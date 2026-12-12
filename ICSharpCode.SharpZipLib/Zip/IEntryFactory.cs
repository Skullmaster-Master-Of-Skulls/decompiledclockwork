using System;
using ICSharpCode.SharpZipLib.Core;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// Defines factory methods for creating new <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry"></see> values.
	/// </summary>
	// Token: 0x0200007B RID: 123
	public interface IEntryFactory
	{
		/// <summary>
		/// Create a <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry" /> for a file given its name
		/// </summary>
		/// <param name="fileName">The name of the file to create an entry for.</param>
		/// <returns>Returns a <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry">file entry</see> based on the <paramref name="fileName" /> passed.</returns>
		// Token: 0x060004CE RID: 1230
		ZipEntry MakeFileEntry(string fileName);

		/// <summary>
		/// Create a <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry" /> for a file given its name
		/// </summary>
		/// <param name="fileName">The name of the file to create an entry for.</param>
		/// <param name="useFileSystem">If true get details from the file system if the file exists.</param>
		/// <returns>Returns a <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry">file entry</see> based on the <paramref name="fileName" /> passed.</returns>
		// Token: 0x060004CF RID: 1231
		ZipEntry MakeFileEntry(string fileName, bool useFileSystem);

		/// <summary>
		/// Create a <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry" /> for a file given its actual name and optional override name
		/// </summary>
		/// <param name="fileName">The name of the file to create an entry for.</param>
		/// <param name="entryName">An alternative name to be used for the new entry. Null if not applicable.</param>
		/// <param name="useFileSystem">If true get details from the file system if the file exists.</param>
		/// <returns>Returns a <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry">file entry</see> based on the <paramref name="fileName" /> passed.</returns>
		// Token: 0x060004D0 RID: 1232
		ZipEntry MakeFileEntry(string fileName, string entryName, bool useFileSystem);

		/// <summary>
		/// Create a <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry" /> for a directory given its name
		/// </summary>
		/// <param name="directoryName">The name of the directory to create an entry for.</param>
		/// <returns>Returns a <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry">directory entry</see> based on the <paramref name="directoryName" /> passed.</returns>
		// Token: 0x060004D1 RID: 1233
		ZipEntry MakeDirectoryEntry(string directoryName);

		/// <summary>
		/// Create a <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry" /> for a directory given its name
		/// </summary>
		/// <param name="directoryName">The name of the directory to create an entry for.</param>
		/// <param name="useFileSystem">If true get details from the file system for this directory if it exists.</param>
		/// <returns>Returns a <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry">directory entry</see> based on the <paramref name="directoryName" /> passed.</returns>
		// Token: 0x060004D2 RID: 1234
		ZipEntry MakeDirectoryEntry(string directoryName, bool useFileSystem);

		/// <summary>
		/// Get/set the <see cref="T:ICSharpCode.SharpZipLib.Core.INameTransform"></see> applicable.
		/// </summary>
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060004D3 RID: 1235
		// (set) Token: 0x060004D4 RID: 1236
		INameTransform NameTransform { get; set; }
	}
}
