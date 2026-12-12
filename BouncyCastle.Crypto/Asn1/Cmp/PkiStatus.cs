using System;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000028 RID: 40
	public enum PkiStatus
	{
		// Token: 0x040000BB RID: 187
		Granted,
		// Token: 0x040000BC RID: 188
		GrantedWithMods,
		// Token: 0x040000BD RID: 189
		Rejection,
		// Token: 0x040000BE RID: 190
		Waiting,
		// Token: 0x040000BF RID: 191
		RevocationWarning,
		// Token: 0x040000C0 RID: 192
		RevocationNotification,
		// Token: 0x040000C1 RID: 193
		KeyUpdateWarning
	}
}
