using System;
using System.Collections;
using System.Globalization;
using System.Web.UI.WebControls;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Provides programmatic access to the HTML <see langword="head" /> element in server code.</summary>
	// Token: 0x02000348 RID: 840
	[ControlBuilder(typeof(HtmlHeadBuilder))]
	public sealed class HtmlHead : HtmlGenericControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlHead" /> class.</summary>
		// Token: 0x060026A3 RID: 9891 RVA: 0x0007E785 File Offset: 0x0007C985
		public HtmlHead()
			: base("head")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlHead" /> class by using the specified tag.</summary>
		/// <param name="tag">A string that specifies the tag name of the control.</param>
		// Token: 0x060026A4 RID: 9892 RVA: 0x0007E792 File Offset: 0x0007C992
		public HtmlHead(string tag)
			: base(tag)
		{
			if (tag == null)
			{
				tag = string.Empty;
			}
			this._tagName = tag;
		}

		/// <summary>Gets an <see cref="T:System.Web.UI.IStyleSheet" /> instance that represents the style rules in the <see cref="T:System.Web.UI.HtmlControls.HtmlHead" /> control.</summary>
		/// <returns>An object that represents the style rules in the <see cref="T:System.Web.UI.HtmlControls.HtmlHead" /> control.</returns>
		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x060026A5 RID: 9893 RVA: 0x0007E7AC File Offset: 0x0007C9AC
		public IStyleSheet StyleSheet
		{
			get
			{
				if (this._styleSheet == null)
				{
					this._styleSheet = new HtmlHead.StyleSheetInternal(this);
				}
				return this._styleSheet;
			}
		}

		/// <summary>Gets the page title.</summary>
		/// <returns>The page title.</returns>
		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x060026A6 RID: 9894 RVA: 0x0007E7C8 File Offset: 0x0007C9C8
		// (set) Token: 0x060026A7 RID: 9895 RVA: 0x0007E7E4 File Offset: 0x0007C9E4
		public string Title
		{
			get
			{
				if (this._title == null)
				{
					return this._cachedTitleText;
				}
				return this._title.Text;
			}
			set
			{
				if (this._title == null)
				{
					this._cachedTitleText = value;
					return;
				}
				this._title.Text = value;
			}
		}

		/// <summary>Gets the content of the "description" <see langword="meta" /> element.</summary>
		/// <returns>The content of the "description" <see langword="meta" /> element.</returns>
		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x060026A8 RID: 9896 RVA: 0x0007E802 File Offset: 0x0007CA02
		// (set) Token: 0x060026A9 RID: 9897 RVA: 0x0007E81E File Offset: 0x0007CA1E
		public string Description
		{
			get
			{
				if (this._description == null)
				{
					return this._cachedDescription;
				}
				return this._description.Content;
			}
			set
			{
				if (this._description == null)
				{
					this._cachedDescription = value;
					return;
				}
				this._description.Content = value;
			}
		}

		/// <summary>Gets the content of the "keywords" <see langword="meta" /> element.</summary>
		/// <returns>The content of the "keywords" <see langword="meta" /> element.</returns>
		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x060026AA RID: 9898 RVA: 0x0007E83C File Offset: 0x0007CA3C
		// (set) Token: 0x060026AB RID: 9899 RVA: 0x0007E858 File Offset: 0x0007CA58
		public string Keywords
		{
			get
			{
				if (this._keywords == null)
				{
					return this._cachedKeywords;
				}
				return this._keywords.Content;
			}
			set
			{
				if (this._keywords == null)
				{
					this._cachedKeywords = value;
					return;
				}
				this._keywords.Content = value;
			}
		}

		// Token: 0x060026AC RID: 9900 RVA: 0x0007E878 File Offset: 0x0007CA78
		protected internal override void AddedControl(Control control, int index)
		{
			base.AddedControl(control, index);
			if (!(control is HtmlTitle))
			{
				if (control is HtmlMeta)
				{
					HtmlMeta htmlMeta = (HtmlMeta)control;
					if (this._description == null && string.Equals(htmlMeta.Name, "description", StringComparison.OrdinalIgnoreCase))
					{
						this._description = htmlMeta;
						return;
					}
					if (this._keywords == null && string.Equals(htmlMeta.Name, "keywords", StringComparison.OrdinalIgnoreCase))
					{
						this._keywords = htmlMeta;
					}
				}
				return;
			}
			if (this._title != null)
			{
				throw new HttpException(SR.GetString("HtmlHead_OnlyOneTitleAllowed"));
			}
			this._title = (HtmlTitle)control;
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x0007E910 File Offset: 0x0007CB10
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			Page page = this.Page;
			if (page == null)
			{
				throw new HttpException(SR.GetString("Head_Needs_Page"));
			}
			if (page.Header != null)
			{
				throw new HttpException(SR.GetString("HtmlHead_OnlyOneHeadAllowed"));
			}
			page.SetHeader(this);
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x0007E95D File Offset: 0x0007CB5D
		internal void RegisterCssStyleString(string outputString)
		{
			((HtmlHead.StyleSheetInternal)this.StyleSheet).CSSStyleString = outputString;
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x0007E970 File Offset: 0x0007CB70
		protected internal override void RemovedControl(Control control)
		{
			base.RemovedControl(control);
			if (control is HtmlTitle)
			{
				this._title = null;
				return;
			}
			if (control == this._description)
			{
				this._description = null;
				return;
			}
			if (control == this._keywords)
			{
				this._keywords = null;
			}
		}

		// Token: 0x060026B0 RID: 9904 RVA: 0x0007E9AC File Offset: 0x0007CBAC
		protected internal override void RenderChildren(HtmlTextWriter writer)
		{
			base.RenderChildren(writer);
			if (this._title == null)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Title);
				if (this._cachedTitleText != null)
				{
					writer.Write(this._cachedTitleText);
				}
				writer.RenderEndTag();
			}
			if (this._description == null && !string.IsNullOrEmpty(this._cachedDescription))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Name, "description");
				writer.AddAttribute(HtmlTextWriterAttribute.Content, this._cachedDescription);
				writer.RenderBeginTag(HtmlTextWriterTag.Meta);
				writer.RenderEndTag();
			}
			if (this._keywords == null && !string.IsNullOrEmpty(this._cachedKeywords))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Name, "keywords");
				writer.AddAttribute(HtmlTextWriterAttribute.Content, this._cachedKeywords);
				writer.RenderBeginTag(HtmlTextWriterTag.Meta);
				writer.RenderEndTag();
			}
			if (this.Page.Request.Browser["requiresXhtmlCssSuppression"] != "true")
			{
				this.RenderStyleSheet(writer);
			}
		}

		// Token: 0x060026B1 RID: 9905 RVA: 0x0007EA93 File Offset: 0x0007CC93
		internal void RenderStyleSheet(HtmlTextWriter writer)
		{
			if (this._styleSheet != null)
			{
				this._styleSheet.Render(writer);
			}
		}

		// Token: 0x060026B2 RID: 9906 RVA: 0x0007EAAC File Offset: 0x0007CCAC
		internal static void RenderCssRule(CssTextWriter cssWriter, string selector, Style style, IUrlResolutionService urlResolver)
		{
			cssWriter.WriteBeginCssRule(selector);
			CssStyleCollection styleAttributes = style.GetStyleAttributes(urlResolver);
			styleAttributes.Render(cssWriter);
			cssWriter.WriteEndCssRule();
		}

		// Token: 0x04001DB8 RID: 7608
		private HtmlHead.StyleSheetInternal _styleSheet;

		// Token: 0x04001DB9 RID: 7609
		private HtmlTitle _title;

		// Token: 0x04001DBA RID: 7610
		private string _cachedTitleText;

		// Token: 0x04001DBB RID: 7611
		private HtmlMeta _description;

		// Token: 0x04001DBC RID: 7612
		private string _cachedDescription;

		// Token: 0x04001DBD RID: 7613
		private HtmlMeta _keywords;

		// Token: 0x04001DBE RID: 7614
		private string _cachedKeywords;

		// Token: 0x0200098C RID: 2444
		private sealed class StyleSheetInternal : IStyleSheet, IUrlResolutionService
		{
			// Token: 0x06006A5E RID: 27230 RVA: 0x0017B841 File Offset: 0x00179A41
			public StyleSheetInternal(HtmlHead owner)
			{
				this._owner = owner;
			}

			// Token: 0x17001D42 RID: 7490
			// (get) Token: 0x06006A5F RID: 27231 RVA: 0x0017B850 File Offset: 0x00179A50
			// (set) Token: 0x06006A60 RID: 27232 RVA: 0x0017B858 File Offset: 0x00179A58
			internal string CSSStyleString
			{
				get
				{
					return this._cssStyleString;
				}
				set
				{
					this._cssStyleString = value;
				}
			}

			// Token: 0x06006A61 RID: 27233 RVA: 0x0017B864 File Offset: 0x00179A64
			public void Render(HtmlTextWriter writer)
			{
				if (this._styles == null && this._selectorStyles == null && this.CSSStyleString == null)
				{
					return;
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Type, "text/css");
				writer.RenderBeginTag(HtmlTextWriterTag.Style);
				CssTextWriter cssTextWriter = new CssTextWriter(writer);
				if (this._styles != null)
				{
					for (int i = 0; i < this._styles.Count; i++)
					{
						HtmlHead.StyleSheetInternal.StyleInfo styleInfo = (HtmlHead.StyleSheetInternal.StyleInfo)this._styles[i];
						string registeredCssClass = styleInfo.style.RegisteredCssClass;
						if (registeredCssClass.Length != 0)
						{
							HtmlHead.RenderCssRule(cssTextWriter, "." + registeredCssClass, styleInfo.style, styleInfo.urlResolver);
						}
					}
				}
				if (this._selectorStyles != null)
				{
					for (int j = 0; j < this._selectorStyles.Count; j++)
					{
						SelectorStyleInfo selectorStyleInfo = (SelectorStyleInfo)this._selectorStyles[j];
						HtmlHead.RenderCssRule(cssTextWriter, selectorStyleInfo.selector, selectorStyleInfo.style, selectorStyleInfo.urlResolver);
					}
				}
				if (this.CSSStyleString != null)
				{
					writer.Write(this.CSSStyleString);
				}
				writer.RenderEndTag();
			}

			// Token: 0x06006A62 RID: 27234 RVA: 0x0017B974 File Offset: 0x00179B74
			void IStyleSheet.CreateStyleRule(Style style, IUrlResolutionService urlResolver, string selector)
			{
				if (style == null)
				{
					throw new ArgumentNullException("style");
				}
				if (selector.Length == 0)
				{
					throw new ArgumentNullException("selector");
				}
				if (this._selectorStyles == null)
				{
					this._selectorStyles = new ArrayList();
				}
				if (urlResolver == null)
				{
					urlResolver = this;
				}
				SelectorStyleInfo selectorStyleInfo = new SelectorStyleInfo();
				selectorStyleInfo.selector = selector;
				selectorStyleInfo.style = style;
				selectorStyleInfo.urlResolver = urlResolver;
				this._selectorStyles.Add(selectorStyleInfo);
				Page page = this._owner.Page;
				if (page.PartialCachingControlStack != null)
				{
					foreach (object obj in page.PartialCachingControlStack)
					{
						BasePartialCachingControl basePartialCachingControl = (BasePartialCachingControl)obj;
						basePartialCachingControl.RegisterStyleInfo(selectorStyleInfo);
					}
				}
			}

			// Token: 0x06006A63 RID: 27235 RVA: 0x0017BA48 File Offset: 0x00179C48
			void IStyleSheet.RegisterStyle(Style style, IUrlResolutionService urlResolver)
			{
				if (style == null)
				{
					throw new ArgumentNullException("style");
				}
				if (this._styles == null)
				{
					this._styles = new ArrayList();
				}
				else if (style.RegisteredCssClass.Length != 0)
				{
					throw new InvalidOperationException(SR.GetString("HtmlHead_StyleAlreadyRegistered"));
				}
				if (urlResolver == null)
				{
					urlResolver = this;
				}
				HtmlHead.StyleSheetInternal.StyleInfo styleInfo = new HtmlHead.StyleSheetInternal.StyleInfo();
				styleInfo.style = style;
				styleInfo.urlResolver = urlResolver;
				int autoGenCount = this._autoGenCount;
				this._autoGenCount = autoGenCount + 1;
				int num = autoGenCount;
				string text = "aspnet_s" + num.ToString(NumberFormatInfo.InvariantInfo);
				style.SetRegisteredCssClass(text);
				this._styles.Add(styleInfo);
			}

			// Token: 0x06006A64 RID: 27236 RVA: 0x0017BAEC File Offset: 0x00179CEC
			string IUrlResolutionService.ResolveClientUrl(string relativeUrl)
			{
				return this._owner.ResolveClientUrl(relativeUrl);
			}

			// Token: 0x040038C6 RID: 14534
			private HtmlHead _owner;

			// Token: 0x040038C7 RID: 14535
			private ArrayList _styles;

			// Token: 0x040038C8 RID: 14536
			private ArrayList _selectorStyles;

			// Token: 0x040038C9 RID: 14537
			private int _autoGenCount;

			// Token: 0x040038CA RID: 14538
			private string _cssStyleString;

			// Token: 0x02000A8D RID: 2701
			private sealed class StyleInfo
			{
				// Token: 0x04003BE0 RID: 15328
				public Style style;

				// Token: 0x04003BE1 RID: 15329
				public IUrlResolutionService urlResolver;
			}
		}
	}
}
