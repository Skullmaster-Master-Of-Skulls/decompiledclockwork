using System;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000026 RID: 38
	public class Link : IDirectResponseSchema
	{
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x00003311 File Offset: 0x00001511
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x00003319 File Offset: 0x00001519
		[JsonProperty("applinkingSource")]
		public virtual string ApplinkingSource { get; set; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x00003322 File Offset: 0x00001522
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000332A File Offset: 0x0000152A
		[JsonProperty("displayInfo")]
		public virtual DisplayInfo DisplayInfo { get; set; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x00003333 File Offset: 0x00001533
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x0000333B File Offset: 0x0000153B
		[JsonProperty("launchInfo")]
		public virtual LaunchInfo LaunchInfo { get; set; }

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x00003344 File Offset: 0x00001544
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x0000334C File Offset: 0x0000154C
		[JsonProperty("platform")]
		public virtual string Platform { get; set; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x00003355 File Offset: 0x00001555
		// (set) Token: 0x060001EA RID: 490 RVA: 0x0000335D File Offset: 0x0000155D
		[JsonProperty("url")]
		public virtual string Url { get; set; }

		/// <summary>The ETag of the item.</summary>
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00003366 File Offset: 0x00001566
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000336E File Offset: 0x0000156E
		public virtual string ETag { get; set; }
	}
}
