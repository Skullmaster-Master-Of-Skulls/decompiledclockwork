using System;

namespace Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player
{
	// Token: 0x02000DAB RID: 3499
	[Flags]
	internal enum GdiPathPointType
	{
		// Token: 0x04005164 RID: 20836
		Start = 0,
		// Token: 0x04005165 RID: 20837
		Line = 1,
		// Token: 0x04005166 RID: 20838
		Bezier = 3,
		// Token: 0x04005167 RID: 20839
		Mask = 7,
		// Token: 0x04005168 RID: 20840
		DashMode = 16,
		// Token: 0x04005169 RID: 20841
		Marker = 32,
		// Token: 0x0400516A RID: 20842
		CloseSubpath = 128,
		// Token: 0x0400516B RID: 20843
		Bezier3 = 3,
		// Token: 0x0400516C RID: 20844
		Invalid = -1
	}
}
