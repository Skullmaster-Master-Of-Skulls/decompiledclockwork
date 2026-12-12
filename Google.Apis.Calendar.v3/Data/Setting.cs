using System;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000027 RID: 39
	public class Setting : IDirectResponseSchema
	{
		/// <summary>ETag of the resource.</summary>
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060001EE RID: 494 RVA: 0x00003377 File Offset: 0x00001577
		// (set) Token: 0x060001EF RID: 495 RVA: 0x0000337F File Offset: 0x0000157F
		[JsonProperty("etag")]
		public virtual string ETag { get; set; }

		/// <summary>The id of the user setting.</summary>
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x00003388 File Offset: 0x00001588
		// (set) Token: 0x060001F1 RID: 497 RVA: 0x00003390 File Offset: 0x00001590
		[JsonProperty("id")]
		public virtual string Id { get; set; }

		/// <summary>Type of the resource ("calendar#setting").</summary>
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x00003399 File Offset: 0x00001599
		// (set) Token: 0x060001F3 RID: 499 RVA: 0x000033A1 File Offset: 0x000015A1
		[JsonProperty("kind")]
		public virtual string Kind { get; set; }

		/// <summary>Value of the user setting. The format of the value depends on the ID of the setting. It must always
		/// be a UTF-8 string of length up to 1024 characters.</summary>
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x000033AA File Offset: 0x000015AA
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x000033B2 File Offset: 0x000015B2
		[JsonProperty("value")]
		public virtual string Value { get; set; }
	}
}
