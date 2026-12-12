using System;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Agreement
{
	// Token: 0x020002B2 RID: 690
	public class DHAgreement
	{
		// Token: 0x060010F1 RID: 4337 RVA: 0x00044914 File Offset: 0x00043914
		public void Init(ICipherParameters parameters)
		{
			AsymmetricKeyParameter asymmetricKeyParameter;
			if (parameters is ParametersWithRandom)
			{
				ParametersWithRandom parametersWithRandom = (ParametersWithRandom)parameters;
				this.random = parametersWithRandom.Random;
				asymmetricKeyParameter = (AsymmetricKeyParameter)parametersWithRandom.Parameters;
			}
			else
			{
				this.random = new SecureRandom();
				asymmetricKeyParameter = (AsymmetricKeyParameter)parameters;
			}
			if (!(asymmetricKeyParameter is DHPrivateKeyParameters))
			{
				throw new ArgumentException("DHEngine expects DHPrivateKeyParameters");
			}
			this.key = (DHPrivateKeyParameters)asymmetricKeyParameter;
			this.dhParams = this.key.Parameters;
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x0004498C File Offset: 0x0004398C
		public BigInteger CalculateMessage()
		{
			DHKeyPairGenerator dhkeyPairGenerator = new DHKeyPairGenerator();
			dhkeyPairGenerator.Init(new DHKeyGenerationParameters(this.random, this.dhParams));
			AsymmetricCipherKeyPair asymmetricCipherKeyPair = dhkeyPairGenerator.GenerateKeyPair();
			this.privateValue = ((DHPrivateKeyParameters)asymmetricCipherKeyPair.Private).X;
			return ((DHPublicKeyParameters)asymmetricCipherKeyPair.Public).Y;
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x000449E4 File Offset: 0x000439E4
		public BigInteger CalculateAgreement(DHPublicKeyParameters pub, BigInteger message)
		{
			if (pub == null)
			{
				throw new ArgumentNullException("pub");
			}
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			if (!pub.Parameters.Equals(this.dhParams))
			{
				throw new ArgumentException("Diffie-Hellman public key has wrong parameters.");
			}
			BigInteger p = this.dhParams.P;
			return message.ModPow(this.key.X, p).Multiply(pub.Y.ModPow(this.privateValue, p)).Mod(p);
		}

		// Token: 0x04000A7D RID: 2685
		private DHPrivateKeyParameters key;

		// Token: 0x04000A7E RID: 2686
		private DHParameters dhParams;

		// Token: 0x04000A7F RID: 2687
		private BigInteger privateValue;

		// Token: 0x04000A80 RID: 2688
		private SecureRandom random;
	}
}
