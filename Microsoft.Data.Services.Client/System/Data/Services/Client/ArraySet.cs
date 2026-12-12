using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace System.Data.Services.Client
{
	/// <summary>a set, collection of unordered, distinct objects, implemented as an array</summary>
	/// <typeparam name="T">element type</typeparam>
	// Token: 0x020000E1 RID: 225
	[DebuggerDisplay("Count = {count}")]
	internal struct ArraySet<T> : IEnumerable<T>, IEnumerable where T : class
	{
		/// <summary>
		/// array set with an intial capacity
		/// </summary>
		/// <param name="capacity">initial capacity</param>
		// Token: 0x0600075C RID: 1884 RVA: 0x0001F78C File Offset: 0x0001D98C
		public ArraySet(int capacity)
		{
			this.items = new T[capacity];
			this.count = 0;
			this.version = 0;
		}

		/// <summary>count of elements in the set</summary>
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x0001F7A8 File Offset: 0x0001D9A8
		public int Count
		{
			get
			{
				return this.count;
			}
		}

		/// <summary>get an item from an index in the set</summary>
		/// <param name="index">index to access</param>
		// Token: 0x170001AF RID: 431
		public T this[int index]
		{
			get
			{
				return this.items[index];
			}
		}

		/// <summary>add new element to the set</summary>
		/// <param name="item">element to add</param>
		/// <param name="equalityComparer">equality comparison function to avoid duplicates</param>
		/// <returns>true if actually added, false if a duplicate was discovered</returns>
		// Token: 0x0600075F RID: 1887 RVA: 0x0001F7C0 File Offset: 0x0001D9C0
		public bool Add(T item, Func<T, T, bool> equalityComparer)
		{
			if (equalityComparer != null && this.Contains(item, equalityComparer))
			{
				return false;
			}
			int num = this.count++;
			if (this.items == null || num == this.items.Length)
			{
				Array.Resize<T>(ref this.items, Math.Min(Math.Max(num, 16), 1073741823) * 2);
			}
			this.items[num] = item;
			this.version++;
			return true;
		}

		/// <summary>is the element contained within the set</summary>
		/// <param name="item">item to find</param>
		/// <param name="equalityComparer">comparer</param>
		/// <returns>true if the element is contained</returns>
		// Token: 0x06000760 RID: 1888 RVA: 0x0001F83C File Offset: 0x0001DA3C
		public bool Contains(T item, Func<T, T, bool> equalityComparer)
		{
			return 0 <= this.IndexOf(item, equalityComparer);
		}

		/// <summary>
		/// enumerator
		/// </summary>
		/// <returns>enumerator</returns>
		// Token: 0x06000761 RID: 1889 RVA: 0x0001F8FC File Offset: 0x0001DAFC
		public IEnumerator<T> GetEnumerator()
		{
			for (int i = 0; i < this.count; i++)
			{
				yield return this.items[i];
			}
			yield break;
		}

		/// <summary>
		/// enumerator
		/// </summary>
		/// <returns>enumerator</returns>
		// Token: 0x06000762 RID: 1890 RVA: 0x0001F91D File Offset: 0x0001DB1D
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <summary>Find the current index of element within the set</summary>
		/// <param name="item">item to find</param>
		/// <param name="comparer">comparision function</param>
		/// <returns>index of the item else (-1)</returns>
		// Token: 0x06000763 RID: 1891 RVA: 0x0001F925 File Offset: 0x0001DB25
		public int IndexOf(T item, Func<T, T, bool> comparer)
		{
			return this.IndexOf<T>(item, new Func<T, T>(ArraySet<T>.IdentitySelect), comparer);
		}

		/// <summary>Find the current index of element within the set</summary>
		/// <typeparam name="K">selected type</typeparam>
		/// <param name="item">item to find</param>
		/// <param name="select">selector for item to compare</param>
		/// <param name="comparer">item to compare</param>
		/// <returns>index of the item else (-1)</returns>
		// Token: 0x06000764 RID: 1892 RVA: 0x0001F93C File Offset: 0x0001DB3C
		public int IndexOf<K>(K item, Func<T, K> select, Func<K, K, bool> comparer)
		{
			T[] array = this.items;
			if (array != null)
			{
				int num = this.count;
				for (int i = 0; i < num; i++)
				{
					if (comparer(item, select(array[i])))
					{
						return i;
					}
				}
			}
			return -1;
		}

		/// <summary>Remove the matched item from within the set</summary>
		/// <param name="item">item to find within the set</param>
		/// <param name="equalityComparer">comparer to find item to remove</param>
		/// <returns>the item that was actually contained else its default</returns>
		// Token: 0x06000765 RID: 1893 RVA: 0x0001F980 File Offset: 0x0001DB80
		public T Remove(T item, Func<T, T, bool> equalityComparer)
		{
			int num = this.IndexOf(item, equalityComparer);
			if (0 <= num)
			{
				item = this.items[num];
				this.RemoveAt(num);
				return item;
			}
			return default(T);
		}

		/// <summary>Remove an item at a specific index from within the set</summary>
		/// <param name="index">index of item to remove within the set</param>
		// Token: 0x06000766 RID: 1894 RVA: 0x0001F9BC File Offset: 0x0001DBBC
		public void RemoveAt(int index)
		{
			T[] array = this.items;
			int num = --this.count;
			array[index] = array[num];
			array[num] = default(T);
			if (num == 0 && 256 <= array.Length)
			{
				this.items = null;
			}
			else if (256 < array.Length && num < array.Length / 4)
			{
				Array.Resize<T>(ref this.items, array.Length / 2);
			}
			this.version++;
		}

		/// <summary>Sort array based on selected value out of item being stored</summary>
		/// <typeparam name="K">selected type</typeparam>
		/// <param name="selector">selector</param>
		/// <param name="comparer">comparer</param>
		// Token: 0x06000767 RID: 1895 RVA: 0x0001FA48 File Offset: 0x0001DC48
		public void Sort<K>(Func<T, K> selector, Func<K, K, int> comparer)
		{
			if (this.items != null)
			{
				ArraySet<T>.SelectorComparer<K> selectorComparer;
				selectorComparer.Selector = selector;
				selectorComparer.Comparer = comparer;
				Array.Sort<T>(this.items, 0, this.count, selectorComparer);
			}
		}

		/// <summary>Sets the capacity to the actual number of elements in the ArraySet.</summary>
		// Token: 0x06000768 RID: 1896 RVA: 0x0001FA85 File Offset: 0x0001DC85
		public void TrimToSize()
		{
			Array.Resize<T>(ref this.items, this.count);
		}

		/// <summary>identity selector, returns self</summary>
		/// <param name="arg">input</param>
		/// <returns>output</returns>
		// Token: 0x06000769 RID: 1897 RVA: 0x0001FA98 File Offset: 0x0001DC98
		private static T IdentitySelect(T arg)
		{
			return arg;
		}

		/// <summary>item array of T</summary>
		// Token: 0x0400048A RID: 1162
		private T[] items;

		/// <summary>count of elements in the items array</summary>
		// Token: 0x0400048B RID: 1163
		private int count;

		/// <summary>number of Add and RemoveAt operations</summary>
		// Token: 0x0400048C RID: 1164
		private int version;

		/// <summary>Compare selected value out of t</summary>
		/// <typeparam name="K">comparison type</typeparam>
		// Token: 0x020000E2 RID: 226
		private struct SelectorComparer<K> : IComparer<T>
		{
			/// <summary>Compare</summary>
			/// <param name="x">x</param>
			/// <param name="y">y</param>
			/// <returns>int</returns>
			// Token: 0x0600076A RID: 1898 RVA: 0x0001FA9B File Offset: 0x0001DC9B
			int IComparer<T>.Compare(T x, T y)
			{
				return this.Comparer(this.Selector(x), this.Selector(y));
			}

			/// <summary>Select something out of T</summary>
			// Token: 0x0400048D RID: 1165
			internal Func<T, K> Selector;

			/// <summary>Comparer of selected value</summary>
			// Token: 0x0400048E RID: 1166
			internal Func<K, K, int> Comparer;
		}
	}
}
