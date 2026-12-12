using System;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x0200001C RID: 28
	public class EventHabitInstance : IDirectResponseSchema
	{
		/// <summary>Metadata specific to this instance.</summary>
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00002F6B File Offset: 0x0000116B
		// (set) Token: 0x06000170 RID: 368 RVA: 0x00002F73 File Offset: 0x00001173
		[JsonProperty("data")]
		public virtual HabitInstanceData Data { get; set; }

		/// <summary>Id of the habit this instance belongs to.</summary>
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00002F7C File Offset: 0x0000117C
		// (set) Token: 0x06000172 RID: 370 RVA: 0x00002F84 File Offset: 0x00001184
		[JsonProperty("parentId")]
		public virtual string ParentId { get; set; }

		/// <summary>The ETag of the item.</summary>
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000173 RID: 371 RVA: 0x00002F8D File Offset: 0x0000118D
		// (set) Token: 0x06000174 RID: 372 RVA: 0x00002F95 File Offset: 0x00001195
		public virtual string ETag { get; set; }
	}
}
