using System;
using System.ComponentModel;

namespace Spire.Xls
{
	/// <summary>
	/// Sheet types.
	/// </summary>
	// Token: 0x02000065 RID: 101
	public enum ExcelSheetType
	{
		/// <summary>
		/// Charts.
		/// </summary>
		// Token: 0x0400025F RID: 607
		[Description("ChartSheet")]
		ChartSheet = 2,
		/// <summary>
		///             Dialogs.
		/// </summary>
		// Token: 0x04000260 RID: 608
		[Description("DialogSheet")]
		DialogSheet,
		/// <summary>
		///             Excel 4.0 International Marcos sheet.
		/// </summary>
		// Token: 0x04000261 RID: 609
		[Description("Excel 4.0 International Marcos")]
		Excel4IntlMacroSheet,
		/// <summary>
		///             Excel 4.0 Marcos sheet.
		/// </summary>
		// Token: 0x04000262 RID: 610
		[Description("Excel 4.0 Macros")]
		Excel4MacroSheet,
		/// <summary>
		///             Worksheets.
		/// </summary>
		// Token: 0x04000263 RID: 611
		[Description("NormalWorksheet")]
		NormalWorksheet = 0
	}
}
