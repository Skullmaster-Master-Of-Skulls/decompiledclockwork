using System;
using System.Web.Routing;
using System.Web.SessionState;

namespace System.Web.Mvc
{
	/// <summary>Defines the methods that are required for a controller factory.</summary>
	// Token: 0x020001E2 RID: 482
	public interface IControllerFactory
	{
		/// <summary>Creates the specified controller by using the specified request context.</summary>
		/// <returns>The controller.</returns>
		/// <param name="requestContext">The request context.</param>
		/// <param name="controllerName">The name of the controller.</param>
		// Token: 0x06000E7E RID: 3710
		IController CreateController(RequestContext requestContext, string controllerName);

		/// <summary>Gets the controller's session behavior.</summary>
		/// <returns>The controller's session behavior.</returns>
		/// <param name="requestContext">The request context.</param>
		/// <param name="controllerName">The name of the controller whose session behavior you want to get.</param>
		// Token: 0x06000E7F RID: 3711
		SessionStateBehavior GetControllerSessionBehavior(RequestContext requestContext, string controllerName);

		/// <summary>Releases the specified controller.</summary>
		/// <param name="controller">The controller.</param>
		// Token: 0x06000E80 RID: 3712
		void ReleaseController(IController controller);
	}
}
