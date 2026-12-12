using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Apart from row selection RadGrid supports the selection of individual cells and columns in the grid table. 
	/// The cell selection functionality is controlled through the ClientSettings.Selecting.CellSelectionMode property:
	/// - SingleCell switches on the single cell selection.
	/// - MultiCell turns on multiple cell selection.
	/// - Column gives you the opportunity to select all the cells withing a given column by clicking on its header or using 
	/// the column selection API (server and client side).
	/// - MultiColumn takes the column selection one step further and equips the grid with the ability to support multiple column selection.
	/// </summary>
	// Token: 0x0200116B RID: 4459
	public enum GridCellSelectionMode
	{
		// Token: 0x04002FEB RID: 12267
		None,
		// Token: 0x04002FEC RID: 12268
		SingleCell,
		// Token: 0x04002FED RID: 12269
		MultiCell,
		// Token: 0x04002FEE RID: 12270
		Column,
		// Token: 0x04002FEF RID: 12271
		MultiColumn
	}
}
