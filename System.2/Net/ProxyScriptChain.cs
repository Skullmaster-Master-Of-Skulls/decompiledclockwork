using System;

namespace System.Net
{
	// Token: 0x020001E0 RID: 480
	internal class ProxyScriptChain : ProxyChain
	{
		// Token: 0x060012B8 RID: 4792 RVA: 0x00063479 File Offset: 0x00061679
		internal ProxyScriptChain(WebProxy proxy, Uri destination)
			: base(destination)
		{
			this.m_Proxy = proxy;
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x0006348C File Offset: 0x0006168C
		protected override bool GetNextProxy(out Uri proxy)
		{
			if (this.m_CurrentIndex < 0)
			{
				proxy = null;
				return false;
			}
			if (this.m_CurrentIndex == 0)
			{
				this.m_ScriptProxies = this.m_Proxy.GetProxiesAuto(base.Destination, ref this.m_SyncStatus);
			}
			if (this.m_ScriptProxies == null || this.m_CurrentIndex >= this.m_ScriptProxies.Length)
			{
				proxy = this.m_Proxy.GetProxyAutoFailover(base.Destination);
				this.m_CurrentIndex = -1;
				return true;
			}
			Uri[] scriptProxies = this.m_ScriptProxies;
			int currentIndex = this.m_CurrentIndex;
			this.m_CurrentIndex = currentIndex + 1;
			proxy = scriptProxies[currentIndex];
			return true;
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x0006351B File Offset: 0x0006171B
		internal override void Abort()
		{
			this.m_Proxy.AbortGetProxiesAuto(ref this.m_SyncStatus);
		}

		// Token: 0x04001505 RID: 5381
		private WebProxy m_Proxy;

		// Token: 0x04001506 RID: 5382
		private Uri[] m_ScriptProxies;

		// Token: 0x04001507 RID: 5383
		private int m_CurrentIndex;

		// Token: 0x04001508 RID: 5384
		private int m_SyncStatus;
	}
}
