using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200044D RID: 1101
	internal sealed class LabelLiteral : Literal
	{
		// Token: 0x0600352D RID: 13613 RVA: 0x000AC52D File Offset: 0x000AA72D
		internal LabelLiteral(Control forControl)
		{
			this._for = forControl;
		}

		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x0600352E RID: 13614 RVA: 0x000AC53C File Offset: 0x000AA73C
		// (set) Token: 0x0600352F RID: 13615 RVA: 0x000AC544 File Offset: 0x000AA744
		internal bool RenderAsLabel
		{
			get
			{
				return this._renderAsLabel;
			}
			set
			{
				this._renderAsLabel = value;
			}
		}

		// Token: 0x06003530 RID: 13616 RVA: 0x000AC550 File Offset: 0x000AA750
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this.RenderAsLabel)
			{
				writer.Write("<asp:label runat=\"server\" AssociatedControlID=\"");
				writer.Write(this._for.ID);
				writer.Write("\" ID=\"");
				writer.Write(this._for.ID);
				writer.Write("Label\">");
				writer.Write(base.Text);
				writer.Write("</asp:label>");
				return;
			}
			writer.AddAttribute(HtmlTextWriterAttribute.For, this._for.ClientID);
			writer.RenderBeginTag(HtmlTextWriterTag.Label);
			base.Render(writer);
			writer.RenderEndTag();
		}

		// Token: 0x040021B6 RID: 8630
		internal Control _for;

		// Token: 0x040021B7 RID: 8631
		internal bool _renderAsLabel;
	}
}
