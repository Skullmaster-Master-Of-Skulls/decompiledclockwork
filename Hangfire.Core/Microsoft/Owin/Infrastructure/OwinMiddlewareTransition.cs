using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Infrastructure
{
	// Token: 0x02000171 RID: 369
	internal sealed class OwinMiddlewareTransition
	{
		// Token: 0x06000A40 RID: 2624 RVA: 0x00020BD0 File Offset: 0x0001EDD0
		public OwinMiddlewareTransition(OwinMiddleware next)
		{
			this._next = next;
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x00020BE0 File Offset: 0x0001EDE0
		public Task Invoke(IDictionary<string, object> environment)
		{
			return this._next.Invoke(new OwinContext(environment));
		}

		// Token: 0x04000325 RID: 805
		private readonly OwinMiddleware _next;
	}
}
