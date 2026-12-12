using System;

namespace Spire.Pdf.General.Render.PdfElement
{
	// Token: 0x02000159 RID: 345
	internal enum TokenType
	{
		// Token: 0x04000A57 RID: 2647
		None,
		// Token: 0x04000A58 RID: 2648
		Comment,
		// Token: 0x04000A59 RID: 2649
		Integer,
		// Token: 0x04000A5A RID: 2650
		Real,
		// Token: 0x04000A5B RID: 2651
		String,
		// Token: 0x04000A5C RID: 2652
		HexString,
		// Token: 0x04000A5D RID: 2653
		UnicodeString,
		// Token: 0x04000A5E RID: 2654
		UnicodeHexString,
		// Token: 0x04000A5F RID: 2655
		Name,
		// Token: 0x04000A60 RID: 2656
		Operator,
		// Token: 0x04000A61 RID: 2657
		BeginArray,
		// Token: 0x04000A62 RID: 2658
		EndArray,
		// Token: 0x04000A63 RID: 2659
		Eof
	}
}
