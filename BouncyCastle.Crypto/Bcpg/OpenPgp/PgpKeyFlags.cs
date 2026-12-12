using System;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x02000596 RID: 1430
	public abstract class PgpKeyFlags
	{
		// Token: 0x04001670 RID: 5744
		public const int CanCertify = 1;

		// Token: 0x04001671 RID: 5745
		public const int CanSign = 2;

		// Token: 0x04001672 RID: 5746
		public const int CanEncryptCommunications = 4;

		// Token: 0x04001673 RID: 5747
		public const int CanEncryptStorage = 8;

		// Token: 0x04001674 RID: 5748
		public const int MaybeSplit = 16;

		// Token: 0x04001675 RID: 5749
		public const int MaybeShared = 128;
	}
}
