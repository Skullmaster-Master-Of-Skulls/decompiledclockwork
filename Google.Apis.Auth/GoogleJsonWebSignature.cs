using System;
using Newtonsoft.Json;

namespace Google.Apis.Auth
{
	/// <summary>
	/// Google JSON Web Signature as specified in https://developers.google.com/accounts/docs/OAuth2ServiceAccount.
	/// </summary>
	// Token: 0x02000004 RID: 4
	public class GoogleJsonWebSignature
	{
		/// <summary>
		/// The header as specified in https://developers.google.com/accounts/docs/OAuth2ServiceAccount#formingheader.
		/// </summary>
		// Token: 0x02000029 RID: 41
		public class Header : JsonWebSignature.Header
		{
		}

		/// <summary>
		/// The payload as specified in 
		/// https://developers.google.com/accounts/docs/OAuth2ServiceAccount#formingclaimset.
		/// </summary>
		// Token: 0x0200002A RID: 42
		public class Payload : JsonWebSignature.Payload
		{
			/// <summary>
			/// a space-delimited list of the permissions the application requests or <c>null</c>.
			/// </summary>
			// Token: 0x17000063 RID: 99
			// (get) Token: 0x06000107 RID: 263 RVA: 0x0000362F File Offset: 0x0000182F
			// (set) Token: 0x06000108 RID: 264 RVA: 0x00003637 File Offset: 0x00001837
			[JsonProperty("scope")]
			public string Scope { get; set; }

			/// <summary>
			/// The email address of the user for which the application is requesting delegated access.
			/// </summary>
			// Token: 0x17000064 RID: 100
			// (get) Token: 0x06000109 RID: 265 RVA: 0x00003640 File Offset: 0x00001840
			// (set) Token: 0x0600010A RID: 266 RVA: 0x00003648 File Offset: 0x00001848
			[JsonProperty("prn")]
			public string Prn { get; set; }
		}
	}
}
