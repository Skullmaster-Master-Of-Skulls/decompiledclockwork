using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The mode of the pager defines what buttons will be displayed and how the pager
	/// will navigate through the pages.
	/// </summary>
	// Token: 0x0200054C RID: 1356
	internal enum RadControlPagerMode
	{
		/// <summary>The treelist Pager will display only the Previous and Next link buttons.</summary>
		// Token: 0x04000CED RID: 3309
		NextPrev,
		/// <summary>The treelist Pager will display only the page numbers as link buttons.</summary>
		// Token: 0x04000CEE RID: 3310
		NumericPages,
		/// <summary>
		/// The treelist Pager will display the Previous button, page numbers,
		/// the Next button, the PageSize dropdown and information about the items and pages count.
		/// </summary>
		// Token: 0x04000CEF RID: 3311
		NextPrevAndNumeric,
		/// <summary>
		/// The treelist Pager will display the Previous button, then the page numbers and then
		/// the Next button. On the next Pager row, the Pager will display text boxes for
		/// navigating to a specific page and setting the Page size (number of items per
		/// page).
		/// </summary>
		// Token: 0x04000CF0 RID: 3312
		NextPrevNumericAndAdvanced,
		/// <summary>
		/// The treelist Pager will display text boxes for navigating to a specific page and
		/// setting the Page size (number of items per page).
		/// </summary>
		// Token: 0x04000CF1 RID: 3313
		Advanced,
		/// <summary>
		/// The grid Pager will display a slider for very fast and AJAX-based navigation
		/// through grid pages.
		/// </summary>
		// Token: 0x04000CF2 RID: 3314
		Slider
	}
}
