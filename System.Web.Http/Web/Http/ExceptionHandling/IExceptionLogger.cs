using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.ExceptionHandling
{
	/// <summary>Defines an unhandled exception logger.</summary>
	// Token: 0x02000038 RID: 56
	public interface IExceptionLogger
	{
		/// <summary>Logs an unhandled exception.</summary>
		/// <returns>A task representing the asynchronous exception logging operation.</returns>
		/// <param name="context">The exception logger context.</param>
		/// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
		// Token: 0x0600014E RID: 334
		Task LogAsync(ExceptionLoggerContext context, CancellationToken cancellationToken);
	}
}
