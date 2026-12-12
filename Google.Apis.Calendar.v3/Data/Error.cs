using System;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000017 RID: 23
	public class Error : IDirectResponseSchema
	{
		/// <summary>Domain, or broad category, of the error.</summary>
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00002B0D File Offset: 0x00000D0D
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00002B15 File Offset: 0x00000D15
		[JsonProperty("domain")]
		public virtual string Domain { get; set; }

		/// <summary>Specific reason for the error. Some of the possible values are: - "groupTooBig" - The group of
		/// users requested is too large for a single query. - "tooManyCalendarsRequested" - The number of calendars
		/// requested is too large for a single query. - "notFound" - The requested resource was not found. -
		/// "internalError" - The API service has encountered an internal error.  Additional error types may be added in
		/// the future, so clients should gracefully handle additional error statuses not included in this
		/// list.</summary>
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00002B1E File Offset: 0x00000D1E
		// (set) Token: 0x060000ED RID: 237 RVA: 0x00002B26 File Offset: 0x00000D26
		[JsonProperty("reason")]
		public virtual string Reason { get; set; }

		/// <summary>The ETag of the item.</summary>
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00002B2F File Offset: 0x00000D2F
		// (set) Token: 0x060000EF RID: 239 RVA: 0x00002B37 File Offset: 0x00000D37
		public virtual string ETag { get; set; }
	}
}
