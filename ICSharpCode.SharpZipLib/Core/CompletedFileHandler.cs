using System;

namespace ICSharpCode.SharpZipLib.Core
{
	/// <summary>
	/// Delegate invoked when a file has been completely processed.
	/// </summary>
	/// <param name="sender">The source of the event</param>
	/// <param name="e">The event arguments.</param>
	// Token: 0x02000063 RID: 99
	// (Invoke) Token: 0x06000405 RID: 1029
	public delegate void CompletedFileHandler(object sender, ScanEventArgs e);
}
