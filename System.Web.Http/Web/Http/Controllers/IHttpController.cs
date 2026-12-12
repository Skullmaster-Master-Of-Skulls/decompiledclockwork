using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Controllers
{
	/// <summary>Represents an HTTP controller.</summary>
	// Token: 0x0200012D RID: 301
	public interface IHttpController
	{
		/// <summary>Executes the controller for synchronization.</summary>
		/// <returns>The controller.</returns>
		/// <param name="controllerContext">The current context for a test controller.</param>
		/// <param name="cancellationToken">The notification that cancels the operation.</param>
		// Token: 0x06000774 RID: 1908
		Task<HttpResponseMessage> ExecuteAsync(HttpControllerContext controllerContext, CancellationToken cancellationToken);
	}
}
