using System;
using System.Collections;

namespace Org.BouncyCastle.Utilities.Collections
{
	// Token: 0x02000622 RID: 1570
	public abstract class UnmodifiableSet : ISet, ICollection, IEnumerable
	{
		// Token: 0x0600318F RID: 12687 RVA: 0x0010BC18 File Offset: 0x0010AC18
		public virtual void Add(object o)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003190 RID: 12688 RVA: 0x0010BC2C File Offset: 0x0010AC2C
		public virtual void AddAll(IEnumerable e)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003191 RID: 12689 RVA: 0x0010BC40 File Offset: 0x0010AC40
		public virtual void Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003192 RID: 12690
		public abstract bool Contains(object o);

		// Token: 0x06003193 RID: 12691
		public abstract void CopyTo(Array array, int index);

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06003194 RID: 12692
		public abstract int Count { get; }

		// Token: 0x06003195 RID: 12693
		public abstract IEnumerator GetEnumerator();

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06003196 RID: 12694
		public abstract bool IsEmpty { get; }

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06003197 RID: 12695
		public abstract bool IsFixedSize { get; }

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06003198 RID: 12696 RVA: 0x0010BC54 File Offset: 0x0010AC54
		public virtual bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06003199 RID: 12697
		public abstract bool IsSynchronized { get; }

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x0600319A RID: 12698
		public abstract object SyncRoot { get; }

		// Token: 0x0600319B RID: 12699 RVA: 0x0010BC64 File Offset: 0x0010AC64
		public virtual void Remove(object o)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600319C RID: 12700 RVA: 0x0010BC78 File Offset: 0x0010AC78
		public virtual void RemoveAll(IEnumerable e)
		{
			throw new NotSupportedException();
		}
	}
}
