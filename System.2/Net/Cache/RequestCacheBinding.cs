using System;

namespace System.Net.Cache
{
	// Token: 0x02000310 RID: 784
	internal class RequestCacheBinding
	{
		// Token: 0x06001BFE RID: 7166 RVA: 0x00085920 File Offset: 0x00083B20
		internal RequestCacheBinding(RequestCache requestCache, RequestCacheValidator cacheValidator, RequestCachePolicy policy)
		{
			this.m_RequestCache = requestCache;
			this.m_CacheValidator = cacheValidator;
			this.m_Policy = policy;
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06001BFF RID: 7167 RVA: 0x0008593D File Offset: 0x00083B3D
		internal RequestCache Cache
		{
			get
			{
				return this.m_RequestCache;
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06001C00 RID: 7168 RVA: 0x00085945 File Offset: 0x00083B45
		internal RequestCacheValidator Validator
		{
			get
			{
				return this.m_CacheValidator;
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06001C01 RID: 7169 RVA: 0x0008594D File Offset: 0x00083B4D
		internal RequestCachePolicy Policy
		{
			get
			{
				return this.m_Policy;
			}
		}

		// Token: 0x04001B37 RID: 6967
		private RequestCache m_RequestCache;

		// Token: 0x04001B38 RID: 6968
		private RequestCacheValidator m_CacheValidator;

		// Token: 0x04001B39 RID: 6969
		private RequestCachePolicy m_Policy;
	}
}
