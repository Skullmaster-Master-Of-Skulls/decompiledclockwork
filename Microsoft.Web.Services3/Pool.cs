using System;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000038 RID: 56
	internal class Pool<T> where T : class
	{
		// Token: 0x060001DE RID: 478 RVA: 0x0000826B File Offset: 0x0000726B
		public Pool(int maxCount)
		{
			this.items = new T[maxCount];
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000827F File Offset: 0x0000727F
		public int Count
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00008288 File Offset: 0x00007288
		public T Take()
		{
			if (this.count > 0)
			{
				T t = this.items[--this.count];
				this.items[this.count] = default(T);
				return t;
			}
			return default(T);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000082E0 File Offset: 0x000072E0
		public bool Return(T item)
		{
			if (this.count < this.items.Length)
			{
				this.items[this.count++] = item;
				return true;
			}
			return false;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00008320 File Offset: 0x00007320
		public void Clear()
		{
			for (int i = 0; i < this.count; i++)
			{
				this.items[i] = default(T);
			}
			this.count = 0;
		}

		// Token: 0x0400036C RID: 876
		private T[] items;

		// Token: 0x0400036D RID: 877
		private int count;
	}
}
