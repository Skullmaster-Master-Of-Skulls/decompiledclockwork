using System;

namespace ICSharpCode.SharpZipLib.Zip.Compression
{
	/// <summary>
	/// Strategies for deflater
	/// </summary>
	// Token: 0x0200004C RID: 76
	public enum DeflateStrategy
	{
		/// <summary>
		/// The default strategy
		/// </summary>
		// Token: 0x04000229 RID: 553
		Default,
		/// <summary>
		/// This strategy will only allow longer string repetitions.  It is
		/// useful for random data with a small character set.
		/// </summary>
		// Token: 0x0400022A RID: 554
		Filtered,
		/// <summary>
		/// This strategy will not look for string repetitions at all.  It
		/// only encodes with Huffman trees (which means, that more common
		/// characters get a smaller encoding.
		/// </summary>
		// Token: 0x0400022B RID: 555
		HuffmanOnly
	}
}
