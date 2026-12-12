using System;

namespace Org.BouncyCastle.Asn1.X509.SigI
{
	// Token: 0x02000146 RID: 326
	public sealed class SigIObjectIdentifiers
	{
		// Token: 0x060007E5 RID: 2021 RVA: 0x000202EC File Offset: 0x0001F2EC
		private SigIObjectIdentifiers()
		{
		}

		// Token: 0x04000589 RID: 1417
		public static readonly DerObjectIdentifier IdSigI = new DerObjectIdentifier("1.3.36.8");

		// Token: 0x0400058A RID: 1418
		public static readonly DerObjectIdentifier IdSigIKP = new DerObjectIdentifier(SigIObjectIdentifiers.IdSigI + ".2");

		// Token: 0x0400058B RID: 1419
		public static readonly DerObjectIdentifier IdSigICP = new DerObjectIdentifier(SigIObjectIdentifiers.IdSigI + ".1");

		// Token: 0x0400058C RID: 1420
		public static readonly DerObjectIdentifier IdSigION = new DerObjectIdentifier(SigIObjectIdentifiers.IdSigI + ".4");

		// Token: 0x0400058D RID: 1421
		public static readonly DerObjectIdentifier IdSigIKPDirectoryService = new DerObjectIdentifier(SigIObjectIdentifiers.IdSigIKP + ".1");

		// Token: 0x0400058E RID: 1422
		public static readonly DerObjectIdentifier IdSigIONPersonalData = new DerObjectIdentifier(SigIObjectIdentifiers.IdSigION + ".1");

		// Token: 0x0400058F RID: 1423
		public static readonly DerObjectIdentifier IdSigICPSigConform = new DerObjectIdentifier(SigIObjectIdentifiers.IdSigICP + ".1");
	}
}
