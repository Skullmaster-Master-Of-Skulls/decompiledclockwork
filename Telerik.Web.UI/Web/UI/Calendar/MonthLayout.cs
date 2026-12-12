using System;

namespace Telerik.Web.UI.Calendar
{
	/// <summary>
	/// Summary description for MonthLayout.
	/// Layout_7columns_x_6rows  - horizontal layout
	/// Layout_14columns_x_3rows - horizontal layout     
	/// Layout_21columns_x_2rows - horizontal layout
	/// Layout_7rows_x_6columns  - vertical layout, required when UseColumnHeadersAsSelectors is true and Orientation is set to RenderInColumns.
	/// Layout_14rows_x_3columns - vertical layout, required when UseColumnHeadersAsSelectors is true and Orientation is set to RenderInColumns.
	/// Layout_21rows_x_2columns - vertical layout, required when UseColumnHeadersAsSelectors is true and Orientation is set to RenderInColumns.
	/// </summary>
	// Token: 0x02000FF1 RID: 4081
	public enum MonthLayout
	{
		/// <summary>
		/// Allows the calendar to display the days in a 7  by 6 matrix.
		/// </summary>
		/// <value>1</value>
		// Token: 0x04002CA8 RID: 11432
		Layout_7columns_x_6rows = 1,
		/// <summary>
		/// Allows the calendar to display the days in a 14 by 3 matrix.
		/// </summary>
		/// <value>2</value>
		// Token: 0x04002CA9 RID: 11433
		Layout_14columns_x_3rows,
		/// <summary>
		/// Allows the calendar to display the days in a 21 by 2 matrix.
		/// </summary>
		/// <value>4</value>
		// Token: 0x04002CAA RID: 11434
		Layout_21columns_x_2rows = 4,
		/// <summary>
		/// Allows the calendar to display the days in a 7  by 6 matrix, required when UseColumnHeadersAsSelectors is true and Orientation is set to RenderInColumns.
		/// </summary>
		/// <value>8</value>
		// Token: 0x04002CAB RID: 11435
		Layout_7rows_x_6columns = 8,
		/// <summary>
		/// Allows the calendar to display the days in a 14 by 3 matrix, required when UseColumnHeadersAsSelectors is true and Orientation is set to RenderInColumns.
		/// </summary>
		/// <value>16</value>
		// Token: 0x04002CAC RID: 11436
		Layout_14rows_x_3columns = 16,
		/// <summary>
		/// Allows the calendar to display the days in a 21 by 2 matrix, required when UseColumnHeadersAsSelectors is true and Orientation is set to RenderInColumns.
		/// </summary>
		/// <value>32</value>
		// Token: 0x04002CAD RID: 11437
		Layout_21rows_x_2columns = 32
	}
}
