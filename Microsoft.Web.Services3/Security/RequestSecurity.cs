using System;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200018C RID: 396
	internal class RequestSecurity
	{
		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x00037592 File Offset: 0x00036592
		public Security Security
		{
			get
			{
				return this.security;
			}
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x0003759A File Offset: 0x0003659A
		public RequestSecurity(Security security)
		{
			if (security == null)
			{
				throw new ArgumentNullException("security");
			}
			this.security = security;
		}

		// Token: 0x04000799 RID: 1945
		private Security security;
	}
}
