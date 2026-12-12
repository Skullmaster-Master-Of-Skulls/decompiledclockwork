using System;
using System.Web.Routing;

namespace System.Web.Mvc
{
	/// <summary>Provides fine-grained control over how controllers are instantiated using dependency injection.</summary>
	// Token: 0x020000B9 RID: 185
	public interface IControllerActivator
	{
		/// <summary>When implemented in a class, creates a controller.</summary>
		/// <returns>The created controller.</returns>
		/// <param name="requestContext">The request context.</param>
		/// <param name="controllerType">The controller type.</param>
		// Token: 0x060004F7 RID: 1271
		IController Create(RequestContext requestContext, Type controllerType);
	}
}
