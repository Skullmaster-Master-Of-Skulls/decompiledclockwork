using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Web.UI
{
	// Token: 0x020003D6 RID: 982
	[DataBindingHandler("System.Web.UI.Design.TextDataBindingHandler, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxItem(false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class DesignerDataBoundLiteralControl : Control
	{
		// Token: 0x06002FD8 RID: 12248 RVA: 0x000D4694 File Offset: 0x000D3694
		public DesignerDataBoundLiteralControl()
		{
			base.PreventAutoID();
		}

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x06002FD9 RID: 12249 RVA: 0x000D46A2 File Offset: 0x000D36A2
		// (set) Token: 0x06002FDA RID: 12250 RVA: 0x000D46AA File Offset: 0x000D36AA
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

		// Token: 0x06002FDB RID: 12251 RVA: 0x000D46BD File Offset: 0x000D36BD
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		// Token: 0x06002FDC RID: 12252 RVA: 0x000D46C5 File Offset: 0x000D36C5
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				this._text = (string)savedState;
			}
		}

		// Token: 0x06002FDD RID: 12253 RVA: 0x000D46D6 File Offset: 0x000D36D6
		protected internal override void Render(HtmlTextWriter output)
		{
			output.Write(this._text);
		}

		// Token: 0x06002FDE RID: 12254 RVA: 0x000D46E4 File Offset: 0x000D36E4
		protected override object SaveViewState()
		{
			return this._text;
		}

		// Token: 0x040021F7 RID: 8695
		private string _text;
	}
}
