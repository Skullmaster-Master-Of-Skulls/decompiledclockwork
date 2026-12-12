using System;

namespace System.Net
{
	// Token: 0x020001E1 RID: 481
	internal class DirectProxy : ProxyChain
	{
		// Token: 0x060012BB RID: 4795 RVA: 0x0006352E File Offset: 0x0006172E
		internal DirectProxy(Uri destination)
			: base(destination)
		{
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x00063537 File Offset: 0x00061737
		protected override bool GetNextProxy(out Uri proxy)
		{
			proxy = null;
			if (this.m_ProxyRetrieved)
			{
				return false;
			}
			this.m_ProxyRetrieved = true;
			return true;
		}

		// Token: 0x04001509 RID: 5385
		private bool m_ProxyRetrieved;
	}
}
