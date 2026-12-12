using System;
using Telerik.Web.UI.PivotGrid.Core.Totals;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Specify the set of properties and methods that a AggregateDescription should implement.
	/// </summary>
	// Token: 0x0200067F RID: 1663
	public interface IAggregateDescription : IDescriptionBase, INamed
	{
		/// <summary>
		/// Get the TotalFormat.
		/// </summary>
		// Token: 0x170013F3 RID: 5107
		// (get) Token: 0x06003CAE RID: 15534
		TotalFormat TotalFormat { get; }

		/// <summary>
		/// Gets a value indicating whether aggregate values should be interpreted as KPIs.
		/// </summary>
		/// <value>
		///   <c>true</c> if values will be interpreted as KPIs; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x170013F4 RID: 5108
		// (get) Token: 0x06003CAF RID: 15535
		bool DisplayValueAsKpi { get; }
	}
}
