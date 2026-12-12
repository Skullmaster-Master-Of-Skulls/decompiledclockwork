using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.GridView.RowCancelingEdit" /> event.</summary>
	// Token: 0x02000415 RID: 1045
	public class GridViewCancelEditEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.GridViewCancelEditEventArgs" /> class.</summary>
		/// <param name="rowIndex">The index of the row containing the Cancel button that raised the event. </param>
		// Token: 0x0600335B RID: 13147 RVA: 0x000A8B5B File Offset: 0x000A6D5B
		public GridViewCancelEditEventArgs(int rowIndex)
		{
			this._rowIndex = rowIndex;
		}

		/// <summary>Gets the index of the row containing the Cancel button that raised the event.</summary>
		/// <returns>The zero-based index of the row containing the Cancel button that raised the event.</returns>
		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x0600335C RID: 13148 RVA: 0x000A8B6A File Offset: 0x000A6D6A
		public int RowIndex
		{
			get
			{
				return this._rowIndex;
			}
		}

		// Token: 0x0400215B RID: 8539
		private int _rowIndex;
	}
}
