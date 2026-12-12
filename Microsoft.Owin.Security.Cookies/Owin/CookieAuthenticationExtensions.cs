using System;
using Microsoft.Owin.Extensions;
using Microsoft.Owin.Security.Cookies;

namespace Owin
{
	/// <summary>
	/// Extension methods provided by the cookies authentication middleware
	/// </summary>
	// Token: 0x02000005 RID: 5
	public static class CookieAuthenticationExtensions
	{
		/// <summary>
		/// Adds a cookie-based authentication middleware to your web application pipeline.
		/// </summary>
		/// <param name="app">The IAppBuilder passed to your configuration method</param>
		/// <param name="options">An options class that controls the middleware behavior</param>
		/// <returns>The original app parameter</returns>
		// Token: 0x06000008 RID: 8 RVA: 0x00003528 File Offset: 0x00001728
		public static IAppBuilder UseCookieAuthentication(this IAppBuilder app, CookieAuthenticationOptions options)
		{
			return app.UseCookieAuthentication(options, PipelineStage.Authenticate);
		}

		/// <summary>
		/// Adds a cookie-based authentication middleware to your web application pipeline.
		/// </summary>
		/// <param name="app">The IAppBuilder passed to your configuration method</param>
		/// <param name="options">An options class that controls the middleware behavior</param>
		/// <param name="stage"></param>
		/// <returns>The original app parameter</returns>
		// Token: 0x06000009 RID: 9 RVA: 0x00003534 File Offset: 0x00001734
		public static IAppBuilder UseCookieAuthentication(this IAppBuilder app, CookieAuthenticationOptions options, PipelineStage stage)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			app.Use(typeof(CookieAuthenticationMiddleware), new object[] { app, options });
			app.UseStageMarker(stage);
			return app;
		}
	}
}
