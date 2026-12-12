using System;

namespace Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player
{
	// Token: 0x02000DAC RID: 3500
	[Flags]
	internal enum GdiPolyPointType
	{
		// Token: 0x0400516E RID: 20846
		CloseFigure = 1,
		// Token: 0x0400516F RID: 20847
		LineTo = 2,
		// Token: 0x04005170 RID: 20848
		BezierTo = 4,
		// Token: 0x04005171 RID: 20849
		MoveTo = 6
	}
}
