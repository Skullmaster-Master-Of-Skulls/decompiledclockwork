using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200044A RID: 1098
	internal interface IWizardSideBarListControl
	{
		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x06003510 RID: 13584
		// (set) Token: 0x06003511 RID: 13585
		object DataSource { get; set; }

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x06003512 RID: 13586
		IEnumerable Items { get; }

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x06003513 RID: 13587
		// (set) Token: 0x06003514 RID: 13588
		ITemplate ItemTemplate { get; set; }

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x06003515 RID: 13589
		// (set) Token: 0x06003516 RID: 13590
		int SelectedIndex { get; set; }

		// Token: 0x140000AC RID: 172
		// (add) Token: 0x06003517 RID: 13591
		// (remove) Token: 0x06003518 RID: 13592
		event CommandEventHandler ItemCommand;

		// Token: 0x140000AD RID: 173
		// (add) Token: 0x06003519 RID: 13593
		// (remove) Token: 0x0600351A RID: 13594
		event EventHandler<WizardSideBarListControlItemEventArgs> ItemDataBound;

		// Token: 0x0600351B RID: 13595
		void DataBind();
	}
}
