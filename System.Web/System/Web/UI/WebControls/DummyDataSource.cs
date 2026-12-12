using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003ED RID: 1005
	internal sealed class DummyDataSource : ICollection, IEnumerable
	{
		// Token: 0x0600308E RID: 12430 RVA: 0x0009E629 File Offset: 0x0009C829
		internal DummyDataSource(int dataItemCount)
		{
			this.dataItemCount = dataItemCount;
		}

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x0600308F RID: 12431 RVA: 0x0009E638 File Offset: 0x0009C838
		public int Count
		{
			get
			{
				return this.dataItemCount;
			}
		}

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x06003090 RID: 12432 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x06003091 RID: 12433 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06003092 RID: 12434 RVA: 0x0009E640 File Offset: 0x0009C840
		public void CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		// Token: 0x06003093 RID: 12435 RVA: 0x0009E670 File Offset: 0x0009C870
		public IEnumerator GetEnumerator()
		{
			return new DummyDataSource.DummyDataSourceEnumerator(this.dataItemCount);
		}

		// Token: 0x04002090 RID: 8336
		private int dataItemCount;

		// Token: 0x0200099F RID: 2463
		private class DummyDataSourceEnumerator : IEnumerator
		{
			// Token: 0x06006B49 RID: 27465 RVA: 0x0017E23B File Offset: 0x0017C43B
			public DummyDataSourceEnumerator(int count)
			{
				this.count = count;
				this.index = -1;
			}

			// Token: 0x17001D97 RID: 7575
			// (get) Token: 0x06006B4A RID: 27466 RVA: 0x0000298D File Offset: 0x00000B8D
			public object Current
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06006B4B RID: 27467 RVA: 0x0017E251 File Offset: 0x0017C451
			public bool MoveNext()
			{
				this.index++;
				return this.index < this.count;
			}

			// Token: 0x06006B4C RID: 27468 RVA: 0x0017E26F File Offset: 0x0017C46F
			public void Reset()
			{
				this.index = -1;
			}

			// Token: 0x0400392B RID: 14635
			private int count;

			// Token: 0x0400392C RID: 14636
			private int index;
		}
	}
}
