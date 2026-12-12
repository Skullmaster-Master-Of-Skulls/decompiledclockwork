using System;
using Microsoft.Owin.Logging;
using Microsoft.Owin.Security.DataHandler;
using Microsoft.Owin.Security.DataProtection;
using Microsoft.Owin.Security.Infrastructure;
using Owin;

namespace Microsoft.Owin.Security.OAuth
{
	/// <summary>
	/// Bearer authentication middleware component which is added to an OWIN pipeline. This class is not
	/// created by application code directly, instead it is added by calling the the IAppBuilder UseOAuthBearerAuthentication
	/// extension method.
	/// </summary>
	// Token: 0x02000010 RID: 16
	public class OAuthBearerAuthenticationMiddleware : AuthenticationMiddleware<OAuthBearerAuthenticationOptions>
	{
		/// <summary>
		/// Bearer authentication component which is added to an OWIN pipeline. This constructor is not
		/// called by application code directly, instead it is added by calling the the IAppBuilder UseOAuthBearerAuthentication 
		/// extension method.
		/// </summary>
		// Token: 0x06000078 RID: 120 RVA: 0x000066A8 File Offset: 0x000048A8
		public OAuthBearerAuthenticationMiddleware(OwinMiddleware next, IAppBuilder app, OAuthBearerAuthenticationOptions options)
			: base(next, options)
		{
			this._logger = app.CreateLogger<OAuthBearerAuthenticationMiddleware>();
			if (!string.IsNullOrWhiteSpace(base.Options.Challenge))
			{
				this._challenge = base.Options.Challenge;
			}
			else if (string.IsNullOrWhiteSpace(base.Options.Realm))
			{
				this._challenge = "Bearer";
			}
			else
			{
				this._challenge = "Bearer realm=\"" + base.Options.Realm + "\"";
			}
			if (base.Options.Provider == null)
			{
				base.Options.Provider = new OAuthBearerAuthenticationProvider();
			}
			if (base.Options.AccessTokenFormat == null)
			{
				IDataProtector dataProtector = app.CreateDataProtector(new string[]
				{
					typeof(OAuthBearerAuthenticationMiddleware).Namespace,
					"Access_Token",
					"v1"
				});
				base.Options.AccessTokenFormat = new TicketDataFormat(dataProtector);
			}
			if (base.Options.AccessTokenProvider == null)
			{
				base.Options.AccessTokenProvider = new AuthenticationTokenProvider();
			}
		}

		/// <summary>
		/// Called by the AuthenticationMiddleware base class to create a per-request handler. 
		/// </summary>
		/// <returns>A new instance of the request handler</returns>
		// Token: 0x06000079 RID: 121 RVA: 0x000067B6 File Offset: 0x000049B6
		protected override AuthenticationHandler<OAuthBearerAuthenticationOptions> CreateHandler()
		{
			return new OAuthBearerAuthenticationHandler(this._logger, this._challenge);
		}

		// Token: 0x04000030 RID: 48
		private readonly ILogger _logger;

		// Token: 0x04000031 RID: 49
		private readonly string _challenge;
	}
}
