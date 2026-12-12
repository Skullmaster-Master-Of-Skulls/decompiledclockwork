using System;

namespace Telerik.Web.UI
{
	/// <summary>
	///     Discribe how <strong>RadGrid</strong> whould respond if the
	///     <see cref="P:Telerik.Web.UI.GridTableView.CurrentPageIndex" /> is invalid when data-binding. See
	///     <see cref="P:Telerik.Web.UI.GridTableView.CurrentResetPageIndexAction" />
	/// </summary>
	// Token: 0x02001186 RID: 4486
	public enum GridResetPageIndexAction
	{
		/// <summary>
		/// CurrentPageIndex would be set to 0
		/// </summary>
		// Token: 0x0400303F RID: 12351
		SetPageIndexToFirst,
		/// <summary>
		/// CurrentPageIndex would be set to current page count - 1
		/// </summary>
		// Token: 0x04003040 RID: 12352
		SetPageIndexToLast,
		/// <summary>
		/// RadGrid would repord an InvalidOperationException.
		/// </summary>
		// Token: 0x04003041 RID: 12353
		ReportError
	}
}
