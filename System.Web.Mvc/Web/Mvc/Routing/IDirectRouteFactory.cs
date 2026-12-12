using System;

namespace System.Web.Mvc.Routing
{
	/// <summary>Defines a factory that creates a route directly to a set of action descriptors (an attribute route).</summary>
	// Token: 0x0200000A RID: 10
	public interface IDirectRouteFactory
	{
		/// <summary>Creates a direct route entry.</summary>
		/// <returns>The direct route entry.</returns>
		/// <param name="context">The context to use to create the route.</param>
		// Token: 0x06000054 RID: 84
		RouteEntry CreateRoute(DirectRouteFactoryContext context);
	}
}
