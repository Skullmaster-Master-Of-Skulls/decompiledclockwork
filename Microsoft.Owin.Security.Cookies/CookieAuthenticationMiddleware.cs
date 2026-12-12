using System;
using Microsoft.Owin.Infrastructure;
using Microsoft.Owin.Logging;
using Microsoft.Owin.Security.DataHandler;
using Microsoft.Owin.Security.DataProtection;
using Microsoft.Owin.Security.Infrastructure;
using Owin;

namespace Microsoft.Owin.Security.Cookies
{
	/// <summary>
	/// Cookie based authentication middleware
	/// </summary>
	// Token: 0x02000006 RID: 6
	public class CookieAuthenticationMiddleware : AuthenticationMiddleware<CookieAuthenticationOptions>
	{
		/// <summary>
		/// Initializes a <see cref="T:Microsoft.Owin.Security.Cookies.CookieAuthenticationMiddleware" />
		/// </summary>
		/// <param name="next">The next middleware in the OWIN pipeline to invoke</param>
		/// <param name="app">The OWIN application</param>
		/// <param name="options">Configuration options for the middleware</param>
		// Token: 0x0600000A RID: 10 RVA: 0x0000357C File Offset: 0x0000177C
		public CookieAuthenticationMiddleware(OwinMiddleware next, IAppBuilder app, CookieAuthenticationOptions options)
			: base(next, options)
		{
			if (base.Options.Provider == null)
			{
				base.Options.Provider = new CookieAuthenticationProvider();
			}
			if (string.IsNullOrEmpty(base.Options.CookieName))
			{
				base.Options.CookieName = ".AspNet." + base.Options.AuthenticationType;
			}
			this._logger = app.CreateLogger<CookieAuthenticationMiddleware>();
			if (base.Options.TicketDataFormat == null)
			{
				IDataProtector dataProtector = app.CreateDataProtector(new string[]
				{
					typeof(CookieAuthenticationMiddleware).FullName,
					base.Options.AuthenticationType,
					"v1"
				});
				base.Options.TicketDataFormat = new TicketDataFormat(dataProtector);
			}
			if (base.Options.CookieManager == null)
			{
				base.Options.CookieManager = new ChunkingCookieManager();
			}
		}

		/// <summary>
		/// Provides the <see cref="T:Microsoft.Owin.Security.Infrastructure.AuthenticationHandler" /> object for processing authentication-related requests.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Owin.Security.Infrastructure.AuthenticationHandler" /> configured with the <see cref="T:Microsoft.Owin.Security.Cookies.CookieAuthenticationOptions" /> supplied to the constructor.</returns>
		// Token: 0x0600000B RID: 11 RVA: 0x0000365E File Offset: 0x0000185E
		protected override AuthenticationHandler<CookieAuthenticationOptions> CreateHandler()
		{
			return new CookieAuthenticationHandler(this._logger);
		}

		// Token: 0x04000016 RID: 22
		private readonly ILogger _logger;
	}
}
