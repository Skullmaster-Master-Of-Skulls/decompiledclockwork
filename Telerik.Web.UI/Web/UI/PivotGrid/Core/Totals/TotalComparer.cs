using System;
using System.Collections.Generic;

namespace Telerik.Web.UI.PivotGrid.Core.Totals
{
	/// <summary>
	/// A base class TotalComparers. One could be used with <see cref="T:Telerik.Web.UI.PivotGrid.Core.Totals.RankTotals" />.
	/// </summary>
	// Token: 0x02000C62 RID: 3170
	internal abstract class TotalComparer : SettingsNode, IComparer<TotalValue>
	{
		/// <summary>
		/// Compares the two <see cref="T:Telerik.Web.UI.PivotGrid.Core.Totals.TotalValue" />s. The results should be as the result from <see cref="T:System.Collections.Generic.IComparer`1" />.
		/// </summary>
		/// <param name="x">The first <see cref="T:Telerik.Web.UI.PivotGrid.Core.Totals.TotalValue" /> to compare.</param>
		/// <param name="y">The second <see cref="T:Telerik.Web.UI.PivotGrid.Core.Totals.TotalValue" /> to compare.</param>
		/// <returns>A signed integer that indicates the relative values of x and y, as shown: Value Meaning Less than zero - x is less than y. Zero - x equals y. Greater than zero - x is greater than y.</returns>
		// Token: 0x0600778D RID: 30605
		public abstract int Compare(TotalValue x, TotalValue y);
	}
}
