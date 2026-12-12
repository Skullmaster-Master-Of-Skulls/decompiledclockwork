using System;

namespace Spire.Pdf.Native
{
	/// <summary>
	/// Native enum.
	/// </summary>
	// Token: 0x02000142 RID: 322
	[Flags]
	internal enum FormatMessageFlags
	{
		// Token: 0x04000997 RID: 2455
		AllocateBuffer = 256,
		// Token: 0x04000998 RID: 2456
		IgnoreInserts = 512,
		// Token: 0x04000999 RID: 2457
		FromString = 1024,
		// Token: 0x0400099A RID: 2458
		FromHmodule = 2048,
		// Token: 0x0400099B RID: 2459
		FromSystem = 4096,
		// Token: 0x0400099C RID: 2460
		ArgumentArray = 8192
	}
}
