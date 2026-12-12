using System;

namespace System.Web.Routing
{
	// Token: 0x0200013D RID: 317
	internal class BoundUrl
	{
		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x060012F1 RID: 4849 RVA: 0x000367E1 File Offset: 0x000349E1
		// (set) Token: 0x060012F2 RID: 4850 RVA: 0x000367E9 File Offset: 0x000349E9
		public string Url { get; set; }

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x060012F3 RID: 4851 RVA: 0x000367F2 File Offset: 0x000349F2
		// (set) Token: 0x060012F4 RID: 4852 RVA: 0x000367FA File Offset: 0x000349FA
		public RouteValueDictionary Values { get; set; }
	}
}
