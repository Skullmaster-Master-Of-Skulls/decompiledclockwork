using System;
using System.Threading.Tasks;

namespace Microsoft.Owin
{
	// Token: 0x0200016F RID: 367
	internal abstract class OwinMiddleware
	{
		// Token: 0x06000A3A RID: 2618 RVA: 0x00020B78 File Offset: 0x0001ED78
		protected OwinMiddleware(OwinMiddleware next)
		{
			this.Next = next;
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x00020B88 File Offset: 0x0001ED88
		// (set) Token: 0x06000A3C RID: 2620 RVA: 0x00020B90 File Offset: 0x0001ED90
		protected OwinMiddleware Next { get; set; }

		// Token: 0x06000A3D RID: 2621
		public abstract Task Invoke(IOwinContext context);
	}
}
