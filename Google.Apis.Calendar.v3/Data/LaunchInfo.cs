using System;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000025 RID: 37
	public class LaunchInfo : IDirectResponseSchema
	{
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x000032BC File Offset: 0x000014BC
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x000032C4 File Offset: 0x000014C4
		[JsonProperty("appId")]
		public virtual string AppId { get; set; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x000032CD File Offset: 0x000014CD
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x000032D5 File Offset: 0x000014D5
		[JsonProperty("installUrl")]
		public virtual string InstallUrl { get; set; }

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060001DA RID: 474 RVA: 0x000032DE File Offset: 0x000014DE
		// (set) Token: 0x060001DB RID: 475 RVA: 0x000032E6 File Offset: 0x000014E6
		[JsonProperty("intentAction")]
		public virtual string IntentAction { get; set; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060001DC RID: 476 RVA: 0x000032EF File Offset: 0x000014EF
		// (set) Token: 0x060001DD RID: 477 RVA: 0x000032F7 File Offset: 0x000014F7
		[JsonProperty("uri")]
		public virtual string Uri { get; set; }

		/// <summary>The ETag of the item.</summary>
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060001DE RID: 478 RVA: 0x00003300 File Offset: 0x00001500
		// (set) Token: 0x060001DF RID: 479 RVA: 0x00003308 File Offset: 0x00001508
		public virtual string ETag { get; set; }
	}
}
