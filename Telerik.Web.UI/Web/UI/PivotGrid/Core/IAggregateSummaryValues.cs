using System;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Expose method to get aggregate value based on group name.
	/// </summary>
	// Token: 0x020006D0 RID: 1744
	public interface IAggregateSummaryValues
	{
		/// <summary>
		/// Gets the coordinate for which an aggregate value is requested.
		/// </summary>
		// Token: 0x17001474 RID: 5236
		// (get) Token: 0x06003EA3 RID: 16035
		Coordinate Coordinate { get; }

		/// <summary>
		/// Gets an aggregate value for given group name.
		/// </summary>
		/// <param name="groupName">The name of the group which aggregate value is requested.</param>
		/// <returns>The aggregate value for this property name.</returns>
		// Token: 0x06003EA4 RID: 16036
		AggregateValue GetAggregateValue(object groupName);
	}
}
