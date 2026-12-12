using System;
using System.Collections;

namespace Org.BouncyCastle.Utilities.Collections
{
	// Token: 0x02000619 RID: 1561
	public sealed class EnumerableProxy : IEnumerable
	{
		// Token: 0x06003121 RID: 12577 RVA: 0x0010B1EC File Offset: 0x0010A1EC
		public EnumerableProxy(IEnumerable inner)
		{
			if (inner == null)
			{
				throw new ArgumentNullException("inner");
			}
			this.inner = inner;
		}

		// Token: 0x06003122 RID: 12578 RVA: 0x0010B214 File Offset: 0x0010A214
		public IEnumerator GetEnumerator()
		{
			return this.inner.GetEnumerator();
		}

		// Token: 0x0400182E RID: 6190
		private readonly IEnumerable inner;
	}
}
