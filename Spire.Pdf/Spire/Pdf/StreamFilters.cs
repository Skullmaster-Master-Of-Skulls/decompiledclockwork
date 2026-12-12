using System;

namespace Spire.Pdf
{
	// Token: 0x02000E05 RID: 3589
	internal enum StreamFilters
	{
		/// <summary>
		/// Decompresses data encoded using a DCT (discrete cosine transform)
		/// technique based on the JPEG standard, reproducing image sample
		/// data that approximates the original data.
		/// </summary>
		// Token: 0x040054D3 RID: 21715
		DCTDecode,
		/// <summary>
		/// Decompresses data encoded using the zlib / deflate
		/// compression method, reproducing the original text or binary
		/// data.
		/// </summary>
		// Token: 0x040054D4 RID: 21716
		FlateDecode
	}
}
