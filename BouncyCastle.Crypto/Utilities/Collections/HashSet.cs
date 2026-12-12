using System;
using System.Collections;

namespace Org.BouncyCastle.Utilities.Collections
{
	// Token: 0x0200061B RID: 1563
	public class HashSet : ISet, ICollection, IEnumerable
	{
		// Token: 0x0600312C RID: 12588 RVA: 0x0010B22C File Offset: 0x0010A22C
		public HashSet()
		{
		}

		// Token: 0x0600312D RID: 12589 RVA: 0x0010B24C File Offset: 0x0010A24C
		public HashSet(IEnumerable s)
		{
			foreach (object obj in s)
			{
				this.Add(obj);
			}
		}

		// Token: 0x0600312E RID: 12590 RVA: 0x0010B2B8 File Offset: 0x0010A2B8
		public virtual void Add(object o)
		{
			this.impl[o] = null;
		}

		// Token: 0x0600312F RID: 12591 RVA: 0x0010B2D4 File Offset: 0x0010A2D4
		public virtual void AddAll(IEnumerable e)
		{
			foreach (object obj in e)
			{
				this.Add(obj);
			}
		}

		// Token: 0x06003130 RID: 12592 RVA: 0x0010B330 File Offset: 0x0010A330
		public virtual void Clear()
		{
			this.impl.Clear();
		}

		// Token: 0x06003131 RID: 12593 RVA: 0x0010B348 File Offset: 0x0010A348
		public virtual bool Contains(object o)
		{
			return this.impl.Contains(o);
		}

		// Token: 0x06003132 RID: 12594 RVA: 0x0010B364 File Offset: 0x0010A364
		public virtual void CopyTo(Array array, int index)
		{
			this.impl.Keys.CopyTo(array, index);
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06003133 RID: 12595 RVA: 0x0010B384 File Offset: 0x0010A384
		public virtual int Count
		{
			get
			{
				return this.impl.Count;
			}
		}

		// Token: 0x06003134 RID: 12596 RVA: 0x0010B39C File Offset: 0x0010A39C
		public virtual IEnumerator GetEnumerator()
		{
			return this.impl.Keys.GetEnumerator();
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06003135 RID: 12597 RVA: 0x0010B3BC File Offset: 0x0010A3BC
		public virtual bool IsEmpty
		{
			get
			{
				return this.impl.Count == 0;
			}
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06003136 RID: 12598 RVA: 0x0010B3D8 File Offset: 0x0010A3D8
		public virtual bool IsFixedSize
		{
			get
			{
				return this.impl.IsFixedSize;
			}
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06003137 RID: 12599 RVA: 0x0010B3F0 File Offset: 0x0010A3F0
		public virtual bool IsReadOnly
		{
			get
			{
				return this.impl.IsReadOnly;
			}
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06003138 RID: 12600 RVA: 0x0010B408 File Offset: 0x0010A408
		public virtual bool IsSynchronized
		{
			get
			{
				return this.impl.IsSynchronized;
			}
		}

		// Token: 0x06003139 RID: 12601 RVA: 0x0010B420 File Offset: 0x0010A420
		public virtual void Remove(object o)
		{
			this.impl.Remove(o);
		}

		// Token: 0x0600313A RID: 12602 RVA: 0x0010B43C File Offset: 0x0010A43C
		public virtual void RemoveAll(IEnumerable e)
		{
			foreach (object obj in e)
			{
				this.Remove(obj);
			}
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x0600313B RID: 12603 RVA: 0x0010B498 File Offset: 0x0010A498
		public virtual object SyncRoot
		{
			get
			{
				return this.impl.SyncRoot;
			}
		}

		// Token: 0x0400182F RID: 6191
		private readonly IDictionary impl = Platform.CreateHashtable();
	}
}
