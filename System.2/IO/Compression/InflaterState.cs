using System;

namespace System.IO.Compression
{
	// Token: 0x02000432 RID: 1074
	internal enum InflaterState
	{
		// Token: 0x040021F8 RID: 8696
		ReadingHeader,
		// Token: 0x040021F9 RID: 8697
		ReadingBFinal = 2,
		// Token: 0x040021FA RID: 8698
		ReadingBType,
		// Token: 0x040021FB RID: 8699
		ReadingNumLitCodes,
		// Token: 0x040021FC RID: 8700
		ReadingNumDistCodes,
		// Token: 0x040021FD RID: 8701
		ReadingNumCodeLengthCodes,
		// Token: 0x040021FE RID: 8702
		ReadingCodeLengthCodes,
		// Token: 0x040021FF RID: 8703
		ReadingTreeCodesBefore,
		// Token: 0x04002200 RID: 8704
		ReadingTreeCodesAfter,
		// Token: 0x04002201 RID: 8705
		DecodeTop,
		// Token: 0x04002202 RID: 8706
		HaveInitialLength,
		// Token: 0x04002203 RID: 8707
		HaveFullLength,
		// Token: 0x04002204 RID: 8708
		HaveDistCode,
		// Token: 0x04002205 RID: 8709
		UncompressedAligning = 15,
		// Token: 0x04002206 RID: 8710
		UncompressedByte1,
		// Token: 0x04002207 RID: 8711
		UncompressedByte2,
		// Token: 0x04002208 RID: 8712
		UncompressedByte3,
		// Token: 0x04002209 RID: 8713
		UncompressedByte4,
		// Token: 0x0400220A RID: 8714
		DecodingUncompressed,
		// Token: 0x0400220B RID: 8715
		StartReadingFooter,
		// Token: 0x0400220C RID: 8716
		ReadingFooter,
		// Token: 0x0400220D RID: 8717
		VerifyingFooter,
		// Token: 0x0400220E RID: 8718
		Done
	}
}
