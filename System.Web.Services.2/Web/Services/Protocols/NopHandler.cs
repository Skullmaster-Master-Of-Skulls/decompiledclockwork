using System;

namespace System.Web.Services.Protocols
{
	// Token: 0x0200012C RID: 300
	internal class NopHandler : IHttpHandler
	{
		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x00007222 File Offset: 0x00005422
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x0000722D File Offset: 0x0000542D
		public void ProcessRequest(HttpContext context)
		{
		}
	}
}
