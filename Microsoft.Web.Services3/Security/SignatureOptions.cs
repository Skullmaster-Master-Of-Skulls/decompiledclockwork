using System;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200017E RID: 382
	[Flags]
	public enum SignatureOptions
	{
		// Token: 0x0400075C RID: 1884
		IncludeNone = 0,
		// Token: 0x0400075D RID: 1885
		IncludeAction = 1,
		// Token: 0x0400075E RID: 1886
		IncludeFaultTo = 2,
		// Token: 0x0400075F RID: 1887
		IncludeFrom = 4,
		// Token: 0x04000760 RID: 1888
		IncludeMessageId = 8,
		// Token: 0x04000761 RID: 1889
		IncludeReferenceProperties = 16,
		// Token: 0x04000762 RID: 1890
		IncludeRelatesTo = 32,
		// Token: 0x04000763 RID: 1891
		IncludeReplyTo = 64,
		// Token: 0x04000764 RID: 1892
		IncludeTo = 128,
		// Token: 0x04000765 RID: 1893
		IncludeReferenceParameters = 256,
		// Token: 0x04000766 RID: 1894
		IncludeAddressing = 511,
		// Token: 0x04000767 RID: 1895
		IncludeTimestamp = 4096,
		// Token: 0x04000768 RID: 1896
		IncludeSoapBody = 65536,
		// Token: 0x04000769 RID: 1897
		IncludeSignatureConfirmation = 1048576
	}
}
