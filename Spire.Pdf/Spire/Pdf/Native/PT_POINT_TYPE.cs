using System;

namespace Spire.Pdf.Native
{
	// Token: 0x0200014E RID: 334
	[Flags]
	internal enum PT_POINT_TYPE : byte
	{
		// Token: 0x040009E4 RID: 2532
		PT_CLOSEFIGURE = 1,
		// Token: 0x040009E5 RID: 2533
		PT_LINETO = 2,
		// Token: 0x040009E6 RID: 2534
		PT_BEZIERTO = 4,
		// Token: 0x040009E7 RID: 2535
		PT_MOVETO = 6
	}
}
