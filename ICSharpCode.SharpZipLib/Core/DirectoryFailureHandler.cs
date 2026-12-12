using System;

namespace ICSharpCode.SharpZipLib.Core
{
	/// <summary>
	/// Delegate invoked when a directory failure is detected.
	/// </summary>
	/// <param name="sender">The source of the event</param>
	/// <param name="e">The event arguments.</param>
	// Token: 0x02000064 RID: 100
	// (Invoke) Token: 0x06000409 RID: 1033
	public delegate void DirectoryFailureHandler(object sender, ScanFailureEventArgs e);
}
