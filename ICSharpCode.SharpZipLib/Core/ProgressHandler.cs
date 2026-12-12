using System;

namespace ICSharpCode.SharpZipLib.Core
{
	/// <summary>
	/// Delegate invoked during processing of a file or directory
	/// </summary>
	/// <param name="sender">The source of the event</param>
	/// <param name="e">The event arguments.</param>
	// Token: 0x02000062 RID: 98
	// (Invoke) Token: 0x06000401 RID: 1025
	public delegate void ProgressHandler(object sender, ProgressEventArgs e);
}
