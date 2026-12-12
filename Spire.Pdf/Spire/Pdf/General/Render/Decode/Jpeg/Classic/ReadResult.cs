using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg.Classic
{
	// Token: 0x02000E2A RID: 3626
	internal enum ReadResult
	{
		// Token: 0x040055DE RID: 21982
		JPEG_SUSPENDED,
		// Token: 0x040055DF RID: 21983
		JPEG_HEADER_OK,
		// Token: 0x040055E0 RID: 21984
		JPEG_HEADER_TABLES_ONLY,
		// Token: 0x040055E1 RID: 21985
		JPEG_REACHED_SOS,
		// Token: 0x040055E2 RID: 21986
		JPEG_REACHED_EOI,
		// Token: 0x040055E3 RID: 21987
		JPEG_ROW_COMPLETED,
		// Token: 0x040055E4 RID: 21988
		JPEG_SCAN_COMPLETED
	}
}
