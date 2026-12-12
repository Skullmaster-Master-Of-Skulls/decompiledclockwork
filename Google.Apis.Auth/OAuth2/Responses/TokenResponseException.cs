using System;

namespace Google.Apis.Auth.OAuth2.Responses
{
	/// <summary>
	/// Token response exception which is thrown in case of receiving a token error when an authorization code or an 
	/// access token is expected.
	/// </summary>
	// Token: 0x02000016 RID: 22
	public class TokenResponseException : Exception
	{
		/// <summary>The error information.</summary>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00002B41 File Offset: 0x00000D41
		// (set) Token: 0x0600007B RID: 123 RVA: 0x00002B49 File Offset: 0x00000D49
		public TokenErrorResponse Error { get; private set; }

		/// <summary>Constructs a new token response exception from the given error.</summary>
		// Token: 0x0600007C RID: 124 RVA: 0x00002B52 File Offset: 0x00000D52
		public TokenResponseException(TokenErrorResponse error)
			: base(error.ToString())
		{
			this.Error = error;
		}
	}
}
