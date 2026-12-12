using System;
using System.Threading.Tasks;
using Microsoft.Owin;
using Microsoft.Owin.Extensions;

namespace Owin
{
	/// <summary>
	/// Extension methods for <see cref="T:Owin.IAppBuilder" />.
	/// </summary>
	// Token: 0x02000002 RID: 2
	public static class AppBuilderUseExtensions
	{
		/// <summary>
		/// Inserts a middleware into the OWIN pipeline.
		/// </summary>
		/// <typeparam name="T">The middleware type</typeparam>
		/// <param name="app"></param>
		/// <param name="args">Any additional arguments for the middleware constructor</param>
		/// <returns></returns>
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		public static IAppBuilder Use<T>(this IAppBuilder app, params object[] args)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			return app.Use(typeof(T), args);
		}

		/// <summary>
		/// Inserts into the OWIN pipeline a middleware which does not have a next middleware reference.
		/// </summary>
		/// <param name="app"></param>
		/// <param name="handler">An app that handles all requests</param>
		// Token: 0x06000002 RID: 2 RVA: 0x000020F4 File Offset: 0x000002F4
		public static void Run(this IAppBuilder app, Func<IOwinContext, Task> handler)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			app.Use<UseHandlerMiddleware>(new object[] { handler });
		}

		/// <summary>
		/// Inserts a middleware into the OWIN pipeline.
		/// </summary>
		/// <param name="app"></param>
		/// <param name="handler">An app that handles the request or calls the given next Func</param>
		/// <returns></returns>
		// Token: 0x06000003 RID: 3 RVA: 0x00002130 File Offset: 0x00000330
		public static IAppBuilder Use(this IAppBuilder app, Func<IOwinContext, Func<Task>, Task> handler)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			return app.Use<UseHandlerMiddleware>(new object[] { handler });
		}
	}
}
