using System;

namespace Spire.Pdf.Tables
{
	/// <summary>
	/// Delegate for handling StartRowLayoutEvent.
	/// </summary>
	/// <param name="sender">The sender of the event.</param>
	/// <param name="args">The arguments of the event.</param>
	/// <remarks>This event is raised when starting a row in a layout.</remarks>
	// Token: 0x020000F9 RID: 249
	// (Invoke) Token: 0x06000825 RID: 2085
	public delegate void BeginRowLayoutEventHandler(object sender, BeginRowLayoutEventArgs args);
}
