using System;

namespace Spire.Pdf.General.Render.Decode.Tiff.Enums
{
	// Token: 0x02000049 RID: 73
	[Flags]
	internal enum TiffPrintFlags
	{
		// Token: 0x040002BC RID: 700
		NONE = 0,
		// Token: 0x040002BD RID: 701
		STRIPS = 1,
		// Token: 0x040002BE RID: 702
		CURVES = 2,
		// Token: 0x040002BF RID: 703
		COLORMAP = 4,
		// Token: 0x040002C0 RID: 704
		JPEGQTABLES = 256,
		// Token: 0x040002C1 RID: 705
		JPEGACTABLES = 512,
		// Token: 0x040002C2 RID: 706
		JPEGDCTABLES = 512
	}
}
