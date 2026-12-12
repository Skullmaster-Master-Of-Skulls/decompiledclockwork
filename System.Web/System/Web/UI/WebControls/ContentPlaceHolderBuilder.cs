using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003A2 RID: 930
	internal class ContentPlaceHolderBuilder : ControlBuilder
	{
		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x06002C60 RID: 11360 RVA: 0x00090908 File Offset: 0x0008EB08
		internal string Name
		{
			get
			{
				return this._templateName;
			}
		}

		// Token: 0x06002C61 RID: 11361 RVA: 0x00090910 File Offset: 0x0008EB10
		public override void Init(TemplateParser parser, ControlBuilder parentBuilder, Type type, string tagName, string ID, IDictionary attribs)
		{
			this._contentPlaceHolderID = ID;
			if (parser.FInDesigner)
			{
				base.Init(parser, parentBuilder, type, tagName, ID, attribs);
				return;
			}
			if (string.IsNullOrEmpty(ID))
			{
				throw new HttpException(SR.GetString("Control_Missing_Attribute", new object[] { "ID", type.Name }));
			}
			this._templateName = ID;
			MasterPageParser masterPageParser = parser as MasterPageParser;
			if (masterPageParser == null)
			{
				throw new HttpException(SR.GetString("ContentPlaceHolder_only_in_master"));
			}
			base.Init(parser, parentBuilder, type, tagName, ID, attribs);
			if (masterPageParser.PlaceHolderList.Contains(this.Name))
			{
				throw new HttpException(SR.GetString("ContentPlaceHolder_duplicate_contentPlaceHolderID", new object[] { this.Name }));
			}
			masterPageParser.PlaceHolderList.Add(this.Name);
		}

		// Token: 0x06002C62 RID: 11362 RVA: 0x000909E4 File Offset: 0x0008EBE4
		public override object BuildObject()
		{
			MasterPage masterPage = base.TemplateControl as MasterPage;
			ContentPlaceHolder contentPlaceHolder = (ContentPlaceHolder)base.BuildObject();
			if (this.PageProvidesMatchingContent(masterPage))
			{
				ITemplate template = (ITemplate)masterPage.ContentTemplates[this._contentPlaceHolderID];
				masterPage.InstantiateInContentPlaceHolder(contentPlaceHolder, template);
			}
			return contentPlaceHolder;
		}

		// Token: 0x06002C63 RID: 11363 RVA: 0x00090A34 File Offset: 0x0008EC34
		internal override void BuildChildren(object parentObj)
		{
			MasterPage masterPage = base.TemplateControl as MasterPage;
			if (this.PageProvidesMatchingContent(masterPage))
			{
				return;
			}
			base.BuildChildren(parentObj);
		}

		// Token: 0x06002C64 RID: 11364 RVA: 0x00090A5E File Offset: 0x0008EC5E
		private bool PageProvidesMatchingContent(MasterPage masterPage)
		{
			return masterPage != null && masterPage.ContentTemplates != null && masterPage.ContentTemplates.Contains(this._contentPlaceHolderID);
		}

		// Token: 0x04001F34 RID: 7988
		private string _contentPlaceHolderID;

		// Token: 0x04001F35 RID: 7989
		private string _templateName;
	}
}
