using System;

namespace System.Net
{
	// Token: 0x020001AE RID: 430
	[Serializable]
	internal sealed class EmptyWebProxy : IAutoWebProxy, IWebProxy
	{
		// Token: 0x060010E2 RID: 4322 RVA: 0x0005B86A File Offset: 0x00059A6A
		public Uri GetProxy(Uri uri)
		{
			return uri;
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x0005B86D File Offset: 0x00059A6D
		public bool IsBypassed(Uri uri)
		{
			return true;
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x060010E4 RID: 4324 RVA: 0x0005B870 File Offset: 0x00059A70
		// (set) Token: 0x060010E5 RID: 4325 RVA: 0x0005B878 File Offset: 0x00059A78
		public ICredentials Credentials
		{
			get
			{
				return this.m_credentials;
			}
			set
			{
				this.m_credentials = value;
			}
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x0005B881 File Offset: 0x00059A81
		ProxyChain IAutoWebProxy.GetProxies(Uri destination)
		{
			return new DirectProxy(destination);
		}

		// Token: 0x040013D6 RID: 5078
		[NonSerialized]
		private ICredentials m_credentials;
	}
}
