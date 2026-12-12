using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents an item which is rendered when <see cref="T:Telerik.Web.UI.RadListView" />'s data source is empty
	/// </summary>
	// Token: 0x0200199C RID: 6556
	public class RadListViewEmptyDataItem : RadListViewItem
	{
		/// <summary>
		/// Creates new instance of RadListViewEmptyDataItem
		/// </summary>
		// Token: 0x0600FDA8 RID: 64936 RVA: 0x0038FB5F File Offset: 0x0038DD5F
		public RadListViewEmptyDataItem(RadListView ownerView)
			: base(RadListViewItemType.EmptyDataItem, ownerView)
		{
		}
	}
}
