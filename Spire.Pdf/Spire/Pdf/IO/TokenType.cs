using System;

namespace Spire.Pdf.IO
{
	// Token: 0x02000E78 RID: 3704
	internal enum TokenType
	{
		// Token: 0x04005A52 RID: 23122
		Unknown,
		// Token: 0x04005A53 RID: 23123
		DictionaryStart,
		// Token: 0x04005A54 RID: 23124
		DictionaryEnd,
		// Token: 0x04005A55 RID: 23125
		StreamStart,
		// Token: 0x04005A56 RID: 23126
		StreamEnd,
		// Token: 0x04005A57 RID: 23127
		HexStringStart,
		// Token: 0x04005A58 RID: 23128
		HexStringEnd,
		// Token: 0x04005A59 RID: 23129
		String,
		// Token: 0x04005A5A RID: 23130
		UnicodeString,
		// Token: 0x04005A5B RID: 23131
		Number,
		// Token: 0x04005A5C RID: 23132
		Real,
		// Token: 0x04005A5D RID: 23133
		Name,
		// Token: 0x04005A5E RID: 23134
		ArrayStart,
		// Token: 0x04005A5F RID: 23135
		ArrayEnd,
		// Token: 0x04005A60 RID: 23136
		Reference,
		// Token: 0x04005A61 RID: 23137
		ObjectStart,
		// Token: 0x04005A62 RID: 23138
		ObjectEnd,
		// Token: 0x04005A63 RID: 23139
		Boolean,
		// Token: 0x04005A64 RID: 23140
		HexDigit,
		// Token: 0x04005A65 RID: 23141
		Eof,
		// Token: 0x04005A66 RID: 23142
		Trailer,
		// Token: 0x04005A67 RID: 23143
		StartXRef,
		// Token: 0x04005A68 RID: 23144
		XRef,
		// Token: 0x04005A69 RID: 23145
		Null,
		// Token: 0x04005A6A RID: 23146
		ObjectType,
		// Token: 0x04005A6B RID: 23147
		HexStringWeird,
		// Token: 0x04005A6C RID: 23148
		HexStringWeirdEscape,
		// Token: 0x04005A6D RID: 23149
		WhiteSpace
	}
}
