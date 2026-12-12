using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;

namespace System.Web.Http.Filters
{
	/// <summary>Defines the methods that are used in an action filter.</summary>
	// Token: 0x020000F0 RID: 240
	public interface IActionFilter : IFilter
	{
		/// <summary>Executes the filter action asynchronously.</summary>
		/// <returns>The newly created task for this operation.</returns>
		/// <param name="actionContext">The action context.</param>
		/// <param name="cancellationToken">The cancellation token assigned for this task.</param>
		/// <param name="continuation">The delegate function to continue after the action method is invoked.</param>
		// Token: 0x060005FE RID: 1534
		Task<HttpResponseMessage> ExecuteActionFilterAsync(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation);
	}
}
