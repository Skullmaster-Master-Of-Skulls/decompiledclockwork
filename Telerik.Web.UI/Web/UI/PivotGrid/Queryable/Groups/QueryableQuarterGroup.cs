using System;

namespace Telerik.Web.UI.PivotGrid.Queryable.Groups
{
	/// <summary>
	/// Used for internal grouping by quarters.
	/// This is for internal use only and is not intended to be used directly from your code.
	/// </summary>
	// Token: 0x02000D6A RID: 3434
	public sealed class QueryableQuarterGroup : QueryableGroup
	{
		/// <summary>
		/// Gets the Quarter part of the group.
		/// </summary>
		// Token: 0x170028B4 RID: 10420
		// (get) Token: 0x06008007 RID: 32775 RVA: 0x001D466D File Offset: 0x001D286D
		// (set) Token: 0x06008008 RID: 32776 RVA: 0x001D4675 File Offset: 0x001D2875
		public int Quarter { get; set; }
	}
}
