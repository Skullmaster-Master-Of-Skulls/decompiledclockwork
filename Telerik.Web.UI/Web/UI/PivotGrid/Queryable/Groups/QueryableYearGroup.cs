using System;

namespace Telerik.Web.UI.PivotGrid.Queryable.Groups
{
	/// <summary>
	/// Used for internal grouping by years.
	/// This is for internal use only and is not intended to be used directly from your code.
	/// </summary>
	// Token: 0x02000D6B RID: 3435
	public sealed class QueryableYearGroup : QueryableGroup
	{
		/// <summary>
		/// Gets the Year part of the group.
		/// </summary>
		// Token: 0x170028B5 RID: 10421
		// (get) Token: 0x0600800A RID: 32778 RVA: 0x001D4686 File Offset: 0x001D2886
		// (set) Token: 0x0600800B RID: 32779 RVA: 0x001D468E File Offset: 0x001D288E
		public int Year { get; set; }
	}
}
