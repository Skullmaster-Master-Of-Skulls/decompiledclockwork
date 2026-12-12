using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Controllers
{
	/// <summary>Contains method that is used to invoke HTTP operation.</summary>
	// Token: 0x020000E1 RID: 225
	public interface IHttpActionInvoker
	{
		/// <summary>Executes asynchronously the HTTP operation.</summary>
		/// <returns>The newly started task.</returns>
		/// <param name="actionContext">The execution context.</param>
		/// <param name="cancellationToken">The cancellation token assigned for the HTTP operation.</param>
		// Token: 0x06000583 RID: 1411
		Task<HttpResponseMessage> InvokeActionAsync(HttpActionContext actionContext, CancellationToken cancellationToken);
	}
}
