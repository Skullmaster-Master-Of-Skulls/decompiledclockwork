using System;

namespace System.Web.Mvc
{
	/// <summary>Defines the contract for an action invoker, which is used to invoke an action in response to an HTTP request.</summary>
	// Token: 0x020000E9 RID: 233
	public interface IActionInvoker
	{
		/// <summary>Invokes the specified action by using the specified controller context.</summary>
		/// <returns>true if the action was found; otherwise, false.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="actionName">The name of the action.</param>
		// Token: 0x060005FA RID: 1530
		bool InvokeAction(ControllerContext controllerContext, string actionName);
	}
}
