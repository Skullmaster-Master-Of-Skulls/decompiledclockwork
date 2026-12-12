using System;
using System.Collections.Generic;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000020 RID: 32
	public class FreeBusyGroup : IDirectResponseSchema
	{
		/// <summary>List of calendars' identifiers within a group.</summary>
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600019D RID: 413 RVA: 0x000030DA File Offset: 0x000012DA
		// (set) Token: 0x0600019E RID: 414 RVA: 0x000030E2 File Offset: 0x000012E2
		[JsonProperty("calendars")]
		public virtual IList<string> Calendars { get; set; }

		/// <summary>Optional error(s) (if computation for the group failed).</summary>
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600019F RID: 415 RVA: 0x000030EB File Offset: 0x000012EB
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x000030F3 File Offset: 0x000012F3
		[JsonProperty("errors")]
		public virtual IList<Error> Errors { get; set; }

		/// <summary>The ETag of the item.</summary>
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x000030FC File Offset: 0x000012FC
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x00003104 File Offset: 0x00001304
		public virtual string ETag { get; set; }
	}
}
