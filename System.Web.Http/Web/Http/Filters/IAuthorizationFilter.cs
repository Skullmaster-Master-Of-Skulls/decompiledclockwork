using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;

namespace System.Web.Http.Filters
{
	/// <summary>Defines the methods that are required for an authorization filter.</summary>
	// Token: 0x020000E4 RID: 228
	public interface IAuthorizationFilter : IFilter
	{
		/// <summary>Executes the authorization filter to synchronize.</summary>
		/// <returns>The authorization filter to synchronize.</returns>
		/// <param name="actionContext">The action context.</param>
		/// <param name="cancellationToken">The cancellation token associated with the filter.</param>
		/// <param name="continuation">The continuation.</param>
		// Token: 0x0600058C RID: 1420
		Task<HttpResponseMessage> ExecuteAuthorizationFilterAsync(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation);
	}
}
