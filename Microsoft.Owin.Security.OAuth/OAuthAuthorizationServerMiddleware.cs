using System;
using Microsoft.Owin.Logging;
using Microsoft.Owin.Security.DataHandler;
using Microsoft.Owin.Security.DataProtection;
using Microsoft.Owin.Security.Infrastructure;
using Owin;

namespace Microsoft.Owin.Security.OAuth
{
	/// <summary>
	/// Authorization Server middleware component which is added to an OWIN pipeline. This class is not
	/// created by application code directly, instead it is added by calling the the IAppBuilder UseOAuthAuthorizationServer 
	/// extension method.
	/// </summary>
	// Token: 0x0200000D RID: 13
	public class OAuthAuthorizationServerMiddleware : AuthenticationMiddleware<OAuthAuthorizationServerOptions>
	{
		/// <summary>
		/// Authorization Server middleware component which is added to an OWIN pipeline. This constructor is not
		/// called by application code directly, instead it is added by calling the the IAppBuilder UseOAuthAuthorizationServer 
		/// extension method.
		/// </summary>
		// Token: 0x06000072 RID: 114 RVA: 0x00005F74 File Offset: 0x00004174
		public OAuthAuthorizationServerMiddleware(OwinMiddleware next, IAppBuilder app, OAuthAuthorizationServerOptions options)
			: base(next, options)
		{
			this._logger = app.CreateLogger<OAuthAuthorizationServerMiddleware>();
			if (base.Options.Provider == null)
			{
				base.Options.Provider = new OAuthAuthorizationServerProvider();
			}
			if (base.Options.AuthorizationCodeFormat == null)
			{
				IDataProtector dataProtector = app.CreateDataProtector(new string[]
				{
					typeof(OAuthAuthorizationServerMiddleware).FullName,
					"Authentication_Code",
					"v1"
				});
				base.Options.AuthorizationCodeFormat = new TicketDataFormat(dataProtector);
			}
			if (base.Options.AccessTokenFormat == null)
			{
				IDataProtector dataProtector2 = app.CreateDataProtector(new string[]
				{
					typeof(OAuthAuthorizationServerMiddleware).Namespace,
					"Access_Token",
					"v1"
				});
				base.Options.AccessTokenFormat = new TicketDataFormat(dataProtector2);
			}
			if (base.Options.RefreshTokenFormat == null)
			{
				IDataProtector dataProtector3 = app.CreateDataProtector(new string[]
				{
					typeof(OAuthAuthorizationServerMiddleware).Namespace,
					"Refresh_Token",
					"v1"
				});
				base.Options.RefreshTokenFormat = new TicketDataFormat(dataProtector3);
			}
			if (base.Options.AuthorizationCodeProvider == null)
			{
				base.Options.AuthorizationCodeProvider = new AuthenticationTokenProvider();
			}
			if (base.Options.AccessTokenProvider == null)
			{
				base.Options.AccessTokenProvider = new AuthenticationTokenProvider();
			}
			if (base.Options.RefreshTokenProvider == null)
			{
				base.Options.RefreshTokenProvider = new AuthenticationTokenProvider();
			}
		}

		/// <summary>
		/// Called by the AuthenticationMiddleware base class to create a per-request handler. 
		/// </summary>
		/// <returns>A new instance of the request handler</returns>
		// Token: 0x06000073 RID: 115 RVA: 0x00006100 File Offset: 0x00004300
		protected override AuthenticationHandler<OAuthAuthorizationServerOptions> CreateHandler()
		{
			return new OAuthAuthorizationServerHandler(this._logger);
		}

		// Token: 0x0400002D RID: 45
		private readonly ILogger _logger;
	}
}
