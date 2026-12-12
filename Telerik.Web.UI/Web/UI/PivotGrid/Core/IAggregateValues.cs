using System;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Expose method to get aggregate value based on <see cref="T:Telerik.Web.UI.PivotGrid.Core.RequiredField" />.
	/// </summary>
	// Token: 0x0200068A RID: 1674
	public interface IAggregateValues
	{
		/// <summary>
		/// Gets the coordinate for which an aggregate value is requested.
		/// </summary>
		// Token: 0x17001404 RID: 5124
		// (get) Token: 0x06003CE1 RID: 15585
		Coordinate Coordinate { get; }

		/// <summary>
		/// Gets an aggregate value for given <see cref="T:Telerik.Web.UI.PivotGrid.Core.RequiredField" />.
		/// </summary>
		/// <param name="calculatedFieldSettings">The calculated field settings which aggregate value is requested.</param>
		/// <returns>The aggregate value for this calculated field.</returns>
		// Token: 0x06003CE2 RID: 15586
		AggregateValue GetAggregateValue(RequiredField calculatedFieldSettings);
	}
}
