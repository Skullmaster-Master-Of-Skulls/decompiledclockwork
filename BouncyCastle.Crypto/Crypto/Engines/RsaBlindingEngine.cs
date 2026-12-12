using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x02000327 RID: 807
	public class RsaBlindingEngine : IAsymmetricBlockCipher
	{
		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06001554 RID: 5460 RVA: 0x00072FB4 File Offset: 0x00071FB4
		public virtual string AlgorithmName
		{
			get
			{
				return "RSA";
			}
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x00072FC8 File Offset: 0x00071FC8
		public virtual void Init(bool forEncryption, ICipherParameters param)
		{
			RsaBlindingParameters rsaBlindingParameters;
			if (param is ParametersWithRandom)
			{
				ParametersWithRandom parametersWithRandom = (ParametersWithRandom)param;
				rsaBlindingParameters = (RsaBlindingParameters)parametersWithRandom.Parameters;
			}
			else
			{
				rsaBlindingParameters = (RsaBlindingParameters)param;
			}
			this.core.Init(forEncryption, rsaBlindingParameters.PublicKey);
			this.forEncryption = forEncryption;
			this.key = rsaBlindingParameters.PublicKey;
			this.blindingFactor = rsaBlindingParameters.BlindingFactor;
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x0007302C File Offset: 0x0007202C
		public virtual int GetInputBlockSize()
		{
			return this.core.GetInputBlockSize();
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x00073044 File Offset: 0x00072044
		public virtual int GetOutputBlockSize()
		{
			return this.core.GetOutputBlockSize();
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x0007305C File Offset: 0x0007205C
		public virtual byte[] ProcessBlock(byte[] inBuf, int inOff, int inLen)
		{
			BigInteger bigInteger = this.core.ConvertInput(inBuf, inOff, inLen);
			if (this.forEncryption)
			{
				bigInteger = this.BlindMessage(bigInteger);
			}
			else
			{
				bigInteger = this.UnblindMessage(bigInteger);
			}
			return this.core.ConvertOutput(bigInteger);
		}

		// Token: 0x06001559 RID: 5465 RVA: 0x000730A0 File Offset: 0x000720A0
		private BigInteger BlindMessage(BigInteger msg)
		{
			BigInteger bigInteger = this.blindingFactor;
			bigInteger = msg.Multiply(bigInteger.ModPow(this.key.Exponent, this.key.Modulus));
			return bigInteger.Mod(this.key.Modulus);
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x000730EC File Offset: 0x000720EC
		private BigInteger UnblindMessage(BigInteger blindedMsg)
		{
			BigInteger modulus = this.key.Modulus;
			BigInteger bigInteger = this.blindingFactor.ModInverse(modulus);
			BigInteger bigInteger2 = blindedMsg.Multiply(bigInteger);
			return bigInteger2.Mod(modulus);
		}

		// Token: 0x04000D2D RID: 3373
		private readonly RsaCoreEngine core = new RsaCoreEngine();

		// Token: 0x04000D2E RID: 3374
		private RsaKeyParameters key;

		// Token: 0x04000D2F RID: 3375
		private BigInteger blindingFactor;

		// Token: 0x04000D30 RID: 3376
		private bool forEncryption;
	}
}
