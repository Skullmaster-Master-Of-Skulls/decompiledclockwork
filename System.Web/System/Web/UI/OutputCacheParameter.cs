using System;

namespace System.Web.UI
{
	// Token: 0x020002CF RID: 719
	[Flags]
	internal enum OutputCacheParameter
	{
		// Token: 0x04001B16 RID: 6934
		CacheProfile = 1,
		// Token: 0x04001B17 RID: 6935
		Duration = 2,
		// Token: 0x04001B18 RID: 6936
		Enabled = 4,
		// Token: 0x04001B19 RID: 6937
		Location = 8,
		// Token: 0x04001B1A RID: 6938
		NoStore = 16,
		// Token: 0x04001B1B RID: 6939
		SqlDependency = 32,
		// Token: 0x04001B1C RID: 6940
		VaryByControl = 64,
		// Token: 0x04001B1D RID: 6941
		VaryByCustom = 128,
		// Token: 0x04001B1E RID: 6942
		VaryByHeader = 256,
		// Token: 0x04001B1F RID: 6943
		VaryByParam = 512,
		// Token: 0x04001B20 RID: 6944
		VaryByContentEncoding = 1024
	}
}
