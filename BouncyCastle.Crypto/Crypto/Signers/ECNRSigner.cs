using System;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x020003F8 RID: 1016
	public class ECNRSigner : IDsa
	{
		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06001B0D RID: 6925 RVA: 0x00093480 File Offset: 0x00092480
		public virtual string AlgorithmName
		{
			get
			{
				return "ECNR";
			}
		}

		// Token: 0x06001B0E RID: 6926 RVA: 0x00093494 File Offset: 0x00092494
		public virtual void Init(bool forSigning, ICipherParameters parameters)
		{
			this.forSigning = forSigning;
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

		// Token: 0x06001B0F RID: 6927 RVA: 0x0009351C File Offset: 0x0009251C
		public virtual BigInteger[] GenerateSignature(byte[] message)
		{
			if (!this.forSigning)
			{
				throw new InvalidOperationException("not initialised for signing");
			}
			BigInteger n = ((ECPrivateKeyParameters)this.key).Parameters.N;
			int bitLength = n.BitLength;
			BigInteger bigInteger = new BigInteger(1, message);
			int bitLength2 = bigInteger.BitLength;
			ECPrivateKeyParameters ecprivateKeyParameters = (ECPrivateKeyParameters)this.key;
			if (bitLength2 > bitLength)
			{
				throw new DataLengthException("input too large for ECNR key.");
			}
			AsymmetricCipherKeyPair asymmetricCipherKeyPair;
			BigInteger bigInteger3;
			do
			{
				ECKeyPairGenerator eckeyPairGenerator = new ECKeyPairGenerator();
				eckeyPairGenerator.Init(new ECKeyGenerationParameters(ecprivateKeyParameters.Parameters, this.random));
				asymmetricCipherKeyPair = eckeyPairGenerator.GenerateKeyPair();
				ECPublicKeyParameters ecpublicKeyParameters = (ECPublicKeyParameters)asymmetricCipherKeyPair.Public;
				BigInteger bigInteger2 = ecpublicKeyParameters.Q.AffineXCoord.ToBigInteger();
				bigInteger3 = bigInteger2.Add(bigInteger).Mod(n);
			}
			while (bigInteger3.SignValue == 0);
			BigInteger d = ecprivateKeyParameters.D;
			BigInteger d2 = ((ECPrivateKeyParameters)asymmetricCipherKeyPair.Private).D;
			BigInteger bigInteger4 = d2.Subtract(bigInteger3.Multiply(d)).Mod(n);
			return new BigInteger[] { bigInteger3, bigInteger4 };
		}

		// Token: 0x06001B10 RID: 6928 RVA: 0x00093638 File Offset: 0x00092638
		public virtual bool VerifySignature(byte[] message, BigInteger r, BigInteger s)
		{
			if (this.forSigning)
			{
				throw new InvalidOperationException("not initialised for verifying");
			}
			ECPublicKeyParameters ecpublicKeyParameters = (ECPublicKeyParameters)this.key;
			BigInteger n = ecpublicKeyParameters.Parameters.N;
			int bitLength = n.BitLength;
			BigInteger bigInteger = new BigInteger(1, message);
			int bitLength2 = bigInteger.BitLength;
			if (bitLength2 > bitLength)
			{
				throw new DataLengthException("input too large for ECNR key.");
			}
			if (r.CompareTo(BigInteger.One) < 0 || r.CompareTo(n) >= 0)
			{
				return false;
			}
			if (s.CompareTo(BigInteger.Zero) < 0 || s.CompareTo(n) >= 0)
			{
				return false;
			}
			ECPoint g = ecpublicKeyParameters.Parameters.G;
			ECPoint q = ecpublicKeyParameters.Q;
			ECPoint ecpoint = ECAlgorithms.SumOfTwoMultiplies(g, s, q, r).Normalize();
			if (ecpoint.IsInfinity)
			{
				return false;
			}
			BigInteger bigInteger2 = ecpoint.AffineXCoord.ToBigInteger();
			BigInteger bigInteger3 = r.Subtract(bigInteger2).Mod(n);
			return bigInteger3.Equals(bigInteger);
		}

		// Token: 0x0400105F RID: 4191
		private bool forSigning;

		// Token: 0x04001060 RID: 4192
		private ECKeyParameters key;

		// Token: 0x04001061 RID: 4193
		private SecureRandom random;
	}
}
