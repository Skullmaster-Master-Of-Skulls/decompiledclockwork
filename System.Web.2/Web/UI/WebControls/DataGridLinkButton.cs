using System;
using System.Drawing;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000540 RID: 1344
	[SupportsEventValidation]
	internal sealed class DataGridLinkButton : LinkButton
	{
		// Token: 0x06004231 RID: 16945 RVA: 0x001121C4 File Offset: 0x001111C4
		internal DataGridLinkButton()
		{
		}

		// Token: 0x06004232 RID: 16946 RVA: 0x001121CC File Offset: 0x001111CC
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.SetForeColor();
			base.Render(writer);
		}

		// Token: 0x06004233 RID: 16947 RVA: 0x001121DC File Offset: 0x001111DC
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
