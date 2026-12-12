using System;

namespace Ionic.Zlib
{
	/// <summary>
	/// An enum to specify the direction of transcoding - whether to compress or decompress.
	/// </summary>
	// Token: 0x02000014 RID: 20
	public enum CompressionMode
	{
		/// <summary>
		/// Used to specify that the stream should compress the data.
		/// </summary>
		// Token: 0x0400010F RID: 271
		Compress,
		/// <summary>
		/// Used to specify that the stream should decompress the data.
		/// </summary>
		// Token: 0x04000110 RID: 272
		Decompress
	}
}
