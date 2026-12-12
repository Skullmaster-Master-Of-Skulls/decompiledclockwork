using System;

namespace Telerik.Web.UI.Calendar
{
	/// <summary>Specifies the type of a selector sell.</summary>
	// Token: 0x02000FF0 RID: 4080
	public enum HeaderType
	{
		/// <summary>
		/// Rendered as the first cell in a row. When clicked if UseRowHeadersAsSelectors is true, 
		/// it will select the entire row.
		/// </summary>
		// Token: 0x04002CA4 RID: 11428
		Row,
		/// <summary>
		/// Rendered as the first cell in a column. When clicked if UseColumnHeadersAsSelectors is true, 
		/// it will select the entire column.
		/// </summary>
		// Token: 0x04002CA5 RID: 11429
		Column,
		/// <summary>
		/// Rendered in the top left corner of the calendar view. When clicked if EnableViewSelector is true, 
		/// it will select the entire view.
		/// </summary>
		// Token: 0x04002CA6 RID: 11430
		View
	}
}
