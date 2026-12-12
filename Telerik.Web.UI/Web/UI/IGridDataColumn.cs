using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Interface that all DataColumns should implement. 
	/// DataColumns are all columns that can be edited, sorted, filtered and bound.
	/// Non-DataColumns are the functionality columns like DragDropColumn, ExpandColumn, RowIndicatorColumn
	/// </summary>
	// Token: 0x020004BE RID: 1214
	public interface IGridDataColumn
	{
		/// <summary>
		/// Returns the DataField that will be used when filtering or sorting
		/// Columns like HyperLinkColumn can contain multiple DataFields, 
		/// but the filtering will be performed based on the ActiveDataField
		/// </summary>
		// Token: 0x06002BE2 RID: 11234
		string GetActiveDataField();

		/// <summary>
		/// Enable or Disable the filtering functionality of the grid for the current column.
		/// </summary>
		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x06002BE3 RID: 11235
		// (set) Token: 0x06002BE4 RID: 11236
		bool AllowFiltering { get; set; }

		/// <summary>
		/// Enable or Disable the sorting functionality of the grid for the current column.
		/// </summary>
		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x06002BE5 RID: 11237
		// (set) Token: 0x06002BE6 RID: 11238
		bool AllowSorting { get; set; }
	}
}
