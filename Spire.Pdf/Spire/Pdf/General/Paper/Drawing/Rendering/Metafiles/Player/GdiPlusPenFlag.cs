using System;

namespace Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player
{
	// Token: 0x02000DA4 RID: 3492
	[Flags]
	internal enum GdiPlusPenFlag
	{
		// Token: 0x0400512B RID: 20779
		Default = 0,
		// Token: 0x0400512C RID: 20780
		Matrix = 1,
		// Token: 0x0400512D RID: 20781
		StartCap = 2,
		// Token: 0x0400512E RID: 20782
		EndCap = 4,
		// Token: 0x0400512F RID: 20783
		LineJoin = 8,
		// Token: 0x04005130 RID: 20784
		MiterLimit = 16,
		// Token: 0x04005131 RID: 20785
		LineStyle = 32,
		// Token: 0x04005132 RID: 20786
		DashCap = 64,
		// Token: 0x04005133 RID: 20787
		DashOffset = 128,
		// Token: 0x04005134 RID: 20788
		DashPattern = 256,
		// Token: 0x04005135 RID: 20789
		Alignment = 512,
		// Token: 0x04005136 RID: 20790
		CompoundArray = 1024,
		// Token: 0x04005137 RID: 20791
		CustomStartCap = 2048,
		// Token: 0x04005138 RID: 20792
		CustomEndCap = 4096
	}
}
