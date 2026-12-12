using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Data.Common
{
	// Token: 0x020002E9 RID: 745
	[Serializable]
	internal sealed class ReadOnlyCollection<T> : ICollection, IEnumerable, ICollection<T>, IEnumerable<T>
	{
		// Token: 0x06002F2E RID: 12078 RVA: 0x0012A5FC File Offset: 0x001299FC
		internal ReadOnlyCollection(T[] items)
		{
			this._items = items;
		}

		// Token: 0x06002F2F RID: 12079 RVA: 0x0012A618 File Offset: 0x00129A18
		public void CopyTo(T[] array, int arrayIndex)
		{
			Array.Copy(this._items, 0, array, arrayIndex, this._items.Length);
		}

		// Token: 0x06002F30 RID: 12080 RVA: 0x0012A63C File Offset: 0x00129A3C
		void ICollection.CopyTo(Array array, int arrayIndex)
		{
			Array.Copy(this._items, 0, array, arrayIndex, this._items.Length);
		}

		// Token: 0x06002F31 RID: 12081 RVA: 0x0012A660 File Offset: 0x00129A60
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return new ReadOnlyCollection<T>.Enumerator<T>(this._items);
		}

		// Token: 0x06002F32 RID: 12082 RVA: 0x0012A680 File Offset: 0x00129A80
		public IEnumerator GetEnumerator()
		{
			return new ReadOnlyCollection<T>.Enumerator<T>(this._items);
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06002F33 RID: 12083 RVA: 0x0012A6A0 File Offset: 0x00129AA0
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06002F34 RID: 12084 RVA: 0x0012A6B0 File Offset: 0x00129AB0
		object ICollection.SyncRoot
		{
			get
			{
				return this._items;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06002F35 RID: 12085 RVA: 0x0012A6C4 File Offset: 0x00129AC4
		bool ICollection<T>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002F36 RID: 12086 RVA: 0x0012A6D4 File Offset: 0x00129AD4
		void ICollection<T>.Add(T value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002F37 RID: 12087 RVA: 0x0012A6E8 File Offset: 0x00129AE8
		void ICollection<T>.Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002F38 RID: 12088 RVA: 0x0012A6FC File Offset: 0x00129AFC
		bool ICollection<T>.Contains(T value)
		{
			return Array.IndexOf<T>(this._items, value) >= 0;
		}

		// Token: 0x06002F39 RID: 12089 RVA: 0x0012A71C File Offset: 0x00129B1C
		bool ICollection<T>.Remove(T value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06002F3A RID: 12090 RVA: 0x0012A730 File Offset: 0x00129B30
		public int Count
		{
			get
			{
				return this._items.Length;
			}
		}

		// Token: 0x04001CE2 RID: 7394
		private T[] _items;

		// Token: 0x02000435 RID: 1077
		[Serializable]
		internal struct Enumerator<K> : IEnumerator<K>, IDisposable, IEnumerator
		{
			// Token: 0x06003636 RID: 13878 RVA: 0x00149578 File Offset: 0x00148978
			internal Enumerator(K[] items)
			{
				this._items = items;
				this._index = -1;
			}

			// Token: 0x06003637 RID: 13879 RVA: 0x00149594 File Offset: 0x00148994
			public void Dispose()
			{
			}

			// Token: 0x06003638 RID: 13880 RVA: 0x001495A4 File Offset: 0x001489A4
			public bool MoveNext()
			{
				int num = this._index + 1;
				this._index = num;
				return num < this._items.Length;
			}

			// Token: 0x1700087A RID: 2170
			// (get) Token: 0x06003639 RID: 13881 RVA: 0x001495CC File Offset: 0x001489CC
			public K Current
			{
				get
				{
					return this._items[this._index];
				}
			}

			// Token: 0x1700087B RID: 2171
			// (get) Token: 0x0600363A RID: 13882 RVA: 0x001495EC File Offset: 0x001489EC
			object IEnumerator.Current
			{
				get
				{
					return this._items[this._index];
				}
			}

			// Token: 0x0600363B RID: 13883 RVA: 0x00149610 File Offset: 0x00148A10
			void IEnumerator.Reset()
			{
				this._index = -1;
			}

			// Token: 0x04002347 RID: 9031
			private K[] _items;

			// Token: 0x04002348 RID: 9032
			private int _index;
		}
	}
}
