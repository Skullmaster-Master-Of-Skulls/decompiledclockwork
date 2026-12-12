using System;

namespace System.Web.Http.Routing
{
	/// <summary>Defines a factory that creates a route directly to a set of action descriptors (an attribute route).</summary>
	// Token: 0x0200000F RID: 15
	public interface IDirectRouteFactory
	{
		/// <summary>Creates a direct route entry.</summary>
		/// <returns>The direct route entry.</returns>
		/// <param name="context">The context to use to create the route.</param>
		// Token: 0x0600007B RID: 123
		RouteEntry CreateRoute(DirectRouteFactoryContext context);
	}
}
