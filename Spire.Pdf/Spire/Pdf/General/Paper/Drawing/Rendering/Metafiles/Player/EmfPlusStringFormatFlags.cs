using System;

namespace Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player
{
	// Token: 0x02000DC1 RID: 3521
	[Flags]
	internal enum EmfPlusStringFormatFlags : long
	{
		// Token: 0x04005243 RID: 21059
		DirectionRightToLeft = 1L,
		// Token: 0x04005244 RID: 21060
		DirectionVertical = 2L,
		// Token: 0x04005245 RID: 21061
		NoFitBlackBox = 4L,
		// Token: 0x04005246 RID: 21062
		DisplayFormatControl = 32L,
		// Token: 0x04005247 RID: 21063
		NoFontFallback = 1024L,
		// Token: 0x04005248 RID: 21064
		MeasureTrailingSpaces = 2048L,
		// Token: 0x04005249 RID: 21065
		NoWrap = 4096L,
		// Token: 0x0400524A RID: 21066
		LineLimit = 8192L,
		// Token: 0x0400524B RID: 21067
		NoClip = 16384L,
		// Token: 0x0400524C RID: 21068
		BypassGdi = 2147483648L
	}
}
