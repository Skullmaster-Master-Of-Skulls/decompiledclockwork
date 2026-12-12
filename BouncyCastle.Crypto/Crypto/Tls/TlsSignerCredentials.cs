using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200041A RID: 1050
	public interface TlsSignerCredentials : TlsCredentials
	{
		// Token: 0x06001C4E RID: 7246
		byte[] GenerateCertificateSignature(byte[] hash);

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06001C4F RID: 7247
		SignatureAndHashAlgorithm SignatureAndHashAlgorithm { get; }
	}
}
