using System;
using System.Threading.Tasks;

namespace Microsoft.Owin.Security.OAuth
{
	/// <summary>
	/// Default implementation of IOAuthAuthorizationServerProvider used by Authorization
	/// Server to communicate with the web application while processing requests. OAuthAuthorizationServerProvider provides some default behavior, 
	/// may be used as a virtual base class, and offers delegate properties which may be used to 
	/// handle individual calls without declaring a new class type.
	/// </summary>
	// Token: 0x02000023 RID: 35
	public class OAuthAuthorizationServerProvider : IOAuthAuthorizationServerProvider
	{
		/// <summary>
		/// Creates new instance of default provider behavior
		/// </summary>
		// Token: 0x060000D0 RID: 208 RVA: 0x00006CDC File Offset: 0x00004EDC
		public OAuthAuthorizationServerProvider()
		{
			this.OnMatchEndpoint = (OAuthMatchEndpointContext context) => Task.FromResult<object>(null);
			this.OnValidateClientRedirectUri = (OAuthValidateClientRedirectUriContext context) => Task.FromResult<object>(null);
			this.OnValidateClientAuthentication = (OAuthValidateClientAuthenticationContext context) => Task.FromResult<object>(null);
			this.OnValidateAuthorizeRequest = DefaultBehavior.ValidateAuthorizeRequest;
			this.OnValidateTokenRequest = DefaultBehavior.ValidateTokenRequest;
			this.OnGrantAuthorizationCode = DefaultBehavior.GrantAuthorizationCode;
			this.OnGrantResourceOwnerCredentials = (OAuthGrantResourceOwnerCredentialsContext context) => Task.FromResult<object>(null);
			this.OnGrantRefreshToken = DefaultBehavior.GrantRefreshToken;
			this.OnGrantClientCredentials = (OAuthGrantClientCredentialsContext context) => Task.FromResult<object>(null);
			this.OnGrantCustomExtension = (OAuthGrantCustomExtensionContext context) => Task.FromResult<object>(null);
			this.OnAuthorizeEndpoint = (OAuthAuthorizeEndpointContext context) => Task.FromResult<object>(null);
			this.OnTokenEndpoint = (OAuthTokenEndpointContext context) => Task.FromResult<object>(null);
			this.OnAuthorizationEndpointResponse = (OAuthAuthorizationEndpointResponseContext context) => Task.FromResult<object>(null);
			this.OnTokenEndpointResponse = (OAuthTokenEndpointResponseContext context) => Task.FromResult<object>(null);
		}

		/// <summary>
		/// Called to determine if an incoming request is treated as an Authorize or Token
		/// endpoint. If Options.AuthorizeEndpointPath or Options.TokenEndpointPath
		/// are assigned values, then handling this event is optional and context.IsAuthorizeEndpoint and context.IsTokenEndpoint
		/// will already be true if the request path matches.
		/// </summary>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00006E79 File Offset: 0x00005079
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00006E81 File Offset: 0x00005081
		public Func<OAuthMatchEndpointContext, Task> OnMatchEndpoint { get; set; }

		/// <summary>
		/// Called to validate that the context.ClientId is a registered "client_id", and that the context.RedirectUri a "redirect_uri" 
		/// registered for that client. This only occurs when processing the Authorize endpoint. The application MUST implement this
		/// call, and it MUST validate both of those factors before calling context.Validated. If the context.Validated method is called
		/// with a given redirectUri parameter, then IsValidated will only become true if the incoming redirect URI matches the given redirect URI. 
		/// If context.Validated is not called the request will not proceed further. 
		/// </summary>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00006E8A File Offset: 0x0000508A
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00006E92 File Offset: 0x00005092
		public Func<OAuthValidateClientRedirectUriContext, Task> OnValidateClientRedirectUri { get; set; }

		/// <summary>
		/// Called to validate that the origin of the request is a registered "client_id", and that the correct credentials for that client are
		/// present on the request. If the web application accepts Basic authentication credentials, 
		/// context.TryGetBasicCredentials(out clientId, out clientSecret) may be called to acquire those values if present in the request header. If the web 
		/// application accepts "client_id" and "client_secret" as form encoded POST parameters, 
		/// context.TryGetFormCredentials(out clientId, out clientSecret) may be called to acquire those values if present in the request body.
		/// If context.Validated is not called the request will not proceed further. 
		/// </summary>
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00006E9B File Offset: 0x0000509B
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00006EA3 File Offset: 0x000050A3
		public Func<OAuthValidateClientAuthenticationContext, Task> OnValidateClientAuthentication { get; set; }

