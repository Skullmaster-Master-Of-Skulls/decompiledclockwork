using System;
using System.Collections;

namespace Org.BouncyCastle.Utilities.Collections
{
	// Token: 0x0200061C RID: 1564
	public class LinkedDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x0600313D RID: 12605 RVA: 0x0010B4DC File Offset: 0x0010A4DC
		public virtual void Add(object k, object v)
		{
			this.hash.Add(k, v);
			this.keys.Add(k);
		}

		// Token: 0x0600313E RID: 12606 RVA: 0x0010B504 File Offset: 0x0010A504
		public virtual void Clear()
		{
			this.hash.Clear();
			this.keys.Clear();
		}

		// Token: 0x0600313F RID: 12607 RVA: 0x0010B528 File Offset: 0x0010A528
		public virtual bool Contains(object k)
		{
			return this.hash.Contains(k);
		}

		// Token: 0x06003140 RID: 12608 RVA: 0x0010B544 File Offset: 0x0010A544
		public virtual void CopyTo(Array array, int index)
		{
			foreach (object obj in this.keys)
			{
				array.SetValue(this.hash[obj], index++);
			}
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06003141 RID: 12609 RVA: 0x0010B5B8 File Offset: 0x0010A5B8
		public virtual int Count
		{
			get
			{
				return this.hash.Count;
			}
		}

		// Token: 0x06003142 RID: 12610 RVA: 0x0010B5D0 File Offset: 0x0010A5D0
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06003143 RID: 12611 RVA: 0x0010B5E4 File Offset: 0x0010A5E4
		public virtual IDictionaryEnumerator GetEnumerator()
		{
			return new LinkedDictionaryEnumerator(this);
		}

		// Token: 0x06003144 RID: 12612 RVA: 0x0010B5F8 File Offset: 0x0010A5F8
		public virtual void Remove(object k)
		{
			this.hash.Remove(k);
			this.keys.Remove(k);
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06003145 RID: 12613 RVA: 0x0010B620 File Offset: 0x0010A620
		public virtual bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06003146 RID: 12614 RVA: 0x0010B630 File Offset: 0x0010A630
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06003147 RID: 12615 RVA: 0x0010B640 File Offset: 0x0010A640
		public virtual bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06003148 RID: 12616 RVA: 0x0010B650 File Offset: 0x0010A650
		public virtual object SyncRoot
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06003149 RID: 12617 RVA: 0x0010B664 File Offset: 0x0010A664
		public virtual ICollection Keys
		{
			get
			{
				return Platform.CreateArrayList(this.keys);
			}
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x0600314A RID: 12618 RVA: 0x0010B67C File Offset: 0x0010A67C
		public virtual ICollection Values
		{
			get
			{
				IList list = Platform.CreateArrayList(this.keys.Count);
				foreach (object obj in this.keys)
				{
					list.Add(this.hash[obj]);
				}
				return list;
			}
		}

		// Token: 0x17000817 RID: 2071
		public virtual object this[object k]
		{
			get
			{
				return this.hash[k];
			}
			set
			{
				if (!this.hash.Contains(k))
				{
					this.keys.Add(k);
				}
				this.hash[k] = value;
			}
		}

		// Token: 0x04001830 RID: 6192
		internal readonly IDictionary hash = Platform.CreateHashtable();

		// Token: 0x04001831 RID: 6193
		internal readonly IList keys = Platform.CreateArrayList();
	}
}
