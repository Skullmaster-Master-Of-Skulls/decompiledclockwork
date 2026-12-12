using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Infrastructure
{
	/// <summary>
	/// Converts between an OwinMiddlware and an <typeref name="Func&lt;IDictionary&lt;string,object&gt;, Task&gt;" />.
	/// </summary>
	// Token: 0x02000046 RID: 70
	internal sealed class AppFuncTransition : OwinMiddleware
	{
		/// <summary>
		///
		/// </summary>
		/// <param name="next"></param>
		// Token: 0x060001FD RID: 509 RVA: 0x00006D3F File Offset: 0x00004F3F
		public AppFuncTransition(Func<IDictionary<string, object>, Task> next)
			: base(null)
		{
			this._next = next;
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="context"></param>
		/// <returns></returns>
		// Token: 0x060001FE RID: 510 RVA: 0x00006D4F File Offset: 0x00004F4F
		public override Task Invoke(IOwinContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return this._next(context.Environment);
		}

		// Token: 0x040000BB RID: 187
		private readonly Func<IDictionary<string, object>, Task> _next;
	}
}
