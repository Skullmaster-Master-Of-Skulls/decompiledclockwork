using System;

namespace System.Web.Mvc.Async
{
	/// <summary>Defines the interface for an action invoker, which is used to invoke an asynchronous action in response to an HTTP request.</summary>
	// Token: 0x020000EB RID: 235
	public interface IAsyncActionInvoker : IActionInvoker
	{
		/// <summary>Invokes the specified action.</summary>
		/// <returns>The status of the asynchronous result.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="actionName">The name of the asynchronous action.</param>
		/// <param name="callback">The callback method.</param>
		/// <param name="state">The state.</param>
		// Token: 0x06000619 RID: 1561
		IAsyncResult BeginInvokeAction(ControllerContext controllerContext, string actionName, AsyncCallback callback, object state);

		/// <summary>Cancels the asynchronous action.</summary>
		/// <returns>true if the asynchronous method could be canceled; otherwise, false.</returns>
		/// <param name="asyncResult">The asynchronous result.</param>
		// Token: 0x0600061A RID: 1562
		bool EndInvokeAction(IAsyncResult asyncResult);
	}
}
