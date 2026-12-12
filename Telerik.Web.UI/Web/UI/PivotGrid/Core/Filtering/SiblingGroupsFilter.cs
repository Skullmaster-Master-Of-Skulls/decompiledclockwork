using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Telerik.Web.UI.PivotGrid.Core.Filtering
{
	/// <summary>
	/// Used for advanced group filtering based on group's siblings.
	/// Can filters the groups based on count, average values, sorted values etc.
	/// </summary>
	// Token: 0x02000CCB RID: 3275
	[DataContract]
	public abstract class SiblingGroupsFilter : GroupFilter
	{
		/// <summary>
		/// Filters the groups within a parent group. Can filter based on count, average values or sorted values.
		/// </summary>
		/// <param name="groups">A read only list of all siblings.</param>
		/// <param name="results">The current aggregate results.</param>
		/// <param name="axis">Identifies if the groups are in <see cref="F:Telerik.Web.UI.PivotGrid.Core.PivotAxis.Rows" /> or <see cref="F:Telerik.Web.UI.PivotGrid.Core.PivotAxis.Columns" />.</param>
		/// <param name="level">The level of the groups.</param>
		/// <returns>A <see cref="T:System.Collections.Generic.ICollection`1" /> implementation that is used to filter the groups.</returns>
		// Token: 0x06007A84 RID: 31364
		protected internal abstract ICollection<IGroup> Filter(IReadOnlyList<IGroup> groups, IAggregateResultProvider results, PivotAxis axis, int level);
	}
}
