using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// The operation in progress reported by a <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipTestResultHandler" /> during testing.
	/// </summary>
	/// <seealso cref="M:ICSharpCode.SharpZipLib.Zip.ZipFile.TestArchive(System.Boolean)">TestArchive</seealso>
	// Token: 0x02000019 RID: 25
	public enum TestOperation
	{
		/// <summary>
		/// Setting up testing.
		/// </summary>
		// Token: 0x040000C5 RID: 197
		Initialising,
		/// <summary>
		/// Testing an individual entries header
		/// </summary>
		// Token: 0x040000C6 RID: 198
		EntryHeader,
		/// <summary>
		/// Testing an individual entries data
		/// </summary>
		// Token: 0x040000C7 RID: 199
		EntryData,
		/// <summary>
		/// Testing an individual entry has completed.
		/// </summary>
		// Token: 0x040000C8 RID: 200
		EntryComplete,
		/// <summary>
		/// Running miscellaneous tests
		/// </summary>
		// Token: 0x040000C9 RID: 201
		MiscellaneousTests,
		/// <summary>
		/// Testing is complete
		/// </summary>
		// Token: 0x040000CA RID: 202
		Complete
	}
}