		/// <summary>
		/// Called for each request to the Authorize endpoint to determine if the request is valid and should continue. 
		/// The default behavior when using the OAuthAuthorizationServerProvider is to assume well-formed requests, with 
		/// validated client redirect URI, should continue processing. An application may add any additional constraints.
		/// </summary>
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00006EAC File Offset: 0x000050AC
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x00006EB4 File Offset: 0x000050B4
		public Func<OAuthValidateAuthorizeRequestContext, Task> OnValidateAuthorizeRequest { get; set; }

		/// <summary>
		/// Called for each request to the Token endpoint to determine if the request is valid and should continue. 
		/// The default behavior when using the OAuthAuthorizationServerProvider is to assume well-formed requests, with 
		/// validated client credentials, should continue processing. An application may add any additional constraints.
		/// </summary>
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00006EBD File Offset: 0x000050BD
		// (set) Token: 0x060000DA RID: 218 RVA: 0x00006EC5 File Offset: 0x000050C5
		public Func<OAuthValidateTokenRequestContext, Task> OnValidateTokenRequest { get; set; }

		/// <summary>
		/// Called when a request to the Token endpoint arrives with a "grant_type" of "authorization_code". This occurs after the Authorize
		/// endpoint as redirected the user-agent back to the client with a "code" parameter, and the client is exchanging that for an "access_token".
		/// The claims and properties 
		/// associated with the authorization code are present in the context.Ticket. The application must call context.Validated to instruct the Authorization
		/// Server middleware to issue an access token based on those claims and properties. The call to context.Validated may be given a different
		/// AuthenticationTicket or ClaimsIdentity in order to control which information flows from authorization code to access token.
		/// The default behavior when using the OAuthAuthorizationServerProvider is to flow information from the authorization code to 
		/// the access token unmodified.
		/// See also http://tools.ietf.org/html/rfc6749#section-4.1.3
		/// </summary>
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00006ECE File Offset: 0x000050CE
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00006ED6 File Offset: 0x000050D6
		public Func<OAuthGrantAuthorizationCodeContext, Task> OnGrantAuthorizationCode { get; set; }

		/// <summary>
		/// Called when a request to the Token endpoint arrives with a "grant_type" of "password". This occurs when the user has provided name and password
		/// credentials directly into the client application's user interface, and the client application is using those to acquire an "access_token" and 
		/// optional "refresh_token". If the web application supports the
		/// resource owner credentials grant type it must validate the context.Username and context.Password as appropriate. To issue an
		/// access token the context.Validated must be called with a new ticket containing the claims about the resource owner which should be associated
		/// with the access token. The application should take appropriate measures to ensure that the endpoint isn’t abused by malicious callers.
		/// The default behavior is to reject this grant type.
		/// See also http://tools.ietf.org/html/rfc6749#section-4.3.2
		/// </summary>
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00006EDF File Offset: 0x000050DF
		// (set) Token: 0x060000DE RID: 222 RVA: 0x00006EE7 File Offset: 0x000050E7
		public Func<OAuthGrantResourceOwnerCredentialsContext, Task> OnGrantResourceOwnerCredentials { get; set; }

		/// <summary>
		/// Called when a request to the Token endpoint arrives with a "grant_type" of "client_credentials". This occurs when a registered client
		/// application wishes to acquire an "access_token" to interact with protected resources on it's own behalf, rather than on behalf of an authenticated user. 
		/// If the web application supports the client credentials it may assume the context.ClientId has been validated by the ValidateClientAuthentication call.
		/// To issue an access token the context.Validated must be called with a new ticket containing the claims about the client application which should be associated
		/// with the access token. The application should take appropriate measures to ensure that the endpoint isn’t abused by malicious callers.
		/// The default behavior is to reject this grant type.
		/// See also http://tools.ietf.org/html/rfc6749#section-4.4.2
		/// </summary>
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00006EF0 File Offset: 0x000050F0
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00006EF8 File Offset: 0x000050F8
		public Func<OAuthGrantClientCredentialsContext, Task> OnGrantClientCredentials { get; set; }

