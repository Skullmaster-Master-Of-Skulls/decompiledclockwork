using System;

namespace Org.BouncyCastle.Crypto
{
	/// interface that a public/private key pair generator should conform to.
	// Token: 0x020001F3 RID: 499
	public interface IAsymmetricCipherKeyPairGenerator
	{
		/// intialise the key pair generator.
		///
		/// @param the parameters the key pair is to be initialised with.
		// Token: 0x06001374 RID: 4980
		void Init(KeyGenerationParameters parameters);

		/// return an AsymmetricCipherKeyPair containing the Generated keys.
		///
		/// @return an AsymmetricCipherKeyPair containing the Generated keys.
		// Token: 0x06001375 RID: 4981
		AsymmetricCipherKeyPair GenerateKeyPair();
	}
}
