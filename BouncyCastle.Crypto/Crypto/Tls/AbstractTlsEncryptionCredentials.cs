using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000413 RID: 1043
	public abstract class AbstractTlsEncryptionCredentials : AbstractTlsCredentials, TlsEncryptionCredentials, TlsCredentials
	{
		// Token: 0x06001BE7 RID: 7143
		public abstract byte[] DecryptPreMasterSecret(byte[] encryptedPreMasterSecret);
	}
}
