using System;
using System.Collections.Generic;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x0200000F RID: 15
	public class CalendarList : IDirectResponseSchema
	{
		/// <summary>ETag of the collection.</summary>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000074 RID: 116 RVA: 0x0000275C File Offset: 0x0000095C
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00002764 File Offset: 0x00000964
		[JsonProperty("etag")]
		public virtual string ETag { get; set; }

		/// <summary>Calendars that are present on the user's calendar list.</summary>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000076 RID: 118 RVA: 0x0000276D File Offset: 0x0000096D
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00002775 File Offset: 0x00000975
		[JsonProperty("items")]
		public virtual IList<CalendarListEntry> Items { get; set; }

		/// <summary>Type of the collection ("calendar#calendarList").</summary>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000078 RID: 120 RVA: 0x0000277E File Offset: 0x0000097E
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00002786 File Offset: 0x00000986
		[JsonProperty("kind")]
		public virtual string Kind { get; set; }

		/// <summary>Token used to access the next page of this result. Omitted if no further results are available, in
		/// which case nextSyncToken is provided.</summary>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600007A RID: 122 RVA: 0x0000278F File Offset: 0x0000098F
		// (set) Token: 0x0600007B RID: 123 RVA: 0x00002797 File Offset: 0x00000997
		[JsonProperty("nextPageToken")]
		public virtual string NextPageToken { get; set; }

		/// <summary>Token used at a later point in time to retrieve only the entries that have changed since this
		/// result was returned. Omitted if further results are available, in which case nextPageToken is
		/// provided.</summary>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600007C RID: 124 RVA: 0x000027A0 File Offset: 0x000009A0
		// (set) Token: 0x0600007D RID: 125 RVA: 0x000027A8 File Offset: 0x000009A8
		[JsonProperty("nextSyncToken")]
		public virtual string NextSyncToken { get; set; }
	}
}
