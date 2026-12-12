using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.GridView.Sorting" /> event.</summary>
	// Token: 0x02000427 RID: 1063
	public class GridViewSortEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.GridViewSortEventArgs" /> class.</summary>
		/// <param name="sortExpression">The sort expression used to sort the items in the control.</param>
		/// <param name="sortDirection">A <see cref="T:System.Web.UI.WebControls.SortDirection" /> that indicates the direction in which to sort the items in the control.</param>
		// Token: 0x060033B1 RID: 13233 RVA: 0x000A8E34 File Offset: 0x000A7034
		public GridViewSortEventArgs(string sortExpression, SortDirection sortDirection)
		{
			this._sortExpression = sortExpression;
			this._sortDirection = sortDirection;
		}

		/// <summary>Gets or sets the direction in which to sort the <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.SortDirection" /> values.</returns>
		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x060033B2 RID: 13234 RVA: 0x000A8E4A File Offset: 0x000A704A
		// (set) Token: 0x060033B3 RID: 13235 RVA: 0x000A8E52 File Offset: 0x000A7052
		public SortDirection SortDirection
		{
			get
			{
				return this._sortDirection;
			}
			set
			{
				this._sortDirection = value;
			}
		}

		/// <summary>Gets or sets the expression used to sort the items in the <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>The expression used to sort the items in the <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x060033B4 RID: 13236 RVA: 0x000A8E5B File Offset: 0x000A705B
		// (set) Token: 0x060033B5 RID: 13237 RVA: 0x000A8E63 File Offset: 0x000A7063
		public string SortExpression
		{
			get
			{
				return this._sortExpression;
			}
			set
			{
				this._sortExpression = value;
			}
		}

		// Token: 0x04002171 RID: 8561
		private string _sortExpression;

		// Token: 0x04002172 RID: 8562
		private SortDirection _sortDirection;
	}
}
