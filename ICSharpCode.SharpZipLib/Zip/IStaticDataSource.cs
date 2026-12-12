using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// Provides a static way to obtain a source of data for an entry.
	/// </summary>
	// Token: 0x02000027 RID: 39
	public interface IStaticDataSource
	{
		/// <summary>
		/// Get a source of data by creating a new stream.
		/// </summary>
		/// <returns>Returns a <see cref="T:System.IO.Stream" /> to use for compression input.</returns>
		/// <remarks>Ideally a new stream is created and opened to achieve this, to avoid locking problems.</remarks>
		// Token: 0x06000193 RID: 403
		Stream GetSource();
	}
}
