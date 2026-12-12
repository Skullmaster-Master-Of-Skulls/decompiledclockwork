using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents the method that will handle grid's Command events including
	/// CancelCommand, DeleteCommand, EditCommand, InsertCommand, ItemCommand, SortCommand and
	/// UpdateCommand.
	/// </summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">A <see cref="T:System.Web.UI.WebControls.CommandEventArgs" /> object that contains the event data.</param>
	// Token: 0x020010D7 RID: 4311
	// (Invoke) Token: 0x0600B0BA RID: 45242
	public delegate void GridCommandEventHandler(object sender, GridCommandEventArgs e);
}
