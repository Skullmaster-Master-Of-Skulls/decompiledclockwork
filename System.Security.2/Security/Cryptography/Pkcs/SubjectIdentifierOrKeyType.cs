using System;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.SubjectIdentifierOrKeyType" /> enumeration defines how a subject is identified.</summary>
	// Token: 0x0200007F RID: 127
	public enum SubjectIdentifierOrKeyType
	{
		/// <summary>The type is unknown.</summary>
		// Token: 0x040004F5 RID: 1269
		Unknown,
		/// <summary>The subject is identified by the certificate issuer and serial number.</summary>
		// Token: 0x040004F6 RID: 1270
		IssuerAndSerialNumber,
		/// <summary>The subject is identified by the hash of the subject key.</summary>
		// Token: 0x040004F7 RID: 1271
		SubjectKeyIdentifier,
		/// <summary>The subject is identified by the public key.</summary>
		// Token: 0x040004F8 RID: 1272
		PublicKeyInfo
	}
}