		/// <summary>
		/// Called when a request to the Token endpoint arrives with a "grant_type" of "refresh_token". This occurs if your application has issued a "refresh_token" 
		/// along with the "access_token", and the client is attempting to use the "refresh_token" to acquire a new "access_token", and possibly a new "refresh_token".
		/// To issue a refresh token the an Options.RefreshTokenProvider must be assigned to create the value which is returned. The claims and properties 
		/// associated with the refresh token are present in the context.Ticket. The application must call context.Validated to instruct the 
		/// Authorization Server middleware to issue an access token based on those claims and properties. The call to context.Validated may 
		/// be given a different AuthenticationTicket or ClaimsIdentity in order to control which information flows from the refresh token to 
		/// the access token. The default behavior when using the OAuthAuthorizationServerProvider is to flow information from the refresh token to 
		/// the access token unmodified.
		/// See also http://tools.ietf.org/html/rfc6749#section-6
		/// </summary>
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00006F01 File Offset: 0x00005101
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00006F09 File Offset: 0x00005109
		public Func<OAuthGrantRefreshTokenContext, Task> OnGrantRefreshToken { get; set; }

		/// <summary>
		/// Called when a request to the Token andpoint arrives with a "grant_type" of any other value. If the application supports custom grant types
		/// it is entirely responsible for determining if the request should result in an access_token. If context.Validated is called with ticket
		/// information the response body is produced in the same way as the other standard grant types. If additional response parameters must be
		/// included they may be added in the final TokenEndpoint call.
		/// See also http://tools.ietf.org/html/rfc6749#section-4.5
		/// </summary>
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00006F12 File Offset: 0x00005112
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00006F1A File Offset: 0x0000511A
		public Func<OAuthGrantCustomExtensionContext, Task> OnGrantCustomExtension { get; set; }

		/// <summary>
		/// Called at the final stage of an incoming Authorize endpoint request before the execution continues on to the web application component 
		/// responsible for producing the html response. Anything present in the OWIN pipeline following the Authorization Server may produce the
		/// response for the Authorize page. If running on IIS any ASP.NET technology running on the server may produce the response for the 
		/// Authorize page. If the web application wishes to produce the response directly in the AuthorizeEndpoint call it may write to the 
		/// context.Response directly and should call context.RequestCompleted to stop other handlers from executing. If the web application wishes
		/// to grant the authorization directly in the AuthorizeEndpoint call it cay call context.OwinContext.Authentication.SignIn with the
		/// appropriate ClaimsIdentity and should call context.RequestCompleted to stop other handlers from executing.
		/// </summary>
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00006F23 File Offset: 0x00005123
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00006F2B File Offset: 0x0000512B
		public Func<OAuthAuthorizeEndpointContext, Task> OnAuthorizeEndpoint { get; set; }

		/// <summary>
		/// Called at the final stage of a successful Token endpoint request. An application may implement this call in order to do any final 
		/// modification of the claims being used to issue access or refresh tokens. This call may also be used in order to add additional 
		/// response parameters to the Token endpoint's json response body.
		/// </summary>
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00006F34 File Offset: 0x00005134
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x00006F3C File Offset: 0x0000513C
		public Func<OAuthTokenEndpointContext, Task> OnTokenEndpoint { get; set; }

		/// <summary>
		/// Called before the AuthorizationEndpoint redirects its response to the caller. The response could be the
		/// token, when using implicit flow or the AuthorizationEndpoint when using authorization code flow.  
		/// An application may implement this call in order to do any final modification of the claims being used 
		/// to issue access or refresh tokens. This call may also be used in order to add additional 
		/// response parameters to the authorization endpoint's response.
		/// </summary>
		/// <param name="context">The context of the event carries information in and results out.</param>
		/// <returns>Task to enable asynchronous execution</returns>
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00006F45 File Offset: 0x00005145
		// (set) Token: 0x060000EA RID: 234 RVA: 0x00006F4D File Offset: 0x0000514D
		public Func<OAuthAuthorizationEndpointResponseContext, Task> OnAuthorizationEndpointResponse { get; set; }

