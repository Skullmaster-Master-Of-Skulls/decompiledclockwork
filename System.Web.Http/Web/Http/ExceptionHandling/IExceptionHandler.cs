using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.ExceptionHandling
{
	/// <summary>Defines an unhandled exception handler.</summary>
	// Token: 0x0200003D RID: 61
	public interface IExceptionHandler
	{
		/// <summary>Process an unhandled exception, either allowing it to propagate or handling it by providing a response message to return instead.</summary>
		/// <returns>A task representing the asynchronous exception handling operation.</returns>
		/// <param name="context">The exception handler context.</param>
		/// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
		// Token: 0x0600015F RID: 351
		Task HandleAsync(ExceptionHandlerContext context, CancellationToken cancellationToken);
	}
}
