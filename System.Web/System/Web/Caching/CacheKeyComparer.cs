using System;
using System.Collections;

namespace System.Web.Caching
{
	// Token: 0x02000870 RID: 2160
	internal sealed class CacheKeyComparer : IEqualityComparer
	{
		// Token: 0x060065C7 RID: 26055 RVA: 0x001665F7 File Offset: 0x001647F7
		internal static CacheKeyComparer GetInstance()
		{
			if (CacheKeyComparer.s_comparerInstance == null)
			{
				CacheKeyComparer.s_comparerInstance = new CacheKeyComparer();
			}
			return CacheKeyComparer.s_comparerInstance;
		}

		// Token: 0x060065C8 RID: 26056 RVA: 0x000030B5 File Offset: 0x000012B5
		private CacheKeyComparer()
		{
		}

		// Token: 0x060065C9 RID: 26057 RVA: 0x0016660F File Offset: 0x0016480F
		bool IEqualityComparer.Equals(object x, object y)
		{
			return this.Compare(x, y) == 0;
		}

		// Token: 0x060065CA RID: 26058 RVA: 0x0016661C File Offset: 0x0016481C
		private int Compare(object x, object y)
		{
			CacheKey cacheKey = (CacheKey)x;
			CacheKey cacheKey2 = (CacheKey)y;
			if (cacheKey.IsPublic)
			{
				if (cacheKey2.IsPublic)
				{
					return string.Compare(cacheKey.Key, cacheKey2.Key, StringComparison.Ordinal);
				}
				return 1;
			}
			else
			{
				if (!cacheKey2.IsPublic)
				{
					return string.Compare(cacheKey.Key, cacheKey2.Key, StringComparison.Ordinal);
				}
				return -1;
			}
		}

		// Token: 0x060065CB RID: 26059 RVA: 0x00166678 File Offset: 0x00164878
		int IEqualityComparer.GetHashCode(object obj)
		{
			CacheKey cacheKey = (CacheKey)obj;
			return cacheKey.GetHashCode();
		}

		// Token: 0x04003472 RID: 13426
		private static CacheKeyComparer s_comparerInstance;
	}
}
