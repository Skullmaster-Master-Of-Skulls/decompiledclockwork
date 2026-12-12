using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;

namespace Org.BouncyCastle.Crypto.Agreement
{
	// Token: 0x020002B7 RID: 695
	public class ECDHCBasicAgreement : IBasicAgreement
	{
		// Token: 0x06001105 RID: 4357 RVA: 0x00044EC0 File Offset: 0x00043EC0
		public virtual void Init(ICipherParameters parameters)
		{
			if (parameters is ParametersWithRandom)
			{
				parameters = ((ParametersWithRandom)parameters).Parameters;
			}
			this.key = (ECPrivateKeyParameters)parameters;
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x00044EF0 File Offset: 0x00043EF0
		public virtual int GetFieldSize()
		{
			return (this.key.Parameters.Curve.FieldSize + 7) / 8;
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x00044F18 File Offset: 0x00043F18
		public virtual BigInteger CalculateAgreement(ICipherParameters pubKey)
		{
			ECPublicKeyParameters ecpublicKeyParameters = (ECPublicKeyParameters)pubKey;
			ECDomainParameters parameters = ecpublicKeyParameters.Parameters;
			BigInteger bigInteger = parameters.H.Multiply(this.key.D).Mod(parameters.N);
			ECPoint ecpoint = ecpublicKeyParameters.Q.Multiply(bigInteger).Normalize();
			if (ecpoint.IsInfinity)
			{
				throw new InvalidOperationException("Infinity is not a valid agreement value for ECDHC");
			}
			return ecpoint.AffineXCoord.ToBigInteger();
		}

		// Token: 0x04000AAC RID: 2732
		private ECPrivateKeyParameters key;
	}
}
