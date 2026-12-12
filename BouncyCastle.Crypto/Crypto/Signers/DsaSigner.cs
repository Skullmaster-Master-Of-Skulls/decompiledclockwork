using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x020003F5 RID: 1013
	public class DsaSigner : IDsa
	{
		// Token: 0x06001AF4 RID: 6900 RVA: 0x00092ACC File Offset: 0x00091ACC
		public DsaSigner()
		{
			this.kCalculator = new RandomDsaKCalculator();
		}

		// Token: 0x06001AF5 RID: 6901 RVA: 0x00092AF8 File Offset: 0x00091AF8
		public DsaSigner(IDsaKCalculator kCalculator)
		{
			this.kCalculator = kCalculator;
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06001AF6 RID: 6902 RVA: 0x00092B20 File Offset: 0x00091B20
		public virtual string AlgorithmName
		{
			get
			{
				return "DSA";
			}
		}

		// Token: 0x06001AF7 RID: 6903 RVA: 0x00092B34 File Offset: 0x00091B34
		public virtual void Init(bool forSigning, ICipherParameters parameters)
		{
			SecureRandom secureRandom = null;
			if (forSigning)
			{
				if (parameters is ParametersWithRandom)
				{
					ParametersWithRandom parametersWithRandom = (ParametersWithRandom)parameters;
					secureRandom = parametersWithRandom.Random;
					parameters = parametersWithRandom.Parameters;
				}
				if (!(parameters is DsaPrivateKeyParameters))
				{
					throw new InvalidKeyException("DSA private key required for signing");
				}
				this.key = (DsaPrivateKeyParameters)parameters;
			}
			else
			{
				if (!(parameters is DsaPublicKeyParameters))
				{
					throw new InvalidKeyException("DSA public key required for verification");
				}
				this.key = (DsaPublicKeyParameters)parameters;
			}
			this.random = this.InitSecureRandom(forSigning && !this.kCalculator.IsDeterministic, secureRandom);
		}

		// Token: 0x06001AF8 RID: 6904 RVA: 0x00092BC8 File Offset: 0x00091BC8
		public virtual BigInteger[] GenerateSignature(byte[] message)
		{
			DsaParameters parameters = this.key.Parameters;
			BigInteger q = parameters.Q;
			BigInteger bigInteger = this.CalculateE(q, message);
			BigInteger x = ((DsaPrivateKeyParameters)this.key).X;
			if (this.kCalculator.IsDeterministic)
			{
				this.kCalculator.Init(q, x, message);
			}
			else
			{
				this.kCalculator.Init(q, this.random);
			}
			BigInteger bigInteger2 = this.kCalculator.NextK();
			BigInteger bigInteger3 = parameters.G.ModPow(bigInteger2, parameters.P).Mod(q);
			bigInteger2 = bigInteger2.ModInverse(q).Multiply(bigInteger.Add(x.Multiply(bigInteger3)));
			BigInteger bigInteger4 = bigInteger2.Mod(q);
			return new BigInteger[] { bigInteger3, bigInteger4 };
		}

		// Token: 0x06001AF9 RID: 6905 RVA: 0x00092C98 File Offset: 0x00091C98
		public virtual bool VerifySignature(byte[] message, BigInteger r, BigInteger s)
		{
			DsaParameters parameters = this.key.Parameters;
			BigInteger q = parameters.Q;
			BigInteger bigInteger = this.CalculateE(q, message);
			if (r.SignValue <= 0 || q.CompareTo(r) <= 0)
			{
				return false;
			}
			if (s.SignValue <= 0 || q.CompareTo(s) <= 0)
			{
				return false;
			}
			BigInteger bigInteger2 = s.ModInverse(q);
			BigInteger bigInteger3 = bigInteger.Multiply(bigInteger2).Mod(q);
			BigInteger bigInteger4 = r.Multiply(bigInteger2).Mod(q);
			BigInteger p = parameters.P;
			bigInteger3 = parameters.G.ModPow(bigInteger3, p);
			bigInteger4 = ((DsaPublicKeyParameters)this.key).Y.ModPow(bigInteger4, p);
			BigInteger bigInteger5 = bigInteger3.Multiply(bigInteger4).Mod(p).Mod(q);
			return bigInteger5.Equals(r);
		}

		// Token: 0x06001AFA RID: 6906 RVA: 0x00092D68 File Offset: 0x00091D68
		protected virtual BigInteger CalculateE(BigInteger n, byte[] message)
		{
			int num = Math.Min(message.Length, n.BitLength / 8);
			return new BigInteger(1, message, 0, num);
		}

		// Token: 0x06001AFB RID: 6907 RVA: 0x00092D90 File Offset: 0x00091D90
		protected virtual SecureRandom InitSecureRandom(bool needed, SecureRandom provided)
		{
			if (!needed)
			{
				return null;
			}
			if (provided == null)
			{
				return new SecureRandom();
			}
			return provided;
		}

		// Token: 0x04001056 RID: 4182
		protected readonly IDsaKCalculator kCalculator;

		// Token: 0x04001057 RID: 4183
		protected DsaKeyParameters key = null;

		// Token: 0x04001058 RID: 4184
		protected SecureRandom random = null;
	}
}
