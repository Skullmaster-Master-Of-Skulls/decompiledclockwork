using System;

namespace Spire.Xls
{
	/// <summary>
	/// Represents possible combo box type values..
	/// </summary>
	// Token: 0x020000F2 RID: 242
	public enum ExcelComboType
	{
		/// <summary>
		/// Regular sheet dropdown control.
		/// </summary>
		// Token: 0x040009AD RID: 2477
		Regular,
		/// <summary>
		/// PivotTable page field dropdown.
		/// </summary>
		// Token: 0x040009AE RID: 2478
		PivotTablePageField,
		/// <summary>
		/// AutoFilter dropdown.
		/// </summary>
		// Token: 0x040009AF RID: 2479
		AutoFilter = 3,
		/// <summary>
		/// AutoComplete dropdown.
		/// </summary>
		// Token: 0x040009B0 RID: 2480
		AutoComplete = 5,
		/// <summary>
		/// Data validation list dropdown.
		/// </summary>
		// Token: 0x040009B1 RID: 2481
		DataValidation,
		/// <summary>
		/// PivotTable row or column field dropdown.
		/// </summary>
		// Token: 0x040009B2 RID: 2482
		PivotTableRowOrColumn,
		/// <summary>
		/// Dropdown for the Total Row of a table.
		/// </summary>
		// Token: 0x040009B3 RID: 2483
		TableTotalRow = 9
	}
}
