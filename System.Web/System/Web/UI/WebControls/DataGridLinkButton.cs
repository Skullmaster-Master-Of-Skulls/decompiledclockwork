using System;
using System.Drawing;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003C2 RID: 962
	[SupportsEventValidation]
	internal sealed class DataGridLinkButton : LinkButton
	{
		// Token: 0x06002E6C RID: 11884 RVA: 0x00097F98 File Offset: 0x00096198
		internal DataGridLinkButton()
		{
		}

		// Token: 0x06002E6D RID: 11885 RVA: 0x00097FA0 File Offset: 0x000961A0
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.SetForeColor();
			base.Render(writer);
		}

		// Token: 0x06002E6E RID: 11886 RVA: 0x00097FB0 File Offset: 0x000961B0
		private void SetForeColor()
		{
			if (!base.ControlStyle.IsSet(4))
			{
				Control control = this;
				for (int i = 0; i < 3; i++)
				{
					control = control.Parent;
					Color foreColor = ((WebControl)control).ForeColor;
					if (foreColor != Color.Empty)
					{
						this.ForeColor = foreColor;
						return;
					}
				}
			}
		}
	}
}
