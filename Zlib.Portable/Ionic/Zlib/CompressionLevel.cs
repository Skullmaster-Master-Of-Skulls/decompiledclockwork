using System;

namespace Ionic.Zlib
{
	/// <summary>
	/// The compression level to be used when using a DeflateStream or ZlibStream with CompressionMode.Compress.
	/// </summary>
	// Token: 0x02000012 RID: 18
	public enum CompressionLevel
	{
		/// <summary>
		/// None means that the data will be simply stored, with no change at all.
		/// If you are producing ZIPs for use on Mac OSX, be aware that archives produced with CompressionLevel.None
		/// cannot be opened with the default zip reader. Use a different CompressionLevel.
		/// </summary>
		// Token: 0x040000FC RID: 252
		None,
		/// <summary>
		/// Same as None.
		/// </summary>
		// Token: 0x040000FD RID: 253
		Level0 = 0,
		/// <summary>
		/// The fastest but least effective compression.
		/// </summary>
		// Token: 0x040000FE RID: 254
		BestSpeed,
		/// <summary>
		/// A synonym for BestSpeed.
		/// </summary>
		// Token: 0x040000FF RID: 255
		Level1 = 1,
		/// <summary>
		/// A little slower, but better, than level 1.
		/// </summary>
		// Token: 0x04000100 RID: 256
		Level2,
		/// <summary>
		/// A little slower, but better, than level 2.
		/// </summary>
		// Token: 0x04000101 RID: 257
		Level3,
		/// <summary>
		/// A little slower, but better, than level 3.
		/// </summary>
		// Token: 0x04000102 RID: 258
		Level4,
		/// <summary>
		/// A little slower than level 4, but with better compression.
		/// </summary>
		// Token: 0x04000103 RID: 259
		Level5,
		/// <summary>
		/// The default compression level, with a good balance of speed and compression efficiency.
		/// </summary>
		// Token: 0x04000104 RID: 260
		Default,
		/// <summary>
		/// A synonym for Default.
		/// </summary>
		// Token: 0x04000105 RID: 261
		Level6 = 6,
		/// <summary>
		/// Pretty good compression!
		/// </summary>
		// Token: 0x04000106 RID: 262
		Level7,
		/// <summary>
		///  Better compression than Level7!
		/// </summary>
		// Token: 0x04000107 RID: 263
		Level8,
		/// <summary>
		/// The "best" compression, where best means greatest reduction in size of the input data stream.
		/// This is also the slowest compression.
		/// </summary>
		// Token: 0x04000108 RID: 264
		BestCompression,
		/// <summary>
		/// A synonym for BestCompression.
		/// </summary>
		// Token: 0x04000109 RID: 265
		Level9 = 9
	}
}
