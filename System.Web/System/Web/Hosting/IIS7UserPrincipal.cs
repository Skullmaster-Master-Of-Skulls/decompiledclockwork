using System;
using System.Security.Principal;

namespace System.Web.Hosting
{
	// Token: 0x020007AF RID: 1967
	internal sealed class IIS7UserPrincipal : IPrincipal
	{
		// Token: 0x06005DAB RID: 23979 RVA: 0x0014491E File Offset: 0x00142B1E
		internal IIS7UserPrincipal(IIS7WorkerRequest wr, IIdentity identity)
		{
			this._wr = wr;
			this._identity = identity;
		}

		// Token: 0x17001B53 RID: 6995
		// (get) Token: 0x06005DAC RID: 23980 RVA: 0x00144934 File Offset: 0x00142B34
		public IIdentity Identity
		{
			get
			{
				return this._identity;
			}
		}

		// Token: 0x06005DAD RID: 23981 RVA: 0x0014493C File Offset: 0x00142B3C
		public bool IsInRole(string role)
		{
			return this._wr.IsUserInRole(role);
		}

		// Token: 0x0400312F RID: 12591
		private IIdentity _identity;

		// Token: 0x04003130 RID: 12592
		private IIS7WorkerRequest _wr;
	}
}
