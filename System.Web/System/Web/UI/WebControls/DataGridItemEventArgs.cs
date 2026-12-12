using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.DataGrid.ItemCreated" /> and <see cref="E:System.Web.UI.WebControls.DataGrid.ItemDataBound" /> events of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control. This class cannot be inherited.</summary>
	// Token: 0x020003C0 RID: 960
	public class DataGridItemEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DataGridItemEventArgs" /> class.</summary>
		/// <param name="item">A <see cref="T:System.Web.UI.WebControls.DataGridItem" /> that represents an item in the <see cref="T:System.Web.UI.WebControls.DataGrid" />. </param>
		// Token: 0x06002E66 RID: 11878 RVA: 0x00097F81 File Offset: 0x00096181
		public DataGridItemEventArgs(DataGridItem item)
		{
			this.item = item;
		}

		/// <summary>Gets the referenced item in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control when the event is raised.</summary>
		/// <returns>The referenced item in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control when the event is raised.</returns>
		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x06002E67 RID: 11879 RVA: 0x00097F90 File Offset: 0x00096190
		public DataGridItem Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x04001FED RID: 8173
		private DataGridItem item;
	}
}