		/// <summary>
		/// Called before the TokenEndpoint redirects its response to the caller. 
		/// </summary>
		/// <param name="context"></param>
		/// <returns></returns>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00006F56 File Offset: 0x00005156
		// (set) Token: 0x060000EC RID: 236 RVA: 0x00006F5E File Offset: 0x0000515E
		public Func<OAuthTokenEndpointResponseContext, Task> OnTokenEndpointResponse { get; set; }

		/// <summary>
		/// Called to determine if an incoming request is treated as an Authorize or Token
		/// endpoint. If Options.AuthorizeEndpointPath or Options.TokenEndpointPath
		/// are assigned values, then handling this event is optional and context.IsAuthorizeEndpoint and context.IsTokenEndpoint
		/// will already be true if the request path matches.
		/// </summary>
		/// <param name="context">The context of the event carries information in and results out.</param>
		/// <returns>Task to enable asynchronous execution</returns>
		// Token: 0x060000ED RID: 237 RVA: 0x00006F67 File Offset: 0x00005167
		public virtual Task MatchEndpoint(OAuthMatchEndpointContext context)
		{
			return this.OnMatchEndpoint(context);
		}

		/// <summary>
		/// Called to validate that the context.ClientId is a registered "client_id", and that the context.RedirectUri a "redirect_uri" 
		/// registered for that client. This only occurs when processing the Authorize endpoint. The application MUST implement this
		/// call, and it MUST validate both of those factors before calling context.Validated. If the context.Validated method is called
		/// with a given redirectUri parameter, then IsValidated will only become true if the incoming redirect URI matches the given redirect URI. 
		/// If context.Validated is not called the request will not proceed further. 
		/// </summary>
		/// <param name="context">The context of the event carries information in and results out.</param>
		/// <returns>Task to enable asynchronous execution</returns>
		// Token: 0x060000EE RID: 238 RVA: 0x00006F75 File Offset: 0x00005175
		public virtual Task ValidateClientRedirectUri(OAuthValidateClientRedirectUriContext context)
		{
			return this.OnValidateClientRedirectUri(context);
		}

		/// <summary>
		/// Called to validate that the origin of the request is a registered "client_id", and that the correct credentials for that client are
		/// present on the request. If the web application accepts Basic authentication credentials, 
		/// context.TryGetBasicCredentials(out clientId, out clientSecret) may be called to acquire those values if present in the request header. If the web 
		/// application accepts "client_id" and "client_secret" as form encoded POST parameters, 
		/// context.TryGetFormCredentials(out clientId, out clientSecret) may be called to acquire those values if present in the request body.
		/// If context.Validated is not called the request will not proceed further. 
		/// </summary>
		/// <param name="context">The context of the event carries information in and results out.</param>
		/// <returns>Task to enable asynchronous execution</returns>
		// Token: 0x060000EF RID: 239 RVA: 0x00006F83 File Offset: 0x00005183
		public virtual Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
		{
			return this.OnValidateClientAuthentication(context);
		}

		/// <summary>
		/// Called for each request to the Authorize endpoint to determine if the request is valid and should continue. 
		/// The default behavior when using the OAuthAuthorizationServerProvider is to assume well-formed requests, with 
		/// validated client redirect URI, should continue processing. An application may add any additional constraints.
		/// </summary>
		/// <param name="context">The context of the event carries information in and results out.</param>
		/// <returns>Task to enable asynchronous execution</returns>
		// Token: 0x060000F0 RID: 240 RVA: 0x00006F91 File Offset: 0x00005191
		public virtual Task ValidateAuthorizeRequest(OAuthValidateAuthorizeRequestContext context)
		{
			return this.OnValidateAuthorizeRequest(context);
		}

		/// <summary>
		/// Called for each request to the Token endpoint to determine if the request is valid and should continue. 
		/// The default behavior when using the OAuthAuthorizationServerProvider is to assume well-formed requests, with 
		/// validated client credentials, should continue processing. An application may add any additional constraints.
		/// </summary>
		/// <param name="context">The context of the event carries information in and results out.</param>
		/// <returns>Task to enable asynchronous execution</returns>
		// Token: 0x060000F1 RID: 241 RVA: 0x00006F9F File Offset: 0x0000519F
		public virtual Task ValidateTokenRequest(OAuthValidateTokenRequestContext context)
		{
			return this.OnValidateTokenRequest(context);
		}

