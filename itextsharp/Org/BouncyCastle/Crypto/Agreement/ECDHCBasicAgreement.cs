using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;

namespace Org.BouncyCastle.Crypto.Agreement
{
	/// P1363 7.2.2 ECSVDP-DHC
	///
	/// ECSVDP-DHC is Elliptic Curve Secret Value Derivation Primitive,
	/// Diffie-Hellman version with cofactor multiplication. It is based on
	/// the work of [DH76], [Mil86], [Kob87], [LMQ98] and [Kal98a]. This
	/// primitive derives a shared secret value from one party's private key
	/// and another party's public key, where both have the same set of EC
	/// domain parameters. If two parties correctly execute this primitive,
	/// they will produce the same output. This primitive can be invoked by a
	/// scheme to derive a shared secret key; specifically, it may be used
	/// with the schemes ECKAS-DH1 and DL/ECKAS-DH2. It does not assume the
	/// validity of the input public key (see also Section 7.2.1).
	/// <p>
	/// Note: As stated P1363 compatibility mode with ECDH can be preset, and
	/// in this case the implementation doesn't have a ECDH compatibility mode
	/// (if you want that just use ECDHBasicAgreement and note they both implement
	/// BasicAgreement!).</p>
	// Token: 0x02000355 RID: 853
	public class ECDHCBasicAgreement : IBasicAgreement
	{
		// Token: 0x06001EBE RID: 7870 RVA: 0x000B977C File Offset: 0x000B877C
		public void Init(ICipherParameters parameters)
		{
			if (parameters is ParametersWithRandom)
			{
				parameters = ((ParametersWithRandom)parameters).Parameters;
			}
			this.key = (ECPrivateKeyParameters)parameters;
		}

		// Token: 0x06001EBF RID: 7871 RVA: 0x000B97A0 File Offset: 0x000B87A0
		public BigInteger CalculateAgreement(ICipherParameters pubKey)
		{
			ECPublicKeyParameters ecpublicKeyParameters = (ECPublicKeyParameters)pubKey;
			ECDomainParameters parameters = ecpublicKeyParameters.Parameters;
			ECPoint ecpoint = ecpublicKeyParameters.Q.Multiply(parameters.H.Multiply(this.key.D));
			return ecpoint.X.ToBigInteger();
		}

		// Token: 0x04001545 RID: 5445
		private ECPrivateKeyParameters key;
	}
}
