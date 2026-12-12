using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Properties;

namespace System.Web.Http.ExceptionHandling
{
	/// <summary>Provides extension methods for <see cref="T:System.Web.Http.ExceptionHandling.IExceptionHandler" />.</summary>
	// Token: 0x0200003B RID: 59
	public static class ExceptionHandlerExtensions
	{
		/// <summary>Calls an exception handler and determines the response handling it, if any.</summary>
		/// <returns>A task that, when completed, contains the response message to return when the exception is handled, or null when the exception remains unhandled.</returns>
		/// <param name="handler">The unhandled exception handler.</param>
		/// <param name="context">The exception context.</param>
		/// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
		// Token: 0x06000158 RID: 344 RVA: 0x00007170 File Offset: 0x00005370
		public static Task<HttpResponseMessage> HandleAsync(this IExceptionHandler handler, ExceptionContext context, CancellationToken cancellationToken)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			ExceptionHandlerContext exceptionHandlerContext = new ExceptionHandlerContext(context);
			return ExceptionHandlerExtensions.HandleAsyncCore(handler, exceptionHandlerContext, cancellationToken);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00007380 File Offset: 0x00005580
		private static async Task<HttpResponseMessage> HandleAsyncCore(IExceptionHandler handler, ExceptionHandlerContext context, CancellationToken cancellationToken)
		{
			await handler.HandleAsync(context, cancellationToken);
			IHttpActionResult result = context.Result;
			HttpResponseMessage httpResponseMessage;
			if (result == null)
			{
				httpResponseMessage = null;
			}
			else
			{
				HttpResponseMessage response = await result.ExecuteAsync(cancellationToken);
				if (response == null)
				{
					throw new InvalidOperationException(Error.Format(SRResources.TypeMethodMustNotReturnNull, new object[]
					{
						typeof(IHttpActionResult).Name,
						"ExecuteAsync"
					}));
				}
				httpResponseMessage = response;
			}
			return httpResponseMessage;
		}
	}
}
