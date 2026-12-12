using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x02000348 RID: 840
	public class ElGamalKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
	{
		// Token: 0x0600164B RID: 5707 RVA: 0x0007F9B8 File Offset: 0x0007E9B8
		public void Init(KeyGenerationParameters parameters)
		{
			this.param = (ElGamalKeyGenerationParameters)parameters;
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x0007F9D4 File Offset: 0x0007E9D4
		public AsymmetricCipherKeyPair GenerateKeyPair()
		{
			DHKeyGeneratorHelper instance = DHKeyGeneratorHelper.Instance;
			ElGamalParameters parameters = this.param.Parameters;
			DHParameters dhparameters = new DHParameters(parameters.P, parameters.G, null, 0, parameters.L);
			BigInteger bigInteger = instance.CalculatePrivate(dhparameters, this.param.Random);
			BigInteger bigInteger2 = instance.CalculatePublic(dhparameters, bigInteger);
			return new AsymmetricCipherKeyPair(new ElGamalPublicKeyParameters(bigInteger2, parameters), new ElGamalPrivateKeyParameters(bigInteger, parameters));
		}

		// Token: 0x04000E37 RID: 3639
		private ElGamalKeyGenerationParameters param;
	}
}
