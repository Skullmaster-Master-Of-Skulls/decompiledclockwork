using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Owin;
using Microsoft.Owin.Mapping;

namespace Owin
{
	// Token: 0x0200014C RID: 332
	internal static class MapWhenExtensions
	{
		// Token: 0x0600090E RID: 2318 RVA: 0x0001D990 File Offset: 0x0001BB90
		public static IAppBuilder MapWhen(this IAppBuilder app, Func<IOwinContext, bool> predicate, Action<IAppBuilder> configuration)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			MapWhenOptions mapWhenOptions = new MapWhenOptions
			{
				Predicate = predicate
			};
			IAppBuilder appBuilder = app.Use<MapWhenMiddleware>(new object[] { mapWhenOptions });
			IAppBuilder appBuilder2 = app.New();
			configuration(appBuilder2);
			mapWhenOptions.Branch = (Func<IDictionary<string, object>, Task>)appBuilder2.Build(typeof(Func<IDictionary<string, object>, Task>));
			return appBuilder;
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x0001DA24 File Offset: 0x0001BC24
		public static IAppBuilder MapWhenAsync(this IAppBuilder app, Func<IOwinContext, Task<bool>> predicate, Action<IAppBuilder> configuration)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			MapWhenOptions mapWhenOptions = new MapWhenOptions
			{
				PredicateAsync = predicate
			};
			IAppBuilder appBuilder = app.Use<MapWhenMiddleware>(new object[] { mapWhenOptions });
			IAppBuilder appBuilder2 = app.New();
			configuration(appBuilder2);
			mapWhenOptions.Branch = (Func<IDictionary<string, object>, Task>)appBuilder2.Build(typeof(Func<IDictionary<string, object>, Task>));
			return appBuilder;
		}
	}
}
