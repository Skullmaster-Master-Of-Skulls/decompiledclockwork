using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Data.Common
{
	// Token: 0x0200012F RID: 303
	[Serializable]
	internal sealed class ReadOnlyCollection<T> : ICollection, ICollection<T>, IEnumerable<T>, IEnumerable
	{
		// Token: 0x060013EE RID: 5102 RVA: 0x0023D878 File Offset: 0x0023CC78
		internal ReadOnlyCollection(T[] items)
		{
			this._items = items;
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x0023D898 File Offset: 0x0023CC98
		public void CopyTo(T[] array, int arrayIndex)
		{
			Array.Copy(this._items, 0, array, arrayIndex, this._items.Length);
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x0023D8C8 File Offset: 0x0023CCC8
		void ICollection.CopyTo(Array array, int arrayIndex)
		{
			Array.Copy(this._items, 0, array, arrayIndex, this._items.Length);
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x0023D8F8 File Offset: 0x0023CCF8
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return new ReadOnlyCollection<T>.Enumerator<T>(this._items);
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x0023D918 File Offset: 0x0023CD18
		public IEnumerator GetEnumerator()
		{
			return new ReadOnlyCollection<T>.Enumerator<T>(this._items);
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060013F3 RID: 5107 RVA: 0x0023D938 File Offset: 0x0023CD38
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060013F4 RID: 5108 RVA: 0x0023D948 File Offset: 0x0023CD48
		object ICollection.SyncRoot
		{
			get
			{
				return this._items;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060013F5 RID: 5109 RVA: 0x0023D968 File Offset: 0x0023CD68
		bool ICollection<T>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060013F6 RID: 5110 RVA: 0x0023D978 File Offset: 0x0023CD78
		void ICollection<T>.Add(T value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x0023D998 File Offset: 0x0023CD98
		void ICollection<T>.Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x0023D9B8 File Offset: 0x0023CDB8
		bool ICollection<T>.Contains(T value)
		{
			return Array.IndexOf<T>(this._items, value) >= 0;
		}

		// Token: 0x060013F9 RID: 5113 RVA: 0x0023D9D8 File Offset: 0x0023CDD8
		bool ICollection<T>.Remove(T value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060013FA RID: 5114 RVA: 0x0023D9F8 File Offset: 0x0023CDF8
		public int Count
		{
			get
			{
				return this._items.Length;
			}
		}

		// Token: 0x04000C38 RID: 3128
		private T[] _items;

		// Token: 0x02000130 RID: 304
		[Serializable]
		internal struct Enumerator<K> : IEnumerator<K>, IDisposable, IEnumerator
		{
			// Token: 0x060013FB RID: 5115 RVA: 0x0023DA18 File Offset: 0x0023CE18
			internal Enumerator(K[] items)
			{
				this._items = items;
				this._index = -1;
			}

			// Token: 0x060013FC RID: 5116 RVA: 0x0023DA38 File Offset: 0x0023CE38
			public void Dispose()
			{
			}

			// Token: 0x060013FD RID: 5117 RVA: 0x0023DA48 File Offset: 0x0023CE48
			public bool MoveNext()
			{
				return ++this._index < this._items.Length;
			}

			// Token: 0x170002BF RID: 703
			// (get) Token: 0x060013FE RID: 5118 RVA: 0x0023DA78 File Offset: 0x0023CE78
			public K Current
			{
				get
				{
					return this._items[this._index];
				}
			}

			// Token: 0x170002C0 RID: 704
			// (get) Token: 0x060013FF RID: 5119 RVA: 0x0023DA98 File Offset: 0x0023CE98
			object IEnumerator.Current
			{
				get
				{
					return this._items[this._index];
				}
			}

			// Token: 0x06001400 RID: 5120 RVA: 0x0023DAC8 File Offset: 0x0023CEC8
			void IEnumerator.Reset()
			{
				this._index = -1;
			}

			// Token: 0x04000C39 RID: 3129
			private K[] _items;

			// Token: 0x04000C3A RID: 3130
			private int _index;
		}
	}
}
