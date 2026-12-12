using System;

namespace System.Net
{
	// Token: 0x020001B4 RID: 436
	internal class HeaderInfo
	{
		// Token: 0x06001129 RID: 4393 RVA: 0x0005D616 File Offset: 0x0005B816
		internal HeaderInfo(string name, bool requestRestricted, bool responseRestricted, bool multi, HeaderParser p)
		{
			this.HeaderName = name;
			this.IsRequestRestricted = requestRestricted;
			this.IsResponseRestricted = responseRestricted;
			this.Parser = p;
			this.AllowMultiValues = multi;
		}

		// Token: 0x040013FB RID: 5115
		internal readonly bool IsRequestRestricted;

		// Token: 0x040013FC RID: 5116
		internal readonly bool IsResponseRestricted;

		// Token: 0x040013FD RID: 5117
		internal readonly HeaderParser Parser;

		// Token: 0x040013FE RID: 5118
		internal readonly string HeaderName;

		// Token: 0x040013FF RID: 5119
		internal readonly bool AllowMultiValues;
	}
}
