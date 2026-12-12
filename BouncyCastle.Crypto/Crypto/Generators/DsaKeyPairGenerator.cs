using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC.Multiplier;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x02000345 RID: 837
	public class DsaKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
	{
		// Token: 0x06001630 RID: 5680 RVA: 0x0007EE6C File Offset: 0x0007DE6C
		public void Init(KeyGenerationParameters parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			this.param = (DsaKeyGenerationParameters)parameters;
		}

		// Token: 0x06001631 RID: 5681 RVA: 0x0007EE94 File Offset: 0x0007DE94
		public AsymmetricCipherKeyPair GenerateKeyPair()
		{
			DsaParameters parameters = this.param.Parameters;
			BigInteger bigInteger = DsaKeyPairGenerator.GeneratePrivateKey(parameters.Q, this.param.Random);
			BigInteger bigInteger2 = DsaKeyPairGenerator.CalculatePublicKey(parameters.P, parameters.G, bigInteger);
			return new AsymmetricCipherKeyPair(new DsaPublicKeyParameters(bigInteger2, parameters), new DsaPrivateKeyParameters(bigInteger, parameters));
		}

		// Token: 0x06001632 RID: 5682 RVA: 0x0007EEEC File Offset: 0x0007DEEC
		private static BigInteger GeneratePrivateKey(BigInteger q, SecureRandom random)
		{
			int num = q.BitLength >> 2;
			BigInteger bigInteger;
			do
			{
				bigInteger = BigIntegers.CreateRandomInRange(DsaKeyPairGenerator.One, q.Subtract(DsaKeyPairGenerator.One), random);
			}
			while (WNafUtilities.GetNafWeight(bigInteger) < num);
			return bigInteger;
		}

		// Token: 0x06001633 RID: 5683 RVA: 0x0007EF24 File Offset: 0x0007DF24
		private static BigInteger CalculatePublicKey(BigInteger p, BigInteger g, BigInteger x)
		{
			return g.ModPow(x, p);
		}

		// Token: 0x04000E2A RID: 3626
		private static readonly BigInteger One = BigInteger.One;

		// Token: 0x04000E2B RID: 3627
		private DsaKeyGenerationParameters param;
	}
}
