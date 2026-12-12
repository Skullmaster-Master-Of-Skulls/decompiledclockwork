using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.Util
{
	// Token: 0x0200020B RID: 523
	internal class ObjectSet : ICollection, IEnumerable
	{
		// Token: 0x06001998 RID: 6552 RVA: 0x000030B5 File Offset: 0x000012B5
		internal ObjectSet()
		{
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06001999 RID: 6553 RVA: 0x00007722 File Offset: 0x00005922
		protected virtual bool CaseInsensitive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600199A RID: 6554 RVA: 0x0004FE1F File Offset: 0x0004E01F
		public void Add(object o)
		{
			if (this._objects == null)
			{
				this._objects = new HybridDictionary(this.CaseInsensitive);
			}
			this._objects[o] = null;
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x0004FE48 File Offset: 0x0004E048
		public void AddCollection(ICollection c)
		{
			foreach (object obj in c)
			{
				this.Add(obj);
			}
		}

		// Token: 0x0600199C RID: 6556 RVA: 0x0004FE98 File Offset: 0x0004E098
		public void Remove(object o)
		{
			if (this._objects == null)
			{
				return;
			}
			this._objects.Remove(o);
		}

		// Token: 0x0600199D RID: 6557 RVA: 0x0004FEAF File Offset: 0x0004E0AF
		public bool Contains(object o)
		{
			return this._objects != null && this._objects.Contains(o);
		}

		// Token: 0x0600199E RID: 6558 RVA: 0x0004FEC7 File Offset: 0x0004E0C7
		IEnumerator IEnumerable.GetEnumerator()
		{
			if (this._objects == null)
			{
				return ObjectSet._emptyEnumerator;
			}
			return this._objects.Keys.GetEnumerator();
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x0600199F RID: 6559 RVA: 0x0004FEE7 File Offset: 0x0004E0E7
		public int Count
		{
			get
			{
				if (this._objects == null)
				{
					return 0;
				}
				return this._objects.Keys.Count;
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x060019A0 RID: 6560 RVA: 0x0004FF03 File Offset: 0x0004E103
		bool ICollection.IsSynchronized
		{
			get
			{
				return this._objects == null || this._objects.Keys.IsSynchronized;
			}
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x060019A1 RID: 6561 RVA: 0x0004FF1F File Offset: 0x0004E11F
		object ICollection.SyncRoot
		{
			get
			{
				if (this._objects == null)
				{
					return this;
				}
				return this._objects.Keys.SyncRoot;
			}
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x0004FF3B File Offset: 0x0004E13B
		public void CopyTo(Array array, int index)
		{
			if (this._objects != null)
			{
				this._objects.Keys.CopyTo(array, index);
			}
		}

		// Token: 0x040017DC RID: 6108
		private static ObjectSet.EmptyEnumerator _emptyEnumerator = new ObjectSet.EmptyEnumerator();

		// Token: 0x040017DD RID: 6109
		private IDictionary _objects;

		// Token: 0x02000949 RID: 2377
		private class EmptyEnumerator : IEnumerator
		{
			// Token: 0x17001D21 RID: 7457
			// (get) Token: 0x06006987 RID: 27015 RVA: 0x0000298D File Offset: 0x00000B8D
			public object Current
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06006988 RID: 27016 RVA: 0x00007722 File Offset: 0x00005922
			public bool MoveNext()
			{
				return false;
			}

			// Token: 0x06006989 RID: 27017 RVA: 0x00006164 File Offset: 0x00004364
			public void Reset()
			{
			}
		}
	}
}
