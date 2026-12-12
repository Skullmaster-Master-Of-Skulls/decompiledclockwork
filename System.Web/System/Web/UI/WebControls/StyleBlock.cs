using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000474 RID: 1140
	internal class StyleBlock : Control
	{
		// Token: 0x06003859 RID: 14425 RVA: 0x000B789C File Offset: 0x000B5A9C
		public StyleBlockStyles AddStyleDefinition(string selector)
		{
			StyleBlockStyles styleBlockStyles = new StyleBlockStyles(selector, this);
			this._styles.Add(styleBlockStyles);
			return styleBlockStyles;
		}

		// Token: 0x0600385A RID: 14426 RVA: 0x000B78BE File Offset: 0x000B5ABE
		public StyleBlockStyles AddStyleDefinition(string selectorFormat, params object[] args)
		{
			return this.AddStyleDefinition(string.Format(CultureInfo.InvariantCulture, selectorFormat, args));
		}

		// Token: 0x0600385B RID: 14427 RVA: 0x000B78D4 File Offset: 0x000B5AD4
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this._styles.Any<StyleBlockStyles>((StyleBlockStyles s) => !s.Empty))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Type, "text/css");
				writer.RenderBeginTag(HtmlTextWriterTag.Style);
				writer.WriteLine("/* <![CDATA[ */");
				foreach (StyleBlockStyles styleBlockStyles in this._styles.Where<StyleBlockStyles>((StyleBlockStyles s) => !s.Empty))
				{
					styleBlockStyles.Render(writer);
				}
				writer.Write("/* ]]> */");
				writer.RenderEndTag();
			}
		}

		// Token: 0x0400227B RID: 8827
		private List<StyleBlockStyles> _styles = new List<StyleBlockStyles>();
	}
}
