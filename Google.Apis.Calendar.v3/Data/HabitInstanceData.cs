using System;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000024 RID: 36
	public class HabitInstanceData : IDirectResponseSchema
	{
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060001CD RID: 461 RVA: 0x00003278 File Offset: 0x00001478
		// (set) Token: 0x060001CE RID: 462 RVA: 0x00003280 File Offset: 0x00001480
		[JsonProperty("status")]
		public virtual string Status { get; set; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060001CF RID: 463 RVA: 0x00003289 File Offset: 0x00001489
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x00003291 File Offset: 0x00001491
		[JsonProperty("statusInferred")]
		public virtual bool? StatusInferred { get; set; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x0000329A File Offset: 0x0000149A
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x000032A2 File Offset: 0x000014A2
		[JsonProperty("type")]
		public virtual string Type { get; set; }

		/// <summary>The ETag of the item.</summary>
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x000032AB File Offset: 0x000014AB
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x000032B3 File Offset: 0x000014B3
		public virtual string ETag { get; set; }
	}
}
