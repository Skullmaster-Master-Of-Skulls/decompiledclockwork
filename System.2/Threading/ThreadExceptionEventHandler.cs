using System;

namespace System.Threading
{
	/// <summary>Represents the method that will handle the <see cref="E:System.Windows.Forms.Application.ThreadException" /> event of an <see cref="T:System.Windows.Forms.Application" />.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">A <see cref="T:System.Threading.ThreadExceptionEventArgs" /> that contains the event data.</param>
	// Token: 0x020003D7 RID: 983
	// (Invoke) Token: 0x060025CE RID: 9678
	public delegate void ThreadExceptionEventHandler(object sender, ThreadExceptionEventArgs e);
}
