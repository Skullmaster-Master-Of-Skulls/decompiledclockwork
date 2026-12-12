using System;
using System.Collections;

namespace Microsoft.Web.Services3.Referral
{
	// Token: 0x0200015F RID: 351
	public class ViaCollection : ICollection, IEnumerable, ICloneable
	{
		// Token: 0x17000255 RID: 597
		public Via this[int index]
		{
			get
			{
				if (index < 0 || index >= this._vias.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this._vias[index] as Via;
			}
			set
			{
				if (index < 0 || index >= this._vias.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._vias[index] = value;
			}
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0002F7AA File Offset: 0x0002E7AA
		public int Add(Via via)
		{
			if (via == null)
			{
				throw new ArgumentNullException("via");
			}
			return this._vias.Add(via);
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x0002F7CC File Offset: 0x0002E7CC
		public object Clone()
		{
			ViaCollection viaCollection = new ViaCollection();
			int count = this._vias.Count;
			for (int i = 0; i < count; i++)
			{
				Via via = this._vias[i] as Via;
				viaCollection.Add(via.Clone() as Via);
			}
			return viaCollection;
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x0002F81C File Offset: 0x0002E81C
		void ICollection.CopyTo(Array array, int index)
		{
			this._vias.CopyTo(array, index);
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x0002F82B File Offset: 0x0002E82B
		public void CopyTo(Via[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x0002F835 File Offset: 0x0002E835
		public int Count
		{
			get
			{
				return this._vias.Count;
			}
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x0002F842 File Offset: 0x0002E842
		public IEnumerator GetEnumerator()
		{
			return this._vias.GetEnumerator();
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0002F84F File Offset: 0x0002E84F
		public void Insert(int index, Via via)
		{
			if (index < 0 || index > this._vias.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (via == null)
			{
				throw new ArgumentNullException("via");
			}
			this._vias.Insert(index, via);
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x0002F88F File Offset: 0x0002E88F
		public void InsertRange(int index, ViaCollection collection)
		{
			if (index < 0 || index > this._vias.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			this._vias.InsertRange(index, collection);
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000AED RID: 2797 RVA: 0x0002F8C9 File Offset: 0x0002E8C9
		public bool IsSynchronized
		{
			get
			{
				return this._vias.IsSynchronized;
			}
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x0002F8D6 File Offset: 0x0002E8D6
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= this._vias.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this._vias.RemoveAt(index);
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000AEF RID: 2799 RVA: 0x0002F901 File Offset: 0x0002E901
		public object SyncRoot
		{
			get
			{
				return this._vias.SyncRoot;
			}
		}

		// Token: 0x0400070C RID: 1804
		private ArrayList _vias = new ArrayList();
	}
}
