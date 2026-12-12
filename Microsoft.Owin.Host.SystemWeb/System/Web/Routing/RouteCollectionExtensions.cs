using System;
using Microsoft.Owin.Host.SystemWeb;
using Owin;

namespace System.Web.Routing
{
	/// <summary>
	/// Provides extension methods for registering OWIN applications as System.Web routes.
	/// </summary>
	// Token: 0x02000033 RID: 51
	public static class RouteCollectionExtensions
	{
		/// <summary>
		/// Registers a route for the default OWIN application.
		/// </summary>
		/// <param name="routes">The route collection.</param>
		/// <param name="pathBase">The route path to map to the default OWIN application.</param>
		/// <returns>The created route.</returns>
		// Token: 0x0600022B RID: 555 RVA: 0x0000C12E File Offset: 0x0000A32E
		public static RouteBase MapOwinPath(this RouteCollection routes, string pathBase)
		{
			return RouteCollectionExtensions.Add<OwinRoute>(routes, null, new OwinRoute(pathBase, OwinApplication.Accessor));
		}

		/// <summary>
		/// Registers a route for a specific OWIN application entry point.
		/// </summary>
		/// <typeparam name="TApp">The OWIN application entry point type.</typeparam>
		/// <param name="routes">The route collection.</param>
		/// <param name="pathBase">The route path to map to the given OWIN application.</param>
		/// <param name="app">The OWIN application entry point.</param>
		/// <returns>The created route.</returns>
		// Token: 0x0600022C RID: 556 RVA: 0x0000C17C File Offset: 0x0000A37C
		public static RouteBase MapOwinPath<TApp>(this RouteCollection routes, string pathBase, TApp app)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			OwinAppContext appDelegate = OwinBuilder.Build(delegate(IAppBuilder builder)
			{
				builder.Use(new Func<object, object>((object _) => app), new object[0]);
			});
			return RouteCollectionExtensions.Add<OwinRoute>(routes, null, new OwinRoute(pathBase, () => appDelegate));
		}

		/// <summary>
		/// Invokes the System.Action startup delegate to build the OWIN application
		/// and then registers a route for it on the given path.
		/// </summary>
		/// <param name="routes">The route collection.</param>
		/// <param name="pathBase">The route path to map to the given OWIN application.</param>
		/// <param name="startup">A System.Action delegate invoked to build the OWIN application.</param>
		/// <returns>The created route.</returns>
		// Token: 0x0600022D RID: 557 RVA: 0x0000C1F0 File Offset: 0x0000A3F0
		public static RouteBase MapOwinPath(this RouteCollection routes, string pathBase, Action<IAppBuilder> startup)
		{
			OwinAppContext appDelegate = OwinBuilder.Build(startup);
			return RouteCollectionExtensions.Add<OwinRoute>(routes, null, new OwinRoute(pathBase, () => appDelegate));
		}

		/// <summary>
		/// Registers a route for the default OWIN application.
		/// </summary>
		/// <param name="routes">The route collection.</param>
		/// <param name="name">The given name of the route.</param>
		/// <param name="pathBase">The route path to map to the default OWIN application.</param>
		/// <returns>The created route.</returns>
		// Token: 0x0600022E RID: 558 RVA: 0x0000C228 File Offset: 0x0000A428
		public static RouteBase MapOwinPath(this RouteCollection routes, string name, string pathBase)
		{
			return RouteCollectionExtensions.Add<OwinRoute>(routes, name, new OwinRoute(pathBase, OwinApplication.Accessor));
		}

