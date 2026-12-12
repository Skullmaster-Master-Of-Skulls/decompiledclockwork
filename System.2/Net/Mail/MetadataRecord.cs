using System;
using System.Runtime.InteropServices;

namespace System.Net.Mail
{
	// Token: 0x02000260 RID: 608
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	internal struct MetadataRecord
	{
		// Token: 0x04001777 RID: 6007
		internal uint Identifier;

		// Token: 0x04001778 RID: 6008
		internal uint Attributes;

		// Token: 0x04001779 RID: 6009
		internal uint UserType;

		// Token: 0x0400177A RID: 6010
		internal uint DataType;

		// Token: 0x0400177B RID: 6011
		internal uint DataLen;

		// Token: 0x0400177C RID: 6012
		internal IntPtr DataBuf;

		// Token: 0x0400177D RID: 6013
		internal uint DataTag;
	}
}
