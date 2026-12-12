using System;

namespace System.Web.Mvc
{
	/// <summary>Represents the result of an action method.</summary>
	// Token: 0x020000DB RID: 219
	public abstract class ActionResult
	{
		/// <summary>Enables processing of the result of an action method by a custom type that inherits from the <see cref="T:System.Web.Mvc.ActionResult" /> class.</summary>
		/// <param name="context">The context in which the result is executed. The context information includes the controller, HTTP content, request context, and route data.</param>
		// Token: 0x060005AF RID: 1455
		public abstract void ExecuteResult(ControllerContext context);
	}
}
