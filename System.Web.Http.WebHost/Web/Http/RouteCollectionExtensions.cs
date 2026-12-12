using System;
using System.ComponentModel;
using System.Net.Http;
using System.Web.Http.Routing;
using System.Web.Http.WebHost.Routing;
using System.Web.Routing;

namespace System.Web.Http
{
	/// <summary> Extension methods for <see cref="T:System.Web.Routing.RouteCollection" /></summary>
	// Token: 0x02000028 RID: 40
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class RouteCollectionExtensions
	{
		/// <summary>Maps the specified route template.</summary>
		/// <returns>A reference to the mapped route.</returns>
		/// <param name="routes">A collection of routes for the application.</param>
		/// <param name="name">The name of the route to map.</param>
		/// <param name="routeTemplate">The route template for the route.</param>
		// Token: 0x06000120 RID: 288 RVA: 0x00006BD0 File Offset: 0x00004DD0
		public static Route MapHttpRoute(this RouteCollection routes, string name, string routeTemplate)
		{
			return routes.MapHttpRoute(name, routeTemplate, null, null, null);
		}

		/// <summary>Maps the specified route template and sets default route.</summary>
		/// <returns>A reference to the mapped route.</returns>
		/// <param name="routes">A collection of routes for the application.</param>
		/// <param name="name">The name of the route to map.</param>
		/// <param name="routeTemplate">The route template for the route.</param>
		/// <param name="defaults">An object that contains default route values.</param>
		// Token: 0x06000121 RID: 289 RVA: 0x00006BDD File Offset: 0x00004DDD
		public static Route MapHttpRoute(this RouteCollection routes, string name, string routeTemplate, object defaults)
		{
			return routes.MapHttpRoute(name, routeTemplate, defaults, null, null);
		}

		/// <summary>Maps the specified route template and sets default route values and constraints.</summary>
		/// <returns>A reference to the mapped route.</returns>
		/// <param name="routes">A collection of routes for the application.</param>
		/// <param name="name">The name of the route to map.</param>
		/// <param name="routeTemplate">The route template for the route.</param>
		/// <param name="defaults">An object that contains default route values.</param>
		/// <param name="constraints">A set of expressions that specify values for routeTemplate.</param>
		// Token: 0x06000122 RID: 290 RVA: 0x00006BEA File Offset: 0x00004DEA
		public static Route MapHttpRoute(this RouteCollection routes, string name, string routeTemplate, object defaults, object constraints)
		{
			return routes.MapHttpRoute(name, routeTemplate, defaults, constraints, null);
		}

		/// <summary>Maps the specified route template and sets default route values, constraints,  and end-point message handler.</summary>
		/// <returns>A reference to the mapped route.</returns>
		/// <param name="routes">A collection of routes for the application.</param>
		/// <param name="name">The name of the route to map.</param>
		/// <param name="routeTemplate">The route template for the route.</param>
		/// <param name="defaults">An object that contains default route values.</param>
		/// <param name="constraints">A set of expressions that specify values for routeTemplate.</param>
		/// <param name="handler">The handler to which the request will be dispatched.</param>
		// Token: 0x06000123 RID: 291 RVA: 0x00006BF8 File Offset: 0x00004DF8
		public static Route MapHttpRoute(this RouteCollection routes, string name, string routeTemplate, object defaults, object constraints, HttpMessageHandler handler)
		{
			if (routes == null)
			{
				throw Error.ArgumentNull("routes");
			}
			HttpRouteValueDictionary httpRouteValueDictionary = new HttpRouteValueDictionary(defaults);
			HttpRouteValueDictionary httpRouteValueDictionary2 = new HttpRouteValueDictionary(constraints);
			HostedHttpRoute hostedHttpRoute = (HostedHttpRoute)GlobalConfiguration.Configuration.Routes.CreateRoute(routeTemplate, httpRouteValueDictionary, httpRouteValueDictionary2, null, handler);
			Route originalRoute = hostedHttpRoute.OriginalRoute;
			routes.Add(name, originalRoute);
			return originalRoute;
		}
	}
}
