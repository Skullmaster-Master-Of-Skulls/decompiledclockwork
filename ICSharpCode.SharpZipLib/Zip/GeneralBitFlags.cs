using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// Defines the contents of the general bit flags field for an archive entry.
	/// </summary>
	// Token: 0x02000015 RID: 21
	[Flags]
	public enum GeneralBitFlags
	{
		/// <summary>
		/// Bit 0 if set indicates that the file is encrypted
		/// </summary>
		// Token: 0x0400008C RID: 140
		Encrypted = 1,
		/// <summary>
		/// Bits 1 and 2 - Two bits defining the compression method (only for Method 6 Imploding and 8,9 Deflating)
		/// </summary>
		// Token: 0x0400008D RID: 141
		Method = 6,
		/// <summary>
		/// Bit 3 if set indicates a trailing data desciptor is appended to the entry data
		/// </summary>
		// Token: 0x0400008E RID: 142
		Descriptor = 8,
		/// <summary>
		/// Bit 4 is reserved for use with method 8 for enhanced deflation
		/// </summary>
		// Token: 0x0400008F RID: 143
		ReservedPKware4 = 16,
		/// <summary>
		/// Bit 5 if set indicates the file contains Pkzip compressed patched data.
		/// Requires version 2.7 or greater.
		/// </summary>
		// Token: 0x04000090 RID: 144
		Patched = 32,
		/// <summary>
		/// Bit 6 if set indicates strong encryption has been used for this entry.
		/// </summary>
		// Token: 0x04000091 RID: 145
		StrongEncryption = 64,
		/// <summary>
		/// Bit 7 is currently unused
		/// </summary>
		// Token: 0x04000092 RID: 146
		Unused7 = 128,
		/// <summary>
		/// Bit 8 is currently unused
		/// </summary>
		// Token: 0x04000093 RID: 147
		Unused8 = 256,
		/// <summary>
		/// Bit 9 is currently unused
		/// </summary>
		// Token: 0x04000094 RID: 148
		Unused9 = 512,
		/// <summary>
		/// Bit 10 is currently unused
		/// </summary>
		// Token: 0x04000095 RID: 149
		Unused10 = 1024,
		/// <summary>
		/// Bit 11 if set indicates the filename and 
		/// comment fields for this file must be encoded using UTF-8.
		/// </summary>
		// Token: 0x04000096 RID: 150
		UnicodeText = 2048,
		/// <summary>
		/// Bit 12 is documented as being reserved by PKware for enhanced compression.
		/// </summary>
		// Token: 0x04000097 RID: 151
		EnhancedCompress = 4096,
		/// <summary>
		/// Bit 13 if set indicates that values in the local header are masked to hide
		/// their actual values, and the central directory is encrypted.
		/// </summary>
		/// <remarks>
		/// Used when encrypting the central directory contents.
		/// </remarks>
		// Token: 0x04000098 RID: 152
		HeaderMasked = 8192,
		/// <summary>
		/// Bit 14 is documented as being reserved for use by PKware
		/// </summary>
		// Token: 0x04000099 RID: 153
		ReservedPkware14 = 16384,
		/// <summary>
		/// Bit 15 is documented as being reserved for use by PKware
		/// </summary>
		// Token: 0x0400009A RID: 154
		ReservedPkware15 = 32768
	}
}
