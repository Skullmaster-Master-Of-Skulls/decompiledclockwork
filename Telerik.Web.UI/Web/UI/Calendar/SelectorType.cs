using System;

namespace Telerik.Web.UI.Calendar
{
	/// <summary>Specifies the type of a selector sell.</summary>
	// Token: 0x02000FF5 RID: 4085
	public enum SelectorType
	{
		/// <summary>
		/// Rendered as the first cell in a row. When clicked, it will select the entire
		/// row.
		/// </summary>
		// Token: 0x04002CBD RID: 11453
		Row,
		/// <summary>
		/// Rendered as the first cell in a column. When clicked, it will select the entire
		/// column.
		/// </summary>
		// Token: 0x04002CBE RID: 11454
		Column,
		/// <summary>
		/// Rendered in the top left corner of the calendar view. When clicked, it will
		/// select the entire view.
		/// </summary>
		// Token: 0x04002CBF RID: 11455
		View
	}
}
