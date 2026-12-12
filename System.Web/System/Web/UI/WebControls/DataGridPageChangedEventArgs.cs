using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.DataGrid.PageIndexChanged" /> event of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control. This class cannot be inherited.</summary>
	// Token: 0x020003C3 RID: 963
	public class DataGridPageChangedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DataGridPageChangedEventArgs" /> class.</summary>
		/// <param name="commandSource">The source of the command. </param>
		/// <param name="newPageIndex">The index of the page selected by the user from the page selection element of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control. </param>
		// Token: 0x06002E6F RID: 11887 RVA: 0x00098001 File Offset: 0x00096201
		public DataGridPageChangedEventArgs(object commandSource, int newPageIndex)
		{
			this.commandSource = commandSource;
			this.newPageIndex = newPageIndex;
		}

		/// <summary>Gets the source of the command.</summary>
		/// <returns>The source of the command.</returns>
		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x06002E70 RID: 11888 RVA: 0x00098017 File Offset: 0x00096217
		public object CommandSource
		{
			get
			{
				return this.commandSource;
			}
		}

		/// <summary>Gets the index of the page selected by the user in the page selection element of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>The index of the page selected by the user in the page selection element of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</returns>
		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x06002E71 RID: 11889 RVA: 0x0009801F File Offset: 0x0009621F
		public int NewPageIndex
		{
			get
			{
				return this.newPageIndex;
			}
		}

		// Token: 0x04001FEE RID: 8174
		private object commandSource;

		// Token: 0x04001FEF RID: 8175
		private int newPageIndex;
	}
}
