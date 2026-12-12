using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000516 RID: 1302
	[SupportsEventValidation]
	internal class WizardDefaultInnerTable : Table
	{
		// Token: 0x06004224 RID: 16932 RVA: 0x000D8235 File Offset: 0x000D6435
		internal WizardDefaultInnerTable()
		{
			base.PreventAutoID();
			this.CellPadding = 0;
			this.CellSpacing = 0;
		}
	}
}
