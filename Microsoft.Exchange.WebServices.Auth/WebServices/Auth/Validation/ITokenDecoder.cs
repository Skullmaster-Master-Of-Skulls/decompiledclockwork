using System;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition for the ITokenDecoder Interface
	/// </summary>
	// Token: 0x02000007 RID: 7
	internal interface ITokenDecoder
	{
		/// <summary>
		/// Gets a string containing the original token in raw form.
		/// </summary>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000020 RID: 32
		string RawToken { get; }

		/// <summary>
		/// Gets the Unique Exchange UserId value listed in the token
		/// </summary>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000021 RID: 33
		string ExchangeUserId { get; }

		/// <summary>
		/// Gets the appctx.version of the token
		/// </summary>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000022 RID: 34
		string Version { get; }

		/// <summary>
		/// Get the thumbprint from the token's header
		/// </summary>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000023 RID: 35
		string Thumbprint { get; }

		/// <summary>
		/// Gets a valid Url for a public key for authenticating the signature in the token.
		/// </summary>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000024 RID: 36
		Uri AuthenticationKeyUrl { get; }
	}
}
