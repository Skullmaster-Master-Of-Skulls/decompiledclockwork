using System;

namespace System.DirectoryServices.ActiveDirectory
{
	// Token: 0x020000F7 RID: 247
	public enum TrustType
	{
		// Token: 0x040005FB RID: 1531
		TreeRoot,
		// Token: 0x040005FC RID: 1532
		ParentChild,
		// Token: 0x040005FD RID: 1533
		CrossLink,
		// Token: 0x040005FE RID: 1534
		External,
		// Token: 0x040005FF RID: 1535
		Forest,
		// Token: 0x04000600 RID: 1536
		Kerberos,
		// Token: 0x04000601 RID: 1537
		Unknown
	}
}
