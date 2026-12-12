using System;
using System.Collections;
using System.Web.UI.WebControls;

namespace System.Web.UI
{
	/// <summary>Parses page files and is the default <see cref="T:System.Web.UI.ControlBuilder" /> class for parsing page files.</summary>
	// Token: 0x020002D1 RID: 721
	public class FileLevelPageControlBuilder : RootBuilder
	{
		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06002070 RID: 8304 RVA: 0x00067F0E File Offset: 0x0006610E
		internal ICollection ContentBuilderEntries
		{
			get
			{
				return this._contentBuilderEntries;
			}
		}

		/// <summary>Adds the specified literal content to a control. </summary>
		/// <param name="text">The content to add to the control.</param>
		/// <exception cref="T:System.Web.HttpException">The <see cref="M:System.Web.UI.FileLevelPageControlBuilder.AppendLiteralString(System.String)" /> method cannot append the literal string to a content page.</exception>
		// Token: 0x06002071 RID: 8305 RVA: 0x00067F18 File Offset: 0x00066118
		public override void AppendLiteralString(string text)
		{
			if (this._firstLiteralText == null && !Util.IsWhiteSpaceString(text))
			{
				int num = Util.FirstNonWhiteSpaceIndex(text);
				if (num < 0)
				{
					num = 0;
				}
				this._firstLiteralLineNumber = base.Parser._lineNumber - Util.LineCount(text, num, text.Length);
				this._firstLiteralText = text;
				if (this._containsContentPage)
				{
					throw new HttpException(SR.GetString("Only_Content_supported_on_content_page"));
				}
			}
			base.AppendLiteralString(text);
		}

		/// <summary>Adds a <see cref="T:System.Web.UI.ControlBuilder" /> object to the <see cref="T:System.Web.UI.FileLevelPageControlBuilder" /> object for any child controls that belong to the container control.</summary>
		/// <param name="subBuilder">The <see cref="T:System.Web.UI.ControlBuilder" /> assigned to the child control. </param>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.UI.ControlBuilder" /> that was added is associated with a <see cref="T:System.Web.UI.WebControls.Content" /> control and is only allowed on pages that contain <see cref="T:System.Web.UI.WebControls.Content" /> controls.</exception>
		/// <exception cref="T:System.Web.HttpParseException">The content page contained a literal other than a <see cref="T:System.Web.UI.WebControls.Content" /> control.</exception>
		// Token: 0x06002072 RID: 8306 RVA: 0x00067F88 File Offset: 0x00066188
		public override void AppendSubBuilder(ControlBuilder subBuilder)
		{
			if (subBuilder is ContentBuilderInternal)
			{
				ContentBuilderInternal contentBuilderInternal = (ContentBuilderInternal)subBuilder;
				this._containsContentPage = true;
				if (this._contentBuilderEntries == null)
				{
					this._contentBuilderEntries = new ArrayList();
				}
				if (this._firstLiteralText != null)
				{
					throw new HttpParseException(SR.GetString("Only_Content_supported_on_content_page"), null, base.Parser.CurrentVirtualPath, this._firstLiteralText, this._firstLiteralLineNumber);
				}
				if (this._firstControlBuilder != null)
				{
					base.Parser._lineNumber = this._firstControlBuilder.Line;
					throw new HttpException(SR.GetString("Only_Content_supported_on_content_page"));
				}
				TemplatePropertyEntry templatePropertyEntry = new TemplatePropertyEntry();
				templatePropertyEntry.Filter = contentBuilderInternal.ContentPlaceHolderFilter;
				templatePropertyEntry.Name = contentBuilderInternal.ContentPlaceHolder;
				templatePropertyEntry.Builder = contentBuilderInternal;
				this._contentBuilderEntries.Add(templatePropertyEntry);
			}
			else if (this._firstControlBuilder == null)
			{
				if (this._containsContentPage)
				{
					throw new HttpException(SR.GetString("Only_Content_supported_on_content_page"));
				}
				this._firstControlBuilder = subBuilder;
			}
			base.AppendSubBuilder(subBuilder);
		}

		// Token: 0x06002073 RID: 8307 RVA: 0x00068084 File Offset: 0x00066284
		internal override void InitObject(object obj)
		{
			base.InitObject(obj);
			if (this._contentBuilderEntries == null)
			{
				return;
			}
			ICollection filteredPropertyEntrySet = base.GetFilteredPropertyEntrySet(this._contentBuilderEntries);
			foreach (object obj2 in filteredPropertyEntrySet)
			{
				TemplatePropertyEntry templatePropertyEntry = (TemplatePropertyEntry)obj2;
				ContentBuilderInternal contentBuilderInternal = (ContentBuilderInternal)templatePropertyEntry.Builder;
				try
				{
					contentBuilderInternal.SetServiceProvider(base.ServiceProvider);
					this.AddContentTemplate(obj, contentBuilderInternal.ContentPlaceHolder, contentBuilderInternal.BuildObject() as ITemplate);
				}
				finally
				{
					contentBuilderInternal.SetServiceProvider(null);
				}
			}
		}

		// Token: 0x06002074 RID: 8308 RVA: 0x00068138 File Offset: 0x00066338
		internal virtual void AddContentTemplate(object obj, string templateName, ITemplate template)
		{
			Page page = (Page)obj;
			page.AddContentTemplate(templateName, template);
		}

		// Token: 0x06002075 RID: 8309 RVA: 0x00068154 File Offset: 0x00066354
		internal override void SortEntries()
		{
			base.SortEntries();
			ControlBuilder.FilteredPropertyEntryComparer filteredPropertyEntryComparer = null;
			base.ProcessAndSortPropertyEntries(this._contentBuilderEntries, ref filteredPropertyEntryComparer);
		}

		// Token: 0x04001B2D RID: 6957
		private ArrayList _contentBuilderEntries;

		// Token: 0x04001B2E RID: 6958
		private ControlBuilder _firstControlBuilder;

		// Token: 0x04001B2F RID: 6959
		private int _firstLiteralLineNumber;

		// Token: 0x04001B30 RID: 6960
		private bool _containsContentPage;

		// Token: 0x04001B31 RID: 6961
		private string _firstLiteralText;
	}
}
