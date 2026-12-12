using System;

namespace Ionic.Zlib
{
	/// <summary>
	/// Describes how to flush the current deflate operation.
	/// </summary>
	/// <remarks>
	/// The different FlushType values are useful when using a Deflate in a streaming application.
	/// </remarks>
	// Token: 0x02000011 RID: 17
	public enum FlushType
	{
		/// <summary>No flush at all.</summary>
		// Token: 0x040000F6 RID: 246
		None,
		/// <summary>Closes the current block, but doesn't flush it to
		/// the output. Used internally only in hypothetical
		/// scenarios.  This was supposed to be removed by Zlib, but it is
		/// still in use in some edge cases.
		/// </summary>
		// Token: 0x040000F7 RID: 247
		Partial,
		/// <summary>
		/// Use this during compression to specify that all pending output should be
		/// flushed to the output buffer and the output should be aligned on a byte
		/// boundary.  You might use this in a streaming communication scenario, so that
		/// the decompressor can get all input data available so far.  When using this
		/// with a ZlibCodec, <c>AvailableBytesIn</c> will be zero after the call if
		/// enough output space has been provided before the call.  Flushing will
		/// degrade compression and so it should be used only when necessary.
		/// </summary>
		// Token: 0x040000F8 RID: 248
		Sync,
		/// <summary>
		/// Use this during compression to specify that all output should be flushed, as
		/// with <c>FlushType.Sync</c>, but also, the compression state should be reset
		/// so that decompression can restart from this point if previous compressed
		/// data has been damaged or if random access is desired.  Using
		/// <c>FlushType.Full</c> too often can significantly degrade the compression.
		/// </summary>
		// Token: 0x040000F9 RID: 249
		Full,
		/// <summary>Signals the end of the compression/decompression stream.</summary>
		// Token: 0x040000FA RID: 250
		Finish
	}
}
