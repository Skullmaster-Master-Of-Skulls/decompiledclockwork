using System;
using Microsoft.Owin.Infrastructure;
using Microsoft.Owin.Security.Infrastructure;

namespace Microsoft.Owin.Security.OAuth
{
	/// <summary>
	/// Options class provides information needed to control Authorization Server middleware behavior
	/// </summary>
	// Token: 0x0200000C RID: 12
	public class OAuthAuthorizationServerOptions : AuthenticationOptions
	{
		/// <summary>
		/// Creates an instance of authorization server options with default values.
		/// </summary>
		// Token: 0x06000053 RID: 83 RVA: 0x00005E35 File Offset: 0x00004035
		public OAuthAuthorizationServerOptions()
			: base("Bearer")
		{
			this.AuthorizationCodeExpireTimeSpan = TimeSpan.FromMinutes(5.0);
			this.AccessTokenExpireTimeSpan = TimeSpan.FromMinutes(20.0);
			this.SystemClock = new SystemClock();
		}

		/// <summary>
		/// The request path where client applications will redirect the user-agent in order to 
		/// obtain user consent to issue a token. Must begin with a leading slash, like "/Authorize".
		/// </summary>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00005E75 File Offset: 0x00004075
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00005E7D File Offset: 0x0000407D
		public PathString AuthorizeEndpointPath { get; set; }

		/// <summary>
		/// The request path client applications communicate with directly as part of the OAuth protocol. 
		/// Must begin with a leading slash, like "/Token". If the client is issued a client_secret, it must
		/// be provided to this endpoint.
		/// </summary>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00005E86 File Offset: 0x00004086
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00005E8E File Offset: 0x0000408E
		public PathString TokenEndpointPath { get; set; }

		/// <summary>
		/// The object provided by the application to process events raised by the Authorization Server middleware.
		/// The application may implement the interface fully, or it may create an instance of OAuthAuthorizationServerProvider
		/// and assign delegates only to the events it wants to process.
		/// </summary>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00005E97 File Offset: 0x00004097
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00005E9F File Offset: 0x0000409F
		public IOAuthAuthorizationServerProvider Provider { get; set; }

		/// <summary>
		/// The data format used to protect and unprotect the information contained in the authorization code. 
		/// If not provided by the application the default data protection provider depends on the host server. 
		/// The SystemWeb host on IIS will use ASP.NET machine key data protection, and HttpListener and other self-hosted
		/// servers will use DPAPI data protection.
		/// </summary>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00005EA8 File Offset: 0x000040A8
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00005EB0 File Offset: 0x000040B0
		public ISecureDataFormat<AuthenticationTicket> AuthorizationCodeFormat { get; set; }

		/// <summary>
		/// The data format used to protect the information contained in the access token. 
		/// If not provided by the application the default data protection provider depends on the host server. 
		/// The SystemWeb host on IIS will use ASP.NET machine key data protection, and HttpListener and other self-hosted
		/// servers will use DPAPI data protection. If a different access token
		/// provider or format is assigned, a compatible instance must be assigned to the OAuthBearerAuthenticationOptions.AccessTokenProvider 
		/// or OAuthBearerAuthenticationOptions.AccessTokenFormat property of the resource server.
		/// </summary>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00005EB9 File Offset: 0x000040B9
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00005EC1 File Offset: 0x000040C1
		public ISecureDataFormat<AuthenticationTicket> AccessTokenFormat { get; set; }

		/// <summary>
		/// The data format used to protect and unprotect the information contained in the refresh token. 
		/// If not provided by the application the default data protection provider depends on the host server. 
		/// The SystemWeb host on IIS will use ASP.NET machine key data protection, and HttpListener and other self-hosted
		/// servers will use DPAPI data protection.
		/// </summary>
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00005ECA File Offset: 0x000040CA
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00005ED2 File Offset: 0x000040D2
		public ISecureDataFormat<AuthenticationTicket> RefreshTokenFormat { get; set; }

