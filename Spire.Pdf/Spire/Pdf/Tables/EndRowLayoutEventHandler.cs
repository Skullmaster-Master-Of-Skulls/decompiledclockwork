using System;

namespace Spire.Pdf.Tables
{
	/// <summary>
	/// Delegate for handling EndRowLayoutEvent.
	/// </summary>
	/// <param name="sender">The sender of the event.</param>
	/// <param name="args">The arguments of the event.</param>
	/// <remarks>This event is raised when you are finished laying out a row on a page.</remarks>
	// Token: 0x020000FA RID: 250
	// (Invoke) Token: 0x06000829 RID: 2089
	public delegate void EndRowLayoutEventHandler(object sender, EndRowLayoutEventArgs args);
}
