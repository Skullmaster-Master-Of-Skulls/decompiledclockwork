using System;
using System.Collections.Generic;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000015 RID: 21
	public class DeepLinkData : IDirectResponseSchema
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00002A74 File Offset: 0x00000C74
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x00002A7C File Offset: 0x00000C7C
		[JsonProperty("links")]
		public virtual IList<Link> Links { get; set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00002A85 File Offset: 0x00000C85
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00002A8D File Offset: 0x00000C8D
		[JsonProperty("url")]
		public virtual string Url { get; set; }

		/// <summary>The ETag of the item.</summary>
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00002A96 File Offset: 0x00000C96
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00002A9E File Offset: 0x00000C9E
		public virtual string ETag { get; set; }
	}
}
