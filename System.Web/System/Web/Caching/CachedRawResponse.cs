using System;

namespace System.Web.Caching
{
	// Token: 0x02000897 RID: 2199
	internal class CachedRawResponse
	{
		// Token: 0x0600671F RID: 26399 RVA: 0x0016BF05 File Offset: 0x0016A105
		internal CachedRawResponse(HttpRawResponse rawResponse, HttpCachePolicySettings settings, string kernelCacheUrl, Guid cachedVaryId)
		{
			this._rawResponse = rawResponse;
			this._settings = settings;
			this._kernelCacheUrl = kernelCacheUrl;
			this._cachedVaryId = cachedVaryId;
		}

		// Token: 0x04003548 RID: 13640
		internal Guid _cachedVaryId;

		// Token: 0x04003549 RID: 13641
		internal readonly HttpRawResponse _rawResponse;

		// Token: 0x0400354A RID: 13642
		internal readonly HttpCachePolicySettings _settings;

		// Token: 0x0400354B RID: 13643
		internal readonly string _kernelCacheUrl;
	}
}
