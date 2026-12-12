using System;

namespace System.Net
{
	// Token: 0x020001E2 RID: 482
	internal class StaticProxy : ProxyChain
	{
		// Token: 0x060012BD RID: 4797 RVA: 0x0006354E File Offset: 0x0006174E
		internal StaticProxy(Uri destination, Uri proxy)
			: base(destination)
		{
			if (proxy == null)
			{
				throw new ArgumentNullException("proxy");
			}
			this.m_Proxy = proxy;
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x00063572 File Offset: 0x00061772
		protected override bool GetNextProxy(out Uri proxy)
		{
			proxy = this.m_Proxy;
			if (proxy == null)
			{
				return false;
			}
			this.m_Proxy = null;
			return true;
		}

		// Token: 0x0400150A RID: 5386
		private Uri m_Proxy;
	}
}
