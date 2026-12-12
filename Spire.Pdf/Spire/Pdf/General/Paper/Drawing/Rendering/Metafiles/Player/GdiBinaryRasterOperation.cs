using System;

namespace Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player
{
	// Token: 0x02000DB0 RID: 3504
	internal enum GdiBinaryRasterOperation
	{
		// Token: 0x04005182 RID: 20866
		Black = 1,
		// Token: 0x04005183 RID: 20867
		NotMergePen,
		// Token: 0x04005184 RID: 20868
		MaskNotPen,
		// Token: 0x04005185 RID: 20869
		NotCopyPen,
		// Token: 0x04005186 RID: 20870
		MaskPenNot,
		// Token: 0x04005187 RID: 20871
		Not,
		// Token: 0x04005188 RID: 20872
		XorPen,
		// Token: 0x04005189 RID: 20873
		NotMaskPen,
		// Token: 0x0400518A RID: 20874
		MaskPen,
		// Token: 0x0400518B RID: 20875
		NotXorPen,
		// Token: 0x0400518C RID: 20876
		Nop,
		// Token: 0x0400518D RID: 20877
		MergeNotPen,
		// Token: 0x0400518E RID: 20878
		CopyPen,
		// Token: 0x0400518F RID: 20879
		MergePenNot,
		// Token: 0x04005190 RID: 20880
		MergePen,
		// Token: 0x04005191 RID: 20881
		White
	}
}
