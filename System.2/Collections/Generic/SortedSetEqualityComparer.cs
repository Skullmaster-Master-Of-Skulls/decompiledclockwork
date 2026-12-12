using System;

namespace System.Collections.Generic
{
	// Token: 0x020003CB RID: 971
	internal class SortedSetEqualityComparer<T> : IEqualityComparer<SortedSet<T>>
	{
		// Token: 0x06002523 RID: 9507 RVA: 0x000AD40F File Offset: 0x000AB60F
		public SortedSetEqualityComparer()
			: this(null, null)
		{
		}

		// Token: 0x06002524 RID: 9508 RVA: 0x000AD419 File Offset: 0x000AB619
		public SortedSetEqualityComparer(IComparer<T> comparer)
			: this(comparer, null)
		{
		}

		// Token: 0x06002525 RID: 9509 RVA: 0x000AD423 File Offset: 0x000AB623
		public SortedSetEqualityComparer(IEqualityComparer<T> memberEqualityComparer)
			: this(null, memberEqualityComparer)
		{
		}

		// Token: 0x06002526 RID: 9510 RVA: 0x000AD42D File Offset: 0x000AB62D
		public SortedSetEqualityComparer(IComparer<T> comparer, IEqualityComparer<T> memberEqualityComparer)
		{
			if (comparer == null)
			{
				this.comparer = Comparer<T>.Default;
			}
			else
			{
				this.comparer = comparer;
			}
			if (memberEqualityComparer == null)
			{
				this.e_comparer = EqualityComparer<T>.Default;
				return;
			}
			this.e_comparer = memberEqualityComparer;
		}

		// Token: 0x06002527 RID: 9511 RVA: 0x000AD462 File Offset: 0x000AB662
		public bool Equals(SortedSet<T> x, SortedSet<T> y)
		{
			return SortedSet<T>.SortedSetEquals(x, y, this.comparer);
		}

		// Token: 0x06002528 RID: 9512 RVA: 0x000AD474 File Offset: 0x000AB674
		public int GetHashCode(SortedSet<T> obj)
		{
			int num = 0;
			if (obj != null)
			{
				foreach (T t in obj)
				{
					num ^= this.e_comparer.GetHashCode(t) & int.MaxValue;
				}
			}
			return num;
		}

		// Token: 0x06002529 RID: 9513 RVA: 0x000AD4D8 File Offset: 0x000AB6D8
		public override bool Equals(object obj)
		{
			SortedSetEqualityComparer<T> sortedSetEqualityComparer = obj as SortedSetEqualityComparer<T>;
			return sortedSetEqualityComparer != null && this.comparer == sortedSetEqualityComparer.comparer;
		}

		// Token: 0x0600252A RID: 9514 RVA: 0x000AD4FF File Offset: 0x000AB6FF
		public override int GetHashCode()
		{
			return this.comparer.GetHashCode() ^ this.e_comparer.GetHashCode();
		}

		// Token: 0x0400202E RID: 8238
		private IComparer<T> comparer;

		// Token: 0x0400202F RID: 8239
		private IEqualityComparer<T> e_comparer;
	}
}
