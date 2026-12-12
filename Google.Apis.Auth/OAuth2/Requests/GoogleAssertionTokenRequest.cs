using System;
using Google.Apis.Util;

namespace Google.Apis.Auth.OAuth2.Requests
{
	/// <summary>
	/// Service account assertion token request as specified in 
	/// https://developers.google.com/accounts/docs/OAuth2ServiceAccount#makingrequest.
	/// </summary>
	// Token: 0x02000020 RID: 32
	public class GoogleAssertionTokenRequest : TokenRequest
	{
		/// <summary>Gets or sets the JWT (including signature).</summary>
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00003346 File Offset: 0x00001546
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x0000334E File Offset: 0x0000154E
		[RequestParameter("assertion")]
		public string Assertion { get; set; }

		/// <summary>
		/// Constructs a new refresh code token request and sets grant_type to 
		/// <c>urn:ietf:params:oauth:grant-type:jwt-bearer</c>.
		/// </summary>
		// Token: 0x060000B9 RID: 185 RVA: 0x00003357 File Offset: 0x00001557
		public GoogleAssertionTokenRequest()
		{
			base.GrantType = "urn:ietf:params:oauth:grant-type:jwt-bearer";
		}
	}
}
