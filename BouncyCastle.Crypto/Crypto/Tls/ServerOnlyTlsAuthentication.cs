using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000473 RID: 1139
	public abstract class ServerOnlyTlsAuthentication : TlsAuthentication
	{
		// Token: 0x06001E2E RID: 7726
		public abstract void NotifyServerCertificate(Certificate serverCertificate);

		// Token: 0x06001E2F RID: 7727 RVA: 0x0009EECC File Offset: 0x0009DECC
		public TlsCredentials GetClientCredentials(CertificateRequest certificateRequest)
		{
			return null;
		}
	}
}
