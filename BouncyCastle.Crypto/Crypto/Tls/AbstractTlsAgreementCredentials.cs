using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000409 RID: 1033
	public abstract class AbstractTlsAgreementCredentials : AbstractTlsCredentials, TlsAgreementCredentials, TlsCredentials
	{
		// Token: 0x06001B8D RID: 7053
		public abstract byte[] GenerateAgreement(AsymmetricKeyParameter peerPublicKey);
	}
}
