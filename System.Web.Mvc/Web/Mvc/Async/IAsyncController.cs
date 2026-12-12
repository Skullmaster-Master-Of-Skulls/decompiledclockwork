using System;
using System.Web.Routing;

namespace System.Web.Mvc.Async
{
	/// <summary>Defines the methods that are required for an asynchronous controller.</summary>
	// Token: 0x02000101 RID: 257
	public interface IAsyncController : IController
	{
		/// <summary>Executes the specified request context.</summary>
		/// <returns>The status of the asynchronous operation.</returns>
		/// <param name="requestContext">The request context.</param>
		/// <param name="callback">The asynchronous callback method.</param>
		/// <param name="state">The state.</param>
		// Token: 0x0600068E RID: 1678
		IAsyncResult BeginExecute(RequestContext requestContext, AsyncCallback callback, object state);

		/// <summary>Ends the asynchronous operation.</summary>
		/// <param name="asyncResult">The asynchronous result.</param>
		// Token: 0x0600068F RID: 1679
		void EndExecute(IAsyncResult asyncResult);
	}
}
