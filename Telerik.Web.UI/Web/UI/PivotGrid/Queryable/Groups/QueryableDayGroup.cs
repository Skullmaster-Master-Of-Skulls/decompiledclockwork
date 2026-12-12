using System;

namespace Telerik.Web.UI.PivotGrid.Queryable.Groups
{
	/// <summary>
	/// Used for internal grouping by days.
	/// This is for internal use only and is not intended to be used directly from your code.
	/// </summary>
	// Token: 0x02000D67 RID: 3431
	public sealed class QueryableDayGroup : QueryableGroup
	{
		/// <summary>
		/// Gets the Day part of the group.
		/// </summary>
		// Token: 0x170028AF RID: 10415
		// (get) Token: 0x06007FFA RID: 32762 RVA: 0x001D4600 File Offset: 0x001D2800
		// (set) Token: 0x06007FFB RID: 32763 RVA: 0x001D4608 File Offset: 0x001D2808
		public int Day { get; set; }

		/// <summary>
		/// Gets the Month part of the group.
		/// </summary>
		// Token: 0x170028B0 RID: 10416
		// (get) Token: 0x06007FFC RID: 32764 RVA: 0x001D4611 File Offset: 0x001D2811
		// (set) Token: 0x06007FFD RID: 32765 RVA: 0x001D4619 File Offset: 0x001D2819
		public int Month { get; set; }
	}
}
