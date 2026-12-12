using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;

namespace Org.BouncyCastle.Crypto.Agreement
{
	// Token: 0x020002B6 RID: 694
	public class ECDHBasicAgreement : IBasicAgreement
	{
		// Token: 0x06001101 RID: 4353 RVA: 0x00044E04 File Offset: 0x00043E04
		public virtual void Init(ICipherParameters parameters)
		{
			if (parameters is ParametersWithRandom)
			{
				parameters = ((ParametersWithRandom)parameters).Parameters;
			}
			this.privKey = (ECPrivateKeyParameters)parameters;
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x00044E34 File Offset: 0x00043E34
		public virtual int GetFieldSize()
		{
			return (this.privKey.Parameters.Curve.FieldSize + 7) / 8;
		}

		// Token: 0x06001103 RID: 4355 RVA: 0x00044E5C File Offset: 0x00043E5C
		public virtual BigInteger CalculateAgreement(ICipherParameters pubKey)
		{
			ECPublicKeyParameters ecpublicKeyParameters = (ECPublicKeyParameters)pubKey;
			ECPoint ecpoint = ecpublicKeyParameters.Q.Multiply(this.privKey.D).Normalize();
			if (ecpoint.IsInfinity)
			{
				throw new InvalidOperationException("Infinity is not a valid agreement value for ECDH");
			}
			return ecpoint.AffineXCoord.ToBigInteger();
		}

		// Token: 0x04000AAB RID: 2731
		protected internal ECPrivateKeyParameters privKey;
	}
}
