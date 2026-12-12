using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000519 RID: 1305
	internal sealed class WizardSideBarListControlItem
	{
		// Token: 0x1700136E RID: 4974
		// (get) Token: 0x0600422F RID: 16943 RVA: 0x000D8291 File Offset: 0x000D6491
		// (set) Token: 0x06004230 RID: 16944 RVA: 0x000D8299 File Offset: 0x000D6499
		public object DataItem { get; private set; }

		// Token: 0x1700136F RID: 4975
		// (get) Token: 0x06004231 RID: 16945 RVA: 0x000D82A2 File Offset: 0x000D64A2
		// (set) Token: 0x06004232 RID: 16946 RVA: 0x000D82AA File Offset: 0x000D64AA
		public ListItemType ItemType { get; private set; }

		// Token: 0x17001370 RID: 4976
		// (get) Token: 0x06004233 RID: 16947 RVA: 0x000D82B3 File Offset: 0x000D64B3
		// (set) Token: 0x06004234 RID: 16948 RVA: 0x000D82BB File Offset: 0x000D64BB
		public int ItemIndex { get; private set; }

		// Token: 0x06004235 RID: 16949 RVA: 0x000D82C4 File Offset: 0x000D64C4
		public WizardSideBarListControlItem(object dataItem, ListItemType itemType, int itemIndex, Control container)
		{
			this.DataItem = dataItem;
			this.ItemType = itemType;
			this.ItemIndex = itemIndex;
			this._container = container;
		}

		// Token: 0x06004236 RID: 16950 RVA: 0x000D82E9 File Offset: 0x000D64E9
		internal Control FindControl(string id)
		{
			return this._container.FindControl(id);
		}

		// Token: 0x04002556 RID: 9558
		private Control _container;
	}
}
