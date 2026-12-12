using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200044F RID: 1103
	internal sealed class LayoutTableCell : TableCell
	{
		// Token: 0x06003533 RID: 13619 RVA: 0x000AC67A File Offset: 0x000AA87A
		protected internal override void AddedControl(Control control, int index)
		{
			if (control.Page == null)
			{
				control.Page = this.Page;
			}
		}

		// Token: 0x06003534 RID: 13620 RVA: 0x00006164 File Offset: 0x00004364
		protected internal override void RemovedControl(Control control)
		{
		}
	}
}
