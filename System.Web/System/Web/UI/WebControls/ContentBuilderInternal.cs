using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200039E RID: 926
	internal class ContentBuilderInternal : TemplateBuilder
	{
		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x06002C46 RID: 11334 RVA: 0x0009057D File Offset: 0x0008E77D
		public override Type BindingContainerType
		{
			get
			{
				return typeof(Control);
			}
		}

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x06002C47 RID: 11335 RVA: 0x00090589 File Offset: 0x0008E789
		internal string ContentPlaceHolderFilter
		{
			get
			{
				return this._contentPlaceHolderFilter;
			}
		}

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x06002C48 RID: 11336 RVA: 0x00090591 File Offset: 0x0008E791
		internal string ContentPlaceHolder
		{
			get
			{
				return this._contentPlaceHolder;
			}
		}

		// Token: 0x06002C49 RID: 11337 RVA: 0x00090599 File Offset: 0x0008E799
		public override object BuildObject()
		{
			if (base.InDesigner)
			{
				return base.BuildObjectInternal();
			}
			return base.BuildObject();
		}

		// Token: 0x06002C4A RID: 11338 RVA: 0x000905B0 File Offset: 0x0008E7B0
		public override void InstantiateIn(Control container)
		{
			base.InstantiateIn(container);
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				TemplateControl templateControl = httpContext.TemplateControl;
				if (templateControl != null && templateControl.NoCompile)
				{
					foreach (object obj in container.Controls)
					{
						Control control = (Control)obj;
						control.TemplateControl = templateControl;
					}
				}
			}
		}

		// Token: 0x06002C4B RID: 11339 RVA: 0x00090630 File Offset: 0x0008E830
		public override void Init(TemplateParser parser, ControlBuilder parentBuilder, Type type, string tagName, string ID, IDictionary attribs)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			ParsedAttributeCollection parsedAttributeCollection = ControlBuilder.ConvertDictionaryToParsedAttributeCollection(attribs);
			foreach (object obj in parsedAttributeCollection.GetFilteredAttributeDictionaries())
			{
				FilteredAttributeDictionary filteredAttributeDictionary = (FilteredAttributeDictionary)obj;
				string filter = filteredAttributeDictionary.Filter;
				foreach (object obj2 in ((IEnumerable)filteredAttributeDictionary))
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
					string text = (string)dictionaryEntry.Key;
					if (StringUtil.EqualsIgnoreCase(text, "ContentPlaceHolderID"))
					{
						if (this._contentPlaceHolder != null)
						{
							throw new HttpException(SR.GetString("Content_only_one_contentPlaceHolderID_allowed"));
						}
						this._contentPlaceHolder = dictionaryEntry.Value.ToString();
						this._contentPlaceHolderFilter = filter;
					}
					else if (ContentBuilderInternal.attributesToPreserve.Contains(text, StringComparer.OrdinalIgnoreCase))
					{
						dictionary[text] = dictionaryEntry.Value.ToString();
					}
				}
			}
			if (!parser.FInDesigner)
			{
				if (this._contentPlaceHolder == null)
				{
					throw new HttpException(SR.GetString("Control_Missing_Attribute", new object[] { "ContentPlaceHolderID", type.Name }));
				}
				attribs.Clear();
				foreach (KeyValuePair<string, string> keyValuePair in dictionary)
				{
					attribs[keyValuePair.Key] = keyValuePair.Value;
				}
			}
			base.Init(parser, parentBuilder, type, tagName, ID, attribs);
		}

		// Token: 0x06002C4C RID: 11340 RVA: 0x000907FC File Offset: 0x0008E9FC
		internal override void SetParentBuilder(ControlBuilder parentBuilder)
		{
			if (!base.InDesigner && !(parentBuilder is FileLevelPageControlBuilder))
			{
				throw new HttpException(SR.GetString("Content_allowed_in_top_level_only"));
			}
			base.SetParentBuilder(parentBuilder);
		}

		// Token: 0x04001F2B RID: 7979
		private const string _contentPlaceHolderIDPropName = "ContentPlaceHolderID";

		// Token: 0x04001F2C RID: 7980
		private static string[] attributesToPreserve = new string[] { "ClientIDMode", "ViewStateMode" };

		// Token: 0x04001F2D RID: 7981
		private string _contentPlaceHolder;

		// Token: 0x04001F2E RID: 7982
		private string _contentPlaceHolderFilter;
	}
}
