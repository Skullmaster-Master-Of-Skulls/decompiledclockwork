using System;
using System.Collections.Generic;
using System.ComponentModel;
using Telerik.Web.UI.PivotGrid.Core.Fields;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Provides data access for pivot grouping.
	/// </summary>
	// Token: 0x02000C8A RID: 3210
	public interface IDataProvider : INotifyPropertyChanged, ISupportInitialize
	{
		/// <summary>
		/// Occurs when the current operation has completed.
		/// </summary>
		// Token: 0x14000121 RID: 289
		// (add) Token: 0x06007850 RID: 30800
		// (remove) Token: 0x06007851 RID: 30801
		event EventHandler<DataProviderStatusChangedEventArgs> StatusChanged;

		/// <summary>
		/// Occurs when description should be prepared for a specified field info.
		/// </summary>
		// Token: 0x14000122 RID: 290
		// (add) Token: 0x06007852 RID: 30802
		// (remove) Token: 0x06007853 RID: 30803
		event EventHandler<PrepareDescriptionForFieldEventArgs> PrepareDescriptionForField;

		/// <summary>
		/// Gets the status of this instance.
		/// </summary>
		// Token: 0x170026DA RID: 9946
		// (get) Token: 0x06007854 RID: 30804
		DataProviderStatus Status { get; }

		/// <summary>
		/// Gets the results from the last grouping.
		/// </summary>
		// Token: 0x170026DB RID: 9947
		// (get) Token: 0x06007855 RID: 30805
		IPivotResults Results { get; }

		/// <summary>
		/// Gets or sets the <see cref="T:Telerik.Web.UI.PivotGrid.Core.IPivotSettings" /> instance that is being used.
		/// </summary>
		// Token: 0x170026DC RID: 9948
		// (get) Token: 0x06007856 RID: 30806
		IPivotSettings Settings { get; }

		/// <summary>
		/// Gets the <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IFieldInfoData" /> instance that provided information for all available properties of the data source.
		/// </summary>
		/// <value>
		/// The field information.
		/// </value>
		// Token: 0x170026DD RID: 9949
		// (get) Token: 0x06007857 RID: 30807
		IFieldInfoData FieldInfos { get; }

		/// <summary>
		/// Gets or sets a value indicating where the aggregate groups should be positioned.
		/// </summary>
		// Token: 0x170026DE RID: 9950
		// (get) Token: 0x06007858 RID: 30808
		// (set) Token: 0x06007859 RID: 30809
		PivotAxis AggregatesPosition { get; set; }

		/// <summary>
		/// Gets or sets the position where groups for the aggregates should be placed.
		/// </summary>
		// Token: 0x170026DF RID: 9951
		// (get) Token: 0x0600785A RID: 30810
		// (set) Token: 0x0600785B RID: 30811
		int AggregatesLevel { get; set; }

		/// <summary>
		/// Gets the state object that is provided to <see cref="M:Telerik.Web.UI.PivotGrid.Core.Fields.IFieldDescriptionProvider.GetDescriptionsDataAsync(System.Object)" /> method.
		/// </summary>
		/// <returns>The object that will be passed to <see cref="M:Telerik.Web.UI.PivotGrid.Core.Fields.IFieldDescriptionProvider.GetDescriptionsDataAsync(System.Object)" /> method.</returns>
		// Token: 0x170026E0 RID: 9952
		// (get) Token: 0x0600785C RID: 30812
		object State { get; }

		/// <summary>
		/// Gets or sets a property that indicates if changes to the grouping settings would trigger computations immediately when invalidated or on explicit <see cref="M:Telerik.Web.UI.PivotGrid.Core.IDataProvider.Refresh" />.
		/// </summary>
		// Token: 0x170026E1 RID: 9953
		// (get) Token: 0x0600785D RID: 30813
		// (set) Token: 0x0600785E RID: 30814
		bool DeferUpdates { get; set; }

		/// <summary>
		/// Gets a value that indicates if there are pending changes since the last <see cref="M:Telerik.Web.UI.PivotGrid.Core.IDataProvider.Refresh" />.
		/// The value will be true after a change is applied.
		/// The value will be false after an automatic or user triggered <see cref="M:Telerik.Web.UI.PivotGrid.Core.IDataProvider.Refresh" />.
		/// The value will be false during any work or download process so even if false <see cref="P:Telerik.Web.UI.PivotGrid.Core.IDataProvider.Results" /> may not be ready yet.
		/// In that case you may check <see cref="P:Telerik.Web.UI.PivotGrid.Core.IDataProvider.Status" /> for additional information.
		/// </summary>
		// Token: 0x170026E2 RID: 9954
		// (get) Token: 0x0600785F RID: 30815
		bool HasPendingChanges { get; }

		/// <summary>
		/// Force recalculation operation.
		/// </summary>
		// Token: 0x06007860 RID: 30816
		void Refresh();

		/// <summary>
		/// Block the calling thread until all calculations performed by calling <see cref="M:Telerik.Web.UI.PivotGrid.Core.IDataProvider.Refresh" /> method completes.
		/// </summary>
		// Token: 0x06007861 RID: 30817
		void BlockUntilRefreshCompletes();

		/// <summary>
		/// Enters a defer cycle that you can use to merge changes to the data provider and delay automatic refresh.
		/// </summary>
		/// <returns>An IDisposable object that you can use to dispose of the calling object.</returns>
		// Token: 0x06007862 RID: 30818
		IDisposable DeferRefresh();

		/// <summary>
		/// Creates and returns an aggregate description suitable for the supplied field description.
		/// </summary>
		/// <param name="info">A <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IPivotFieldInfo" /> instance.</param>
		/// <returns>An <see cref="T:Telerik.Web.UI.PivotGrid.Core.IAggregateDescription" /> instance.</returns>
		// Token: 0x06007863 RID: 30819
		IAggregateDescription GetAggregateDescriptionForFieldDescription(IPivotFieldInfo info);

		/// <summary>
		/// Creates and returns a group description suitable for the supplied field description.
		/// </summary>
		/// <param name="info">A <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IPivotFieldInfo" /> instance.</param>
		/// <returns>An <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroupDescription" /> instance.</returns>
		// Token: 0x06007864 RID: 30820
		IGroupDescription GetGroupDescriptionForFieldDescription(IPivotFieldInfo info);

		/// <summary>
		/// Returns a filter description suitable for the supplied field description.
		/// </summary>
		/// <param name="info">A <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IPivotFieldInfo" /> instance.</param>
		/// <returns>An <see cref="T:Telerik.Web.UI.PivotGrid.Core.FilterDescription" /> instance.</returns>
		// Token: 0x06007865 RID: 30821
		FilterDescription GetFilterDescriptionForFieldDescription(IPivotFieldInfo info);

		/// <summary>
		/// Returns a list of suitable functions for the supplied aggregate description.
		/// </summary>
		/// <param name="aggregateDescription">The <see cref="T:Telerik.Web.UI.PivotGrid.Core.IAggregateDescription" />.</param>
		/// <returns>A list of possible aggregate functions.</returns>
		// Token: 0x06007866 RID: 30822
		[Obsolete("Not used. Obsoleted after 2013.Q2.SP1")]
		IEnumerable<object> GetAggregateFunctionsForAggregateDescription(IAggregateDescription aggregateDescription);

		/// <summary>
		/// Set the <paramref name="aggregateFunction" /> retrieved from <see cref="M:Telerik.Web.UI.PivotGrid.Core.IDataProvider.GetAggregateFunctionsForAggregateDescription(Telerik.Web.UI.PivotGrid.Core.IAggregateDescription)" /> to the <paramref name="aggregateDescription" />.
		/// </summary>
		/// <param name="aggregateDescription">The <see cref="T:Telerik.Web.UI.PivotGrid.Core.IAggregateDescription" />.</param>
		/// <param name="aggregateFunction">The aggregate function.</param>
		// Token: 0x06007867 RID: 30823
		[Obsolete("Not used. Obsoleted after 2013.Q2.SP1")]
		void SetAggregateFunctionToAggregateDescription(IAggregateDescription aggregateDescription, object aggregateFunction);
	}
}
