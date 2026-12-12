using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// Defines facilities for data storage when updating Zip Archives.
	/// </summary>
	// Token: 0x0200002B RID: 43
	public interface IArchiveStorage
	{
		/// <summary>
		/// Get the <see cref="T:ICSharpCode.SharpZipLib.Zip.FileUpdateMode" /> to apply during updates.
		/// </summary>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000199 RID: 409
		FileUpdateMode UpdateMode { get; }

		/// <summary>
		/// Get an empty <see cref="T:System.IO.Stream" /> that can be used for temporary output.
		/// </summary>
		/// <returns>Returns a temporary output <see cref="T:System.IO.Stream" /></returns>
		/// <seealso cref="M:ICSharpCode.SharpZipLib.Zip.IArchiveStorage.ConvertTemporaryToFinal"></seealso>
		// Token: 0x0600019A RID: 410
		Stream GetTemporaryOutput();

		/// <summary>
		/// Convert a temporary output stream to a final stream.
		/// </summary>
		/// <returns>The resulting final <see cref="T:System.IO.Stream" /></returns>
		/// <seealso cref="M:ICSharpCode.SharpZipLib.Zip.IArchiveStorage.GetTemporaryOutput" />
		// Token: 0x0600019B RID: 411
		Stream ConvertTemporaryToFinal();

		/// <summary>
		/// Make a temporary copy of the original stream.
		/// </summary>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> to copy.</param>
		/// <returns>Returns a temporary output <see cref="T:System.IO.Stream" /> that is a copy of the input.</returns>
		// Token: 0x0600019C RID: 412
		Stream MakeTemporaryCopy(Stream stream);

		/// <summary>
		/// Return a stream suitable for performing direct updates on the original source.
		/// </summary>
		/// <param name="stream">The current stream.</param>
		/// <returns>Returns a stream suitable for direct updating.</returns>
		/// <remarks>This may be the current stream passed.</remarks>
		// Token: 0x0600019D RID: 413
		Stream OpenForDirectUpdate(Stream stream);

		/// <summary>
		/// Dispose of this instance.
		/// </summary>
		// Token: 0x0600019E RID: 414
		void Dispose();
	}
}
