using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;

namespace Org.BouncyCastle.Crypto.Agreement
{
	/// P1363 7.2.1 ECSVDP-DH
	///
	/// ECSVDP-DH is Elliptic Curve Secret Value Derivation Primitive,
	/// Diffie-Hellman version. It is based on the work of [DH76], [Mil86],
	/// and [Kob87]. This primitive derives a shared secret value from one
	/// party's private key and another party's public key, where both have
	/// the same set of EC domain parameters. If two parties correctly
	/// execute this primitive, they will produce the same output. This
	/// primitive can be invoked by a scheme to derive a shared secret key;
	/// specifically, it may be used with the schemes ECKAS-DH1 and
	/// DL/ECKAS-DH2. It assumes that the input keys are valid (see also
	/// Section 7.2.2).
	// Token: 0x020002FD RID: 765
	public class ECDHBasicAgreement : IBasicAgreement
	{
		// Token: 0x06001C16 RID: 7190 RVA: 0x000A8663 File Offset: 0x000A7663
		public void Init(ICipherParameters parameters)
		{
			if (parameters is ParametersWithRandom)
			{
				parameters = ((ParametersWithRandom)parameters).Parameters;
			}
			this.privKey = (ECPrivateKeyParameters)parameters;
		}

		// Token: 0x06001C17 RID: 7191 RVA: 0x000A8688 File Offset: 0x000A7688
		public virtual BigInteger CalculateAgreement(ICipherParameters pubKey)
		{
			ECPublicKeyParameters ecpublicKeyParameters = (ECPublicKeyParameters)pubKey;
			ECPoint ecpoint = ecpublicKeyParameters.Q.Multiply(this.privKey.D);
			return ecpoint.X.ToBigInteger();
		}

		// Token: 0x04001350 RID: 4944
		protected internal ECPrivateKeyParameters privKey;
	}
}
