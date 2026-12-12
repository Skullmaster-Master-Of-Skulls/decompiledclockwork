using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000472 RID: 1138
	public interface TlsAuthentication
	{
		// Token: 0x06001E2C RID: 7724
		void NotifyServerCertificate(Certificate serverCertificate);

		// Token: 0x06001E2D RID: 7725
		TlsCredentials GetClientCredentials(CertificateRequest certificateRequest);
	}
}
