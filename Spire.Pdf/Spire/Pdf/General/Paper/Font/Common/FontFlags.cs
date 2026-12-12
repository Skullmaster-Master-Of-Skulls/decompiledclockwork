using System;

namespace Spire.Pdf.General.Paper.Font.Common
{
	// Token: 0x02000F80 RID: 3968
	[Flags]
	internal enum FontFlags
	{
		// Token: 0x04006118 RID: 24856
		FixedPitch = 1,
		// Token: 0x04006119 RID: 24857
		Serif = 2,
		// Token: 0x0400611A RID: 24858
		Symbolic = 4,
		// Token: 0x0400611B RID: 24859
		Script = 8,
		// Token: 0x0400611C RID: 24860
		Nonsymbolic = 32,
		// Token: 0x0400611D RID: 24861
		Italic = 64,
		// Token: 0x0400611E RID: 24862
		AllCap = 65536,
		// Token: 0x0400611F RID: 24863
		SmallCap = 131072,
		// Token: 0x04006120 RID: 24864
		ForceBold = 262144,
		// Token: 0x04006121 RID: 24865
		NotDefined = -2147483648
	}
}