		/// <summary>
		/// Called when a request to the Token endpoint arrives with a "grant_type" of "authorization_code". This occurs after the Authorize
		/// endpoint as redirected the user-agent back to the client with a "code" parameter, and the client is exchanging that for an "access_token".
		/// The claims and properties 
		/// associated with the authorization code are present in the context.Ticket. The application must call context.Validated to instruct the Authorization
		/// Server middleware to issue an access token based on those claims and properties. The call to context.Validated may be given a different
		/// AuthenticationTicket or ClaimsIdentity in order to control which information flows from authorization code to access token.
		/// The default behavior when using the OAuthAuthorizationServerProvider is to flow information from the authorization code to 
		/// the access token unmodified.
		/// See also http://tools.ietf.org/html/rfc6749#section-4.1.3
		/// </summary>
		/// <param name="context">The context of the event carries information in and results out.</param>
		/// <returns>Task to enable asynchronous execution</returns>
		// Token: 0x060000F2 RID: 242 RVA: 0x00006FAD File Offset: 0x000051AD
		public virtual Task GrantAuthorizationCode(OAuthGrantAuthorizationCodeContext context)
		{
			return this.OnGrantAuthorizationCode(context);
		}

		/// <summary>
		/// Called when a request to the Token endpoint arrives with a "grant_type" of "refresh_token". This occurs if your application has issued a "refresh_token" 
		/// along with the "access_token", and the client is attempting to use the "refresh_token" to acquire a new "access_token", and possibly a new "refresh_token".
		/// To issue a refresh token the an Options.RefreshTokenProvider must be assigned to create the value which is returned. The claims and properties 
		/// associated with the refresh token are present in the context.Ticket. The application must call context.Validated to instruct the 
		/// Authorization Server middleware to issue an access token based on those claims and properties. The call to context.Validated may 
		/// be given a different AuthenticationTicket or ClaimsIdentity in order to control which information flows from the refresh token to 
		/// the access token. The default behavior when using the OAuthAuthorizationServerProvider is to flow information from the refresh token to 
		/// the access token unmodified.
		/// See also http://tools.ietf.org/html/rfc6749#section-6
		/// </summary>
		/// <param name="context">The context of the event carries information in and results out.</param>
		/// <returns>Task to enable asynchronous execution</returns>
		// Token: 0x060000F3 RID: 243 RVA: 0x00006FBB File Offset: 0x000051BB
		public virtual Task GrantRefreshToken(OAuthGrantRefreshTokenContext context)
		{
			return this.OnGrantRefreshToken(context);
		}

		/// <summary>
		/// Called when a request to the Token endpoint arrives with a "grant_type" of "password". This occurs when the user has provided name and password
		/// credentials directly into the client application's user interface, and the client application is using those to acquire an "access_token" and 
		/// optional "refresh_token". If the web application supports the
		/// resource owner credentials grant type it must validate the context.Username and context.Password as appropriate. To issue an
		/// access token the context.Validated must be called with a new ticket containing the claims about the resource owner which should be associated
		/// with the access token. The application should take appropriate measures to ensure that the endpoint isn’t abused by malicious callers.
		/// The default behavior is to reject this grant type.
		/// See also http://tools.ietf.org/html/rfc6749#section-4.3.2
		/// </summary>
		/// <param name="context">The context of the event carries information in and results out.</param>
		/// <returns>Task to enable asynchronous execution</returns>
		// Token: 0x060000F4 RID: 244 RVA: 0x00006FC9 File Offset: 0x000051C9
		public virtual Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
		{
			return this.OnGrantResourceOwnerCredentials(context);
		}

		/// <summary>
		/// Called when a request to the Token endpoint arrives with a "grant_type" of "client_credentials". This occurs when a registered client
		/// application wishes to acquire an "access_token" to interact with protected resources on it's own behalf, rather than on behalf of an authenticated user. 
		/// If the web application supports the client credentials it may assume the context.ClientId has been validated by the ValidateClientAuthentication call.
		/// To issue an access token the context.Validated must be called with a new ticket containing the claims about the client application which should be associated
		/// with the access token. The application should take appropriate measures to ensure that the endpoint isn’t abused by malicious callers.
		/// The default behavior is to reject this grant type.
		/// See also http://tools.ietf.org/html/rfc6749#section-4.4.2
		/// </summary>
		/// <param name="context">The context of the event carries information in and results out.</param>
		/// <returns>Task to enable asynchronous execution</returns>
		// Token: 0x060000F5 RID: 245 RVA: 0x00006FD7 File Offset: 0x000051D7
		public virtual Task GrantClientCredentials(OAuthGrantClientCredentialsContext context)
		{
			return this.OnGrantClientCredentials(context);
		}

