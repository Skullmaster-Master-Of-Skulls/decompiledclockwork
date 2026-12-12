using System;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x020000CC RID: 204
	public abstract class OcspObjectIdentifiers
	{
		// Token: 0x04000368 RID: 872
		internal const string PkixOcspId = "1.3.6.1.5.5.7.48.1";

		// Token: 0x04000369 RID: 873
		public static readonly DerObjectIdentifier PkixOcsp = new DerObjectIdentifier("1.3.6.1.5.5.7.48.1");

		// Token: 0x0400036A RID: 874
		public static readonly DerObjectIdentifier PkixOcspBasic = new DerObjectIdentifier("1.3.6.1.5.5.7.48.1.1");

		// Token: 0x0400036B RID: 875
		public static readonly DerObjectIdentifier PkixOcspNonce = new DerObjectIdentifier(OcspObjectIdentifiers.PkixOcsp + ".2");

		// Token: 0x0400036C RID: 876
		public static readonly DerObjectIdentifier PkixOcspCrl = new DerObjectIdentifier(OcspObjectIdentifiers.PkixOcsp + ".3");

		// Token: 0x0400036D RID: 877
		public static readonly DerObjectIdentifier PkixOcspResponse = new DerObjectIdentifier(OcspObjectIdentifiers.PkixOcsp + ".4");

		// Token: 0x0400036E RID: 878
		public static readonly DerObjectIdentifier PkixOcspNocheck = new DerObjectIdentifier(OcspObjectIdentifiers.PkixOcsp + ".5");

		// Token: 0x0400036F RID: 879
		public static readonly DerObjectIdentifier PkixOcspArchiveCutoff = new DerObjectIdentifier(OcspObjectIdentifiers.PkixOcsp + ".6");

		// Token: 0x04000370 RID: 880
		public static readonly DerObjectIdentifier PkixOcspServiceLocator = new DerObjectIdentifier(OcspObjectIdentifiers.PkixOcsp + ".7");
	}
}
