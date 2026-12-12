using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Grand totals visibility enumeration. Please see the <a href="http://docs.telerik.com/devtools/aspnet-ajax/controls/pivotgrid/totals/settings">Totals</a> topic for detailed information.
	/// </summary>
	// Token: 0x02000E1F RID: 3615
	public enum PivotGridGrandTotalsVisibility
	{
		/// <summary>
		/// The default value is RowAndColumns, where both row and column grand totals are visible.
		/// </summary>
		// Token: 0x0400263E RID: 9790
		RowsAndColumns,
		/// <summary>
		/// Only the row grand totals will be shown.
		/// </summary>
		// Token: 0x0400263F RID: 9791
		RowsOnly,
		/// <summary>
		/// The row grand totals won’t be visible, but you will still have the column totals.
		/// </summary>
		// Token: 0x04002640 RID: 9792
		ColumnsOnly,
		/// <summary>
		/// No grand totals will be shown.
		/// </summary>
		// Token: 0x04002641 RID: 9793
		None
	}
}
