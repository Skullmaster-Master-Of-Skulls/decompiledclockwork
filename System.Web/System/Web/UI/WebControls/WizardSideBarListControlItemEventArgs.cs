using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200051A RID: 1306
	internal sealed class WizardSideBarListControlItemEventArgs : EventArgs
	{
		// Token: 0x17001371 RID: 4977
		// (get) Token: 0x06004237 RID: 16951 RVA: 0x000D82F7 File Offset: 0x000D64F7
		// (set) Token: 0x06004238 RID: 16952 RVA: 0x000D82FF File Offset: 0x000D64FF
		public WizardSideBarListControlItem Item { get; private set; }

		// Token: 0x06004239 RID: 16953 RVA: 0x000D8308 File Offset: 0x000D6508
		public WizardSideBarListControlItemEventArgs(WizardSideBarListControlItem item)
		{
			this.Item = item;
		}
	}
}
