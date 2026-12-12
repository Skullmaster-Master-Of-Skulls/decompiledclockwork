using System;

namespace System.Net
{
	// Token: 0x020001A1 RID: 417
	internal struct TunnelStateObject
	{
		// Token: 0x06000FEA RID: 4074 RVA: 0x0005368B File Offset: 0x0005188B
		internal TunnelStateObject(HttpWebRequest r, Connection c)
		{
			this.Connection = c;
			this.OriginalRequest = r;
		}

		// Token: 0x0400131B RID: 4891
		internal Connection Connection;

		// Token: 0x0400131C RID: 4892
		internal HttpWebRequest OriginalRequest;
	}
}
