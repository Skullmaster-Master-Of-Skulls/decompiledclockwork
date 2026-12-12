using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// The possible ways of <see cref="M:ICSharpCode.SharpZipLib.Zip.ZipFile.CommitUpdate">applying updates</see> to an archive.
	/// </summary>
	// Token: 0x0200001C RID: 28
	public enum FileUpdateMode
	{
		/// <summary>
		/// Perform all updates on temporary files ensuring that the original file is saved.
		/// </summary>
		// Token: 0x040000D2 RID: 210
		Safe,
		/// <summary>
		/// Update the archive directly, which is faster but less safe.
		/// </summary>
		// Token: 0x040000D3 RID: 211
		Direct
	}
}
