using System;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// This interface provides access to the <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" />s and intermediate <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" />s accumulated during a pivot grouping process.
	/// </summary>
	// Token: 0x02000712 RID: 1810
	public interface IAggregateResultProvider
	{
		/// <summary>
		/// A coordinate with the GrandTotal root <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" />s.
		/// </summary>
		// Token: 0x170014F1 RID: 5361
		// (get) Token: 0x06004055 RID: 16469
		Coordinate Root { get; }

		/// <summary>
		/// Gets the <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" /> for the <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateDescriptionBase" /> at index <paramref name="aggregateIndex" /> for the row and column <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" />s defined by <paramref name="groups" />.
		/// </summary>
		/// <param name="aggregateIndex">The index of the <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateDescriptionBase" /> for which an <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" /> should be retrieved.</param>
		/// <param name="groups">A <see cref="T:Telerik.Web.UI.PivotGrid.Core.Coordinate" /> of the <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" />s we want to retrieve value for.</param>
		/// <returns></returns>
		// Token: 0x06004056 RID: 16470
		AggregateValue GetAggregateResult(int aggregateIndex, Coordinate groups);
	}
}
