using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200041B RID: 1051
	public abstract class AbstractTlsSignerCredentials : AbstractTlsCredentials, TlsSignerCredentials, TlsCredentials
	{
		// Token: 0x06001C50 RID: 7248
		public abstract byte[] GenerateCertificateSignature(byte[] hash);

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06001C51 RID: 7249 RVA: 0x00097670 File Offset: 0x00096670
		public virtual SignatureAndHashAlgorithm SignatureAndHashAlgorithm
		{
			get
			{
				throw new InvalidOperationException("TlsSignerCredentials implementation does not support (D)TLS 1.2+");
			}
		}
	}
}
