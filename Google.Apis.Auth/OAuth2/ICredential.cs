using System;
using Google.Apis.Http;

namespace Google.Apis.Auth.OAuth2
{
	/// <summary>
	/// The main interface to represent credential in the client library.
	/// Service account, User account and Compute credential inherit from this interface
	/// to provide access token functionality. In addition this interface inherits from
	/// <see cref="T:Google.Apis.Http.IConfigurableHttpClientInitializer" /> to be able to hook to http requests.
	/// More details are available in the specific implementations.
	/// </summary>
	// Token: 0x02000006 RID: 6
	public interface ICredential : IConfigurableHttpClientInitializer, ITokenAccess
	{
	}
}
