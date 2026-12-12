using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.ExceptionHandling
{
	/// <summary>Provides extension methods for <see cref="T:System.Web.Http.ExceptionHandling.IExceptionLogger" />.</summary>
	// Token: 0x02000042 RID: 66
	public static class ExceptionLoggerExtensions
	{
		/// <summary>Calls an exception logger.</summary>
		/// <returns>A task representing the asynchronous exception logging operation.</returns>
		/// <param name="logger">The unhandled exception logger.</param>
		/// <param name="context">The exception context.</param>
		/// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
		// Token: 0x06000182 RID: 386 RVA: 0x0000781C File Offset: 0x00005A1C
		public static Task LogAsync(this IExceptionLogger logger, ExceptionContext context, CancellationToken cancellationToken)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			ExceptionLoggerContext exceptionLoggerContext = new ExceptionLoggerContext(context);
			return logger.LogAsync(exceptionLoggerContext, cancellationToken);
		}
	}
}
