using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000408 RID: 1032
	public interface TlsAgreementCredentials : TlsCredentials
	{
		// Token: 0x06001B8C RID: 7052
		byte[] GenerateAgreement(AsymmetricKeyParameter peerPublicKey);
	}
}
