using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;

namespace Org.BouncyCastle.Crypto.Agreement
{
	// Token: 0x020002B9 RID: 697
	public class ECMqvBasicAgreement : IBasicAgreement
	{
		// Token: 0x0600110C RID: 4364 RVA: 0x00045070 File Offset: 0x00044070
		public virtual void Init(ICipherParameters parameters)
		{
			if (parameters is ParametersWithRandom)
			{
				parameters = ((ParametersWithRandom)parameters).Parameters;
			}
			this.privParams = (MqvPrivateParameters)parameters;
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x000450A0 File Offset: 0x000440A0
		public virtual int GetFieldSize()
		{
			return (this.privParams.StaticPrivateKey.Parameters.Curve.FieldSize + 7) / 8;
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x000450CC File Offset: 0x000440CC
		public virtual BigInteger CalculateAgreement(ICipherParameters pubKey)
		{
			MqvPublicParameters mqvPublicParameters = (MqvPublicParameters)pubKey;
			ECPrivateKeyParameters staticPrivateKey = this.privParams.StaticPrivateKey;
			ECPoint ecpoint = ECMqvBasicAgreement.CalculateMqvAgreement(staticPrivateKey.Parameters, staticPrivateKey, this.privParams.EphemeralPrivateKey, this.privParams.EphemeralPublicKey, mqvPublicParameters.StaticPublicKey, mqvPublicParameters.EphemeralPublicKey).Normalize();
			if (ecpoint.IsInfinity)
			{
				throw new InvalidOperationException("Infinity is not a valid agreement value for MQV");
			}
			return ecpoint.AffineXCoord.ToBigInteger();
		}

		// Token: 0x0600110F RID: 4367 RVA: 0x00045140 File Offset: 0x00044140
		private static ECPoint CalculateMqvAgreement(ECDomainParameters parameters, ECPrivateKeyParameters d1U, ECPrivateKeyParameters d2U, ECPublicKeyParameters Q2U, ECPublicKeyParameters Q1V, ECPublicKeyParameters Q2V)
		{
			BigInteger n = parameters.N;
			int num = (n.BitLength + 1) / 2;
			BigInteger bigInteger = BigInteger.One.ShiftLeft(num);
			ECCurve curve = parameters.Curve;
			ECPoint[] array = new ECPoint[]
			{
				ECAlgorithms.ImportPoint(curve, (Q2U == null) ? parameters.G.Multiply(d2U.D) : Q2U.Q),
				ECAlgorithms.ImportPoint(curve, Q1V.Q),
				ECAlgorithms.ImportPoint(curve, Q2V.Q)
			};
			curve.NormalizeAll(array);
			ECPoint ecpoint = array[0];
			ECPoint ecpoint2 = array[1];
			ECPoint ecpoint3 = array[2];
			BigInteger bigInteger2 = ecpoint.AffineXCoord.ToBigInteger();
			BigInteger bigInteger3 = bigInteger2.Mod(bigInteger);
			BigInteger bigInteger4 = bigInteger3.SetBit(num);
			BigInteger bigInteger5 = d1U.D.Multiply(bigInteger4).Add(d2U.D).Mod(n);
			BigInteger bigInteger6 = ecpoint3.AffineXCoord.ToBigInteger();
			BigInteger bigInteger7 = bigInteger6.Mod(bigInteger);
			BigInteger bigInteger8 = bigInteger7.SetBit(num);
			BigInteger bigInteger9 = parameters.H.Multiply(bigInteger5).Mod(n);
			return ECAlgorithms.SumOfTwoMultiplies(ecpoint2, bigInteger8.Multiply(bigInteger9).Mod(n), ecpoint3, bigInteger9);
		}

		// Token: 0x04000AAF RID: 2735
		protected internal MqvPrivateParameters privParams;
	}
}
