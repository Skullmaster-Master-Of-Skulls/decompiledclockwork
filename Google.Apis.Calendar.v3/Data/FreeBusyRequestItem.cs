using System;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000022 RID: 34
	public class FreeBusyRequestItem : IDirectResponseSchema
	{
		/// <summary>The identifier of a calendar or a group.</summary>
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x000031BA File Offset: 0x000013BA
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x000031C2 File Offset: 0x000013C2
		[JsonProperty("id")]
		public virtual string Id { get; set; }

		/// <summary>The ETag of the item.</summary>
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x000031CB File Offset: 0x000013CB
		// (set) Token: 0x060001BA RID: 442 RVA: 0x000031D3 File Offset: 0x000013D3
		public virtual string ETag { get; set; }
	}
}
