using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Math.EC.Multiplier;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x020003F6 RID: 1014
	public class ECDsaSigner : IDsa
	{
		// Token: 0x06001AFC RID: 6908 RVA: 0x00092DAC File Offset: 0x00091DAC
		public ECDsaSigner()
		{
			this.kCalculator = new RandomDsaKCalculator();
		}

		// Token: 0x06001AFD RID: 6909 RVA: 0x00092DD8 File Offset: 0x00091DD8
		public ECDsaSigner(IDsaKCalculator kCalculator)
		{
			this.kCalculator = kCalculator;
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06001AFE RID: 6910 RVA: 0x00092E00 File Offset: 0x00091E00
		public virtual string AlgorithmName
		{
			get
			{
				return "ECDSA";
			}
		}

		// Token: 0x06001AFF RID: 6911 RVA: 0x00092E14 File Offset: 0x00091E14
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
				if (!(parameters is ECPrivateKeyParameters))
				{
					throw new InvalidKeyException("EC private key required for signing");
				}
				this.key = (ECPrivateKeyParameters)parameters;
			}
			else
			{
				if (!(parameters is ECPublicKeyParameters))
				{
					throw new InvalidKeyException("EC public key required for verification");
				}
				this.key = (ECPublicKeyParameters)parameters;
			}
			this.random = this.InitSecureRandom(forSigning && !this.kCalculator.IsDeterministic, secureRandom);
		}

		// Token: 0x06001B00 RID: 6912 RVA: 0x00092EA8 File Offset: 0x00091EA8
		public virtual BigInteger[] GenerateSignature(byte[] message)
		{
			ECDomainParameters parameters = this.key.Parameters;
			BigInteger n = parameters.N;
			BigInteger bigInteger = this.CalculateE(n, message);
			BigInteger d = ((ECPrivateKeyParameters)this.key).D;
			if (this.kCalculator.IsDeterministic)
			{
				this.kCalculator.Init(n, d, message);
			}
			else
			{
				this.kCalculator.Init(n, this.random);
			}
			ECMultiplier ecmultiplier = this.CreateBasePointMultiplier();
			BigInteger bigInteger3;
			BigInteger bigInteger4;
			for (;;)
			{
				BigInteger bigInteger2 = this.kCalculator.NextK();
				ECPoint ecpoint = ecmultiplier.Multiply(parameters.G, bigInteger2).Normalize();
				bigInteger3 = ecpoint.AffineXCoord.ToBigInteger().Mod(n);
				if (bigInteger3.SignValue != 0)
				{
					bigInteger4 = bigInteger2.ModInverse(n).Multiply(bigInteger.Add(d.Multiply(bigInteger3))).Mod(n);
					if (bigInteger4.SignValue != 0)
					{
						break;
					}
				}
			}
			return new BigInteger[] { bigInteger3, bigInteger4 };
		}

		// Token: 0x06001B01 RID: 6913 RVA: 0x00092F9C File Offset: 0x00091F9C
		public virtual bool VerifySignature(byte[] message, BigInteger r, BigInteger s)
		{
			BigInteger n = this.key.Parameters.N;
			if (r.SignValue < 1 || s.SignValue < 1 || r.CompareTo(n) >= 0 || s.CompareTo(n) >= 0)
			{
				return false;
			}
			BigInteger bigInteger = this.CalculateE(n, message);
			BigInteger bigInteger2 = s.ModInverse(n);
			BigInteger bigInteger3 = bigInteger.Multiply(bigInteger2).Mod(n);
			BigInteger bigInteger4 = r.Multiply(bigInteger2).Mod(n);
			ECPoint g = this.key.Parameters.G;
			ECPoint q = ((ECPublicKeyParameters)this.key).Q;
			ECPoint ecpoint = ECAlgorithms.SumOfTwoMultiplies(g, bigInteger3, q, bigInteger4);
			if (ecpoint.IsInfinity)
			{
				return false;
			}
			ECCurve curve = ecpoint.Curve;
			if (curve != null)
			{
				BigInteger cofactor = curve.Cofactor;
				if (cofactor != null && cofactor.CompareTo(ECDsaSigner.Eight) <= 0)
				{
					ECFieldElement denominator = this.GetDenominator(curve.CoordinateSystem, ecpoint);
					if (denominator != null && !denominator.IsZero)
					{
						ECFieldElement xcoord = ecpoint.XCoord;
						while (curve.IsValidFieldElement(r))
						{
							ECFieldElement ecfieldElement = curve.FromBigInteger(r).Multiply(denominator);
							if (ecfieldElement.Equals(xcoord))
							{
								return true;
							}
							r = r.Add(n);
						}
						return false;
					}
				}
			}
			BigInteger bigInteger5 = ecpoint.Normalize().AffineXCoord.ToBigInteger().Mod(n);
			return bigInteger5.Equals(r);
		}

		// Token: 0x06001B02 RID: 6914 RVA: 0x000930F4 File Offset: 0x000920F4
		protected virtual BigInteger CalculateE(BigInteger n, byte[] message)
		{
			int num = message.Length * 8;
			BigInteger bigInteger = new BigInteger(1, message);
			if (n.BitLength < num)
			{
				bigInteger = bigInteger.ShiftRight(num - n.BitLength);
			}
			return bigInteger;
		}

		// Token: 0x06001B03 RID: 6915 RVA: 0x00093128 File Offset: 0x00092128
		protected virtual ECMultiplier CreateBasePointMultiplier()
		{
			return new FixedPointCombMultiplier();
		}

		// Token: 0x06001B04 RID: 6916 RVA: 0x0009313C File Offset: 0x0009213C
		protected virtual ECFieldElement GetDenominator(int coordinateSystem, ECPoint p)
		{
			switch (coordinateSystem)
			{
			case 1:
			case 6:
			case 7:
				return p.GetZCoord(0);
			case 2:
			case 3:
			case 4:
				return p.GetZCoord(0).Square();
			}
			return null;
		}

		// Token: 0x06001B05 RID: 6917 RVA: 0x00093188 File Offset: 0x00092188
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

		// Token: 0x04001059 RID: 4185
		private static readonly BigInteger Eight = BigInteger.ValueOf(8L);

		// Token: 0x0400105A RID: 4186
		protected readonly IDsaKCalculator kCalculator;

		// Token: 0x0400105B RID: 4187
		protected ECKeyParameters key = null;

		// Token: 0x0400105C RID: 4188
		protected SecureRandom random = null;
	}
}
