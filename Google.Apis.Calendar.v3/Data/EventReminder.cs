using System;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x0200001D RID: 29
	public class EventReminder : IDirectResponseSchema
	{
		/// <summary>The method used by this reminder. Possible values are: - "email" - Reminders are sent via email. -
		/// "sms" - Reminders are sent via SMS. These are only available for G Suite customers. Requests to set SMS
		/// reminders for other account types are ignored. - "popup" - Reminders are sent via a UI popup.</summary>
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00002F9E File Offset: 0x0000119E
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00002FA6 File Offset: 0x000011A6
		[JsonProperty("method")]
		public virtual string Method { get; set; }

		/// <summary>Number of minutes before the start of the event when the reminder should trigger. Valid values are
		/// between 0 and 40320 (4 weeks in minutes).</summary>
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00002FAF File Offset: 0x000011AF
		// (set) Token: 0x06000179 RID: 377 RVA: 0x00002FB7 File Offset: 0x000011B7
		[JsonProperty("minutes")]
		public virtual int? Minutes { get; set; }

		/// <summary>The ETag of the item.</summary>
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00002FC0 File Offset: 0x000011C0
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00002FC8 File Offset: 0x000011C8
		public virtual string ETag { get; set; }
	}
}
