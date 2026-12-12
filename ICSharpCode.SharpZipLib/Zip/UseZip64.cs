using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// Determines how entries are tested to see if they should use Zip64 extensions or not.
	/// </summary>
	// Token: 0x02000012 RID: 18
	public enum UseZip64
	{
		/// <summary>
		/// Zip64 will not be forced on entries during processing.
		/// </summary>
		/// <remarks>An entry can have this overridden if required <see cref="M:ICSharpCode.SharpZipLib.Zip.ZipEntry.ForceZip64"></see></remarks>
		// Token: 0x04000073 RID: 115
		Off,
		/// <summary>
		/// Zip64 should always be used.
		/// </summary>
		// Token: 0x04000074 RID: 116
		On,
		/// <summary>
		/// #ZipLib will determine use based on entry values when added to archive.
		/// </summary>
		// Token: 0x04000075 RID: 117
		Dynamic
	}
}
