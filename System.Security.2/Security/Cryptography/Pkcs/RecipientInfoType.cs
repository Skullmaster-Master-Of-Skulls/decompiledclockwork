using System;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.RecipientInfoType" /> enumeration defines the types of recipient information.</summary>
	// Token: 0x02000075 RID: 117
	public enum RecipientInfoType
	{
		/// <summary>The recipient information type is unknown.</summary>
		// Token: 0x040004C8 RID: 1224
		Unknown,
		/// <summary>Key transport recipient information.</summary>
		// Token: 0x040004C9 RID: 1225
		KeyTransport,
		/// <summary>Key agreement recipient information.</summary>
		// Token: 0x040004CA RID: 1226
		KeyAgreement
	}
}
