using System;
using Newtonsoft.Json;

namespace Google.Apis.Auth.OAuth2
{
	/// <summary>
	/// Holder for credential parameters read from JSON credential file.
	/// Fields are union of parameters for all supported credential types.
	/// </summary>
	// Token: 0x02000008 RID: 8
	public class JsonCredentialParameters
	{
		/// <summary>Type of the credential.</summary>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002125 File Offset: 0x00000325
		// (set) Token: 0x0600000C RID: 12 RVA: 0x0000212D File Offset: 0x0000032D
		[JsonProperty("type")]
		public string Type { get; set; }

		/// <summary>
		/// Client Id associated with UserCredential created by
		/// <a href="https://cloud.google.com/sdk/gcloud/reference/auth/login">GCloud Auth Login</a>.
		/// </summary>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002136 File Offset: 0x00000336
		// (set) Token: 0x0600000E RID: 14 RVA: 0x0000213E File Offset: 0x0000033E
		[JsonProperty("client_id")]
		public string ClientId { get; set; }

		/// <summary>
		/// Client Secret associated with UserCredential created by
		/// <a href="https://cloud.google.com/sdk/gcloud/reference/auth/login">GCloud Auth Login</a>.
		/// </summary>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002147 File Offset: 0x00000347
		// (set) Token: 0x06000010 RID: 16 RVA: 0x0000214F File Offset: 0x0000034F
		[JsonProperty("client_secret")]
		public string ClientSecret { get; set; }

		/// <summary>
		/// Client Email associated with ServiceAccountCredential obtained from
		/// <a href="https://console.developers.google.com">Google Developers Console</a>
		/// </summary>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002158 File Offset: 0x00000358
		// (set) Token: 0x06000012 RID: 18 RVA: 0x00002160 File Offset: 0x00000360
		[JsonProperty("client_email")]
		public string ClientEmail { get; set; }

		/// <summary>
		/// Private Key associated with ServiceAccountCredential obtained from
		/// <a href="https://console.developers.google.com">Google Developers Console</a>.
		/// </summary>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002169 File Offset: 0x00000369
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00002171 File Offset: 0x00000371
		[JsonProperty("private_key")]
		public string PrivateKey { get; set; }

		/// <summary>
		/// Refresh Token associated with UserCredential created by
		/// <a href="https://cloud.google.com/sdk/gcloud/reference/auth/login">GCloud Auth Login</a>.
		/// </summary>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000015 RID: 21 RVA: 0x0000217A File Offset: 0x0000037A
		// (set) Token: 0x06000016 RID: 22 RVA: 0x00002182 File Offset: 0x00000382
		[JsonProperty("refresh_token")]
		public string RefreshToken { get; set; }

		/// <summary>
		/// UserCredential is created by the GCloud SDK tool when the user runs
		/// <a href="https://cloud.google.com/sdk/gcloud/reference/auth/login">GCloud Auth Login</a>.
		/// </summary>
		// Token: 0x04000007 RID: 7
		public const string AuthorizedUserCredentialType = "authorized_user";

		/// <summary>
		/// ServiceAccountCredential is downloaded by the user from
		/// <a href="https://console.developers.google.com">Google Developers Console</a>.
		/// </summary>
		// Token: 0x04000008 RID: 8
		public const string ServiceAccountCredentialType = "service_account";
	}
}
