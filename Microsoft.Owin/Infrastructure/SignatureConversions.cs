using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Owin.Builder;
using Owin;

namespace Microsoft.Owin.Infrastructure
{
	/// <summary>
	/// Adds adapters between <typeref name="Func&lt;IDictionary&lt;string,object&gt;, Task&gt;" /> and OwinMiddleware.
	/// </summary>
	// Token: 0x02000048 RID: 72
	public static class SignatureConversions
	{
		/// <summary>
		/// Adds adapters between <typeref name="Func&lt;IDictionary&lt;string,object&gt;, Task&gt;" /> and OwinMiddleware.
		/// </summary>
		/// <param name="app"></param>
		// Token: 0x06000201 RID: 513 RVA: 0x00006D92 File Offset: 0x00004F92
		public static void AddConversions(IAppBuilder app)
		{
			app.AddSignatureConversion<Func<IDictionary<string, object>, Task>, OwinMiddleware>(new Func<Func<IDictionary<string, object>, Task>, OwinMiddleware>(SignatureConversions.Conversion1));
			app.AddSignatureConversion<OwinMiddleware, Func<IDictionary<string, object>, Task>>(new Func<OwinMiddleware, Func<IDictionary<string, object>, Task>>(SignatureConversions.Conversion2));
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00006DB8 File Offset: 0x00004FB8
		private static OwinMiddleware Conversion1(Func<IDictionary<string, object>, Task> next)
		{
			return new AppFuncTransition(next);
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00006DC0 File Offset: 0x00004FC0
		private static Func<IDictionary<string, object>, Task> Conversion2(OwinMiddleware next)
		{
			return new Func<IDictionary<string, object>, Task>(new OwinMiddlewareTransition(next).Invoke);
		}
	}
}
