using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// A factory that creates <see cref="T:ICSharpCode.SharpZipLib.Zip.ITaggedData">tagged data</see> instances.
	/// </summary>
	// Token: 0x02000078 RID: 120
	internal interface ITaggedDataFactory
	{
		/// <summary>
		/// Get data for a specific tag value.
		/// </summary>
		/// <param name="tag">The tag ID to find.</param>
		/// <param name="data">The data to search.</param>
		/// <param name="offset">The offset to begin extracting data from.</param>
		/// <param name="count">The number of bytes to extract.</param>
		/// <returns>The located <see cref="T:ICSharpCode.SharpZipLib.Zip.ITaggedData">value found</see>, or null if not found.</returns>
		// Token: 0x060004A9 RID: 1193
		ITaggedData Create(short tag, byte[] data, int offset, int count);
	}
}
