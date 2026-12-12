using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// Represents a source of data that can dynamically provide
	/// multiple <see cref="T:System.IO.Stream">data sources</see> based on the parameters passed.
	/// </summary>
	// Token: 0x02000028 RID: 40
	public interface IDynamicDataSource
	{
		/// <summary>
		/// Get a data source.
		/// </summary>
		/// <param name="entry">The <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry" /> to get a source for.</param>
		/// <param name="name">The name for data if known.</param>
		/// <returns>Returns a <see cref="T:System.IO.Stream" /> to use for compression input.</returns>
		/// <remarks>Ideally a new stream is created and opened to achieve this, to avoid locking problems.</remarks>
		// Token: 0x06000194 RID: 404
		Stream GetSource(ZipEntry entry, string name);
	}
}
