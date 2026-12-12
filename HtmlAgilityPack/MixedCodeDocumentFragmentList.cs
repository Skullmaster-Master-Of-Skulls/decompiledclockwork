using System;
using System.Collections;
using System.Collections.Generic;

namespace HtmlAgilityPack
{
	/// <summary>
	/// Represents a list of mixed code fragments.
	/// </summary>
	// Token: 0x0200001D RID: 29
	public class MixedCodeDocumentFragmentList : IEnumerable
	{
		// Token: 0x060001FD RID: 509 RVA: 0x00010019 File Offset: 0x0000E219
		internal MixedCodeDocumentFragmentList(MixedCodeDocument doc)
		{
			this._doc = doc;
		}

		/// <summary>
		///  Gets the Document
		/// </summary>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001FE RID: 510 RVA: 0x00010033 File Offset: 0x0000E233
		public MixedCodeDocument Doc
		{
			get
			{
				return this._doc;
			}
		}

		/// <summary>
		/// Gets the number of fragments contained in the list.
		/// </summary>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001FF RID: 511 RVA: 0x0001003B File Offset: 0x0000E23B
		public int Count
		{
			get
			{
				return this._items.Count;
			}
		}

		/// <summary>
		/// Gets a fragment from the list using its index.
		/// </summary>
		// Token: 0x17000075 RID: 117
		public MixedCodeDocumentFragment this[int index]
		{
			get
			{
				return this._items[index];
			}
		}

		/// <summary>
		/// Gets an enumerator that can iterate through the fragment list.
		/// </summary>
		// Token: 0x06000201 RID: 513 RVA: 0x00010056 File Offset: 0x0000E256
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <summary>
		/// Appends a fragment to the list of fragments.
		/// </summary>
		/// <param name="newFragment">The fragment to append. May not be null.</param>
		// Token: 0x06000202 RID: 514 RVA: 0x0001005E File Offset: 0x0000E25E
		public void Append(MixedCodeDocumentFragment newFragment)
		{
			if (newFragment == null)
			{
				throw new ArgumentNullException("newFragment");
			}
			this._items.Add(newFragment);
		}

		/// <summary>
		/// Gets an enumerator that can iterate through the fragment list.
		/// </summary>
		// Token: 0x06000203 RID: 515 RVA: 0x0001007A File Offset: 0x0000E27A
		public MixedCodeDocumentFragmentList.MixedCodeDocumentFragmentEnumerator GetEnumerator()
		{
			return new MixedCodeDocumentFragmentList.MixedCodeDocumentFragmentEnumerator(this._items);
		}

		/// <summary>
		/// Prepends a fragment to the list of fragments.
		/// </summary>
		/// <param name="newFragment">The fragment to append. May not be null.</param>
		// Token: 0x06000204 RID: 516 RVA: 0x00010087 File Offset: 0x0000E287
		public void Prepend(MixedCodeDocumentFragment newFragment)
		{
			if (newFragment == null)
			{
				throw new ArgumentNullException("newFragment");
			}
			this._items.Insert(0, newFragment);
		}

		/// <summary>
		/// Remove a fragment from the list of fragments. If this fragment was not in the list, an exception will be raised.
		/// </summary>
		/// <param name="fragment">The fragment to remove. May not be null.</param>
		// Token: 0x06000205 RID: 517 RVA: 0x000100A4 File Offset: 0x0000E2A4
		public void Remove(MixedCodeDocumentFragment fragment)
		{
			if (fragment == null)
			{
				throw new ArgumentNullException("fragment");
			}
			int fragmentIndex = this.GetFragmentIndex(fragment);
			if (fragmentIndex == -1)
			{
				throw new IndexOutOfRangeException();
			}
			this.RemoveAt(fragmentIndex);
		}

		/// <summary>
		/// Remove all fragments from the list.
		/// </summary>
		// Token: 0x06000206 RID: 518 RVA: 0x000100D8 File Offset: 0x0000E2D8
		public void RemoveAll()
		{
			this._items.Clear();
		}

		/// <summary>
		/// Remove a fragment from the list of fragments, using its index in the list.
		/// </summary>
		/// <param name="index">The index of the fragment to remove.</param>
		// Token: 0x06000207 RID: 519 RVA: 0x000100E5 File Offset: 0x0000E2E5
		public void RemoveAt(int index)
		{
			this._items.RemoveAt(index);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x000100D8 File Offset: 0x0000E2D8
		internal void Clear()
		{
			this._items.Clear();
		}

		// Token: 0x06000209 RID: 521 RVA: 0x000100F4 File Offset: 0x0000E2F4
		internal int GetFragmentIndex(MixedCodeDocumentFragment fragment)
		{
			if (fragment == null)
			{
				throw new ArgumentNullException("fragment");
			}
			for (int i = 0; i < this._items.Count; i++)
			{
				if (this._items[i] == fragment)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x040000B4 RID: 180
		private MixedCodeDocument _doc;

		// Token: 0x040000B5 RID: 181
		private IList<MixedCodeDocumentFragment> _items = new List<MixedCodeDocumentFragment>();

		/// <summary>
		/// Represents a fragment enumerator.
		/// </summary>
		// Token: 0x0200003D RID: 61
		public class MixedCodeDocumentFragmentEnumerator : IEnumerator
		{
			// Token: 0x060002C7 RID: 711 RVA: 0x00011FEF File Offset: 0x000101EF
			internal MixedCodeDocumentFragmentEnumerator(IList<MixedCodeDocumentFragment> items)
			{
				this._items = items;
				this._index = -1;
			}

			/// <summary>
			/// Gets the current element in the collection.
			/// </summary>
			// Token: 0x1700009A RID: 154
			// (get) Token: 0x060002C8 RID: 712 RVA: 0x00012005 File Offset: 0x00010205
			public MixedCodeDocumentFragment Current
			{
				get
				{
					return this._items[this._index];
				}
			}

			/// <summary>
			/// Gets the current element in the collection.
			/// </summary>
			// Token: 0x1700009B RID: 155
			// (get) Token: 0x060002C9 RID: 713 RVA: 0x00012018 File Offset: 0x00010218
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			/// <summary>
			/// Advances the enumerator to the next element of the collection.
			/// </summary>
			/// <returns>true if the enumerator was successfully advanced to the next element; false if the enumerator has passed the end of the collection.</returns>
			// Token: 0x060002CA RID: 714 RVA: 0x00012020 File Offset: 0x00010220
			public bool MoveNext()
			{
				this._index++;
				return this._index < this._items.Count;
			}

			/// <summary>
			/// Sets the enumerator to its initial position, which is before the first element in the collection.
			/// </summary>
			// Token: 0x060002CB RID: 715 RVA: 0x00012043 File Offset: 0x00010243
			public void Reset()
			{
				this._index = -1;
			}

			// Token: 0x0400014E RID: 334
			private int _index;

			// Token: 0x0400014F RID: 335
			private IList<MixedCodeDocumentFragment> _items;
		}
	}
}
