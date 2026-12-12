using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Mapping
{
	/// <summary>
	/// Options for the MapWhen middleware
	/// </summary>
	// Token: 0x02000018 RID: 24
	public class MapWhenOptions
	{
		/// <summary>
		/// The user callback that determines if the branch should be taken
		/// </summary>
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x000039C2 File Offset: 0x00001BC2
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x000039CA File Offset: 0x00001BCA
		public Func<IOwinContext, bool> Predicate { get; set; }

		/// <summary>
		/// The async user callback that determines if the branch should be taken
		/// </summary>
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x000039D3 File Offset: 0x00001BD3
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x000039DB File Offset: 0x00001BDB
		public Func<IOwinContext, Task<bool>> PredicateAsync { get; set; }

		/// <summary>
		/// The branch taken for a positive match
		/// </summary>
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000CA RID: 202 RVA: 0x000039E4 File Offset: 0x00001BE4
		// (set) Token: 0x060000CB RID: 203 RVA: 0x000039EC File Offset: 0x00001BEC
		public Func<IDictionary<string, object>, Task> Branch { get; set; }
	}
}
