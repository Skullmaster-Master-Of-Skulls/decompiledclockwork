using System;
using Newtonsoft.Json;

namespace Google.Apis.Auth.OAuth2
{
	/// <summary>Client credential details for installed and web applications.</summary>
	// Token: 0x0200000D RID: 13
	public sealed class ClientSecrets
	{
		/// <summary>Gets or sets the client identifier.</summary>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000038 RID: 56 RVA: 0x0000272E File Offset: 0x0000092E
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002736 File Offset: 0x00000936
		[JsonProperty("client_id")]
		public string ClientId { get; set; }

		/// <summary>Gets or sets the client Secret.</summary>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600003A RID: 58 RVA: 0x0000273F File Offset: 0x0000093F
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00002747 File Offset: 0x00000947
		[JsonProperty("client_secret")]
		public string ClientSecret { get; set; }
	}
}
