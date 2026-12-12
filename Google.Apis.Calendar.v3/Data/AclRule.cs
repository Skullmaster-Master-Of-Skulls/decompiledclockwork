using System;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x0200000D RID: 13
	public class AclRule : IDirectResponseSchema
	{
		/// <summary>ETag of the resource.</summary>
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002690 File Offset: 0x00000890
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00002698 File Offset: 0x00000898
		[JsonProperty("etag")]
		public virtual string ETag { get; set; }

		/// <summary>Identifier of the ACL rule.</summary>
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600005C RID: 92 RVA: 0x000026A1 File Offset: 0x000008A1
		// (set) Token: 0x0600005D RID: 93 RVA: 0x000026A9 File Offset: 0x000008A9
		[JsonProperty("id")]
		public virtual string Id { get; set; }

		/// <summary>Type of the resource ("calendar#aclRule").</summary>
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600005E RID: 94 RVA: 0x000026B2 File Offset: 0x000008B2
		// (set) Token: 0x0600005F RID: 95 RVA: 0x000026BA File Offset: 0x000008BA
		[JsonProperty("kind")]
		public virtual string Kind { get; set; }

		/// <summary>The role assigned to the scope. Possible values are: - "none" - Provides no access. -
		/// "freeBusyReader" - Provides read access to free/busy information. - "reader" - Provides read access to the
		/// calendar. Private events will appear to users with reader access, but event details will be hidden. -
		/// "writer" - Provides read and write access to the calendar. Private events will appear to users with writer
		/// access, and event details will be visible. - "owner" - Provides ownership of the calendar. This role has all
		/// of the permissions of the writer role with the additional ability to see and manipulate ACLs.</summary>
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000026C3 File Offset: 0x000008C3
		// (set) Token: 0x06000061 RID: 97 RVA: 0x000026CB File Offset: 0x000008CB
		[JsonProperty("role")]
		public virtual string Role { get; set; }

		/// <summary>The scope of the rule.</summary>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000026D4 File Offset: 0x000008D4
		// (set) Token: 0x06000063 RID: 99 RVA: 0x000026DC File Offset: 0x000008DC
		[JsonProperty("scope")]
		public virtual AclRule.ScopeData Scope { get; set; }

		/// <summary>The scope of the rule.</summary>
		// Token: 0x02000051 RID: 81
		public class ScopeData
		{
			/// <summary>The type of the scope. Possible values are: - "default" - The public scope. This is the default
			/// value. - "user" - Limits the scope to a single user. - "group" - Limits the scope to a group. - "domain"
			/// - Limits the scope to a domain.  Note: The permissions granted to the "default", or public, scope apply
			/// to any user, authenticated or not.</summary>
			// Token: 0x170001EA RID: 490
			// (get) Token: 0x06000405 RID: 1029 RVA: 0x00006747 File Offset: 0x00004947
			// (set) Token: 0x06000406 RID: 1030 RVA: 0x0000674F File Offset: 0x0000494F
			[JsonProperty("type")]
			public virtual string Type { get; set; }

			/// <summary>The email address of a user or group, or the name of a domain, depending on the scope type.
			/// Omitted for type "default".</summary>
			// Token: 0x170001EB RID: 491
			// (get) Token: 0x06000407 RID: 1031 RVA: 0x00006758 File Offset: 0x00004958
			// (set) Token: 0x06000408 RID: 1032 RVA: 0x00006760 File Offset: 0x00004960
			[JsonProperty("value")]
			public virtual string Value { get; set; }
		}
	}
}
