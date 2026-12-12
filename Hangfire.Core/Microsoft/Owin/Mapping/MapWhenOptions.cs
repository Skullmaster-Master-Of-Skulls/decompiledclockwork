using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Mapping
{
	// Token: 0x0200014E RID: 334
	internal class MapWhenOptions
	{
		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x0001DB44 File Offset: 0x0001BD44
		// (set) Token: 0x06000913 RID: 2323 RVA: 0x0001DB4C File Offset: 0x0001BD4C
		public Func<IOwinContext, bool> Predicate { get; set; }

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x0001DB58 File Offset: 0x0001BD58
		// (set) Token: 0x06000915 RID: 2325 RVA: 0x0001DB60 File Offset: 0x0001BD60
		public Func<IOwinContext, Task<bool>> PredicateAsync { get; set; }

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x0001DB6C File Offset: 0x0001BD6C
		// (set) Token: 0x06000917 RID: 2327 RVA: 0x0001DB74 File Offset: 0x0001BD74
		public Func<IDictionary<string, object>, Task> Branch { get; set; }
	}
}
