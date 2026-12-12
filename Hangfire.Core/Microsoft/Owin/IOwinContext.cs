using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Owin.Security;

namespace Microsoft.Owin
{
	// Token: 0x02000144 RID: 324
	internal interface IOwinContext
	{
		// Token: 0x1700027C RID: 636
		// (get) Token: 0x060008A5 RID: 2213
		IOwinRequest Request { get; }

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x060008A6 RID: 2214
		IOwinResponse Response { get; }

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x060008A7 RID: 2215
		IAuthenticationManager Authentication { get; }

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x060008A8 RID: 2216
		IDictionary<string, object> Environment { get; }

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x060008A9 RID: 2217
		// (set) Token: 0x060008AA RID: 2218
		TextWriter TraceOutput { get; set; }

		// Token: 0x060008AB RID: 2219
		T Get<T>(string key);

		// Token: 0x060008AC RID: 2220
		IOwinContext Set<T>(string key, T value);
	}
}
