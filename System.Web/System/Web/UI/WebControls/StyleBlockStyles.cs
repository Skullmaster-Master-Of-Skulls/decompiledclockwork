using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000475 RID: 1141
	internal class StyleBlockStyles
	{
		// Token: 0x0600385D RID: 14429 RVA: 0x000B79BB File Offset: 0x000B5BBB
		public StyleBlockStyles(string selector, StyleBlock styleControl)
		{
			this._selector = selector;
			this._styleControl = styleControl;
		}

		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x0600385E RID: 14430 RVA: 0x000B79DC File Offset: 0x000B5BDC
		public bool Empty
		{
			get
			{
				return this._styles.Count == 0;
			}
		}

		// Token: 0x0600385F RID: 14431 RVA: 0x000B79EC File Offset: 0x000B5BEC
		public StyleBlockStyles AddStyle(HtmlTextWriterStyle styleName, string value)
		{
			this._styles.Add(styleName, value);
			return this;
		}

		// Token: 0x06003860 RID: 14432 RVA: 0x000B79FC File Offset: 0x000B5BFC
		public StyleBlockStyles AddStyle(string styleName, string value)
		{
			this._styles.Add(styleName, value);
			return this;
		}

		// Token: 0x06003861 RID: 14433 RVA: 0x000B7A0C File Offset: 0x000B5C0C
		public StyleBlockStyles AddStyles(Style style)
		{
			if (style != null)
			{
				this.AddStyles(style.GetStyleAttributes(this._styleControl));
			}
			return this;
		}

		// Token: 0x06003862 RID: 14434 RVA: 0x000B7A28 File Offset: 0x000B5C28
		public StyleBlockStyles AddStyles(CssStyleCollection styles)
		{
			if (styles != null)
			{
				foreach (object obj in styles.Keys)
				{
					string text = (string)obj;
					this._styles.Add(text, styles[text]);
				}
			}
			return this;
		}

		// Token: 0x06003863 RID: 14435 RVA: 0x000B7A94 File Offset: 0x000B5C94
		public void Render(HtmlTextWriter writer)
		{
			writer.WriteLine("{0} {{ {1} }}", this._selector, this._styles.Value);
		}

		// Token: 0x0400227C RID: 8828
		private string _selector;

		// Token: 0x0400227D RID: 8829
		private StyleBlock _styleControl;

		// Token: 0x0400227E RID: 8830
		private CssStyleCollection _styles = new CssStyleCollection();
	}
}
