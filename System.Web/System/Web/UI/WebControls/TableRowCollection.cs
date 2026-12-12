using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	/// <summary>Encapsulates a collection of <see cref="T:System.Web.UI.WebControls.TableRow" /> objects that represent a single row in a <see cref="T:System.Web.UI.WebControls.Table" /> control. This class cannot be inherited.</summary>
	// Token: 0x020004EC RID: 1260
	[Editor("System.Web.UI.Design.WebControls.TableRowsCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public sealed class TableRowCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x06003ED0 RID: 16080 RVA: 0x000C9F85 File Offset: 0x000C8185
		internal TableRowCollection(Table owner)
		{
			this.owner = owner;
		}

		/// <summary>Gets the number of <see cref="T:System.Web.UI.WebControls.TableRow" /> objects in the <see cref="T:System.Web.UI.WebControls.TableRowCollection" />.</summary>
		/// <returns>The number of <see cref="T:System.Web.UI.WebControls.TableRow" /> objects in the <see cref="T:System.Web.UI.WebControls.TableRowCollection" />. The default is 0.</returns>
		// Token: 0x17001251 RID: 4689
		// (get) Token: 0x06003ED1 RID: 16081 RVA: 0x000C9F94 File Offset: 0x000C8194
		public int Count
		{
			get
			{
				if (this.owner.HasControls())
				{
					return this.owner.Controls.Count;
				}
				return 0;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.TableRow" /> from the <see cref="T:System.Web.UI.WebControls.TableRowCollection" /> at the specified index.</summary>
		/// <param name="index">An ordinal index value that specifies which <see cref="T:System.Web.UI.WebControls.TableRow" /> object to return. This index is zero-based.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableRow" /> that represents an element in the <see cref="T:System.Web.UI.WebControls.TableRowCollection" />.</returns>
		// Token: 0x17001252 RID: 4690
		public TableRow this[int index]
		{
			get
			{
				return (TableRow)this.owner.Controls[index];
			}
		}

		/// <summary>Appends the specified <see cref="T:System.Web.UI.WebControls.TableRow" /> object to the end of the <see cref="T:System.Web.UI.WebControls.TableRowCollection" />.</summary>
		/// <param name="row">The <see cref="T:System.Web.UI.WebControls.TableRow" /> object to add to the <see cref="T:System.Web.UI.WebControls.TableRowCollection" />. </param>
		/// <returns>The index of the <see cref="T:System.Web.UI.WebControls.TableRow" />.</returns>
		// Token: 0x06003ED3 RID: 16083 RVA: 0x000C9FCD File Offset: 0x000C81CD
		public int Add(TableRow row)
		{
			this.AddAt(-1, row);
			return this.owner.Controls.Count - 1;
		}

		/// <summary>Adds the specified <see cref="T:System.Web.UI.WebControls.TableRow" /> object to the <see cref="T:System.Web.UI.WebControls.TableRowCollection" /> at the specified index location.</summary>
		/// <param name="index">The location in the <see cref="T:System.Web.UI.WebControls.TableRowCollection" /> at which to add the <see cref="T:System.Web.UI.WebControls.TableRow" />. </param>
		/// <param name="row">The <see cref="T:System.Web.UI.WebControls.TableRow" /> object to add to the <see cref="T:System.Web.UI.WebControls.TableRowCollection" />. </param>
		// Token: 0x06003ED4 RID: 16084 RVA: 0x000C9FE9 File Offset: 0x000C81E9
		public void AddAt(int index, TableRow row)
		{
			this.owner.Controls.AddAt(index, row);
			if (row.TableSection != TableRowSection.TableBody)
			{
				this.owner.HasRowSections = true;
			}
		}

		/// <summary>Appends the <see cref="T:System.Web.UI.WebControls.TableRow" /> objects from the specified array to the end of the collection.</summary>
		/// <param name="rows">The array containing the <see cref="T:System.Web.UI.WebControls.TableRow" /> objects to add to the collection. </param>
		/// <exception cref="T:System.ArgumentNullException">The value of the <paramref name="rows" /> parameter is <see langword="null" />. </exception>
		// Token: 0x06003ED5 RID: 16085 RVA: 0x000CA014 File Offset: 0x000C8214
		public void AddRange(TableRow[] rows)
		{
			if (rows == null)
			{
				throw new ArgumentNullException("rows");
			}
			foreach (TableRow tableRow in rows)
			{
				this.Add(tableRow);
			}
		}

		/// <summary>Removes all <see cref="T:System.Web.UI.WebControls.TableRow" /> controls from the <see cref="T:System.Web.UI.WebControls.TableRowCollection" />.</summary>
		// Token: 0x06003ED6 RID: 16086 RVA: 0x000CA04B File Offset: 0x000C824B
		public void Clear()
		{
			if (this.owner.HasControls())
			{
				this.owner.Controls.Clear();
				this.owner.HasRowSections = false;
			}
		}

		/// <summary>Returns a value that represents the index of the specified <see cref="T:System.Web.UI.WebControls.TableRow" /> from the <see cref="T:System.Web.UI.WebControls.TableRowCollection" />.</summary>
		/// <param name="row">The <see cref="T:System.Web.UI.WebControls.TableRow" /> object to search for in the <see cref="T:System.Web.UI.WebControls.TableRowCollection" />. </param>
		/// <returns>The ordinal index position of the specified <see cref="T:System.Web.UI.WebControls.TableRow" /> within the collection. The default is -1, which indicates that the specified <see cref="T:System.Web.UI.WebControls.TableRow" /> has not been found.</returns>
		// Token: 0x06003ED7 RID: 16087 RVA: 0x000CA076 File Offset: 0x000C8276
		public int GetRowIndex(TableRow row)
		{
			if (this.owner.HasControls())
			{
				return this.owner.Controls.IndexOf(row);
			}
			return -1;
		}

		/// <summary>Returns a <see cref="T:System.Collections.IEnumerator" /> implemented object that contains all <see cref="T:System.Web.UI.WebControls.TableRow" /> objects within the <see cref="T:System.Web.UI.WebControls.TableRowCollection" />.</summary>
		/// <returns>A <see cref="T:System.Collections.IEnumerator" /> implemented object that contains all <see cref="T:System.Web.UI.WebControls.TableRow" /> objects within the <see cref="T:System.Web.UI.WebControls.TableRowCollection" />.</returns>
		// Token: 0x06003ED8 RID: 16088 RVA: 0x000CA098 File Offset: 0x000C8298
		public IEnumerator GetEnumerator()
		{
			return this.owner.Controls.GetEnumerator();
		}

		/// <summary>Copies the items from the <see cref="T:System.Web.UI.WebControls.TableRowCollection" /> to the specified <see cref="T:System.Array" />, starting with the specified index in the <see cref="T:System.Array" />.</summary>
		/// <param name="array">A zero-based <see cref="T:System.Array" /> that receives the copied items from the <see cref="T:System.Web.UI.WebControls.TableRowCollection" />. </param>
		/// <param name="index">The first position in the specified <see cref="T:System.Array" /> to receive copied contents. </param>
		// Token: 0x06003ED9 RID: 16089 RVA: 0x000CA0AC File Offset: 0x000C82AC
		public void CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		/// <summary>Gets the object that can be used to synchronize access to the <see cref="T:System.Web.UI.WebControls.TableRowCollection" />.</summary>
		/// <returns>An object that can be used to synchronize access to the collection.</returns>
		// Token: 0x17001253 RID: 4691
		// (get) Token: 0x06003EDA RID: 16090 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.TableRowCollection" /> is read-only.</summary>
		/// <returns>
		///     <see langword="false" /> for all cases.</returns>
		// Token: 0x17001254 RID: 4692
		// (get) Token: 0x06003EDB RID: 16091 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether access to the <see cref="T:System.Web.UI.WebControls.TableRowCollection" /> is synchronized (thread-safe).</summary>
		/// <returns>
		///     <see langword="false" /> for all cases.</returns>
		// Token: 0x17001255 RID: 4693
		// (get) Token: 0x06003EDC RID: 16092 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.WebControls.TableRow" /> from the <see cref="T:System.Web.UI.WebControls.TableRowCollection" />.</summary>
		/// <param name="row">The <see cref="T:System.Web.UI.WebControls.TableRow" /> object to remove from the <see cref="T:System.Web.UI.WebControls.TableRowCollection" />. </param>
		// Token: 0x06003EDD RID: 16093 RVA: 0x000CA0DC File Offset: 0x000C82DC
		public void Remove(TableRow row)
		{
			this.owner.Controls.Remove(row);
		}

		/// <summary>Removes a <see cref="T:System.Web.UI.WebControls.TableRow" /> from the <see cref="T:System.Web.UI.WebControls.TableRowCollection" /> at the specified index.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.UI.WebControls.TableRow" /> object to remove from the <see cref="T:System.Web.UI.WebControls.TableRowCollection" />. </param>
		// Token: 0x06003EDE RID: 16094 RVA: 0x000CA0EF File Offset: 0x000C82EF
		public void RemoveAt(int index)
		{
			this.owner.Controls.RemoveAt(index);
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.IList.Item(System.Int32)" />.</summary>
		/// <param name="index">The zero-based index of the element to get or set. </param>
		/// <returns>The element at the specified index.</returns>
		// Token: 0x17001256 RID: 4694
		object IList.this[int index]
		{
			get
			{
				return this.owner.Controls[index];
			}
			set
			{
				this.RemoveAt(index);
				this.AddAt(index, (TableRow)value);
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.IList.IsFixedSize" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the list has a fixed size; otherwise, <see langword="false" /></returns>
		// Token: 0x17001257 RID: 4695
		// (get) Token: 0x06003EE1 RID: 16097 RVA: 0x00007722 File Offset: 0x00005922
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		/// <summary>Adds an object to the collection.</summary>
		/// <param name="o">The object to add to the collection.</param>
		/// <returns>The index at which the object was added to the collection.</returns>
		// Token: 0x06003EE2 RID: 16098 RVA: 0x000CA12B File Offset: 0x000C832B
		int IList.Add(object o)
		{
			return this.Add((TableRow)o);
		}

		/// <summary>Determines whether the specified object is contained within the collection.</summary>
		/// <param name="o">The object to locate within the collection.</param>
		/// <returns>
		///     <see langword="true" /> if the object is in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003EE3 RID: 16099 RVA: 0x000CA139 File Offset: 0x000C8339
		bool IList.Contains(object o)
		{
			return this.owner.Controls.Contains((TableRow)o);
		}

		/// <summary>Searches for the specified object and returns the zero-based index of the first occurrence within the collection.</summary>
		/// <param name="o">The object to locate within the collection.</param>
		/// <returns>The zero-based index of the first occurrence of the object within the collection; otherwise, -1 if the object is not in the collection.</returns>
		// Token: 0x06003EE4 RID: 16100 RVA: 0x000CA151 File Offset: 0x000C8351
		int IList.IndexOf(object o)
		{
			return this.owner.Controls.IndexOf((TableRow)o);
		}

		/// <summary>Inserts an object into the collection at the specified index.</summary>
		/// <param name="index">The zero-based index within the collection at which to insert the object.</param>
		/// <param name="o">The object to insert into the collection.</param>
		// Token: 0x06003EE5 RID: 16101 RVA: 0x000CA169 File Offset: 0x000C8369
		void IList.Insert(int index, object o)
		{
			this.AddAt(index, (TableRow)o);
		}

		/// <summary>Removes an object from the collection.</summary>
		/// <param name="o">The object to remove from the collection.</param>
		// Token: 0x06003EE6 RID: 16102 RVA: 0x000CA178 File Offset: 0x000C8378
		void IList.Remove(object o)
		{
			this.Remove((TableRow)o);
		}

		// Token: 0x04002418 RID: 9240
		private Table owner;
	}
}
