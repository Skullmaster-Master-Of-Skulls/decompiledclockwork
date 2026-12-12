using System;

namespace Telerik.Web.UI.PivotGrid.Core.Aggregates
{
	/// <summary>
	/// Provides initialization context for <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" />.
	/// </summary>
	// Token: 0x02000689 RID: 1673
	public interface IAggregateContext
	{
		/// <summary>
		/// Gets the type of the data item.
		/// </summary>
		// Token: 0x17001402 RID: 5122
		// (get) Token: 0x06003CDF RID: 15583
		Type DataType { get; }

		/// <summary>
		/// Gets a value that indicates if there are calculated groups with calculated <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" />s.
		/// If there are calculated groups they may store values of types different than the <see cref="P:Telerik.Web.UI.PivotGrid.Core.Aggregates.IAggregateContext.DataType" />.
		/// In that case it is recommended to provide <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" /> that accumulate and merge <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" /> convertible to double.
		/// </summary>
		// Token: 0x17001403 RID: 5123
		// (get) Token: 0x06003CE0 RID: 15584
		bool HasCalculatedGroups { get; }
	}
}
