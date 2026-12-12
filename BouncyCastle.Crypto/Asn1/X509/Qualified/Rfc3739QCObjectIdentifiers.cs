using System;

namespace Org.BouncyCastle.Asn1.X509.Qualified
{
	// Token: 0x02000141 RID: 321
	public sealed class Rfc3739QCObjectIdentifiers
	{
		// Token: 0x060007C1 RID: 1985 RVA: 0x0001FA30 File Offset: 0x0001EA30
		private Rfc3739QCObjectIdentifiers()
		{
		}

		// Token: 0x04000578 RID: 1400
		public static readonly DerObjectIdentifier IdQcs = new DerObjectIdentifier("1.3.6.1.5.5.7.11");

		// Token: 0x04000579 RID: 1401
		public static readonly DerObjectIdentifier IdQcsPkixQCSyntaxV1 = new DerObjectIdentifier(Rfc3739QCObjectIdentifiers.IdQcs + ".1");

		// Token: 0x0400057A RID: 1402
		public static readonly DerObjectIdentifier IdQcsPkixQCSyntaxV2 = new DerObjectIdentifier(Rfc3739QCObjectIdentifiers.IdQcs + ".2");
	}
}
