using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x0200033F RID: 831
	public interface IAsymmetricCipherKeyPairGenerator
	{
		// Token: 0x0600161C RID: 5660
		void Init(KeyGenerationParameters parameters);

		// Token: 0x0600161D RID: 5661
		AsymmetricCipherKeyPair GenerateKeyPair();
	}
}
