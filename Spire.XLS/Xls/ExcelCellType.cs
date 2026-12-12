using System;

namespace Spire.Xls
{
	/// <summary>
	/// Excel cell type.
	/// </summary>
	// Token: 0x0200009F RID: 159
	public enum ExcelCellType
	{
		/// <summary>
		/// Cells of any format.
		/// </summary>
		// Token: 0x040006D1 RID: 1745
		AllFormatConditions,
		/// <summary>
		/// Cells having validation criteria.
		/// </summary>
		// Token: 0x040006D2 RID: 1746
		AllValidation,
		/// <summary>
		/// Empty cells.
		/// </summary>
		// Token: 0x040006D3 RID: 1747
		Blanks,
		/// <summary>
		/// Cells containing notes.
		/// </summary>
		// Token: 0x040006D4 RID: 1748
		Comments,
		/// <summary>
		/// Cells containing constants.
		/// </summary>
		// Token: 0x040006D5 RID: 1749
		Constants,
		/// <summary>
		/// Cells containing formulas.
		/// </summary>
		// Token: 0x040006D6 RID: 1750
		Formulas,
		/// <summary>
		/// The last cell in the used range.
		/// </summary>
		// Token: 0x040006D7 RID: 1751
		LastCell,
		/// <summary>
		/// Cells having the same format.
		/// </summary>
		// Token: 0x040006D8 RID: 1752
		SameFormatConditions,
		/// <summary>
		/// Cells having the same validation criteria.
		/// </summary>
		// Token: 0x040006D9 RID: 1753
		SameValidation,
		/// <summary>
		/// All visible cells.
		/// </summary>
		// Token: 0x040006DA RID: 1754
		Visible
	}
}
