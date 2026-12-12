using System;
using System.Collections.Generic;
using Google.Apis.Requests;
using Google.Apis.Util;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x0200001E RID: 30
	public class Events : IDirectResponseSchema
	{
		/// <summary>The user's access role for this calendar. Read-only. Possible values are: - "none" - The user has
		/// no access. - "freeBusyReader" - The user has read access to free/busy information. - "reader" - The user has
		/// read access to the calendar. Private events will appear to users with reader access, but event details will
		/// be hidden. - "writer" - The user has read and write access to the calendar. Private events will appear to
		/// users with writer access, and event details will be visible. - "owner" - The user has ownership of the
		/// calendar. This role has all of the permissions of the writer role with the additional ability to see and
		/// manipulate ACLs.</summary>
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00002FD1 File Offset: 0x000011D1
		// (set) Token: 0x0600017E RID: 382 RVA: 0x00002FD9 File Offset: 0x000011D9
		[JsonProperty("accessRole")]
		public virtual string AccessRole { get; set; }

		/// <summary>The default reminders on the calendar for the authenticated user. These reminders apply to all
		/// events on this calendar that do not explicitly override them (i.e. do not have reminders.useDefault set to
		/// True).</summary>
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00002FE2 File Offset: 0x000011E2
		// (set) Token: 0x06000180 RID: 384 RVA: 0x00002FEA File Offset: 0x000011EA
		[JsonProperty("defaultReminders")]
		public virtual IList<EventReminder> DefaultReminders { get; set; }

		/// <summary>Description of the calendar. Read-only.</summary>
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000181 RID: 385 RVA: 0x00002FF3 File Offset: 0x000011F3
		// (set) Token: 0x06000182 RID: 386 RVA: 0x00002FFB File Offset: 0x000011FB
		[JsonProperty("description")]
		public virtual string Description { get; set; }

		/// <summary>ETag of the collection.</summary>
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00003004 File Offset: 0x00001204
		// (set) Token: 0x06000184 RID: 388 RVA: 0x0000300C File Offset: 0x0000120C
		[JsonProperty("etag")]
		public virtual string ETag { get; set; }

		/// <summary>List of events on the calendar.</summary>
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00003015 File Offset: 0x00001215
		// (set) Token: 0x06000186 RID: 390 RVA: 0x0000301D File Offset: 0x0000121D
		[JsonProperty("items")]
		public virtual IList<Event> Items { get; set; }

		/// <summary>Type of the collection ("calendar#events").</summary>
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00003026 File Offset: 0x00001226
		// (set) Token: 0x06000188 RID: 392 RVA: 0x0000302E File Offset: 0x0000122E
		[JsonProperty("kind")]
		public virtual string Kind { get; set; }

		/// <summary>Token used to access the next page of this result. Omitted if no further results are available, in
		/// which case nextSyncToken is provided.</summary>
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00003037 File Offset: 0x00001237
		// (set) Token: 0x0600018A RID: 394 RVA: 0x0000303F File Offset: 0x0000123F
		[JsonProperty("nextPageToken")]
		public virtual string NextPageToken { get; set; }

		/// <summary>Token used at a later point in time to retrieve only the entries that have changed since this
		/// result was returned. Omitted if further results are available, in which case nextPageToken is
		/// provided.</summary>
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00003048 File Offset: 0x00001248
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00003050 File Offset: 0x00001250
		[JsonProperty("nextSyncToken")]
		public virtual string NextSyncToken { get; set; }

		/// <summary>Title of the calendar. Read-only.</summary>
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00003059 File Offset: 0x00001259
		// (set) Token: 0x0600018E RID: 398 RVA: 0x00003061 File Offset: 0x00001261
		[JsonProperty("summary")]
		public virtual string Summary { get; set; }

		/// <summary>The time zone of the calendar. Read-only.</summary>
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600018F RID: 399 RVA: 0x0000306A File Offset: 0x0000126A
		// (set) Token: 0x06000190 RID: 400 RVA: 0x00003072 File Offset: 0x00001272
		[JsonProperty("timeZone")]
		public virtual string TimeZone { get; set; }

		/// <summary>Last modification time of the calendar (as a RFC3339 timestamp). Read-only.</summary>
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000191 RID: 401 RVA: 0x0000307B File Offset: 0x0000127B
		// (set) Token: 0x06000192 RID: 402 RVA: 0x00003083 File Offset: 0x00001283
		[JsonProperty("updated")]
		public virtual string UpdatedRaw { get; set; }

		/// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Calendar.v3.Data.Events.UpdatedRaw" />.</summary>
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000193 RID: 403 RVA: 0x0000308C File Offset: 0x0000128C
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00003099 File Offset: 0x00001299
		[JsonIgnore]
		public virtual DateTime? Updated
		{
			get
			{
				return Utilities.GetDateTimeFromString(this.UpdatedRaw);
			}
			set
			{
				this.UpdatedRaw = Utilities.GetStringFromDateTime(value);
			}
		}
	}
}
