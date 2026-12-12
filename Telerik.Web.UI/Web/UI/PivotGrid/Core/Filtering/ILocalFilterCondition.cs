using System;

namespace Telerik.Web.UI.PivotGrid.Core.Filtering
{
	/// <summary>
	/// A filter abstraction.
	/// </summary>
	// Token: 0x020006BB RID: 1723
	internal interface ILocalFilterCondition
	{
		/// <summary>
		/// Determines if an object should be filtered.
		/// </summary>
		/// <param name="item">The item.</param>
		/// <returns>True if the <paramref name="item" /> should be used in the results. False if it should be ignored.</returns>
		// Token: 0x06003DEE RID: 15854
		bool PassesFilter(object item);
	}
}
