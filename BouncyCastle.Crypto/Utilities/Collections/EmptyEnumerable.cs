using System;
using System.Collections;

namespace Org.BouncyCastle.Utilities.Collections
{
	// Token: 0x02000617 RID: 1559
	public sealed class EmptyEnumerable : IEnumerable
	{
		// Token: 0x06003119 RID: 12569 RVA: 0x0010B148 File Offset: 0x0010A148
		private EmptyEnumerable()
		{
		}

		// Token: 0x0600311A RID: 12570 RVA: 0x0010B15C File Offset: 0x0010A15C
		public IEnumerator GetEnumerator()
		{
			return EmptyEnumerator.Instance;
		}

		// Token: 0x0400182C RID: 6188
		public static readonly IEnumerable Instance = new EmptyEnumerable();
	}
}
