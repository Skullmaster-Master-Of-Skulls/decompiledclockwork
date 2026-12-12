using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Infrastructure
{
	// Token: 0x02000170 RID: 368
	internal sealed class AppFuncTransition : OwinMiddleware
	{
		// Token: 0x06000A3E RID: 2622 RVA: 0x00020B9C File Offset: 0x0001ED9C
		public AppFuncTransition(Func<IDictionary<string, object>, Task> next)
			: base(null)
		{
			this._next = next;
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x00020BAC File Offset: 0x0001EDAC
		public override Task Invoke(IOwinContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return this._next(context.Environment);
		}

		// Token: 0x04000324 RID: 804
		private readonly Func<IDictionary<string, object>, Task> _next;
	}
}
