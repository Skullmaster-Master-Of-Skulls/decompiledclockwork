using System;
using System.Collections.Generic;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x0200000C RID: 12
	public class Acl : IDirectResponseSchema
	{
		/// <summary>ETag of the collection.</summary>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002633 File Offset: 0x00000833
		// (set) Token: 0x06000050 RID: 80 RVA: 0x0000263B File Offset: 0x0000083B
		[JsonProperty("etag")]
		public virtual string ETag { get; set; }

		/// <summary>List of rules on the access control list.</summary>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002644 File Offset: 0x00000844
		// (set) Token: 0x06000052 RID: 82 RVA: 0x0000264C File Offset: 0x0000084C
		[JsonProperty("items")]
		public virtual IList<AclRule> Items { get; set; }

		/// <summary>Type of the collection ("calendar#acl").</summary>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002655 File Offset: 0x00000855
		// (set) Token: 0x06000054 RID: 84 RVA: 0x0000265D File Offset: 0x0000085D
		[JsonProperty("kind")]
		public virtual string Kind { get; set; }

		/// <summary>Token used to access the next page of this result. Omitted if no further results are available, in
		/// which case nextSyncToken is provided.</summary>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00002666 File Offset: 0x00000866
		// (set) Token: 0x06000056 RID: 86 RVA: 0x0000266E File Offset: 0x0000086E
		[JsonProperty("nextPageToken")]
		public virtual string NextPageToken { get; set; }

		/// <summary>Token used at a later point in time to retrieve only the entries that have changed since this
		/// result was returned. Omitted if further results are available, in which case nextPageToken is
		/// provided.</summary>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002677 File Offset: 0x00000877
		// (set) Token: 0x06000058 RID: 88 RVA: 0x0000267F File Offset: 0x0000087F
		[JsonProperty("nextSyncToken")]
		public virtual string NextSyncToken { get; set; }
	}
}
