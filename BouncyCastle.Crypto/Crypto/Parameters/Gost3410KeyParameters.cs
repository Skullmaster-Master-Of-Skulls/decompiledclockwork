using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.CryptoPro;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003B8 RID: 952
	public abstract class Gost3410KeyParameters : AsymmetricKeyParameter
	{
		// Token: 0x060019B5 RID: 6581 RVA: 0x0008E66C File Offset: 0x0008D66C
		protected Gost3410KeyParameters(bool isPrivate, Gost3410Parameters parameters)
			: base(isPrivate)
		{
			this.parameters = parameters;
		}

		// Token: 0x060019B6 RID: 6582 RVA: 0x0008E688 File Offset: 0x0008D688
		protected Gost3410KeyParameters(bool isPrivate, DerObjectIdentifier publicKeyParamSet)
			: base(isPrivate)
		{
			this.parameters = Gost3410KeyParameters.LookupParameters(publicKeyParamSet);
			this.publicKeyParamSet = publicKeyParamSet;
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x060019B7 RID: 6583 RVA: 0x0008E6B0 File Offset: 0x0008D6B0
		public Gost3410Parameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x060019B8 RID: 6584 RVA: 0x0008E6C4 File Offset: 0x0008D6C4
		public DerObjectIdentifier PublicKeyParamSet
		{
			get
			{
				return this.publicKeyParamSet;
			}
		}

		// Token: 0x060019B9 RID: 6585 RVA: 0x0008E6D8 File Offset: 0x0008D6D8
		private static Gost3410Parameters LookupParameters(DerObjectIdentifier publicKeyParamSet)
		{
			if (publicKeyParamSet == null)
			{
				throw new ArgumentNullException("publicKeyParamSet");
			}
			Gost3410ParamSetParameters byOid = Gost3410NamedParameters.GetByOid(publicKeyParamSet);
			if (byOid == null)
			{
				throw new ArgumentException("OID is not a valid CryptoPro public key parameter set", "publicKeyParamSet");
			}
			return new Gost3410Parameters(byOid.P, byOid.Q, byOid.A);
		}

		// Token: 0x04000FA8 RID: 4008
		private readonly Gost3410Parameters parameters;

		// Token: 0x04000FA9 RID: 4009
		private readonly DerObjectIdentifier publicKeyParamSet;
	}
}
