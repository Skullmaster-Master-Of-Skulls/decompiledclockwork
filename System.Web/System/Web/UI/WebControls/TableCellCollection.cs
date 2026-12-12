using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	/// <summary>Encapsulates a collection of <see cref="T:System.Web.UI.WebControls.TableHeaderCell" /> and <see cref="T:System.Web.UI.WebControls.TableCell" /> objects that make up a row in a <see cref="T:System.Web.UI.WebControls.Table" /> control. This class cannot be inherited.</summary>
	// Token: 0x020004E5 RID: 1253
	[Editor("System.Web.UI.Design.WebControls.TableCellsCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public sealed class TableCellCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x06003E94 RID: 16020 RVA: 0x000C9758 File Offset: 0x000C7958
		internal TableCellCollection(TableRow owner)
		{
			this.owner = owner;
		}

		/// <summary>Gets the number of <see cref="T:System.Web.UI.WebControls.TableCell" /> objects in the <see cref="T:System.Web.UI.WebControls.TableCellCollection" />.</summary>
		/// <returns>The number of <see cref="T:System.Web.UI.WebControls.TableCell" /> objects in the <see cref="T:System.Web.UI.WebControls.TableCellCollection" />. The default is 0.</returns>
		// Token: 0x1700123E RID: 4670
		// (get) Token: 0x06003E95 RID: 16021 RVA: 0x000C9767 File Offset: 0x000C7967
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

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.TableCell" /> from the <see cref="T:System.Web.UI.WebControls.TableCellCollection" /> at the specified index.</summary>
		/// <param name="index">An ordinal index value that specifies the <see cref="T:System.Web.UI.WebControls.TableCell" /> to return. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableCell" /> that represents an element in the <see cref="T:System.Web.UI.WebControls.TableCellCollection" />.</returns>
		// Token: 0x1700123F RID: 4671
		public TableCell this[int index]
		{
			get
			{
				return (TableCell)this.owner.Controls[index];
			}
		}

		/// <summary>Appends the specified <see cref="T:System.Web.UI.WebControls.TableCell" /> to the end of the <see cref="T:System.Web.UI.WebControls.TableCellCollection" />.</summary>
		/// <param name="cell">The <see cref="T:System.Web.UI.WebControls.TableCell" /> to add to the collection. </param>
		/// <returns>The index number of the <see cref="T:System.Web.UI.WebControls.TableCell" />.</returns>
		// Token: 0x06003E97 RID: 16023 RVA: 0x000C97A0 File Offset: 0x000C79A0
		public int Add(TableCell cell)
		{
			this.AddAt(-1, cell);
			return this.owner.Controls.Count - 1;
		}

		/// <summary>Adds the specified <see cref="T:System.Web.UI.WebControls.TableCell" /> to the <see cref="T:System.Web.UI.WebControls.TableCellCollection" /> at the specified index location.</summary>
		/// <param name="index">The location in the <see cref="T:System.Web.UI.WebControls.TableCellCollection" /> at which to add the <see cref="T:System.Web.UI.WebControls.TableCell" />. </param>
		/// <param name="cell">The <see cref="T:System.Web.UI.WebControls.TableCell" /> to add to the <see cref="T:System.Web.UI.WebControls.TableCellCollection" />. </param>
		// Token: 0x06003E98 RID: 16024 RVA: 0x000C97BC File Offset: 0x000C79BC
		public void AddAt(int index, TableCell cell)
		{
			this.owner.Controls.AddAt(index, cell);
		}

		/// <summary>Appends the <see cref="T:System.Web.UI.WebControls.TableCell" /> objects from the specified array to the end of the collection.</summary>
		/// <param name="cells">The array containing the <see cref="T:System.Web.UI.WebControls.TableCell" /> objects to add to the collection. </param>
		/// <exception cref="T:System.ArgumentNullException">The value of the <paramref name="cells" /> parameter is <see langword="null" />. </exception>
		// Token: 0x06003E99 RID: 16025 RVA: 0x000C97D0 File Offset: 0x000C79D0
		public void AddRange(TableCell[] cells)
		{
			if (cells == null)
			{
				throw new ArgumentNullException("cells");
			}
			foreach (TableCell tableCell in cells)
			{
				this.Add(tableCell);
			}
		}

		/// <summary>Removes all <see cref="T:System.Web.UI.WebControls.TableCell" /> objects from the <see cref="T:System.Web.UI.WebControls.TableCellCollection" />.</summary>
		// Token: 0x06003E9A RID: 16026 RVA: 0x000C9807 File Offset: 0x000C7A07
		public void Clear()
		{
			if (this.owner.HasControls())
			{
				this.owner.Controls.Clear();
			}
		}

		/// <summary>Returns a value that represents the index of the specified <see cref="T:System.Web.UI.WebControls.TableCell" /> from the <see cref="T:System.Web.UI.WebControls.TableCellCollection" />.</summary>
		/// <param name="cell">The <see cref="T:System.Web.UI.WebControls.TableCell" /> to get the index of in the <see cref="T:System.Web.UI.WebControls.TableCellCollection" />. </param>
		/// <returns>The index of the specified <see cref="T:System.Web.UI.WebControls.TableCell" /> within the <see cref="T:System.Web.UI.WebControls.TableCellCollection" />. The default is -1, which indicates that a match has not been found.</returns>
		// Token: 0x06003E9B RID: 16027 RVA: 0x000C9826 File Offset: 0x000C7A26
		public int GetCellIndex(TableCell cell)
		{
			if (this.owner.HasControls())
			{
				return this.owner.Controls.IndexOf(cell);
			}
			return -1;
		}

		/// <summary>Returns a <see cref="T:System.Collections.IEnumerator" /> implemented object that contains all <see cref="T:System.Web.UI.WebControls.TableCell" /> objects in the <see cref="T:System.Web.UI.WebControls.TableCellCollection" />.</summary>
		/// <returns>A <see cref="T:System.Collections.IEnumerator" /> implemented object that contains all <see cref="T:System.Web.UI.WebControls.TableCell" /> objects within the <see cref="T:System.Web.UI.WebControls.TableCellCollection" />.</returns>
		// Token: 0x06003E9C RID: 16028 RVA: 0x000C9848 File Offset: 0x000C7A48
		public IEnumerator GetEnumerator()
		{
			return this.owner.Controls.GetEnumerator();
		}

		/// <summary>Copies the items from the <see cref="T:System.Web.UI.WebControls.TableCellCollection" /> to the specified <see cref="T:System.Array" />, starting with the specified index in the <see cref="T:System.Array" />.</summary>
		/// <param name="array">A zero-based <see cref="T:System.Array" /> that receives the copied items from the <see cref="T:System.Web.UI.WebControls.TableCellCollection" />. </param>
		/// <param name="index">The first index in the specified <see cref="T:System.Array" /> to receive the items. </param>
		// Token: 0x06003E9D RID: 16029 RVA: 0x000C985C File Offset: 0x000C7A5C
		public void CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		/// <summary>Gets the object that can be used to synchronize access to the <see cref="T:System.Web.UI.WebControls.TableCellCollection" />.</summary>
		/// <returns>An object that can be used to synchronize access to the collection.</returns>
		// Token: 0x17001240 RID: 4672
		// (get) Token: 0x06003E9E RID: 16030 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.TableCellCollection" /> is read-only.</summary>
		/// <returns>
		///     <see langword="false" /> for all cases.</returns>
		// Token: 0x17001241 RID: 4673
		// (get) Token: 0x06003E9F RID: 16031 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether access to the <see cref="T:System.Web.UI.WebControls.TableCellCollection" /> is synchronized (thread-safe).</summary>
		/// <returns>
		///     <see langword="false" /> for all cases.</returns>
		// Token: 0x17001242 RID: 4674
		// (get) Token: 0x06003EA0 RID: 16032 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.WebControls.TableCell" /> from the <see cref="T:System.Web.UI.WebControls.TableCellCollection" />.</summary>
		/// <param name="cell">The <see cref="T:System.Web.UI.WebControls.TableCell" /> to remove from the <see cref="T:System.Web.UI.WebControls.TableCellCollection" />. </param>
		// Token: 0x06003EA1 RID: 16033 RVA: 0x000C988C File Offset: 0x000C7A8C
		public void Remove(TableCell cell)
		{
			this.owner.Controls.Remove(cell);
		}

		/// <summary>Removes a <see cref="T:System.Web.UI.WebControls.TableCell" /> from the <see cref="T:System.Web.UI.WebControls.TableCellCollection" /> at the specified index.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.UI.WebControls.TableCell" /> to remove from the <see cref="T:System.Web.UI.WebControls.TableCellCollection" />. </param>
		// Token: 0x06003EA2 RID: 16034 RVA: 0x000C989F File Offset: 0x000C7A9F
		public void RemoveAt(int index)
		{
			this.owner.Controls.RemoveAt(index);
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.IList.Item(System.Int32)" />.</summary>
		/// <param name="index">The zero-based index of the element to get or set. </param>
		/// <returns>The element at the specified index.</returns>
		// Token: 0x17001243 RID: 4675
		object IList.this[int index]
		{
			get
			{
				return this.owner.Controls[index];
			}
			set
			{
				this.RemoveAt(index);
				this.AddAt(index, (TableCell)value);
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.IList.IsFixedSize" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the list has a fixed size; otherwise, <see langword="false" /></returns>
		// Token: 0x17001244 RID: 4676
		// (get) Token: 0x06003EA5 RID: 16037 RVA: 0x00007722 File Offset: 0x00005922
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
		// Token: 0x06003EA6 RID: 16038 RVA: 0x000C98DB File Offset: 0x000C7ADB
		int IList.Add(object o)
		{
			return this.Add((TableCell)o);
		}

		/// <summary>Determines whether the specified object is contained within the collection.</summary>
		/// <param name="o">The object to locate within the collection.</param>
		/// <returns>
		///     <see langword="true" /> if the object is in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003EA7 RID: 16039 RVA: 0x000C98E9 File Offset: 0x000C7AE9
		bool IList.Contains(object o)
		{
			return this.owner.Controls.Contains((TableCell)o);
		}

		/// <summary>Searches for the specified object and returns the zero-based index of the first occurrence within the collection.</summary>
		/// <param name="o">The object to locate within the collection.</param>
		/// <returns>The zero-based index of the first occurrence of the object within the collection; otherwise, -1 if the object is not in the collection.</returns>
		// Token: 0x06003EA8 RID: 16040 RVA: 0x000C9901 File Offset: 0x000C7B01
		int IList.IndexOf(object o)
		{
			return this.owner.Controls.IndexOf((TableCell)o);
		}

		/// <summary>Inserts an object into the collection at the specified index.</summary>
		/// <param name="index">The zero-based index within the collection at which to insert the object.</param>
		/// <param name="o">The object to insert into the collection.</param>
		// Token: 0x06003EA9 RID: 16041 RVA: 0x000C9919 File Offset: 0x000C7B19
		void IList.Insert(int index, object o)
		{
			this.owner.Controls.AddAt(index, (TableCell)o);
		}

		/// <summary>Removes an object from the collection.</summary>
		/// <param name="o">The object to remove from the collection.</param>
		// Token: 0x06003EAA RID: 16042 RVA: 0x000C9932 File Offset: 0x000C7B32
		void IList.Remove(object o)
		{
			this.owner.Controls.Remove((TableCell)o);
		}

		// Token: 0x0400240F RID: 9231
		private TableRow owner;
	}
}
