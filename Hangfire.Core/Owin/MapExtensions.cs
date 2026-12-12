using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Owin;
using Microsoft.Owin.Mapping;

namespace Owin
{
	// Token: 0x02000149 RID: 329
	internal static class MapExtensions
	{
		// Token: 0x06000905 RID: 2309 RVA: 0x0001D794 File Offset: 0x0001B994
		public static IAppBuilder Map(this IAppBuilder app, string pathMatch, Action<IAppBuilder> configuration)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			if (pathMatch == null)
			{
				throw new ArgumentNullException("pathMatch");
			}
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			if (!string.IsNullOrEmpty(pathMatch) && pathMatch.EndsWith("/", StringComparison.Ordinal))
			{
				throw new ArgumentException(Resources.Exception_PathMustNotEndWithSlash, "pathMatch");
			}
			return app.Map(new PathString(pathMatch), configuration);
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x0001D814 File Offset: 0x0001BA14
		public static IAppBuilder Map(this IAppBuilder app, PathString pathMatch, Action<IAppBuilder> configuration)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			if (pathMatch.HasValue && pathMatch.Value.EndsWith("/", StringComparison.Ordinal))
			{
				throw new ArgumentException(Resources.Exception_PathMustNotEndWithSlash, "pathMatch");
			}
			MapOptions mapOptions = new MapOptions
			{
				PathMatch = pathMatch
			};
			IAppBuilder appBuilder = app.Use<MapMiddleware>(new object[] { mapOptions });
			IAppBuilder appBuilder2 = app.New();
			configuration(appBuilder2);
			mapOptions.Branch = (Func<IDictionary<string, object>, Task>)appBuilder2.Build(typeof(Func<IDictionary<string, object>, Task>));
			return appBuilder;
		}
	}
}
