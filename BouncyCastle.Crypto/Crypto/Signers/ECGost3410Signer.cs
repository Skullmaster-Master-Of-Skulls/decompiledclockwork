using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Math.EC.Multiplier;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x020003F7 RID: 1015
	public class ECGost3410Signer : IDsa
	{
		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06001B07 RID: 6919 RVA: 0x000931C0 File Offset: 0x000921C0
		public virtual string AlgorithmName
		{
			get
			{
				return "ECGOST3410";
			}
		}

		// Token: 0x06001B08 RID: 6920 RVA: 0x000931D4 File Offset: 0x000921D4
		public virtual void Init(bool forSigning, ICipherParameters parameters)
		{
			if (forSigning)
			{
				if (parameters is ParametersWithRandom)
				{
					ParametersWithRandom parametersWithRandom = (ParametersWithRandom)parameters;
					this.random = parametersWithRandom.Random;
					parameters = parametersWithRandom.Parameters;
				}
				else
				{
					this.random = new SecureRandom();
				}
				if (!(parameters is ECPrivateKeyParameters))
				{
					throw new InvalidKeyException("EC private key required for signing");
				}
				this.key = (ECPrivateKeyParameters)parameters;
				return;
			}
			else
			{
				if (!(parameters is ECPublicKeyParameters))
				{
					throw new InvalidKeyException("EC public key required for verification");
				}
				this.key = (ECPublicKeyParameters)parameters;
				return;
			}
		}

		// Token: 0x06001B09 RID: 6921 RVA: 0x00093254 File Offset: 0x00092254
		public virtual BigInteger[] GenerateSignature(byte[] message)
		{
			byte[] array = new byte[message.Length];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = message[array.Length - 1 - num];
			}
			BigInteger bigInteger = new BigInteger(1, array);
			ECDomainParameters parameters = this.key.Parameters;
			BigInteger n = parameters.N;
			BigInteger d = ((ECPrivateKeyParameters)this.key).D;
			ECMultiplier ecmultiplier = this.CreateBasePointMultiplier();
			BigInteger bigInteger3;
			BigInteger bigInteger4;
			for (;;)
			{
				BigInteger bigInteger2 = new BigInteger(n.BitLength, this.random);
				if (bigInteger2.SignValue != 0)
				{
					ECPoint ecpoint = ecmultiplier.Multiply(parameters.G, bigInteger2).Normalize();
					bigInteger3 = ecpoint.AffineXCoord.ToBigInteger().Mod(n);
					if (bigInteger3.SignValue != 0)
					{
						bigInteger4 = bigInteger2.Multiply(bigInteger).Add(d.Multiply(bigInteger3)).Mod(n);
						if (bigInteger4.SignValue != 0)
						{
							break;
						}
					}
				}
			}
			return new BigInteger[] { bigInteger3, bigInteger4 };
		}

		// Token: 0x06001B0A RID: 6922 RVA: 0x0009334C File Offset: 0x0009234C
		public virtual bool VerifySignature(byte[] message, BigInteger r, BigInteger s)
		{
			byte[] array = new byte[message.Length];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = message[array.Length - 1 - num];
			}
			BigInteger bigInteger = new BigInteger(1, array);
			BigInteger n = this.key.Parameters.N;
			if (r.CompareTo(BigInteger.One) < 0 || r.CompareTo(n) >= 0)
			{
				return false;
			}
			if (s.CompareTo(BigInteger.One) < 0 || s.CompareTo(n) >= 0)
			{
				return false;
			}
			BigInteger bigInteger2 = bigInteger.ModInverse(n);
			BigInteger bigInteger3 = s.Multiply(bigInteger2).Mod(n);
			BigInteger bigInteger4 = n.Subtract(r).Multiply(bigInteger2).Mod(n);
			ECPoint g = this.key.Parameters.G;
			ECPoint q = ((ECPublicKeyParameters)this.key).Q;
			ECPoint ecpoint = ECAlgorithms.SumOfTwoMultiplies(g, bigInteger3, q, bigInteger4).Normalize();
			if (ecpoint.IsInfinity)
			{
				return false;
			}
			BigInteger bigInteger5 = ecpoint.AffineXCoord.ToBigInteger().Mod(n);
			return bigInteger5.Equals(r);
		}

		// Token: 0x06001B0B RID: 6923 RVA: 0x00093458 File Offset: 0x00092458
		protected virtual ECMultiplier CreateBasePointMultiplier()
		{
			return new FixedPointCombMultiplier();
		}

		// Token: 0x0400105D RID: 4189
		private ECKeyParameters key;

		// Token: 0x0400105E RID: 4190
		private SecureRandom random;
	}
}
