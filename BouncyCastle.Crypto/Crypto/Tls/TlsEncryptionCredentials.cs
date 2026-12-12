using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000412 RID: 1042
	public interface TlsEncryptionCredentials : TlsCredentials
	{
		// Token: 0x06001BE6 RID: 7142
		byte[] DecryptPreMasterSecret(byte[] encryptedPreMasterSecret);
	}
}
