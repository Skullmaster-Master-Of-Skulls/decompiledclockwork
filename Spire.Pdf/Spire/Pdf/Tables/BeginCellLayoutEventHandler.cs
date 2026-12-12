using System;

namespace Spire.Pdf.Tables
{
	/// <summary>
	/// Delegate for handling StartCellLayoutEvent.
	/// </summary>
	/// <param name="sender">The sender of the event.</param>
	/// <param name="args">The arguments of the event.</param>
	/// <remarks>This event is raised when laying out a cell on a page.</remarks>
	// Token: 0x020000FB RID: 251
	// (Invoke) Token: 0x0600082D RID: 2093
	public delegate void BeginCellLayoutEventHandler(object sender, BeginCellLayoutEventArgs args);
}
