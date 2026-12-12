using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// Delegate invoked during <see cref="M:ICSharpCode.SharpZipLib.Zip.ZipFile.TestArchive(System.Boolean,ICSharpCode.SharpZipLib.Zip.TestStrategy,ICSharpCode.SharpZipLib.Zip.ZipTestResultHandler)">testing</see> if supplied indicating current progress and status.
	/// </summary>
	/// <remarks>If the message is non-null an error has occured.  If the message is null
	/// the operation as found in <see cref="T:ICSharpCode.SharpZipLib.Zip.TestStatus">status</see> has started.</remarks>
	// Token: 0x0200001B RID: 27
	// (Invoke) Token: 0x060000EB RID: 235
	public delegate void ZipTestResultHandler(TestStatus status, string message);
}
