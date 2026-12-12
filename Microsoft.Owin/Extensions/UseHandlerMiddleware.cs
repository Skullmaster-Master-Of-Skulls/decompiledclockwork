using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Extensions
{
	/// <summary>
	/// Represents a middleware for executing in-line function middleware.
	/// </summary>
	// Token: 0x02000003 RID: 3
	public class UseHandlerMiddleware
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.Extensions.UseHandlerMiddleware" /> class.
		/// </summary>
		/// <param name="next">The pointer to next middleware.</param>
		/// <param name="handler">A function that handles all requests.</param>
		// Token: 0x06000004 RID: 4 RVA: 0x0000216B File Offset: 0x0000036B
		public UseHandlerMiddleware(Func<IDictionary<string, object>, Task> next, Func<IOwinContext, Task> handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			this._next = next;
			this._handler = handler;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.Extensions.UseHandlerMiddleware" /> class.
		/// </summary>
		/// <param name="next">The pointer to next middleware.</param>
		/// <param name="handler">A function that handles the request or calls the given next function.</param>
		// Token: 0x06000005 RID: 5 RVA: 0x00002204 File Offset: 0x00000404
		public UseHandlerMiddleware(Func<IDictionary<string, object>, Task> next, Func<IOwinContext, Func<Task>, Task> handler)
		{
			UseHandlerMiddleware <>4__this = this;
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			this._next = next;
			this._handler = (IOwinContext context) => handler(context, () => <>4__this._next(context.Environment));
		}

		/// <summary>
		/// Invokes the handler for processing the request.
		/// </summary>
		/// <param name="environment">The OWIN context.</param>
		/// <returns>The <see cref="T:System.Threading.Tasks.Task" /> object that represents the request operation.</returns>
		// Token: 0x06000006 RID: 6 RVA: 0x00002260 File Offset: 0x00000460
		public Task Invoke(IDictionary<string, object> environment)
		{
			IOwinContext owinContext = new OwinContext(environment);
			return this._handler(owinContext);
		}

		// Token: 0x04000001 RID: 1
		private readonly Func<IDictionary<string, object>, Task> _next;

		// Token: 0x04000002 RID: 2
		private readonly Func<IOwinContext, Task> _handler;
	}
}
