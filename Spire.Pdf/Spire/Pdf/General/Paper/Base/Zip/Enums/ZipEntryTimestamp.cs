using System;

namespace Spire.Pdf.General.Paper.Base.Zip.Enums
{
	// Token: 0x0200012D RID: 301
	[Flags]
	internal enum ZipEntryTimestamp
	{
		// Token: 0x04000909 RID: 2313
		None = 0,
		// Token: 0x0400090A RID: 2314
		DOS = 1,
		// Token: 0x0400090B RID: 2315
		Windows = 2,
		// Token: 0x0400090C RID: 2316
		Unix = 4,
		// Token: 0x0400090D RID: 2317
		InfoZip1 = 8
	}
}
