using System;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000011 RID: 17
	public class CalendarNotification : IDirectResponseSchema
	{
		/// <summary>The method used to deliver the notification. Possible values are: - "email" - Reminders are sent
		/// via email. - "sms" - Reminders are sent via SMS. This value is read-only and is ignored on inserts and
		/// updates. SMS reminders are only available for G Suite customers.</summary>
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x000028E3 File Offset: 0x00000AE3
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x000028EB File Offset: 0x00000AEB
		[JsonProperty("method")]
		public virtual string Method { get; set; }

		/// <summary>The type of notification. Possible values are: - "eventCreation" - Notification sent when a new
		/// event is put on the calendar. - "eventChange" - Notification sent when an event is changed. -
		/// "eventCancellation" - Notification sent when an event is cancelled. - "eventResponse" - Notification sent
		/// when an event is changed. - "agenda" - An agenda with the events of the day (sent out in the
		/// morning).</summary>
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x000028F4 File Offset: 0x00000AF4
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x000028FC File Offset: 0x00000AFC
		[JsonProperty("type")]
		public virtual string Type { get; set; }

		/// <summary>The ETag of the item.</summary>
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00002905 File Offset: 0x00000B05
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x0000290D File Offset: 0x00000B0D
		public virtual string ETag { get; set; }
	}
}