		/// <summary>
		/// Called when a request to the Token endpoint arrives with a "grant_type" of any other value. If the application supports custom grant types
		/// it is entirely responsible for determining if the request should result in an access_token. If context.Validated is called with ticket
		/// information the response body is produced in the same way as the other standard grant types. If additional response parameters must be
		/// included they may be added in the final TokenEndpoint call.
		/// See also http://tools.ietf.org/html/rfc6749#section-4.5
		/// </summary>
		/// <param name="context">The context of the event carries information in and results out.</param>
		/// <returns>Task to enable asynchronous execution</returns>
		// Token: 0x060000F6 RID: 246 RVA: 0x00006FE5 File Offset: 0x000051E5
		public virtual Task GrantCustomExtension(OAuthGrantCustomExtensionContext context)
		{
			return this.OnGrantCustomExtension(context);
		}

		/// <summary>
		/// Called at the final stage of an incoming Authorize endpoint request before the execution continues on to the web application component 
		/// responsible for producing the html response. Anything present in the OWIN pipeline following the Authorization Server may produce the
		/// response for the Authorize page. If running on IIS any ASP.NET technology running on the server may produce the response for the 
		/// Authorize page. If the web application wishes to produce the response directly in the AuthorizeEndpoint call it may write to the 
		/// context.Response directly and should call context.RequestCompleted to stop other handlers from executing. If the web application wishes
		/// to grant the authorization directly in the AuthorizeEndpoint call it cay call context.OwinContext.Authentication.SignIn with the
		/// appropriate ClaimsIdentity and should call context.RequestCompleted to stop other handlers from executing.
		/// </summary>
		/// <param name="context">The context of the event carries information in and results out.</param>
		/// <returns>Task to enable asynchronous execution</returns>
		// Token: 0x060000F7 RID: 247 RVA: 0x00006FF3 File Offset: 0x000051F3
		public virtual Task AuthorizeEndpoint(OAuthAuthorizeEndpointContext context)
		{
			return this.OnAuthorizeEndpoint(context);
		}

		/// <summary>
		/// Called at the final stage of a successful Token endpoint request. An application may implement this call in order to do any final 
		/// modification of the claims being used to issue access or refresh tokens. This call may also be used in order to add additional 
		/// response parameters to the Token endpoint's json response body.
		/// </summary>
		/// <param name="context">The context of the event carries information in and results out.</param>
		/// <returns>Task to enable asynchronous execution</returns>
		// Token: 0x060000F8 RID: 248 RVA: 0x00007001 File Offset: 0x00005201
		public virtual Task TokenEndpoint(OAuthTokenEndpointContext context)
		{
			return this.OnTokenEndpoint(context);
		}

		/// <summary>
		/// Called before the AuthorizationEndpoint redirects its response to the caller. The response could be the
		/// token, when using implicit flow or the AuthorizationEndpoint when using authorization code flow.  
		/// An application may implement this call in order to do any final modification of the claims being used 
		/// to issue access or refresh tokens. This call may also be used in order to add additional 
		/// response parameters to the authorization endpoint's response.
		/// </summary>
		/// <param name="context">The context of the event carries information in and results out.</param>
		/// <returns>Task to enable asynchronous execution</returns>
		// Token: 0x060000F9 RID: 249 RVA: 0x0000700F File Offset: 0x0000520F
		public virtual Task AuthorizationEndpointResponse(OAuthAuthorizationEndpointResponseContext context)
		{
			return this.OnAuthorizationEndpointResponse(context);
		}

		/// <summary>
		/// Called before the TokenEndpoint redirects its response to the caller. 
		/// </summary>
		/// <param name="context"></param>
		/// <returns></returns>
		// Token: 0x060000FA RID: 250 RVA: 0x0000701D File Offset: 0x0000521D
		public virtual Task TokenEndpointResponse(OAuthTokenEndpointResponseContext context)
		{
			return this.OnTokenEndpointResponse(context);
		}
	}
}
