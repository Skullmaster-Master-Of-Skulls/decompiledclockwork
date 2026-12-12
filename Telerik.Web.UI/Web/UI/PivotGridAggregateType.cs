using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Determines the aggregate type when filtering <see cref="T:Telerik.Web.UI.RadPivotGrid" />
	/// with Top and Bottom filtering functions.
	/// </summary>
	// Token: 0x02000DB0 RID: 3504
	public enum PivotGridAggregateType
	{
		/// <summary>
		/// Finds the top or bottom items depending on their sum.
		/// </summary>
		// Token: 0x04002422 RID: 9250
		Sum,
		/// <summary>
		/// Finds the top or bottom items.
		/// </summary>
		// Token: 0x04002423 RID: 9251
		Items,
		/// <summary>
		/// Fintd the top or bottom items depending on their calculated percent.
		/// </summary>
		// Token: 0x04002424 RID: 9252
		Percent
	}
}
