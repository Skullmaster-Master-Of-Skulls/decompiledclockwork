using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.GridView.RowCreated" /> and <see cref="E:System.Web.UI.WebControls.GridView.RowDataBound" /> events.</summary>
	// Token: 0x02000423 RID: 1059
	public class GridViewRowEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.GridViewRowEventArgs" /> class.</summary>
		/// <param name="row">A <see cref="T:System.Web.UI.WebControls.GridViewRow" /> object that represents the row being created or data-bound. </param>
		// Token: 0x060033A4 RID: 13220 RVA: 0x000A8DFD File Offset: 0x000A6FFD
		public GridViewRowEventArgs(GridViewRow row)
		{
			this._row = row;
		}

		/// <summary>Gets the row being created or data-bound.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.GridViewRow" /> object that represents the row being created or data-bound.</returns>
		// Token: 0x17000EF8 RID: 3832
		// (get) Token: 0x060033A5 RID: 13221 RVA: 0x000A8E0C File Offset: 0x000A700C
		public GridViewRow Row
		{
			get
			{
				return this._row;
			}
		}

		// Token: 0x0400216F RID: 8559
		private GridViewRow _row;
	}
}
