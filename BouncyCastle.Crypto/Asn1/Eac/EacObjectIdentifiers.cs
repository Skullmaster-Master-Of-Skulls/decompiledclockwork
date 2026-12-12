using System;

namespace Org.BouncyCastle.Asn1.Eac
{
	// Token: 0x02000083 RID: 131
	public abstract class EacObjectIdentifiers
	{
		// Token: 0x0400020C RID: 524
		public static readonly DerObjectIdentifier bsi_de = new DerObjectIdentifier("0.4.0.127.0.7");

		// Token: 0x0400020D RID: 525
		public static readonly DerObjectIdentifier id_PK = new DerObjectIdentifier(EacObjectIdentifiers.bsi_de + ".2.2.1");

		// Token: 0x0400020E RID: 526
		public static readonly DerObjectIdentifier id_PK_DH = new DerObjectIdentifier(EacObjectIdentifiers.id_PK + ".1");

		// Token: 0x0400020F RID: 527
		public static readonly DerObjectIdentifier id_PK_ECDH = new DerObjectIdentifier(EacObjectIdentifiers.id_PK + ".2");

		// Token: 0x04000210 RID: 528
		public static readonly DerObjectIdentifier id_CA = new DerObjectIdentifier(EacObjectIdentifiers.bsi_de + ".2.2.3");

		// Token: 0x04000211 RID: 529
		public static readonly DerObjectIdentifier id_CA_DH = new DerObjectIdentifier(EacObjectIdentifiers.id_CA + ".1");

		// Token: 0x04000212 RID: 530
		public static readonly DerObjectIdentifier id_CA_DH_3DES_CBC_CBC = new DerObjectIdentifier(EacObjectIdentifiers.id_CA_DH + ".1");

		// Token: 0x04000213 RID: 531
		public static readonly DerObjectIdentifier id_CA_ECDH = new DerObjectIdentifier(EacObjectIdentifiers.id_CA + ".2");

		// Token: 0x04000214 RID: 532
		public static readonly DerObjectIdentifier id_CA_ECDH_3DES_CBC_CBC = new DerObjectIdentifier(EacObjectIdentifiers.id_CA_ECDH + ".1");

		// Token: 0x04000215 RID: 533
		public static readonly DerObjectIdentifier id_TA = new DerObjectIdentifier(EacObjectIdentifiers.bsi_de + ".2.2.2");

		// Token: 0x04000216 RID: 534
		public static readonly DerObjectIdentifier id_TA_RSA = new DerObjectIdentifier(EacObjectIdentifiers.id_TA + ".1");

		// Token: 0x04000217 RID: 535
		public static readonly DerObjectIdentifier id_TA_RSA_v1_5_SHA_1 = new DerObjectIdentifier(EacObjectIdentifiers.id_TA_RSA + ".1");

		// Token: 0x04000218 RID: 536
		public static readonly DerObjectIdentifier id_TA_RSA_v1_5_SHA_256 = new DerObjectIdentifier(EacObjectIdentifiers.id_TA_RSA + ".2");

		// Token: 0x04000219 RID: 537
		public static readonly DerObjectIdentifier id_TA_RSA_PSS_SHA_1 = new DerObjectIdentifier(EacObjectIdentifiers.id_TA_RSA + ".3");

		// Token: 0x0400021A RID: 538
		public static readonly DerObjectIdentifier id_TA_RSA_PSS_SHA_256 = new DerObjectIdentifier(EacObjectIdentifiers.id_TA_RSA + ".4");

		// Token: 0x0400021B RID: 539
		public static readonly DerObjectIdentifier id_TA_ECDSA = new DerObjectIdentifier(EacObjectIdentifiers.id_TA + ".2");

		// Token: 0x0400021C RID: 540
		public static readonly DerObjectIdentifier id_TA_ECDSA_SHA_1 = new DerObjectIdentifier(EacObjectIdentifiers.id_TA_ECDSA + ".1");

		// Token: 0x0400021D RID: 541
		public static readonly DerObjectIdentifier id_TA_ECDSA_SHA_224 = new DerObjectIdentifier(EacObjectIdentifiers.id_TA_ECDSA + ".2");

		// Token: 0x0400021E RID: 542
		public static readonly DerObjectIdentifier id_TA_ECDSA_SHA_256 = new DerObjectIdentifier(EacObjectIdentifiers.id_TA_ECDSA + ".3");

		// Token: 0x0400021F RID: 543
		public static readonly DerObjectIdentifier id_TA_ECDSA_SHA_384 = new DerObjectIdentifier(EacObjectIdentifiers.id_TA_ECDSA + ".4");

		// Token: 0x04000220 RID: 544
		public static readonly DerObjectIdentifier id_TA_ECDSA_SHA_512 = new DerObjectIdentifier(EacObjectIdentifiers.id_TA_ECDSA + ".5");
	}
}
