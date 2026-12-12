using System;
using System.Collections;

namespace Org.BouncyCastle.Utilities.Collections
{
	// Token: 0x02000620 RID: 1568
	public abstract class UnmodifiableList : IList, ICollection, IEnumerable
	{
		// Token: 0x06003173 RID: 12659 RVA: 0x0010BA64 File Offset: 0x0010AA64
		public virtual int Add(object o)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003174 RID: 12660 RVA: 0x0010BA78 File Offset: 0x0010AA78
		public virtual void Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003175 RID: 12661
		public abstract bool Contains(object o);

		// Token: 0x06003176 RID: 12662
		public abstract void CopyTo(Array array, int index);

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06003177 RID: 12663
		public abstract int Count { get; }

		// Token: 0x06003178 RID: 12664
		public abstract IEnumerator GetEnumerator();

		// Token: 0x06003179 RID: 12665
		public abstract int IndexOf(object o);

		// Token: 0x0600317A RID: 12666 RVA: 0x0010BA8C File Offset: 0x0010AA8C
		public virtual void Insert(int i, object o)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x0600317B RID: 12667
		public abstract bool IsFixedSize { get; }

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x0600317C RID: 12668 RVA: 0x0010BAA0 File Offset: 0x0010AAA0
		public virtual bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x0600317D RID: 12669
		public abstract bool IsSynchronized { get; }

		// Token: 0x0600317E RID: 12670 RVA: 0x0010BAB0 File Offset: 0x0010AAB0
		public virtual void Remove(object o)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600317F RID: 12671 RVA: 0x0010BAC4 File Offset: 0x0010AAC4
		public virtual void RemoveAt(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06003180 RID: 12672
		public abstract object SyncRoot { get; }

		// Token: 0x17000830 RID: 2096
		public virtual object this[int i]
		{
			get
			{
				return this.GetValue(i);
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06003183 RID: 12675
		protected abstract object GetValue(int i);
	}
}
