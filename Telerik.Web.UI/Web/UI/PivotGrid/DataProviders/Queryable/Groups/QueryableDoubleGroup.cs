using System;
using Telerik.Web.UI.PivotGrid.Queryable.Groups;

namespace Telerik.Web.UI.PivotGrid.DataProviders.Queryable.Groups
{
	/// <summary>
	/// Used for internal grouping by numeric ranges.
	/// This is for internal use only and is not intended to be used directly from your code.
	/// </summary>
	// Token: 0x02000D68 RID: 3432
	public sealed class QueryableDoubleGroup : QueryableGroup
	{
		/// <summary>
		/// Gets the start part of the group.
		/// </summary>
		// Token: 0x170028B1 RID: 10417
		// (get) Token: 0x06007FFF RID: 32767 RVA: 0x001D462A File Offset: 0x001D282A
		// (set) Token: 0x06008000 RID: 32768 RVA: 0x001D4632 File Offset: 0x001D2832
		public double Start { get; set; }

		/// <summary>
		/// Gets the end part of the group.
		/// </summary>
		// Token: 0x170028B2 RID: 10418
		// (get) Token: 0x06008001 RID: 32769 RVA: 0x001D463B File Offset: 0x001D283B
		// (set) Token: 0x06008002 RID: 32770 RVA: 0x001D4643 File Offset: 0x001D2843
		public double End { get; set; }
	}
}
