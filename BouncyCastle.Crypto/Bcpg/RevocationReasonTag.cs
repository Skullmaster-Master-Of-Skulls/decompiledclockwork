using System;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000214 RID: 532
	public enum RevocationReasonTag : byte
	{
		// Token: 0x040007FC RID: 2044
		NoReason,
		// Token: 0x040007FD RID: 2045
		KeySuperseded,
		// Token: 0x040007FE RID: 2046
		KeyCompromised,
		// Token: 0x040007FF RID: 2047
		KeyRetired,
		// Token: 0x04000800 RID: 2048
		UserNoLongerValid = 32
	}
}
