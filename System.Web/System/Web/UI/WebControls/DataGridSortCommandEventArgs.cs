using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.DataGrid.SortCommand" /> event of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control. This class cannot be inherited.</summary>
	// Token: 0x020003C6 RID: 966
	public class DataGridSortCommandEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DataGridSortCommandEventArgs" /> class.</summary>
		/// <param name="commandSource">The source of the command. </param>
		/// <param name="dce">A <see cref="T:System.Web.UI.WebControls.DataGridCommandEventArgs" /> that contains the event data. </param>
		// Token: 0x06002E88 RID: 11912 RVA: 0x00098579 File Offset: 0x00096779
		public DataGridSortCommandEventArgs(object commandSource, DataGridCommandEventArgs dce)
		{
			this.commandSource = commandSource;
			this.sortExpression = (string)dce.CommandArgument;
		}

		/// <summary>Gets the source of the command.</summary>
		/// <returns>The source of the command.</returns>
		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06002E89 RID: 11913 RVA: 0x00098599 File Offset: 0x00096799
		public object CommandSource
		{
			get
			{
				return this.commandSource;
			}
		}

		/// <summary>Gets the expression used to sort the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>The expression used to sort the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</returns>
		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06002E8A RID: 11914 RVA: 0x000985A1 File Offset: 0x000967A1
		public string SortExpression
		{
			get
			{
				return this.sortExpression;
			}
		}

		// Token: 0x04001FF7 RID: 8183
		private string sortExpression;

		// Token: 0x04001FF8 RID: 8184
		private object commandSource;
	}
}
