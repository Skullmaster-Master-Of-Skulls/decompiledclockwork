using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Infrastructure
{
	/// <summary>
	/// Transitions between <typeref name="Func&lt;IDictionary&lt;string,object&gt;, Task&gt;" /> and OwinMiddleware.
	/// </summary>
	// Token: 0x02000047 RID: 71
	internal sealed class OwinMiddlewareTransition
	{
		/// <summary>
		///
		/// </summary>
		/// <param name="next"></param>
		// Token: 0x060001FF RID: 511 RVA: 0x00006D70 File Offset: 0x00004F70
		public OwinMiddlewareTransition(OwinMiddleware next)
		{
			this._next = next;
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="environment">OWIN environment dictionary which stores state information about the request, response and relevant server state.</param>
		/// <returns></returns>
		// Token: 0x06000200 RID: 512 RVA: 0x00006D7F File Offset: 0x00004F7F
		public Task Invoke(IDictionary<string, object> environment)
		{
			return this._next.Invoke(new OwinContext(environment));
		}

		// Token: 0x040000BC RID: 188
		private readonly OwinMiddleware _next;
	}
}
