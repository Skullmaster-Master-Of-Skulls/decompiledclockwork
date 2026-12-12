using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the method that handles the <see cref="E:System.Web.UI.WebControls.DataGrid.CancelCommand" />, <see cref="E:System.Web.UI.WebControls.DataGrid.DeleteCommand" />, <see cref="E:System.Web.UI.WebControls.DataGrid.EditCommand" />, <see cref="E:System.Web.UI.WebControls.DataGrid.ItemCommand" />, and <see cref="E:System.Web.UI.WebControls.DataGrid.UpdateCommand" /> events of a <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
	/// <param name="source">The source of the event. </param>
	/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DataGridCommandEventArgs" /> that contains the event data. </param>
	// Token: 0x020003BD RID: 957
	// (Invoke) Token: 0x06002E50 RID: 11856
	public delegate void DataGridCommandEventHandler(object source, DataGridCommandEventArgs e);
}
