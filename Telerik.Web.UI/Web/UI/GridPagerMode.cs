using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The mode of the pager defines what buttons will be displayed and how the pager
	/// will navigate through the pages.
	/// </summary>
	// Token: 0x02001157 RID: 4439
	public enum GridPagerMode
	{
		/// <summary>The grid Pager will display only the Previous and Next link buttons.</summary>
		// Token: 0x04002F9E RID: 12190
		NextPrev,
		/// <summary>The grid Pager will display only the page numbers as link buttons.</summary>
		// Token: 0x04002F9F RID: 12191
		NumericPages,
		/// <summary>
		/// The grid Pager will display the Previous button, page numbers,
		/// the Next button, the PageSize dropdown and information about the items and pages count.
		/// </summary>
		// Token: 0x04002FA0 RID: 12192
		NextPrevAndNumeric,
		/// <summary>
		/// The grid Pager will display the Previous button, then the page numbers and then
		/// the Next button. On the next Pager row, the Pager will display text boxes for
		/// navigating to a specific page and setting the Page size (number of items per
		/// page).
		/// </summary>
		// Token: 0x04002FA1 RID: 12193
		NextPrevNumericAndAdvanced,
		/// <summary>
		/// The grid Pager will display text boxes for navigating to a specific page and
		/// setting the Page size (number of items per page).
		/// </summary>
		// Token: 0x04002FA2 RID: 12194
		Advanced,
		/// <summary>
		/// The grid Pager will display a slider for very fast and AJAX-based navigation
		/// through grid pages.
		/// </summary>
		// Token: 0x04002FA3 RID: 12195
		Slider
	}
}
