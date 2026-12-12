using System;

namespace Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player
{
	// Token: 0x02000DA0 RID: 3488
	[Flags]
	internal enum GdiTextAlign
	{
		// Token: 0x04005111 RID: 20753
		NoUpdateCP = 0,
		// Token: 0x04005112 RID: 20754
		UpdateCP = 1,
		// Token: 0x04005113 RID: 20755
		Left = 0,
		// Token: 0x04005114 RID: 20756
		Right = 2,
		// Token: 0x04005115 RID: 20757
		Center = 6,
		// Token: 0x04005116 RID: 20758
		Top = 0,
		// Token: 0x04005117 RID: 20759
		Bottom = 8,
		// Token: 0x04005118 RID: 20760
		Baseline = 24,
		// Token: 0x04005119 RID: 20761
		RtlReading = 256,
		// Token: 0x0400511A RID: 20762
		Horizontal = 6,
		// Token: 0x0400511B RID: 20763
		Vertical = 24
	}
}
