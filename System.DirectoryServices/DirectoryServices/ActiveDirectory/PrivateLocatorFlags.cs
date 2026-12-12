using System;

namespace System.DirectoryServices.ActiveDirectory
{
	// Token: 0x020000B3 RID: 179
	[Flags]
	internal enum PrivateLocatorFlags : long
	{
		// Token: 0x04000485 RID: 1157
		DirectoryServicesRequired = 16L,
		// Token: 0x04000486 RID: 1158
		DirectoryServicesPreferred = 32L,
		// Token: 0x04000487 RID: 1159
		GCRequired = 64L,
		// Token: 0x04000488 RID: 1160
		PdcRequired = 128L,
		// Token: 0x04000489 RID: 1161
		BackgroundOnly = 256L,
		// Token: 0x0400048A RID: 1162
		IPRequired = 512L,
		// Token: 0x0400048B RID: 1163
		DSWriteableRequired = 4096L,
		// Token: 0x0400048C RID: 1164
		GoodTimeServerPreferred = 8192L,
		// Token: 0x0400048D RID: 1165
		OnlyLDAPNeeded = 32768L,
		// Token: 0x0400048E RID: 1166
		IsFlatName = 65536L,
		// Token: 0x0400048F RID: 1167
		IsDNSName = 131072L,
		// Token: 0x04000490 RID: 1168
		ReturnDNSName = 1073741824L,
		// Token: 0x04000491 RID: 1169
		ReturnFlatName = 2147483648L
	}
}
