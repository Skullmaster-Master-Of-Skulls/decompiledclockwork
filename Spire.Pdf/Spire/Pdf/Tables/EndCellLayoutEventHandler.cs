using System;

namespace Spire.Pdf.Tables
{
	/// <summary>
	/// Delegate for handling EndCellLayoutEvent.
	/// </summary>
	/// <param name="sender">The sender of the event.</param>
	/// <param name="args">The arguments of the event.</param>
	/// <remarks>This event is raised when you have finished laying out a page.</remarks>
	// Token: 0x020000FC RID: 252
	// (Invoke) Token: 0x06000831 RID: 2097
	public delegate void EndCellLayoutEventHandler(object sender, EndCellLayoutEventArgs args);
}
