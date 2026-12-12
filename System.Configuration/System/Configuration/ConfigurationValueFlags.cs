using System;

namespace System.Configuration
{
	// Token: 0x02000040 RID: 64
	[Flags]
	internal enum ConfigurationValueFlags
	{
		// Token: 0x0400021E RID: 542
		Default = 0,
		// Token: 0x0400021F RID: 543
		Inherited = 1,
		// Token: 0x04000220 RID: 544
		Modified = 2,
		// Token: 0x04000221 RID: 545
		Locked = 4,
		// Token: 0x04000222 RID: 546
		XMLParentInherited = 8
	}
}
