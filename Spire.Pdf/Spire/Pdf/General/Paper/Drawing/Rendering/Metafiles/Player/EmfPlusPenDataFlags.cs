using System;

namespace Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player
{
	// Token: 0x02000DBF RID: 3519
	internal enum EmfPlusPenDataFlags
	{
		// Token: 0x04005231 RID: 21041
		PenDataTransform = 1,
		// Token: 0x04005232 RID: 21042
		PenDataStartCap,
		// Token: 0x04005233 RID: 21043
		PenDataEndCap = 4,
		// Token: 0x04005234 RID: 21044
		PenDataJoin = 8,
		// Token: 0x04005235 RID: 21045
		PenDataMiterLimit = 16,
		// Token: 0x04005236 RID: 21046
		PenDataLineStyle = 32,
		// Token: 0x04005237 RID: 21047
		PenDataDashedLineCap = 64,
		// Token: 0x04005238 RID: 21048
		PenDataDashedLineOffset = 128,
		// Token: 0x04005239 RID: 21049
		PenDataDashedLine = 256,
		// Token: 0x0400523A RID: 21050
		PenDataNonCenter = 512,
		// Token: 0x0400523B RID: 21051
		PenDataCompoundLine = 1024,
		// Token: 0x0400523C RID: 21052
		PenDataCustomStartCap = 2048,
		// Token: 0x0400523D RID: 21053
		PenDataCustomEndCap = 4096
	}
}
