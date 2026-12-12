using System;

namespace Telerik.Web.UI.PivotGrid.Core.Filtering
{
	/// <summary>
	/// A list of all possible filtering conditions used in <see cref="T:Telerik.Web.UI.PivotGrid.Core.Filtering.IntervalCondition" />.
	/// </summary>
	// Token: 0x02000CBC RID: 3260
	public enum IntervalComparison
	{
		/// <summary>
		/// <see cref="T:Telerik.Web.UI.PivotGrid.Core.Filtering.IntervalCondition" /> that checks if a value is within an interval.
		/// </summary>
		// Token: 0x04002162 RID: 8546
		IsBetween,
		/// <summary>
		/// Gets the <see cref="T:Telerik.Web.UI.PivotGrid.Core.Filtering.IntervalCondition" /> that checks if a value is outside an interval.
		/// </summary>
		// Token: 0x04002163 RID: 8547
		IsNotBetween
	}
}
