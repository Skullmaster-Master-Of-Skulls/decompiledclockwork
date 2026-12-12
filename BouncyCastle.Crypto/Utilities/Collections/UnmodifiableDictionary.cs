using System;
using System.Collections;

namespace Org.BouncyCastle.Utilities.Collections
{
	// Token: 0x0200061E RID: 1566
	public abstract class UnmodifiableDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x06003156 RID: 12630 RVA: 0x0010B8B0 File Offset: 0x0010A8B0
		public virtual void Add(object k, object v)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003157 RID: 12631 RVA: 0x0010B8C4 File Offset: 0x0010A8C4
		public virtual void Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003158 RID: 12632
		public abstract bool Contains(object k);

		// Token: 0x06003159 RID: 12633
		public abstract void CopyTo(Array array, int index);

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x0600315A RID: 12634
		public abstract int Count { get; }

		// Token: 0x0600315B RID: 12635 RVA: 0x0010B8D8 File Offset: 0x0010A8D8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600315C RID: 12636
		public abstract IDictionaryEnumerator GetEnumerator();

		// Token: 0x0600315D RID: 12637 RVA: 0x0010B8EC File Offset: 0x0010A8EC
		public virtual void Remove(object k)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x0600315E RID: 12638
		public abstract bool IsFixedSize { get; }

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x0600315F RID: 12639 RVA: 0x0010B900 File Offset: 0x0010A900
		public virtual bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06003160 RID: 12640
		public abstract bool IsSynchronized { get; }

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06003161 RID: 12641
		public abstract object SyncRoot { get; }

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06003162 RID: 12642
		public abstract ICollection Keys { get; }

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06003163 RID: 12643
		public abstract ICollection Values { get; }

		// Token: 0x17000824 RID: 2084
		public virtual object this[object k]
		{
			get
			{
				return this.GetValue(k);
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06003166 RID: 12646
		protected abstract object GetValue(object k);
	}
}
