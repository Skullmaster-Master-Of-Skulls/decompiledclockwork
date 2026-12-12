using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Owin;
using Microsoft.Owin.Mapping;

namespace Owin
{
	/// <summary>
	/// Extension methods for the MapWhenMiddleware
	/// </summary>
	// Token: 0x02000016 RID: 22
	public static class MapWhenExtensions
	{
		/// <summary>
		/// Branches the request pipeline based on the result of the given predicate.
		/// </summary>
		/// <param name="app"></param>
		/// <param name="predicate">Invoked with the request environment to determine if the branch should be taken</param>
		/// <param name="configuration">Configures a branch to take</param>
		/// <returns></returns>
		// Token: 0x060000C2 RID: 194 RVA: 0x000034F8 File Offset: 0x000016F8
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

		/// <summary>
		/// Branches the request pipeline based on the async result of the given predicate.
		/// </summary>
		/// <param name="app"></param>
		/// <param name="predicate">Invoked asynchronously with the request environment to determine if the branch should be taken</param>
		/// <param name="configuration">Configures a branch to take</param>
		/// <returns></returns>
		// Token: 0x060000C3 RID: 195 RVA: 0x00003580 File Offset: 0x00001780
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
