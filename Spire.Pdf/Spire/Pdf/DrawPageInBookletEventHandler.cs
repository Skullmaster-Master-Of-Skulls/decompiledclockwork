using System;

namespace Spire.Pdf
{
	/// <summary>
	/// Delegate for handling event when drawing page in a booklet.
	/// </summary>
	/// <param name="sender">The sender of the event.</param>
	/// <param name="args">The arguments of the event.</param>
	/// <remarks>This event is raised when starting/finished drawing a page of the source file in a booklet.</remarks>
	// Token: 0x02000E0E RID: 3598
	// (Invoke) Token: 0x06006B03 RID: 27395
	public delegate void DrawPageInBookletEventHandler(object sender, DrawPageInBookletEventArgs args);
}
