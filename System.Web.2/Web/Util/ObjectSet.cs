using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.Util
{
	// Token: 0x02000770 RID: 1904
	internal class ObjectSet : ICollection, IEnumerable
	{
		// Token: 0x06005C53 RID: 23635 RVA: 0x0017241C File Offset: 0x0017141C
		internal ObjectSet()
		{
		}

		// Token: 0x170017BC RID: 6076
		// (get) Token: 0x06005C54 RID: 23636 RVA: 0x00172424 File Offset: 0x00171424
		protected virtual bool CaseInsensitive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06005C55 RID: 23637 RVA: 0x00172427 File Offset: 0x00171427
		public void Add(object o)
		{
			if (this._objects == null)
			{
				this._objects = new HybridDictionary(this.CaseInsensitive);
			}
			this._objects[o] = null;
		}

		// Token: 0x06005C56 RID: 23638 RVA: 0x00172450 File Offset: 0x00171450
		public void AddCollection(ICollection c)
		{
			foreach (object obj in c)
			{
				this.Add(obj);
			}
		}

		// Token: 0x06005C57 RID: 23639 RVA: 0x001724A0 File Offset: 0x001714A0
		public void Remove(object o)
		{
			if (this._objects == null)
			{
				return;
			}
			this._objects.Remove(o);
		}

		// Token: 0x06005C58 RID: 23640 RVA: 0x001724B7 File Offset: 0x001714B7
		public bool Contains(object o)
		{
			return this._objects != null && this._objects.Contains(o);
		}

		// Token: 0x06005C59 RID: 23641 RVA: 0x001724CF File Offset: 0x001714CF
		IEnumerator IEnumerable.GetEnumerator()
		{
			if (this._objects == null)
			{
				return ObjectSet._emptyEnumerator;
			}
			return this._objects.Keys.GetEnumerator();
		}

		// Token: 0x170017BD RID: 6077
		// (get) Token: 0x06005C5A RID: 23642 RVA: 0x001724EF File Offset: 0x001714EF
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

		// Token: 0x170017BE RID: 6078
		// (get) Token: 0x06005C5B RID: 23643 RVA: 0x0017250B File Offset: 0x0017150B
		bool ICollection.IsSynchronized
		{
			get
			{
				return this._objects == null || this._objects.Keys.IsSynchronized;
			}
		}

		// Token: 0x170017BF RID: 6079
		// (get) Token: 0x06005C5C RID: 23644 RVA: 0x00172527 File Offset: 0x00171527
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

		// Token: 0x06005C5D RID: 23645 RVA: 0x00172543 File Offset: 0x00171543
		public void CopyTo(Array array, int index)
		{
			if (this._objects != null)
			{
				this._objects.Keys.CopyTo(array, index);
			}
		}

		// Token: 0x04003166 RID: 12646
		private static ObjectSet.EmptyEnumerator _emptyEnumerator = new ObjectSet.EmptyEnumerator();

		// Token: 0x04003167 RID: 12647
		private IDictionary _objects;

		// Token: 0x02000771 RID: 1905
		private class EmptyEnumerator : IEnumerator
		{
			// Token: 0x170017C0 RID: 6080
			// (get) Token: 0x06005C5F RID: 23647 RVA: 0x0017256B File Offset: 0x0017156B
			public object Current
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06005C60 RID: 23648 RVA: 0x0017256E File Offset: 0x0017156E
			public bool MoveNext()
			{
				return false;
			}

			// Token: 0x06005C61 RID: 23649 RVA: 0x00172571 File Offset: 0x00171571
			public void Reset()
			{
			}
		}
	}
}
