using System;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x0200006D RID: 109
	public abstract class CrmfObjectIdentifiers
	{
		// Token: 0x040001A9 RID: 425
		public static readonly DerObjectIdentifier id_pkix = new DerObjectIdentifier("1.3.6.1.5.5.7");

		// Token: 0x040001AA RID: 426
		public static readonly DerObjectIdentifier id_pkip = CrmfObjectIdentifiers.id_pkix.Branch("5");

		// Token: 0x040001AB RID: 427
		public static readonly DerObjectIdentifier id_regCtrl = CrmfObjectIdentifiers.id_pkip.Branch("1");

		// Token: 0x040001AC RID: 428
		public static readonly DerObjectIdentifier id_regCtrl_regToken = CrmfObjectIdentifiers.id_regCtrl.Branch("1");

		// Token: 0x040001AD RID: 429
		public static readonly DerObjectIdentifier id_regCtrl_authenticator = CrmfObjectIdentifiers.id_regCtrl.Branch("2");

		// Token: 0x040001AE RID: 430
		public static readonly DerObjectIdentifier id_regCtrl_pkiPublicationInfo = CrmfObjectIdentifiers.id_regCtrl.Branch("3");

		// Token: 0x040001AF RID: 431
		public static readonly DerObjectIdentifier id_regCtrl_pkiArchiveOptions = CrmfObjectIdentifiers.id_regCtrl.Branch("4");

		// Token: 0x040001B0 RID: 432
		public static readonly DerObjectIdentifier id_ct_encKeyWithID = new DerObjectIdentifier("1.2.840.113549.1.9.16.1.21");
	}
}
