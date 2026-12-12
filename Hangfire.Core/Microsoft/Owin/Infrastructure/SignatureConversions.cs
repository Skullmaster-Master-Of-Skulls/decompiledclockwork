using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Owin.Builder;
using Owin;

namespace Microsoft.Owin.Infrastructure
{
	// Token: 0x02000172 RID: 370
	internal static class SignatureConversions
	{
		// Token: 0x06000A42 RID: 2626 RVA: 0x00020BF4 File Offset: 0x0001EDF4
		public static void AddConversions(IAppBuilder app)
		{
			app.AddSignatureConversion<Func<IDictionary<string, object>, Task>, OwinMiddleware>(new Func<Func<IDictionary<string, object>, Task>, OwinMiddleware>(SignatureConversions.Conversion1));
			app.AddSignatureConversion<OwinMiddleware, Func<IDictionary<string, object>, Task>>(new Func<OwinMiddleware, Func<IDictionary<string, object>, Task>>(SignatureConversions.Conversion2));
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x00020C1C File Offset: 0x0001EE1C
		private static OwinMiddleware Conversion1(Func<IDictionary<string, object>, Task> next)
		{
			return new AppFuncTransition(next);
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x00020C24 File Offset: 0x0001EE24
		private static Func<IDictionary<string, object>, Task> Conversion2(OwinMiddleware next)
		{
			return new Func<IDictionary<string, object>, Task>(new OwinMiddlewareTransition(next).Invoke);
		}
	}
}
