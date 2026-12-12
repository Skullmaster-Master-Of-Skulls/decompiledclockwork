using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x02000342 RID: 834
	public class DHKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
	{
		// Token: 0x06001625 RID: 5669 RVA: 0x0007EB24 File Offset: 0x0007DB24
		public virtual void Init(KeyGenerationParameters parameters)
		{
			this.param = (DHKeyGenerationParameters)parameters;
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x0007EB40 File Offset: 0x0007DB40
		public virtual AsymmetricCipherKeyPair GenerateKeyPair()
		{
			DHKeyGeneratorHelper instance = DHKeyGeneratorHelper.Instance;
			DHParameters parameters = this.param.Parameters;
			BigInteger bigInteger = instance.CalculatePrivate(parameters, this.param.Random);
			BigInteger bigInteger2 = instance.CalculatePublic(parameters, bigInteger);
			return new AsymmetricCipherKeyPair(new DHPublicKeyParameters(bigInteger2, parameters), new DHPrivateKeyParameters(bigInteger, parameters));
		}

		// Token: 0x04000E22 RID: 3618
		private DHKeyGenerationParameters param;
	}
}
