using System;
using Microsoft.Owin.Security.OAuth;

namespace Owin
{
	/// <summary>
	/// Extension methods to add Authorization Server capabilities to an OWIN pipeline
	/// </summary>
	// Token: 0x0200000B RID: 11
	public static class OAuthAuthorizationServerExtensions
	{
		/// <summary>
		/// Adds OAuth2 Authorization Server capabilities to an OWIN web application. This middleware
		/// performs the request processing for the Authorize and Token endpoints defined by the OAuth2 specification.
		/// See also http://tools.ietf.org/html/rfc6749
		/// </summary>
		/// <param name="app">The web application builder</param>
		/// <param name="options">Options which control the behavior of the Authorization Server.</param>
		/// <returns>The application builder</returns>
		// Token: 0x06000052 RID: 82 RVA: 0x00005DF8 File Offset: 0x00003FF8
		public static IAppBuilder UseOAuthAuthorizationServer(this IAppBuilder app, OAuthAuthorizationServerOptions options)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			app.Use(typeof(OAuthAuthorizationServerMiddleware), new object[] { app, options });
			return app;
		}
	}
}