		/// <summary>
		/// Registers a route for a specific OWIN application entry point.
		/// </summary>
		/// <typeparam name="TApp">The OWIN application entry point type.</typeparam>
		/// <param name="routes">The route collection.</param>
		/// <param name="name">The given name of the route.</param>
		/// <param name="pathBase">The route path to map to the given OWIN application.</param>
		/// <param name="app">The OWIN application entry point.</param>
		/// <returns>The created route.</returns>
		// Token: 0x0600022F RID: 559 RVA: 0x0000C274 File Offset: 0x0000A474
		public static RouteBase MapOwinPath<TApp>(this RouteCollection routes, string name, string pathBase, TApp app)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			OwinAppContext appDelegate = OwinBuilder.Build(delegate(IAppBuilder builder)
			{
				builder.Use(new Func<object, object>((object _) => app), new object[0]);
			});
			return RouteCollectionExtensions.Add<OwinRoute>(routes, name, new OwinRoute(pathBase, () => appDelegate));
		}

		/// <summary>
		/// Invokes the System.Action startup delegate to build the OWIN application
		/// and then registers a route for it on the given path.
		/// </summary>
		/// <param name="routes">The route collection.</param>
		/// <param name="name">The given name of the route.</param>
		/// <param name="pathBase">The route path to map to the given OWIN application.</param>
		/// <param name="startup">A System.Action delegate invoked to build the OWIN application.</param>
		/// <returns>The created route.</returns>
		// Token: 0x06000230 RID: 560 RVA: 0x0000C2E8 File Offset: 0x0000A4E8
		public static RouteBase MapOwinPath(this RouteCollection routes, string name, string pathBase, Action<IAppBuilder> startup)
		{
			OwinAppContext appDelegate = OwinBuilder.Build(startup);
			return RouteCollectionExtensions.Add<OwinRoute>(routes, name, new OwinRoute(pathBase, () => appDelegate));
		}

		/// <summary>
		/// Provides a way to define routes for an OWIN pipeline.
		/// </summary>
		/// <param name="routes">The route collection.</param>
		/// <param name="routeUrl">The URL pattern for the route.</param>
		/// <param name="startup">The method to initialize the pipeline that processes requests for the route.</param>
		// Token: 0x06000231 RID: 561 RVA: 0x0000C320 File Offset: 0x0000A520
		public static Route MapOwinRoute(this RouteCollection routes, string routeUrl, Action<IAppBuilder> startup)
		{
			return RouteCollectionExtensions.Add<Route>(routes, null, new Route(routeUrl, new OwinRouteHandler(startup)));
		}

		/// <summary>
		/// Provides a way to define routes for an OWIN pipeline.
		/// </summary>
		/// <param name="routes">The route collection.</param>
		/// <param name="routeUrl">The URL pattern for the route.</param>
		/// <param name="defaults">The values to use if the URL does not contain all the parameters.</param>
		/// <param name="startup">The method to initialize the pipeline that processes requests for the route.</param>
		// Token: 0x06000232 RID: 562 RVA: 0x0000C335 File Offset: 0x0000A535
		public static Route MapOwinRoute(this RouteCollection routes, string routeUrl, RouteValueDictionary defaults, Action<IAppBuilder> startup)
		{
			return RouteCollectionExtensions.Add<Route>(routes, null, new Route(routeUrl, defaults, new OwinRouteHandler(startup)));
		}

		/// <summary>
		/// Provides a way to define routes for an OWIN pipeline.
		/// </summary>
		/// <param name="routes">The route collection.</param>
		/// <param name="routeUrl">The URL pattern for the route.</param>
		/// <param name="defaults">The values to use if the URL does not contain all the parameters.</param>
		/// <param name="constraints">A regular expression that specifies valid values for a URL parameter.</param>
		/// <param name="startup">The method to initialize the pipeline that processes requests for the route.</param>
		// Token: 0x06000233 RID: 563 RVA: 0x0000C34B File Offset: 0x0000A54B
		public static Route MapOwinRoute(this RouteCollection routes, string routeUrl, RouteValueDictionary defaults, RouteValueDictionary constraints, Action<IAppBuilder> startup)
		{
			return RouteCollectionExtensions.Add<Route>(routes, null, new Route(routeUrl, defaults, constraints, new OwinRouteHandler(startup)));
		}

		/// <summary>
		/// Provides a way to define routes for an OWIN pipeline.
		/// </summary>
		/// <param name="routes">The route collection.</param>
		/// <param name="routeUrl">The URL pattern for the route.</param>
		/// <param name="defaults">The values to use if the URL does not contain all the parameters.</param>
		/// <param name="constraints">A regular expression that specifies valid values for a URL parameter.</param>
		/// <param name="dataTokens">Custom values that are passed to the route handler, but which are not used to determine whether the route matches a specific URL pattern. These values are passed to the route handler, where they can be used for processing the request.</param>
		/// <param name="startup">The method to initialize the pipeline that processes requests for the route.</param>
		// Token: 0x06000234 RID: 564 RVA: 0x0000C363 File Offset: 0x0000A563
		public static Route MapOwinRoute(this RouteCollection routes, string routeUrl, RouteValueDictionary defaults, RouteValueDictionary constraints, RouteValueDictionary dataTokens, Action<IAppBuilder> startup)
		{
			return RouteCollectionExtensions.Add<Route>(routes, null, new Route(routeUrl, defaults, constraints, dataTokens, new OwinRouteHandler(startup)));
		}

		/// <summary>
		/// Provides a way to define routes for an OWIN pipeline.
		/// </summary>
		/// <param name="routes">The route collection.</param>
		/// <param name="routeName">The name of the route.</param>
		/// <param name="routeUrl">The URL pattern for the route.</param>
		/// <param name="startup">The method to initialize the pipeline that processes requests for the route.</param>
		// Token: 0x06000235 RID: 565 RVA: 0x0000C37D File Offset: 0x0000A57D
		public static Route MapOwinRoute(this RouteCollection routes, string routeName, string routeUrl, Action<IAppBuilder> startup)
		{
			return RouteCollectionExtensions.Add<Route>(routes, routeName, new Route(routeUrl, new OwinRouteHandler(startup)));
		}

		/// <summary>
		/// Provides a way to define routes for an OWIN pipeline.
		/// </summary>
		/// <param name="routes">The route collection.</param>
		/// <param name="routeName">The name of the route.</param>
		/// <param name="routeUrl">The URL pattern for the route.</param>
		/// <param name="defaults">The values to use if the URL does not contain all the parameters.</param>
		/// <param name="startup">The method to initialize the pipeline that processes requests for the route.</param>
		// Token: 0x06000236 RID: 566 RVA: 0x0000C392 File Offset: 0x0000A592
		public static Route MapOwinRoute(this RouteCollection routes, string routeName, string routeUrl, RouteValueDictionary defaults, Action<IAppBuilder> startup)
		{
			return RouteCollectionExtensions.Add<Route>(routes, routeName, new Route(routeUrl, defaults, new OwinRouteHandler(startup)));
		}

		/// <summary>
		/// Provides a way to define routes for an OWIN pipeline.
		/// </summary>
		/// <param name="routes">The route collection.</param>
		/// <param name="routeName">The name of the route.</param>
		/// <param name="routeUrl">The URL pattern for the route.</param>
		/// <param name="defaults">The values to use if the URL does not contain all the parameters.</param>
		/// <param name="constraints">A regular expression that specifies valid values for a URL parameter.</param>
		/// <param name="startup">The method to initialize the pipeline that processes requests for the route.</param>
		// Token: 0x06000237 RID: 567 RVA: 0x0000C3A9 File Offset: 0x0000A5A9
		public static Route MapOwinRoute(this RouteCollection routes, string routeName, string routeUrl, RouteValueDictionary defaults, RouteValueDictionary constraints, Action<IAppBuilder> startup)
		{
			return RouteCollectionExtensions.Add<Route>(routes, routeName, new Route(routeUrl, defaults, constraints, new OwinRouteHandler(startup)));
		}

		/// <summary>
		/// Provides a way to define routes for an OWIN pipeline.
		/// </summary>
		/// <param name="routes">The route collection.</param>
		/// <param name="routeName">The name of the route.</param>
		/// <param name="routeUrl">The URL pattern for the route.</param>
		/// <param name="defaults">The values to use if the URL does not contain all the parameters.</param>
		/// <param name="constraints">A regular expression that specifies valid values for a URL parameter.</param>
		/// <param name="dataTokens">Custom values that are passed to the route handler, but which are not used to determine whether the route matches a specific URL pattern. These values are passed to the route handler, where they can be used for processing the request.</param>
		/// <param name="startup">The method to initialize the pipeline that processes requests for the route.</param>
		// Token: 0x06000238 RID: 568 RVA: 0x0000C3C2 File Offset: 0x0000A5C2
		public static Route MapOwinRoute(this RouteCollection routes, string routeName, string routeUrl, RouteValueDictionary defaults, RouteValueDictionary constraints, RouteValueDictionary dataTokens, Action<IAppBuilder> startup)
		{
			return RouteCollectionExtensions.Add<Route>(routes, routeName, new Route(routeUrl, defaults, constraints, dataTokens, new OwinRouteHandler(startup)));
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000C3DD File Offset: 0x0000A5DD
		private static T Add<T>(RouteCollection routes, string name, T item) where T : RouteBase
		{
			if (string.IsNullOrEmpty(name))
			{
				routes.Add(item);
			}
			else
			{
				routes.Add(name, item);
			}
			return item;
		}
	}
}
