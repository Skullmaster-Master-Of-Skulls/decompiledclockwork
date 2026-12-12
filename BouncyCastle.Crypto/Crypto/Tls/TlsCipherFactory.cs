using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200040A RID: 1034
	public interface TlsCipherFactory
	{
		// Token: 0x06001B8F RID: 7055
		TlsCipher CreateCipher(TlsContext context, int encryptionAlgorithm, int macAlgorithm);
	}
}
