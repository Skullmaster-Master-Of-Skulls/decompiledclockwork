using System;
using Google.Apis.Util;

namespace Google.Apis.Auth.OAuth2.Requests
{
	/// <summary>
	/// OAuth 2.0 request for an access token as specified in http://tools.ietf.org/html/rfc6749#section-4.
	/// </summary>
	// Token: 0x02000024 RID: 36
	public class TokenRequest
	{
		/// <summary>
		/// Gets or sets space-separated list of scopes as specified in http://tools.ietf.org/html/rfc6749#section-3.3.
		/// </summary>
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00003463 File Offset: 0x00001663
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x0000346B File Offset: 0x0000166B
		[RequestParameter("scope")]
		public string Scope { get; set; }

		/// <summary>
		/// Gets or sets the Grant type. Sets <c>authorization_code</c> or <c>password</c> or <c>client_credentials</c> 
		/// or <c>refresh_token</c> or absolute URI of the extension grant type.
		/// </summary>
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00003474 File Offset: 0x00001674
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x0000347C File Offset: 0x0000167C
		[RequestParameter("grant_type")]
		public string GrantType { get; set; }

		/// <summary>Gets or sets the client Identifier.</summary>
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00003485 File Offset: 0x00001685
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x0000348D File Offset: 0x0000168D
		[RequestParameter("client_id")]
		public string ClientId { get; set; }

		/// <summary>Gets or sets the client Secret.</summary>
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00003496 File Offset: 0x00001696
		// (set) Token: 0x060000DB RID: 219 RVA: 0x0000349E File Offset: 0x0000169E
		[RequestParameter("client_secret")]
		public string ClientSecret { get; set; }
	}
}
