using System;

namespace System.Web.Caching
{
	// Token: 0x02000885 RID: 2181
	internal class DependencyCacheEntry
	{
		// Token: 0x17001CB8 RID: 7352
		// (get) Token: 0x0600669A RID: 26266 RVA: 0x00169407 File Offset: 0x00167607
		internal string ProviderName
		{
			get
			{
				return this._providerName;
			}
		}

		// Token: 0x17001CB9 RID: 7353
		// (get) Token: 0x0600669B RID: 26267 RVA: 0x0016940F File Offset: 0x0016760F
		internal string OutputCacheEntryKey
		{
			get
			{
				return this._outputCacheEntryKey;
			}
		}

		// Token: 0x17001CBA RID: 7354
		// (get) Token: 0x0600669C RID: 26268 RVA: 0x00169417 File Offset: 0x00167617
		internal string KernelCacheEntryKey
		{
			get
			{
				return this._kernelCacheEntryKey;
			}
		}

		// Token: 0x0600669D RID: 26269 RVA: 0x0016941F File Offset: 0x0016761F
		internal DependencyCacheEntry(string oceKey, string kernelCacheEntryKey, string providerName)
		{
			this._outputCacheEntryKey = oceKey;
			this._kernelCacheEntryKey = kernelCacheEntryKey;
			this._providerName = providerName;
		}

		// Token: 0x040034EA RID: 13546
		private string _providerName;

		// Token: 0x040034EB RID: 13547
		private string _outputCacheEntryKey;

		// Token: 0x040034EC RID: 13548
		private string _kernelCacheEntryKey;
	}
}
