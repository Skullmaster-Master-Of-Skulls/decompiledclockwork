using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Mapping
{
	// Token: 0x0200014B RID: 331
	internal class MapOptions
	{
		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000909 RID: 2313 RVA: 0x0001D960 File Offset: 0x0001BB60
		// (set) Token: 0x0600090A RID: 2314 RVA: 0x0001D968 File Offset: 0x0001BB68
		public PathString PathMatch { get; set; }

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x0001D974 File Offset: 0x0001BB74
		// (set) Token: 0x0600090C RID: 2316 RVA: 0x0001D97C File Offset: 0x0001BB7C
		public Func<IDictionary<string, object>, Task> Branch { get; set; }
	}
}
