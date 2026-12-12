using System;

namespace Ionic.Zlib
{
	/// <summary>
	/// A bunch of constants used in the Zlib interface.
	/// </summary>
	// Token: 0x0200001D RID: 29
	public static class ZlibConstants
	{
		/// <summary>
		/// The maximum number of window bits for the Deflate algorithm.
		/// </summary>
		// Token: 0x0400014C RID: 332
		public const int WindowBitsMax = 15;

		/// <summary>
		/// The default number of window bits for the Deflate algorithm.
		/// </summary>
		// Token: 0x0400014D RID: 333
		public const int WindowBitsDefault = 15;

		/// <summary>
		/// indicates everything is A-OK
		/// </summary>
		// Token: 0x0400014E RID: 334
		public const int Z_OK = 0;

		/// <summary>
		/// Indicates that the last operation reached the end of the stream.
		/// </summary>
		// Token: 0x0400014F RID: 335
		public const int Z_STREAM_END = 1;

		/// <summary>
		/// The operation ended in need of a dictionary. 
		/// </summary>
		// Token: 0x04000150 RID: 336
		public const int Z_NEED_DICT = 2;

		/// <summary>
		/// There was an error with the stream - not enough data, not open and readable, etc.
		/// </summary>
		// Token: 0x04000151 RID: 337
		public const int Z_STREAM_ERROR = -2;

		/// <summary>
		/// There was an error with the data - not enough data, bad data, etc.
		/// </summary>
		// Token: 0x04000152 RID: 338
		public const int Z_DATA_ERROR = -3;

		/// <summary>
		/// There was an error with the working buffer.
		/// </summary>
		// Token: 0x04000153 RID: 339
		public const int Z_BUF_ERROR = -5;

		/// <summary>
		/// The size of the working buffer used in the ZlibCodec class. Defaults to 8192 bytes.
		/// </summary>
		// Token: 0x04000154 RID: 340
		public const int WorkingBufferSizeDefault = 16384;

		/// <summary>
		/// The minimum size of the working buffer used in the ZlibCodec class.  Currently it is 128 bytes.
		/// </summary>
		// Token: 0x04000155 RID: 341
		public const int WorkingBufferSizeMin = 1024;
	}
}
