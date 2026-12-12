using System;
using System.Collections.Generic;
using System.Web.Http.Controllers;

namespace System.Web.Http.Routing
{
	/// <summary>Defines a provider for routes that directly target action descriptors (attribute routes).</summary>
	// Token: 0x02000010 RID: 16
	public interface IDirectRouteProvider
	{
		/// <summary>Gets the direct routes for a controller.</summary>
		/// <returns>A set of route entries for the controller.</returns>
		/// <param name="controllerDescriptor">The controller descriptor.</param>
		/// <param name="actionDescriptors">The action descriptors.</param>
		/// <param name="constraintResolver">The inline constraint resolver.</param>
		// Token: 0x0600007C RID: 124
		IReadOnlyList<RouteEntry> GetDirectRoutes(HttpControllerDescriptor controllerDescriptor, IReadOnlyList<HttpActionDescriptor> actionDescriptors, IInlineConstraintResolver constraintResolver);
	}
}
