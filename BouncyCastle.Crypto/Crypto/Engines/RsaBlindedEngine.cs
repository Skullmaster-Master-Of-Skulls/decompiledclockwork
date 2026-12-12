using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x02000326 RID: 806
	public class RsaBlindedEngine : IAsymmetricBlockCipher
	{
		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x0600154E RID: 5454 RVA: 0x00072DE8 File Offset: 0x00071DE8
		public virtual string AlgorithmName
		{
			get
			{
				return "RSA";
			}
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x00072DFC File Offset: 0x00071DFC
		public virtual void Init(bool forEncryption, ICipherParameters param)
		{
			this.core.Init(forEncryption, param);
			if (param is ParametersWithRandom)
			{
				ParametersWithRandom parametersWithRandom = (ParametersWithRandom)param;
				this.key = (RsaKeyParameters)parametersWithRandom.Parameters;
				this.random = parametersWithRandom.Random;
				return;
			}
			this.key = (RsaKeyParameters)param;
			this.random = new SecureRandom();
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x00072E5C File Offset: 0x00071E5C
		public virtual int GetInputBlockSize()
		{
			return this.core.GetInputBlockSize();
		}

		// Token: 0x06001551 RID: 5457 RVA: 0x00072E74 File Offset: 0x00071E74
		public virtual int GetOutputBlockSize()
		{
			return this.core.GetOutputBlockSize();
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x00072E8C File Offset: 0x00071E8C
		public virtual byte[] ProcessBlock(byte[] inBuf, int inOff, int inLen)
		{
			if (this.key == null)
			{
				throw new InvalidOperationException("RSA engine not initialised");
			}
			BigInteger bigInteger = this.core.ConvertInput(inBuf, inOff, inLen);
			BigInteger bigInteger6;
			if (this.key is RsaPrivateCrtKeyParameters)
			{
				RsaPrivateCrtKeyParameters rsaPrivateCrtKeyParameters = (RsaPrivateCrtKeyParameters)this.key;
				BigInteger publicExponent = rsaPrivateCrtKeyParameters.PublicExponent;
				if (publicExponent != null)
				{
					BigInteger modulus = rsaPrivateCrtKeyParameters.Modulus;
					BigInteger bigInteger2 = BigIntegers.CreateRandomInRange(BigInteger.One, modulus.Subtract(BigInteger.One), this.random);
					BigInteger bigInteger3 = bigInteger2.ModPow(publicExponent, modulus).Multiply(bigInteger).Mod(modulus);
					BigInteger bigInteger4 = this.core.ProcessBlock(bigInteger3);
					BigInteger bigInteger5 = bigInteger2.ModInverse(modulus);
					bigInteger6 = bigInteger4.Multiply(bigInteger5).Mod(modulus);
					if (!bigInteger.Equals(bigInteger6.ModPow(publicExponent, modulus)))
					{
						throw new InvalidOperationException("RSA engine faulty decryption/signing detected");
					}
				}
				else
				{
					bigInteger6 = this.core.ProcessBlock(bigInteger);
				}
			}
			else
			{
				bigInteger6 = this.core.ProcessBlock(bigInteger);
			}
			return this.core.ConvertOutput(bigInteger6);
		}

		// Token: 0x04000D2A RID: 3370
		private readonly RsaCoreEngine core = new RsaCoreEngine();

		// Token: 0x04000D2B RID: 3371
		private RsaKeyParameters key;

		// Token: 0x04000D2C RID: 3372
		private SecureRandom random;
	}
}
