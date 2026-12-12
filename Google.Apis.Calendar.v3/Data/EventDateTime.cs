using System;
using Google.Apis.Requests;
using Google.Apis.Util;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x0200001B RID: 27
	public class EventDateTime : IDirectResponseSchema
	{
		/// <summary>The date, in the format "yyyy-mm-dd", if this is an all-day event.</summary>
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000164 RID: 356 RVA: 0x00002F0C File Offset: 0x0000110C
		// (set) Token: 0x06000165 RID: 357 RVA: 0x00002F14 File Offset: 0x00001114
		[JsonProperty("date")]
		public virtual string Date { get; set; }

		/// <summary>The time, as a combined date-time value (formatted according to RFC3339). A time zone offset is
		/// required unless a time zone is explicitly specified in timeZone.</summary>
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00002F1D File Offset: 0x0000111D
		// (set) Token: 0x06000167 RID: 359 RVA: 0x00002F25 File Offset: 0x00001125
		[JsonProperty("dateTime")]
		public virtual string DateTimeRaw { get; set; }

		/// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Calendar.v3.Data.EventDateTime.DateTimeRaw" />.</summary>
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00002F2E File Offset: 0x0000112E
		// (set) Token: 0x06000169 RID: 361 RVA: 0x00002F3B File Offset: 0x0000113B
		[JsonIgnore]
		public virtual DateTime? DateTime
		{
			get
			{
				return Utilities.GetDateTimeFromString(this.DateTimeRaw);
			}
			set
			{
				this.DateTimeRaw = Utilities.GetStringFromDateTime(value);
			}
		}

		/// <summary>The time zone in which the time is specified. (Formatted as an IANA Time Zone Database name, e.g.
		/// "Europe/Zurich".) For recurring events this field is required and specifies the time zone in which the
		/// recurrence is expanded. For single events this field is optional and indicates a custom time zone for the
		/// event start/end.</summary>
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00002F49 File Offset: 0x00001149
		// (set) Token: 0x0600016B RID: 363 RVA: 0x00002F51 File Offset: 0x00001151
		[JsonProperty("timeZone")]
		public virtual string TimeZone { get; set; }

		/// <summary>The ETag of the item.</summary>
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00002F5A File Offset: 0x0000115A
		// (set) Token: 0x0600016D RID: 365 RVA: 0x00002F62 File Offset: 0x00001162
		public virtual string ETag { get; set; }
	}
}
