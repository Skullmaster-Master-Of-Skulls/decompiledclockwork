using System;
using System.Threading.Tasks;
using Microsoft.Owin;
using Microsoft.Owin.Extensions;

namespace Owin
{
	// Token: 0x02000139 RID: 313
	internal static class AppBuilderUseExtensions
	{
		// Token: 0x06000851 RID: 2129 RVA: 0x0001C780 File Offset: 0x0001A980
		public static IAppBuilder Use<T>(this IAppBuilder app, params object[] args)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			return app.Use(typeof(T), args);
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x0001C7A4 File Offset: 0x0001A9A4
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

		// Token: 0x06000853 RID: 2131 RVA: 0x0001C7EC File Offset: 0x0001A9EC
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
