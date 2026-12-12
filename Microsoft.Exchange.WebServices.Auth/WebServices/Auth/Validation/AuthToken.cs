using System;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition for AuthToken
	/// </summary>
	// Token: 0x02000006 RID: 6
	public abstract class AuthToken
	{
		/// <summary>
		/// static method for parsing a token for validation
		/// </summary>
		/// <param name="token">token as string</param>
		/// <returns>a instance of the Base64EncodedTokenParser</returns>
		// Token: 0x0600001E RID: 30 RVA: 0x000027FC File Offset: 0x000009FC
		public static AuthToken Parse(string token)
		{
			Base64EncodedTokenDecoder base64EncodedTokenDecoder = new Base64EncodedTokenDecoder(token);
			return new AppIdentityToken(base64EncodedTokenDecoder, HttpMetaDocumentRetriever.Instance);
		}
	}
}
