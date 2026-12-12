using System;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// A list of all possible filtering conditions used in <see cref="T:Telerik.Web.UI.PivotGrid.Core.Filtering.ComparisonCondition" />.
	/// </summary>
	// Token: 0x02000CBB RID: 3259
	public enum Comparison
	{
		/// <summary>
		/// <see cref="T:Telerik.Web.UI.PivotGrid.Core.Filtering.ComparisonCondition" /> checks if the compared value equals the comparison value.
		/// </summary>
		// Token: 0x0400215B RID: 8539
		Equals,
		/// <summary>
		/// <see cref="T:Telerik.Web.UI.PivotGrid.Core.Filtering.ComparisonCondition" /> checks if the compared value does not equals the comparison value.
		/// </summary>
		// Token: 0x0400215C RID: 8540
		DoesNotEqual,
		/// <summary>
		/// <see cref="T:Telerik.Web.UI.PivotGrid.Core.Filtering.ComparisonCondition" /> checks if the compared value is greater than the comparison value.
		/// </summary>
		// Token: 0x0400215D RID: 8541
		IsGreaterThan,
		/// <summary>
		/// <see cref="T:Telerik.Web.UI.PivotGrid.Core.Filtering.ComparisonCondition" /> checks if the compared value is greater than or equal the comparison value.
		/// </summary>
		// Token: 0x0400215E RID: 8542
		IsGreaterThanOrEqualTo,
		/// <summary>
		/// <see cref="T:Telerik.Web.UI.PivotGrid.Core.Filtering.ComparisonCondition" /> checks if the compared value is less than the comparison value.
		/// </summary>
		// Token: 0x0400215F RID: 8543
		IsLessThan,
		/// <summary>
		/// <see cref="T:Telerik.Web.UI.PivotGrid.Core.Filtering.ComparisonCondition" /> checks if the compared value is less than or equal to the comparison value.
		/// </summary>
		// Token: 0x04002160 RID: 8544
		IsLessThanOrEqualTo
	}
}
