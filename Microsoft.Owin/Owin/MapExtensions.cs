using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Owin;
using Microsoft.Owin.Mapping;

namespace Owin
{
	/// <summary>
	/// Extension methods for the MapMiddleware
	/// </summary>
	// Token: 0x02000013 RID: 19
	public static class MapExtensions
	{
		/// <summary>
		/// If the request path starts with the given pathMatch, execute the app configured via configuration parameter instead of
		/// continuing to the next component in the pipeline.
		/// </summary>
		/// <param name="app"></param>
		/// <param name="pathMatch">The path to match</param>
		/// <param name="configuration">The branch to take for positive path matches</param>
		/// <returns></returns>
		// Token: 0x060000B9 RID: 185 RVA: 0x000030F4 File Offset: 0x000012F4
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

		/// <summary>
		/// If the request path starts with the given pathMatch, execute the app configured via configuration parameter instead of
		/// continuing to the next component in the pipeline.
		/// </summary>
		/// <param name="app"></param>
		/// <param name="pathMatch">The path to match</param>
		/// <param name="configuration">The branch to take for positive path matches</param>
		/// <returns></returns>
		// Token: 0x060000BA RID: 186 RVA: 0x00003160 File Offset: 0x00001360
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
