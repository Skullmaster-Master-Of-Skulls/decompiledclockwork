using System;
using System.Runtime.Serialization;

namespace Telerik.Web.UI.PivotGrid.Core.Filtering
{
	/// <summary>
	/// Used to filter groups based on simple values and aggregate results.
	/// </summary>
	// Token: 0x020006DF RID: 1759
	[DataContract]
	public abstract class SingleGroupFilter : GroupFilter
	{
		/// <summary>
		/// Identifies if a group should be filtered or not.
		/// </summary>
		/// <param name="group">The group.</param>
		/// <param name="results">Results for the current grouping. Could be used for totals lookup.</param>
		/// <param name="axis">Identifies if the <paramref name="group" /> is positioned in the <see cref="F:Telerik.Web.UI.PivotGrid.Core.PivotAxis.Rows" /> or <see cref="F:Telerik.Web.UI.PivotGrid.Core.PivotAxis.Columns" />.</param>
		/// <returns>True if the group should be preserved, False if the group should be removed.</returns>
		// Token: 0x06003ECC RID: 16076
		protected internal abstract bool Filter(IGroup group, IAggregateResultProvider results, PivotAxis axis);
	}
}
