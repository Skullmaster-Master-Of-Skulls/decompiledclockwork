using System;

namespace Org.BouncyCastle.Asn1.X509.Qualified
{
	// Token: 0x0200013D RID: 317
	public abstract class EtsiQCObjectIdentifiers
	{
		// Token: 0x0400056A RID: 1386
		public static readonly DerObjectIdentifier IdEtsiQcs = new DerObjectIdentifier("0.4.0.1862.1");

		// Token: 0x0400056B RID: 1387
		public static readonly DerObjectIdentifier IdEtsiQcsQcCompliance = new DerObjectIdentifier(EtsiQCObjectIdentifiers.IdEtsiQcs + ".1");

		// Token: 0x0400056C RID: 1388
		public static readonly DerObjectIdentifier IdEtsiQcsLimitValue = new DerObjectIdentifier(EtsiQCObjectIdentifiers.IdEtsiQcs + ".2");

		// Token: 0x0400056D RID: 1389
		public static readonly DerObjectIdentifier IdEtsiQcsRetentionPeriod = new DerObjectIdentifier(EtsiQCObjectIdentifiers.IdEtsiQcs + ".3");

		// Token: 0x0400056E RID: 1390
		public static readonly DerObjectIdentifier IdEtsiQcsQcSscd = new DerObjectIdentifier(EtsiQCObjectIdentifiers.IdEtsiQcs + ".4");
	}
}
