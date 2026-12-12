using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Extensions
{
	// Token: 0x0200013A RID: 314
	internal class UseHandlerMiddleware
	{
		// Token: 0x06000854 RID: 2132 RVA: 0x0001C834 File Offset: 0x0001AA34
		public UseHandlerMiddleware(Func<IDictionary<string, object>, Task> next, Func<IOwinContext, Task> handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			this._next = next;
			this._handler = handler;
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x0001C85C File Offset: 0x0001AA5C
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

		// Token: 0x06000856 RID: 2134 RVA: 0x0001C8C0 File Offset: 0x0001AAC0
		public Task Invoke(IDictionary<string, object> environment)
		{
			IOwinContext owinContext = new OwinContext(environment);
			return this._handler(owinContext);
		}

		// Token: 0x040002B6 RID: 694
		private readonly Func<IDictionary<string, object>, Task> _next;

		// Token: 0x040002B7 RID: 695
		private readonly Func<IOwinContext, Task> _handler;
	}
}
