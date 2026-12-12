using System;

namespace Spire.Pdf.Security
{
	/// <summary>
	/// Specifies length of the encryption key for encryption.
	/// </summary>
	// Token: 0x02000D39 RID: 3385
	public enum PdfEncryptionKeySize
	{
		/// <summary>
		/// The key is 40 bit long.
		/// </summary>
		// Token: 0x04004D51 RID: 19793
		Key40Bit = 1,
		/// <summary>
		/// The key is 128 bit long.
		/// </summary>
		// Token: 0x04004D52 RID: 19794
		Key128Bit,
		/// <summary>
		/// The key is 256 bit long.
		/// </summary>
		// Token: 0x04004D53 RID: 19795
		Key256Bit
	}
}
