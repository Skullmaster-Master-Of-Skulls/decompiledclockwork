using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003AE RID: 942
	public class ECKeyGenerationParameters : KeyGenerationParameters
	{
		// Token: 0x06001976 RID: 6518 RVA: 0x0008DCC4 File Offset: 0x0008CCC4
		public ECKeyGenerationParameters(ECDomainParameters domainParameters, SecureRandom random)
			: base(random, domainParameters.N.BitLength)
		{
			this.domainParams = domainParameters;
		}

		// Token: 0x06001977 RID: 6519 RVA: 0x0008DCEC File Offset: 0x0008CCEC
		public ECKeyGenerationParameters(DerObjectIdentifier publicKeyParamSet, SecureRandom random)
			: this(ECKeyParameters.LookupParameters(publicKeyParamSet), random)
		{
			this.publicKeyParamSet = publicKeyParamSet;
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001978 RID: 6520 RVA: 0x0008DD10 File Offset: 0x0008CD10
		public ECDomainParameters DomainParameters
		{
			get
			{
				return this.domainParams;
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001979 RID: 6521 RVA: 0x0008DD24 File Offset: 0x0008CD24
		public DerObjectIdentifier PublicKeyParamSet
		{
			get
			{
				return this.publicKeyParamSet;
			}
		}

		// Token: 0x04000F97 RID: 3991
		private readonly ECDomainParameters domainParams;

		// Token: 0x04000F98 RID: 3992
		private readonly DerObjectIdentifier publicKeyParamSet;
	}
}
