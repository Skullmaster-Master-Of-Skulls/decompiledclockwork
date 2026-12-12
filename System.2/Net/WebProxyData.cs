using System;
using System.Collections;

namespace System.Net
{
	// Token: 0x02000188 RID: 392
	internal class WebProxyData
	{
		// Token: 0x04001269 RID: 4713
		internal bool bypassOnLocal;

		// Token: 0x0400126A RID: 4714
		internal bool automaticallyDetectSettings;

		// Token: 0x0400126B RID: 4715
		internal Uri proxyAddress;

		// Token: 0x0400126C RID: 4716
		internal Hashtable proxyHostAddresses;

		// Token: 0x0400126D RID: 4717
		internal Uri scriptLocation;

		// Token: 0x0400126E RID: 4718
		internal ArrayList bypassList;
	}
}
