using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The mode of the pager defines what buttons will be displayed and how the pager
	/// will navigate through the pages.
	/// </summary>
	// Token: 0x0200125B RID: 4699
	public enum TreeListPagerMode
	{
		/// <summary>The treelist Pager will display only the Previous and Next link buttons.</summary>
		// Token: 0x04003300 RID: 13056
		NextPrev,
		/// <summary>The treelist Pager will display only the page numbers as link buttons.</summary>
		// Token: 0x04003301 RID: 13057
		NumericPages,
		/// <summary>
		/// The treelist Pager will display the Previous button, page numbers,
		/// the Next button, the PageSize dropdown and information about the items and pages count.
		/// </summary>
		// Token: 0x04003302 RID: 13058
		NextPrevAndNumeric,
		/// <summary>
		/// The treelist Pager will display the Previous button, then the page numbers and then
		/// the Next button. On the next Pager row, the Pager will display text boxes for
		/// navigating to a specific page and setting the Page size (number of items per
		/// page).
		/// </summary>
		// Token: 0x04003303 RID: 13059
		NextPrevNumericAndAdvanced,
		/// <summary>
		/// The treelist Pager will display text boxes for navigating to a specific page and
		/// setting the Page size (number of items per page).
		/// </summary>
		// Token: 0x04003304 RID: 13060
		Advanced,
		/// <summary>
		/// The grid Pager will display a slider for very fast and AJAX-based navigation
		/// through grid pages.
		/// </summary>
		// Token: 0x04003305 RID: 13061
		Slider
	}
}
