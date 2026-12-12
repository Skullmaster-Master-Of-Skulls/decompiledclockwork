using System;
using System.Collections.Generic;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// This interface provides access to the <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" />s and <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" />s accumulated during a pivot grouping process.
	/// </summary>
	// Token: 0x02000D0F RID: 3343
	public interface IPivotResults : IAggregateResultProvider
	{
		/// <summary>
		/// A read-only collection of the <see cref="T:Telerik.Web.UI.PivotGrid.Core.GroupDescription" />s used to generate the <see cref="P:Telerik.Web.UI.PivotGrid.Core.IAggregateResultProvider.Root" />'s <see cref="P:Telerik.Web.UI.PivotGrid.Core.Coordinate.RowGroup" /> <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" />s tree.
		/// </summary>
		// Token: 0x170027BA RID: 10170
		// (get) Token: 0x06007C96 RID: 31894
		IReadOnlyList<GroupDescription> RowGroupDescriptions { get; }

		/// <summary>
		/// A read-only collection of the <see cref="T:Telerik.Web.UI.PivotGrid.Core.GroupDescription" />s used to generate the <see cref="P:Telerik.Web.UI.PivotGrid.Core.IAggregateResultProvider.Root" />'s <see cref="P:Telerik.Web.UI.PivotGrid.Core.Coordinate.ColumnGroup" /> <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" />s tree.
		/// </summary>
		// Token: 0x170027BB RID: 10171
		// (get) Token: 0x06007C97 RID: 31895
		IReadOnlyList<GroupDescription> ColumnGroupDescriptions { get; }

		/// <summary>
		/// A read-only collection of the <see cref="T:Telerik.Web.UI.PivotGrid.Core.IAggregateDescription" /> used to generate the the available <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" />s for the <see cref="M:Telerik.Web.UI.PivotGrid.Core.IPivotResults.GetAggregateResult(System.Int32,Telerik.Web.UI.PivotGrid.Core.IGroup,Telerik.Web.UI.PivotGrid.Core.IGroup)" />.
		/// </summary>
		// Token: 0x170027BC RID: 10172
		// (get) Token: 0x06007C98 RID: 31896
		IReadOnlyList<IAggregateDescription> AggregateDescriptions { get; }

		/// <summary>
		/// A read-only collection of the <see cref="T:Telerik.Web.UI.PivotGrid.Core.FilterDescription" /> used to filter the items.
		/// </summary>
		// Token: 0x170027BD RID: 10173
		// (get) Token: 0x06007C99 RID: 31897
		IReadOnlyList<FilterDescription> FilterDescriptions { get; }

		/// <summary>
		/// Gets the AggregateValue for the <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateDescriptionBase" /> at index <paramref name="aggregateIndex" /> for the <paramref name="row" /> and <paramref name="column" /> <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" />s.
		/// </summary>
		/// <param name="aggregateIndex">The index of the <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateDescriptionBase" /> for which a value is retrieved.</param>
		/// <param name="row">An <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" /> from the <see cref="P:Telerik.Web.UI.PivotGrid.Core.IAggregateResultProvider.Root" />'s <see cref="P:Telerik.Web.UI.PivotGrid.Core.Coordinate.RowGroup" /> tree.</param>
		/// <param name="column">An <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" /> from the <see cref="P:Telerik.Web.UI.PivotGrid.Core.IAggregateResultProvider.Root" />'s <see cref="P:Telerik.Web.UI.PivotGrid.Core.Coordinate.ColumnGroup" /> tree.</param>
		/// <returns>Null or <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" /> if it is available.</returns>
		// Token: 0x06007C9A RID: 31898
		AggregateValue GetAggregateResult(int aggregateIndex, IGroup row, IGroup column);

		/// <summary>
		/// Returns the unique keys generated for the GroupDescription located at <see ref="axis" /> at index <see ref="index" />.
		/// </summary>
		/// <param name="axis">The axis.</param>
		/// <param name="index">The GroupDescription index.</param>
		/// <returns>The unique keys.</returns>
		// Token: 0x06007C9B RID: 31899
		IEnumerable<object> GetUniqueKeys(PivotAxis axis, int index);

		/// <summary>
		/// Returns the unique items generated for FilterDescription located at index <paramref name="filterIndex" />.
		/// </summary>
		/// <param name="filterIndex">The FilterDescription index.</param>
		/// <returns>The unique items.</returns>
		// Token: 0x06007C9C RID: 31900
		IEnumerable<object> GetUniqueFilterItems(int filterIndex);
	}
}
