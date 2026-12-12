using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// <see cref="T:Telerik.Web.UI.RadListViewItem" /> representing empty item which will be shown when no records
	/// are returned as DataSource for <see cref="T:Telerik.Web.UI.RadListView" />.
	/// </summary>
	// Token: 0x0200199B RID: 6555
	public class RadListViewEmptyItem : RadListViewItem
	{
		// Token: 0x0600FDA7 RID: 64935 RVA: 0x0038FB55 File Offset: 0x0038DD55
		public RadListViewEmptyItem(RadListView ownerView)
			: base(RadListViewItemType.EmptyItem, ownerView)
		{
		}
	}
}
