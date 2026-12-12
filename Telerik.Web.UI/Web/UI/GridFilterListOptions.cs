using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Choose which filter function will be enabled for a column
	/// </summary>
	/// <seealso cref="!:grdBasicFiltering.html" cat="RadGrid Manual">Basic Filtering</seealso>
	/// <seealso cref="!:grdCustomOptionForFiltering.html" cat="RadGrid Manual: How-To">Custom option for filtering (FilterListOptions -&gt;
	/// VaryByDataTypeAllowCustom)</seealso>
	// Token: 0x02001100 RID: 4352
	public enum GridFilterListOptions
	{
		/// <summary>
		/// Depending of data type of the column, RadGrid will automatically choose which filters to be displayed in the list
		/// </summary>
		// Token: 0x04002EDA RID: 11994
		VaryByDataType,
		/// <summary>
		/// As VaryByDataType with custom filtering enabled
		/// </summary>
		// Token: 0x04002EDB RID: 11995
		VaryByDataTypeAllowCustom,
		/// <summary>
		/// All filters will be displayed. Note that some data types are not applicatble to some filter functions. For example you cannot apply
		/// the 'like' function for integer data type. In such cases you should handle the filtering in a custom manner, handling
		/// <see cref="E:Telerik.Web.UI.RadGrid.ItemCommand" /> for 'Filter' command
		/// </summary>
		// Token: 0x04002EDC RID: 11996
		AllowAllFilters
	}
}
