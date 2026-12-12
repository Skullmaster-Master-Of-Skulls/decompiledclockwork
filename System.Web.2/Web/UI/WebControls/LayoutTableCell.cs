using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020005C6 RID: 1478
	internal sealed class LayoutTableCell : TableCell
	{
		// Token: 0x0600481C RID: 18460 RVA: 0x00126A7E File Offset: 0x00125A7E
		protected internal override void AddedControl(Control control, int index)
		{
			if (control.Page == null)
			{
				control.Page = this.Page;
			}
		}

		// Token: 0x0600481D RID: 18461 RVA: 0x00126A94 File Offset: 0x00125A94
		protected internal override void RemovedControl(Control control)
		{
		}
	}
}
