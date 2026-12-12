using System;
using System.Collections.Generic;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x0200001F RID: 31
	public class FreeBusyCalendar : IDirectResponseSchema
	{
		/// <summary>List of time ranges during which this calendar should be regarded as busy.</summary>
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000196 RID: 406 RVA: 0x000030A7 File Offset: 0x000012A7
		// (set) Token: 0x06000197 RID: 407 RVA: 0x000030AF File Offset: 0x000012AF
		[JsonProperty("busy")]
		public virtual IList<TimePeriod> Busy { get; set; }

		/// <summary>Optional error(s) (if computation for the calendar failed).</summary>
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000198 RID: 408 RVA: 0x000030B8 File Offset: 0x000012B8
		// (set) Token: 0x06000199 RID: 409 RVA: 0x000030C0 File Offset: 0x000012C0
		[JsonProperty("errors")]
		public virtual IList<Error> Errors { get; set; }

		/// <summary>The ETag of the item.</summary>
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600019A RID: 410 RVA: 0x000030C9 File Offset: 0x000012C9
		// (set) Token: 0x0600019B RID: 411 RVA: 0x000030D1 File Offset: 0x000012D1
		public virtual string ETag { get; set; }
	}
}
