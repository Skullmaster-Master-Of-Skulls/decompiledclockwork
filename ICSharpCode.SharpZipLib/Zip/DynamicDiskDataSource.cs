using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// Default implementation of <see cref="T:ICSharpCode.SharpZipLib.Zip.IDynamicDataSource" /> for files stored on disk.
	/// </summary>
	// Token: 0x0200002A RID: 42
	public class DynamicDiskDataSource : IDynamicDataSource
	{
		/// <summary>
		/// Get a <see cref="T:System.IO.Stream" /> providing data for an entry.
		/// </summary>
		/// <param name="entry">The entry to provide data for.</param>
		/// <param name="name">The file name for data if known.</param>
		/// <returns>Returns a stream providing data; or null if not available</returns>
		// Token: 0x06000198 RID: 408 RVA: 0x000094D4 File Offset: 0x000084D4
		public Stream GetSource(ZipEntry entry, string name)
		{
			Stream stream = null;
			if (name != null)
			{
				stream = File.Open(name, FileMode.Open, FileAccess.Read, FileShare.Read);
			}
			return stream;
		}
	}
}
