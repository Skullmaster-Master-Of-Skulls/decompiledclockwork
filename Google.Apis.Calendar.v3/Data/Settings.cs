using System;
using System.Collections.Generic;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000028 RID: 40
	public class Settings : IDirectResponseSchema
	{
		/// <summary>Etag of the collection.</summary>
		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x000033BB File Offset: 0x000015BB
		// (set) Token: 0x060001F8 RID: 504 RVA: 0x000033C3 File Offset: 0x000015C3
		[JsonProperty("etag")]
		public virtual string ETag { get; set; }

		/// <summary>List of user settings.</summary>
		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x000033CC File Offset: 0x000015CC
		// (set) Token: 0x060001FA RID: 506 RVA: 0x000033D4 File Offset: 0x000015D4
		[JsonProperty("items")]
		public virtual IList<Setting> Items { get; set; }

		/// <summary>Type of the collection ("calendar#settings").</summary>
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060001FB RID: 507 RVA: 0x000033DD File Offset: 0x000015DD
		// (set) Token: 0x060001FC RID: 508 RVA: 0x000033E5 File Offset: 0x000015E5
		[JsonProperty("kind")]
		public virtual string Kind { get; set; }

		/// <summary>Token used to access the next page of this result. Omitted if no further results are available, in
		/// which case nextSyncToken is provided.</summary>
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060001FD RID: 509 RVA: 0x000033EE File Offset: 0x000015EE
		// (set) Token: 0x060001FE RID: 510 RVA: 0x000033F6 File Offset: 0x000015F6
		[JsonProperty("nextPageToken")]
		public virtual string NextPageToken { get; set; }

		/// <summary>Token used at a later point in time to retrieve only the entries that have changed since this
		/// result was returned. Omitted if further results are available, in which case nextPageToken is
		/// provided.</summary>
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060001FF RID: 511 RVA: 0x000033FF File Offset: 0x000015FF
		// (set) Token: 0x06000200 RID: 512 RVA: 0x00003407 File Offset: 0x00001607
		[JsonProperty("nextSyncToken")]
		public virtual string NextSyncToken { get; set; }
	}
}
