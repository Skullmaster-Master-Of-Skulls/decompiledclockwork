using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200040B RID: 1035
	public class AbstractTlsCipherFactory : TlsCipherFactory
	{
		// Token: 0x06001B90 RID: 7056 RVA: 0x000968D4 File Offset: 0x000958D4
		public virtual TlsCipher CreateCipher(TlsContext context, int encryptionAlgorithm, int macAlgorithm)
		{
			throw new TlsFatalAlert(80);
		}
	}
}
