using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Determines on which page the <see cref="T:Telerik.Web.UI.RadGrid" /> will go 
	/// after a successful insert.
	/// </summary>
	// Token: 0x02001187 RID: 4487
	public enum GridInsertItemPageIndexAction
	{
		/// <summary>
		/// InsertItem will be shown on first page
		/// </summary>
		// Token: 0x04003043 RID: 12355
		ShowItemOnFirstPage,
		/// <summary>
		/// InsertItem will be shown on the last page
		/// </summary>
		// Token: 0x04003044 RID: 12356
		ShowItemOnLastPage,
		/// <summary>
		/// InsertItem will be shown on the current page
		/// </summary>
		// Token: 0x04003045 RID: 12357
		ShowItemOnCurrentPage
	}
}
