using System;

namespace ICSharpCode.SharpZipLib.Tar
{
	/// <summary>
	/// Used to advise clients of 'events' while processing archives
	/// </summary>
	// Token: 0x02000044 RID: 68
	// (Invoke) Token: 0x060002EA RID: 746
	public delegate void ProgressMessageHandler(TarArchive archive, TarEntry entry, string message);
}
