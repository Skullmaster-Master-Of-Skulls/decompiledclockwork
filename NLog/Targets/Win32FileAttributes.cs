using System;

namespace NLog.Targets
{
	/// <summary>
	/// Win32 file attributes.
	/// </summary>
	/// <remarks>
	/// For more information see <a href="http://msdn.microsoft.com/library/default.asp?url=/library/en-us/fileio/fs/createfile.asp">http://msdn.microsoft.com/library/default.asp?url=/library/en-us/fileio/fs/createfile.asp</a>.
	/// </remarks>
	// Token: 0x02000172 RID: 370
	[Flags]
	public enum Win32FileAttributes
	{
		/// <summary>
		/// Read-only file.
		/// </summary>
		// Token: 0x040003DB RID: 987
		ReadOnly = 1,
		/// <summary>
		/// Hidden file.
		/// </summary>
		// Token: 0x040003DC RID: 988
		Hidden = 2,
		/// <summary>
		/// System file.
		/// </summary>
		// Token: 0x040003DD RID: 989
		System = 4,
		/// <summary>
		/// File should be archived.
		/// </summary>
		// Token: 0x040003DE RID: 990
		Archive = 32,
		/// <summary>
		/// Device file.
		/// </summary>
		// Token: 0x040003DF RID: 991
		Device = 64,
		/// <summary>
		/// Normal file.
		/// </summary>
		// Token: 0x040003E0 RID: 992
		Normal = 128,
		/// <summary>
		/// File is temporary (should be kept in cache and not 
		/// written to disk if possible).
		/// </summary>
		// Token: 0x040003E1 RID: 993
		Temporary = 256,
		/// <summary>
		/// Sparse file.
		/// </summary>
		// Token: 0x040003E2 RID: 994
		SparseFile = 512,
		/// <summary>
		/// Reparse point.
		/// </summary>
		// Token: 0x040003E3 RID: 995
		ReparsePoint = 1024,
		/// <summary>
		/// Compress file contents.
		/// </summary>
		// Token: 0x040003E4 RID: 996
		Compressed = 2048,
		/// <summary>
		/// File should not be indexed by the content indexing service. 
		/// </summary>
		// Token: 0x040003E5 RID: 997
		NotContentIndexed = 8192,
		/// <summary>
		/// Encrypted file.
		/// </summary>
		// Token: 0x040003E6 RID: 998
		Encrypted = 16384,
		/// <summary>
		/// The system writes through any intermediate cache and goes directly to disk. 
		/// </summary>
		// Token: 0x040003E7 RID: 999
		WriteThrough = -2147483648,
		/// <summary>
		/// The system opens a file with no system caching.
		/// </summary>
		// Token: 0x040003E8 RID: 1000
		NoBuffering = 536870912,
		/// <summary>
		/// Delete file after it is closed.
		/// </summary>
		// Token: 0x040003E9 RID: 1001
		DeleteOnClose = 67108864,
		/// <summary>
		/// A file is accessed according to POSIX rules.
		/// </summary>
		// Token: 0x040003EA RID: 1002
		PosixSemantics = 16777216
	}
}
