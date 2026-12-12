using System;
using System.ComponentModel;

namespace System.Web.UI
{
	/// <summary>Represents the design-time version of the <see cref="T:System.Web.UI.DataBoundLiteralControl" /> control. This class cannot be inherited.</summary>
	// Token: 0x02000273 RID: 627
	[DataBindingHandler("System.Web.UI.Design.TextDataBindingHandler, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxItem(false)]
	public sealed class DesignerDataBoundLiteralControl : Control
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.DesignerDataBoundLiteralControl" /> class.</summary>
		// Token: 0x06001DCE RID: 7630 RVA: 0x000608A9 File Offset: 0x0005EAA9
		public DesignerDataBoundLiteralControl()
		{
			base.PreventAutoID();
		}

		/// <summary>Gets or sets the text content of the <see cref="T:System.Web.UI.DataBoundLiteralControl" /> control.</summary>
		/// <returns>A <see cref="T:System.String" /> that represents the text in the &lt;%# … %&gt; data-binding expression.</returns>
		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06001DCF RID: 7631 RVA: 0x000608B7 File Offset: 0x0005EAB7
		// (set) Token: 0x06001DD0 RID: 7632 RVA: 0x000608BF File Offset: 0x0005EABF
		public string Text
		{
			get
			{
				return this._text;
			}
			set
			{
				this._text = ((value != null) ? value : string.Empty);
			}
		}

		// Token: 0x06001DD1 RID: 7633 RVA: 0x0006080F File Offset: 0x0005EA0F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		// Token: 0x06001DD2 RID: 7634 RVA: 0x000608D2 File Offset: 0x0005EAD2
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				this._text = (string)savedState;
			}
		}

		// Token: 0x06001DD3 RID: 7635 RVA: 0x000608E3 File Offset: 0x0005EAE3
		protected internal override void Render(HtmlTextWriter output)
		{
			output.Write(this._text);
		}

		// Token: 0x06001DD4 RID: 7636 RVA: 0x000608B7 File Offset: 0x0005EAB7
		protected override object SaveViewState()
		{
			return this._text;
		}

		// Token: 0x04001969 RID: 6505
		private string _text;
	}
}
