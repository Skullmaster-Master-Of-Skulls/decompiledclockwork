using System;

namespace Spire.Pdf
{
	// Token: 0x02000E04 RID: 3588
	internal enum CompressionType
	{
		/// <summary>
		/// No compression.
		/// </summary>
		// Token: 0x040054CE RID: 21710
		None,
		/// <summary>
		/// Compresses data using the zlib or deflate compression method,
		/// reproducing the original text or binary data.
		/// </summary>
		// Token: 0x040054CF RID: 21711
		Zlib,
		/// <summary>
		/// Compresses data using the LZW compression method, reproducing
		/// the original text or binary data.
		/// </summary>
		// Token: 0x040054D0 RID: 21712
		LZW,
		/// <summary>
		/// Compresses data using the ASCII85 compression method, reproducing
		/// the original text or binary data.
		/// </summary>
		// Token: 0x040054D1 RID: 21713
		ASCII85
	}
}
