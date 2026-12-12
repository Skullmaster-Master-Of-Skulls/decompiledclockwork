using System;

namespace ICSharpCode.SharpZipLib.Core
{
	/// <summary>
	/// Delegate invoked before starting to process a file.
	/// </summary>
	/// <param name="sender">The source of the event</param>
	/// <param name="e">The event arguments.</param>
	// Token: 0x02000061 RID: 97
	// (Invoke) Token: 0x060003FD RID: 1021
	public delegate void ProcessFileHandler(object sender, ScanEventArgs e);
}
