using System;
using System.Collections.Generic;
using Google.Apis.Util;

namespace Google.Apis.Auth.OAuth2.Requests
{
	/// <summary>
	/// Google-specific implementation of the OAuth 2.0 URL for an authorization web page to allow the end user to 
	/// authorize the application to access their protected resources and that returns an authorization code, as 
	/// specified in https://developers.google.com/accounts/docs/OAuth2WebServer.
	/// </summary>
	// Token: 0x02000021 RID: 33
	public class GoogleAuthorizationCodeRequestUrl : AuthorizationCodeRequestUrl
	{
		/// <summary>
		/// Gets or sets the access type. Set <c>online</c> to request on-line access or <c>offline</c> to request 
		/// off-line access or <c>null</c> for the default behavior. The default value is <c>offline</c>.
		/// </summary>
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000BA RID: 186 RVA: 0x0000336A File Offset: 0x0000156A
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00003372 File Offset: 0x00001572
		[RequestParameter("access_type", RequestParameterType.Query)]
		public string AccessType { get; set; }

		/// <summary>
		/// Gets or sets prompt for consent behavior <c>auto</c> to request auto-approval or<c>force</c> to force the 
		/// approval UI to show, or <c>null</c> for the default behavior.
		/// </summary>
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000BC RID: 188 RVA: 0x0000337B File Offset: 0x0000157B
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00003383 File Offset: 0x00001583
		[RequestParameter("approval_prompt", RequestParameterType.Query)]
		public string ApprovalPrompt { get; set; }

		/// <summary>
		/// Gets or sets the login hint. Sets <c>email address</c> or sub <c>identifier</c>.
		/// When your application knows which user it is trying to authenticate, it may provide this parameter as a
		/// hint to the Authentication Server. Passing this hint will either pre-fill the email box on the sign-in form
		/// or select the proper multi-login session, thereby simplifying the login flow.
		/// </summary>
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000BE RID: 190 RVA: 0x0000338C File Offset: 0x0000158C
		// (set) Token: 0x060000BF RID: 191 RVA: 0x00003394 File Offset: 0x00001594
		[RequestParameter("login_hint", RequestParameterType.Query)]
		public string LoginHint { get; set; }

		/// <summary>
		/// Gets or sets the include granted scopes to determine if this authorization request should use
		/// incremental authorization (https://developers.google.com/+/web/api/rest/oauth#incremental-auth).
		/// If true and the authorization request is granted, the authorization will include any previous 
		/// authorizations granted to this user/application combination for other scopes.
		/// </summary>
		/// <remarks>Currently unsupported for installed apps.</remarks>
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x0000339D File Offset: 0x0000159D
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x000033A5 File Offset: 0x000015A5
		[RequestParameter("include_granted_scopes", RequestParameterType.Query)]
		public string IncludeGrantedScopes { get; set; }

		/// <summary>
		/// Gets or sets a collection of user defined query parameters to facilitate any not explicitly supported
		/// by the library which will be included in the resultant authentication URL.
		/// </summary>
		/// <remarks>
		/// The name of this parameter is used only for the constructor and will not end up in the resultant query
		/// string.
		/// </remarks>
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x000033AE File Offset: 0x000015AE
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x000033B6 File Offset: 0x000015B6
		[RequestParameter("user_defined_query_params", RequestParameterType.UserDefinedQueries)]
		public IEnumerable<KeyValuePair<string, string>> UserDefinedQueryParams { get; set; }

		/// <summary>
		/// Constructs a new authorization code request with the given authorization server URL. This constructor sets
		/// the <see cref="P:Google.Apis.Auth.OAuth2.Requests.GoogleAuthorizationCodeRequestUrl.AccessType" /> to <c>offline</c>.
		/// </summary>
		// Token: 0x060000C4 RID: 196 RVA: 0x000033BF File Offset: 0x000015BF
		public GoogleAuthorizationCodeRequestUrl(Uri authorizationServerUrl)
			: base(authorizationServerUrl)
		{
			this.AccessType = "offline";
		}
	}
}
