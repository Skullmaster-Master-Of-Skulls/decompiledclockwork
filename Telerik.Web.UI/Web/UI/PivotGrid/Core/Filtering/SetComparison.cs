using System;

namespace Telerik.Web.UI.PivotGrid.Core.Filtering
{
	/// <summary>
	/// A list of all possible filtering conditions used in <see cref="T:Telerik.Web.UI.PivotGrid.Core.Filtering.SetCondition" />.
	/// </summary>
	// Token: 0x02000CBE RID: 3262
	public enum SetComparison
	{
		/// <summary>
		/// Items included in the <see cref="P:Telerik.Web.UI.PivotGrid.Core.Filtering.SetCondition.Items" /> will pass the condition.
		/// </summary>
		// Token: 0x04002165 RID: 8549
		Includes,
		/// <summary>
		/// Items that are not included in the <see cref="P:Telerik.Web.UI.PivotGrid.Core.Filtering.SetCondition.Items" /> will pass the condition.
		/// </summary>
		// Token: 0x04002166 RID: 8550
		DoesNotInclude
	}
}
