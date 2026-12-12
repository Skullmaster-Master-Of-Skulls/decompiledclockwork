using System;

namespace Spire.Compression.Zip
{
	// Token: 0x0200019B RID: 411
	internal enum CompressionMethod
	{
		// Token: 0x04000BFC RID: 3068
		Stored,
		// Token: 0x04000BFD RID: 3069
		Shrunk,
		// Token: 0x04000BFE RID: 3070
		ReducedFactor1,
		// Token: 0x04000BFF RID: 3071
		ReducedFactor2,
		// Token: 0x04000C00 RID: 3072
		ReducedFactor3,
		// Token: 0x04000C01 RID: 3073
		ReducedFactor4,
		// Token: 0x04000C02 RID: 3074
		Imploded,
		// Token: 0x04000C03 RID: 3075
		Tokenizing,
		// Token: 0x04000C04 RID: 3076
		Deflated,
		// Token: 0x04000C05 RID: 3077
		Defalte64,
		// Token: 0x04000C06 RID: 3078
		PRWARE,
		// Token: 0x04000C07 RID: 3079
		BZIP2 = 12,
		// Token: 0x04000C08 RID: 3080
		LZMA = 14,
		// Token: 0x04000C09 RID: 3081
		IBMTerse = 18,
		// Token: 0x04000C0A RID: 3082
		LZ77,
		// Token: 0x04000C0B RID: 3083
		PPMd = 98
	}
}
