using System;

namespace ICSharpCode.SharpZipLib.Core
{
	/// <summary>
	/// Delegate invoked when a file failure is detected.
	/// </summary>
	/// <param name="sender">The source of the event</param>
	/// <param name="e">The event arguments.</param>
	// Token: 0x02000065 RID: 101
	// (Invoke) Token: 0x0600040D RID: 1037
	public delegate void FileFailureHandler(object sender, ScanFailureEventArgs e);
}
