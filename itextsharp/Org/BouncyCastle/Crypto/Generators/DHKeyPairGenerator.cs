using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Generators
{
	/// a Diffie-Hellman key pair generator.
	///
	/// This generates keys consistent for use in the MTI/A0 key agreement protocol
	/// as described in "Handbook of Applied Cryptography", Pages 516-519.
	// Token: 0x020001F5 RID: 501
	public class DHKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
	{
		// Token: 0x0600137A RID: 4986 RVA: 0x0006F342 File Offset: 0x0006E342
		public virtual void Init(KeyGenerationParameters parameters)
		{
			this.param = (DHKeyGenerationParameters)parameters;
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x0006F350 File Offset: 0x0006E350
		public virtual AsymmetricCipherKeyPair GenerateKeyPair()
		{
			DHKeyGeneratorHelper instance = DHKeyGeneratorHelper.Instance;
			DHParameters parameters = this.param.Parameters;
			BigInteger bigInteger = instance.CalculatePrivate(parameters, this.param.Random);
			BigInteger bigInteger2 = instance.CalculatePublic(parameters, bigInteger);
			return new AsymmetricCipherKeyPair(new DHPublicKeyParameters(bigInteger2, parameters), new DHPrivateKeyParameters(bigInteger, parameters));
		}

		// Token: 0x04000D96 RID: 3478
		private DHKeyGenerationParameters param;
	}
}
