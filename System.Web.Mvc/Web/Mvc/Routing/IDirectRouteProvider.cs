using System;
using System.Collections.Generic;

namespace System.Web.Mvc.Routing
{
	/// <summary>Defines a provider for routes that directly target action descriptors (attribute routes).</summary>
	// Token: 0x0200003D RID: 61
	public interface IDirectRouteProvider
	{
		/// <summary>Gets the direct routes for a controller.</summary>
		/// <returns>A set of route entries for the controller.</returns>
		/// <param name="controllerDescriptor">The controller descriptor.</param>
		/// <param name="actionDescriptors">The action descriptors.</param>
		/// <param name="constraintResolver">The inline constraint resolver.</param>
		// Token: 0x06000127 RID: 295
		IReadOnlyList<RouteEntry> GetDirectRoutes(ControllerDescriptor controllerDescriptor, IReadOnlyList<ActionDescriptor> actionDescriptors, IInlineConstraintResolver constraintResolver);
	}
}
