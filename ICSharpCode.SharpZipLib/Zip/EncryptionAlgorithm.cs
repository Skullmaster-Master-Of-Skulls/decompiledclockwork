using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// Identifies the encryption algorithm used for an entry
	/// </summary>
	// Token: 0x02000014 RID: 20
	public enum EncryptionAlgorithm
	{
		/// <summary>
		/// No encryption has been used.
		/// </summary>
		// Token: 0x0400007D RID: 125
		None,
		/// <summary>
		/// Encrypted using PKZIP 2.0 or 'classic' encryption.
		/// </summary>
		// Token: 0x0400007E RID: 126
		PkzipClassic,
		/// <summary>
		/// DES encryption has been used.
		/// </summary>
		// Token: 0x0400007F RID: 127
		Des = 26113,
		/// <summary>
		/// RC2 encryption has been used for encryption.
		/// </summary>
		// Token: 0x04000080 RID: 128
		RC2,
		/// <summary>
		/// Triple DES encryption with 168 bit keys has been used for this entry.
		/// </summary>
		// Token: 0x04000081 RID: 129
		TripleDes168,
		/// <summary>
		/// Triple DES with 112 bit keys has been used for this entry.
		/// </summary>
		// Token: 0x04000082 RID: 130
		TripleDes112 = 26121,
		/// <summary>
		/// AES 128 has been used for encryption.
		/// </summary>
		// Token: 0x04000083 RID: 131
		Aes128 = 26126,
		/// <summary>
		/// AES 192 has been used for encryption.
		/// </summary>
		// Token: 0x04000084 RID: 132
		Aes192,
		/// <summary>
		/// AES 256 has been used for encryption.
		/// </summary>
		// Token: 0x04000085 RID: 133
		Aes256,
		/// <summary>
		/// RC2 corrected has been used for encryption.
		/// </summary>
		// Token: 0x04000086 RID: 134
		RC2Corrected = 26370,
		/// <summary>
		/// Blowfish has been used for encryption.
		/// </summary>
		// Token: 0x04000087 RID: 135
		Blowfish = 26400,
		/// <summary>
		/// Twofish has been used for encryption.
		/// </summary>
		// Token: 0x04000088 RID: 136
		Twofish,
		/// <summary>
		/// RC4 has been used for encryption.
		/// </summary>
		// Token: 0x04000089 RID: 137
		RC4 = 26625,
		/// <summary>
		/// An unknown algorithm has been used for encryption.
		/// </summary>
		// Token: 0x0400008A RID: 138
		Unknown = 65535
	}
}
