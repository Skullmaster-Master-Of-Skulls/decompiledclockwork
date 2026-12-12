using System;
using Newtonsoft.Json;

namespace Google.Apis.Auth.OAuth2.Responses
{
	/// <summary>
	/// OAuth 2.0 model for a unsuccessful access token response as specified in 
	/// http://tools.ietf.org/html/rfc6749#section-5.2.
	/// </summary>
	// Token: 0x02000014 RID: 20
	public class TokenErrorResponse
	{
		/// <summary>
		/// Gets or sets error code (e.g. "invalid_request", "invalid_client", "invalid_grant", "unauthorized_client", 
		/// "unsupported_grant_type", "invalid_scope") as specified in http://tools.ietf.org/html/rfc6749#section-5.2.
		/// </summary>
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002975 File Offset: 0x00000B75
		// (set) Token: 0x0600005F RID: 95 RVA: 0x0000297D File Offset: 0x00000B7D
		[JsonProperty("error")]
		public string Error { get; set; }

		/// <summary>
		/// Gets or sets a human-readable text which provides additional information used to assist the client 
		/// developer in understanding the error occurred.
		/// </summary>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00002986 File Offset: 0x00000B86
		// (set) Token: 0x06000061 RID: 97 RVA: 0x0000298E File Offset: 0x00000B8E
		[JsonProperty("error_description")]
		public string ErrorDescription { get; set; }

		/// <summary>
		/// Gets or sets the URI identifying a human-readable web page with provides information about the error.
		/// </summary>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00002997 File Offset: 0x00000B97
		// (set) Token: 0x06000063 RID: 99 RVA: 0x0000299F File Offset: 0x00000B9F
		[JsonProperty("error_uri")]
		public string ErrorUri { get; set; }

		// Token: 0x06000064 RID: 100 RVA: 0x000029A8 File Offset: 0x00000BA8
		public override string ToString()
		{
			return string.Format("Error:\"{0}\", Description:\"{1}\", Uri:\"{2}\"", this.Error, this.ErrorDescription, this.ErrorUri);
		}

		/// <summary>Constructs a new empty token error response.</summary>
		// Token: 0x06000065 RID: 101 RVA: 0x00002050 File Offset: 0x00000250
		public TokenErrorResponse()
		{
		}

		/// <summary>Constructs a new token error response from the given authorization code response.</summary>
		// Token: 0x06000066 RID: 102 RVA: 0x000029C6 File Offset: 0x00000BC6
		public TokenErrorResponse(AuthorizationCodeResponseUrl authorizationCode)
		{
			this.Error = authorizationCode.Error;
			this.ErrorDescription = authorizationCode.ErrorDescription;
			this.ErrorUri = authorizationCode.ErrorUri;
		}
	}
}
