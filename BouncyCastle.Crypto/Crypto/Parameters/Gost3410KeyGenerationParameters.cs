using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.CryptoPro;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003B7 RID: 951
	public class Gost3410KeyGenerationParameters : KeyGenerationParameters
	{
		// Token: 0x060019B0 RID: 6576 RVA: 0x0008E5AC File Offset: 0x0008D5AC
		public Gost3410KeyGenerationParameters(SecureRandom random, Gost3410Parameters parameters)
			: base(random, parameters.P.BitLength - 1)
		{
			this.parameters = parameters;
		}

		// Token: 0x060019B1 RID: 6577 RVA: 0x0008E5D4 File Offset: 0x0008D5D4
		public Gost3410KeyGenerationParameters(SecureRandom random, DerObjectIdentifier publicKeyParamSet)
			: this(random, Gost3410KeyGenerationParameters.LookupParameters(publicKeyParamSet))
		{
			this.publicKeyParamSet = publicKeyParamSet;
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x060019B2 RID: 6578 RVA: 0x0008E5F8 File Offset: 0x0008D5F8
		public Gost3410Parameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x060019B3 RID: 6579 RVA: 0x0008E60C File Offset: 0x0008D60C
		public DerObjectIdentifier PublicKeyParamSet
		{
			get
			{
				return this.publicKeyParamSet;
			}
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x0008E620 File Offset: 0x0008D620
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

		// Token: 0x04000FA6 RID: 4006
		private readonly Gost3410Parameters parameters;

		// Token: 0x04000FA7 RID: 4007
		private readonly DerObjectIdentifier publicKeyParamSet;
	}
}
