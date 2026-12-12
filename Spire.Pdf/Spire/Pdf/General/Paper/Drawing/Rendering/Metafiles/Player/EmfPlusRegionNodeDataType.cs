using System;

namespace Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player
{
	// Token: 0x02000DC2 RID: 3522
	internal enum EmfPlusRegionNodeDataType
	{
		// Token: 0x0400524E RID: 21070
		And = 1,
		// Token: 0x0400524F RID: 21071
		Or,
		// Token: 0x04005250 RID: 21072
		Xor,
		// Token: 0x04005251 RID: 21073
		Exclude,
		// Token: 0x04005252 RID: 21074
		Complement,
		// Token: 0x04005253 RID: 21075
		Rect = 268435456,
		// Token: 0x04005254 RID: 21076
		Path,
		// Token: 0x04005255 RID: 21077
		Empty,
		// Token: 0x04005256 RID: 21078
		Infinite
	}
}
