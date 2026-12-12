using System;

namespace Spire.Pdf.Exporting
{
	// Token: 0x02000004 RID: 4
	internal enum TokenType
	{
		// Token: 0x0400000B RID: 11
		None,
		// Token: 0x0400000C RID: 12
		Comment,
		// Token: 0x0400000D RID: 13
		Integer,
		// Token: 0x0400000E RID: 14
		Real,
		// Token: 0x0400000F RID: 15
		String,
		// Token: 0x04000010 RID: 16
		HexString,
		// Token: 0x04000011 RID: 17
		UnicodeString,
		// Token: 0x04000012 RID: 18
		UnicodeHexString,
		// Token: 0x04000013 RID: 19
		Name,
		// Token: 0x04000014 RID: 20
		Operator,
		// Token: 0x04000015 RID: 21
		BeginArray,
		// Token: 0x04000016 RID: 22
		EndArray,
		// Token: 0x04000017 RID: 23
		Eof
	}
}
