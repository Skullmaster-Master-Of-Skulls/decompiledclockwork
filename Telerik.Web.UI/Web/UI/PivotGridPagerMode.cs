using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The mode of the pager defines what buttons will be displayed and how the pager
	/// will navigate through the pages.
	/// </summary>
	// Token: 0x02000DDF RID: 3551
	public enum PivotGridPagerMode
	{
		/// <summary>The pivotgrid Pager will display only the Previous and Next link buttons.</summary>
		// Token: 0x04002493 RID: 9363
		NextPrev,
		/// <summary>The pivotgrid Pager will display only the page numbers as link buttons.</summary>
		// Token: 0x04002494 RID: 9364
		NumericPages,
		/// <summary>
		/// The pivotgrid Pager will display the Previous button, page numbers,
		/// the Next button, the PageSize dropdown and information about the items and pages count.
		/// </summary>
		// Token: 0x04002495 RID: 9365
		NextPrevAndNumeric,
		/// <summary>
		/// The pivotgrid Pager will display the Previous button, then the page numbers and then
		/// the Next button. On the next Pager row, the Pager will display text boxes for
		/// navigating to a specific page and setting the Page size (number of items per
		/// page).
		/// </summary>
		// Token: 0x04002496 RID: 9366
		NextPrevNumericAndAdvanced,
		/// <summary>
		/// The pivotgrid Pager will display text boxes for navigating to a specific page and
		/// setting the Page size (number of items per page).
		/// </summary>
		// Token: 0x04002497 RID: 9367
		Advanced,
		/// <summary>
		/// The pivotgrid Pager will display a slider for very fast and AJAX-based navigation
		/// through pivotgrid pages.
		/// </summary>
		// Token: 0x04002498 RID: 9368
		Slider
	}
}
