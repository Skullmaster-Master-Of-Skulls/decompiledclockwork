using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x02000340 RID: 832
	public class DHBasicKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
	{
		// Token: 0x0600161E RID: 5662 RVA: 0x0007E9BC File Offset: 0x0007D9BC
		public virtual void Init(KeyGenerationParameters parameters)
		{
			this.param = (DHKeyGenerationParameters)parameters;
		}

		// Token: 0x0600161F RID: 5663 RVA: 0x0007E9D8 File Offset: 0x0007D9D8
		public virtual AsymmetricCipherKeyPair GenerateKeyPair()
		{
			DHKeyGeneratorHelper instance = DHKeyGeneratorHelper.Instance;
			DHParameters parameters = this.param.Parameters;
			BigInteger bigInteger = instance.CalculatePrivate(parameters, this.param.Random);
			BigInteger bigInteger2 = instance.CalculatePublic(parameters, bigInteger);
			return new AsymmetricCipherKeyPair(new DHPublicKeyParameters(bigInteger2, parameters), new DHPrivateKeyParameters(bigInteger, parameters));
		}

		// Token: 0x04000E20 RID: 3616
		private DHKeyGenerationParameters param;
	}
}
