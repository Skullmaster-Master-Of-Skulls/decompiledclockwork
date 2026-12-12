using System;

namespace Telerik.Web.UI.PivotGrid.Queryable.Groups
{
	/// <summary>
	/// Used for internal grouping by months.
	/// This is for internal use only and is not intended to be used directly from your code.
	/// </summary>
	// Token: 0x02000D69 RID: 3433
	public sealed class QueryableMonthGroup : QueryableGroup
	{
		/// <summary>
		/// Gets the Month part of the group.
		/// </summary>
		// Token: 0x170028B3 RID: 10419
		// (get) Token: 0x06008004 RID: 32772 RVA: 0x001D4654 File Offset: 0x001D2854
		// (set) Token: 0x06008005 RID: 32773 RVA: 0x001D465C File Offset: 0x001D285C
		public int Month { get; set; }
	}
}
