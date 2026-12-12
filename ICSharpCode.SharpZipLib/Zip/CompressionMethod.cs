using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// The kind of compression used for an entry in an archive
	/// </summary>
	// Token: 0x02000013 RID: 19
	public enum CompressionMethod
	{
		/// <summary>
		/// A direct copy of the file contents is held in the archive
		/// </summary>
		// Token: 0x04000077 RID: 119
		Stored,
		/// <summary>
		/// Common Zip compression method using a sliding dictionary 
		/// of up to 32KB and secondary compression from Huffman/Shannon-Fano trees
		/// </summary>
		// Token: 0x04000078 RID: 120
		Deflated = 8,
		/// <summary>
		/// An extension to deflate with a 64KB window. Not supported by #Zip currently
		/// </summary>
		// Token: 0x04000079 RID: 121
		Deflate64,
		/// <summary>
		/// BZip2 compression. Not supported by #Zip.
		/// </summary>
		// Token: 0x0400007A RID: 122
		BZip2 = 11,
		/// <summary>
		/// WinZip special for AES encryption, Now supported by #Zip.
		/// </summary>
		// Token: 0x0400007B RID: 123
		WinZipAES = 99
	}
}
