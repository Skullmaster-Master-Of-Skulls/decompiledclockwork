using System;
using System.Collections;

namespace System.Web.Caching
{
	// Token: 0x020000FF RID: 255
	internal sealed class CacheKeyComparer : IEqualityComparer
	{
		// Token: 0x06000BED RID: 3053 RVA: 0x0002F0E7 File Offset: 0x0002E0E7
		internal static CacheKeyComparer GetInstance()
		{
			if (CacheKeyComparer.s_comparerInstance == null)
			{
				CacheKeyComparer.s_comparerInstance = new CacheKeyComparer();
			}
			return CacheKeyComparer.s_comparerInstance;
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x0002F0FF File Offset: 0x0002E0FF
		private CacheKeyComparer()
		{
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x0002F107 File Offset: 0x0002E107
		bool IEqualityComparer.Equals(object x, object y)
		{
			return this.Compare(x, y) == 0;
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x0002F114 File Offset: 0x0002E114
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

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0002F170 File Offset: 0x0002E170
		int IEqualityComparer.GetHashCode(object obj)
		{
			CacheKey cacheKey = (CacheKey)obj;
			return cacheKey.GetHashCode();
		}

		// Token: 0x040013DC RID: 5084
		private static CacheKeyComparer s_comparerInstance;
	}
}
