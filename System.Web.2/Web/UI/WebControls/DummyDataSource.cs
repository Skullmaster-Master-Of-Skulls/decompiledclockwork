using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200056F RID: 1391
	internal sealed class DummyDataSource : ICollection, IEnumerable
	{
		// Token: 0x0600446D RID: 17517 RVA: 0x00119C3C File Offset: 0x00118C3C
		internal DummyDataSource(int dataItemCount)
		{
			this.dataItemCount = dataItemCount;
		}

		// Token: 0x170010C1 RID: 4289
		// (get) Token: 0x0600446E RID: 17518 RVA: 0x00119C4B File Offset: 0x00118C4B
		public int Count
		{
			get
			{
				return this.dataItemCount;
			}
		}

		// Token: 0x170010C2 RID: 4290
		// (get) Token: 0x0600446F RID: 17519 RVA: 0x00119C53 File Offset: 0x00118C53
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170010C3 RID: 4291
		// (get) Token: 0x06004470 RID: 17520 RVA: 0x00119C56 File Offset: 0x00118C56
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06004471 RID: 17521 RVA: 0x00119C5C File Offset: 0x00118C5C
		public void CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		// Token: 0x06004472 RID: 17522 RVA: 0x00119C8C File Offset: 0x00118C8C
		public IEnumerator GetEnumerator()
		{
			return new DummyDataSource.DummyDataSourceEnumerator(this.dataItemCount);
		}

		// Token: 0x040029B2 RID: 10674
		private int dataItemCount;

		// Token: 0x02000570 RID: 1392
		private class DummyDataSourceEnumerator : IEnumerator
		{
			// Token: 0x06004473 RID: 17523 RVA: 0x00119C99 File Offset: 0x00118C99
			public DummyDataSourceEnumerator(int count)
			{
				this.count = count;
				this.index = -1;
			}

			// Token: 0x170010C4 RID: 4292
			// (get) Token: 0x06004474 RID: 17524 RVA: 0x00119CAF File Offset: 0x00118CAF
			public object Current
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06004475 RID: 17525 RVA: 0x00119CB2 File Offset: 0x00118CB2
			public bool MoveNext()
			{
				this.index++;
				return this.index < this.count;
			}

			// Token: 0x06004476 RID: 17526 RVA: 0x00119CD0 File Offset: 0x00118CD0
			public void Reset()
			{
				this.index = -1;
			}

			// Token: 0x040029B3 RID: 10675
			private int count;

			// Token: 0x040029B4 RID: 10676
			private int index;
		}
	}
}