		/// <summary>
		/// The period of time the authorization code remains valid after being issued. The default is five minutes.
		/// This time span must also take into account clock synchronization between servers in a web farm, so a very 
		/// brief value could result in unexpectedly expired tokens.
		/// </summary>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00005EDB File Offset: 0x000040DB
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00005EE3 File Offset: 0x000040E3
		public TimeSpan AuthorizationCodeExpireTimeSpan { get; set; }

		/// <summary>
		/// The period of time the access token remains valid after being issued. The default is twenty minutes.
		/// The client application is expected to refresh or acquire a new access token after the token has expired. 
		/// </summary>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00005EEC File Offset: 0x000040EC
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00005EF4 File Offset: 0x000040F4
		public TimeSpan AccessTokenExpireTimeSpan { get; set; }

		/// <summary>
		/// Produces a single-use authorization code to return to the client application. For the OAuth server to be secure the
		/// application MUST provide an instance for AuthorizationCodeProvider where the token produced by the OnCreate or OnCreateAsync event 
		/// is considered valid for only one call to OnReceive or OnReceiveAsync. 
		/// </summary>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00005EFD File Offset: 0x000040FD
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00005F05 File Offset: 0x00004105
		public IAuthenticationTokenProvider AuthorizationCodeProvider { get; set; }

		/// <summary>
		/// Produces a bearer token the client application will typically be providing to resource server as the authorization bearer 
		/// http request header. If not provided the token produced on the server's default data protection. If a different access token
		/// provider or format is assigned, a compatible instance must be assigned to the OAuthBearerAuthenticationOptions.AccessTokenProvider 
		/// or OAuthBearerAuthenticationOptions.AccessTokenFormat property of the resource server.
		/// </summary>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00005F0E File Offset: 0x0000410E
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00005F16 File Offset: 0x00004116
		public IAuthenticationTokenProvider AccessTokenProvider { get; set; }

		/// <summary>
		/// Produces a refresh token which may be used to produce a new access token when needed. If not provided the authorization server will
		/// not return refresh tokens from the /Token endpoint.
		/// </summary>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00005F1F File Offset: 0x0000411F
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00005F27 File Offset: 0x00004127
		public IAuthenticationTokenProvider RefreshTokenProvider { get; set; }

		/// <summary>
		/// Set to true if the web application is able to render error messages on the /Authorize endpoint. This is only needed for cases where
		/// the browser is not redirected back to the client application, for example, when the client_id or redirect_uri are incorrect. The 
		/// /Authorize endpoint should expect to see "oauth.Error", "oauth.ErrorDescription", "oauth.ErrorUri" properties added to the owin environment.
		/// </summary>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00005F30 File Offset: 0x00004130
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00005F38 File Offset: 0x00004138
		public bool ApplicationCanDisplayErrors { get; set; }

		/// <summary>
		/// Used to know what the current clock time is when calculating or validating token expiration. When not assigned default is based on
		/// DateTimeOffset.UtcNow. This is typically needed only for unit testing.
		/// </summary>
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00005F41 File Offset: 0x00004141
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00005F49 File Offset: 0x00004149
		public ISystemClock SystemClock { get; set; }

		/// <summary>
		/// True to allow authorize and token requests to arrive on http URI addresses, and to allow incoming 
		/// redirect_uri authorize request parameter to have http URI addresses.
		/// </summary>
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00005F52 File Offset: 0x00004152
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00005F5A File Offset: 0x0000415A
		public bool AllowInsecureHttp { get; set; }

		/// <summary>
		/// Endpoint responsible for Form Post Response Mode
		/// See also, http://openid.net/specs/oauth-v2-form-post-response-mode-1_0.html
		/// </summary>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00005F63 File Offset: 0x00004163
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00005F6B File Offset: 0x0000416B
		public PathString FormPostEndpoint { get; set; }
	}
}
