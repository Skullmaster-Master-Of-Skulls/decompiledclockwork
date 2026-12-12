using System;
using System.Collections;
using System.Design;
using System.Globalization;

namespace System.Web.UI.Design
{
	/// <summary>Represents a collection of <see cref="T:System.Web.UI.Design.DesignerRegion" /> objects within a control designer.</summary>
	// Token: 0x02000035 RID: 53
	public class DesignerRegionCollection : IList, ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.DesignerRegionCollection" /> class.</summary>
		// Token: 0x060001C3 RID: 451 RVA: 0x0000362F File Offset: 0x0000182F
		public DesignerRegionCollection()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.DesignerRegionCollection" /> class for the specified control designer.</summary>
		/// <param name="owner">The control designer that owns this collection of designer regions.</param>
		// Token: 0x060001C4 RID: 452 RVA: 0x0000CDB1 File Offset: 0x0000AFB1
		public DesignerRegionCollection(ControlDesigner owner)
		{
			this._owner = owner;
		}

		/// <summary>Gets the number of <see cref="T:System.Web.UI.Design.DesignerRegion" /> objects in the collection.</summary>
		/// <returns>The number of <see cref="T:System.Web.UI.Design.DesignerRegion" /> objects in the collection.</returns>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000CDC0 File Offset: 0x0000AFC0
		public int Count
		{
			get
			{
				return this.InternalList.Count;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x0000CDCD File Offset: 0x0000AFCD
		private ArrayList InternalList
		{
			get
			{
				if (this._list == null)
				{
					this._list = new ArrayList();
				}
				return this._list;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.Design.DesignerRegionCollection" /> object has a fixed size.</summary>
		/// <returns>
		///   <see langword="true" />, if the size of the collection cannot be changed by adding or removing items; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000CDE8 File Offset: 0x0000AFE8
		public bool IsFixedSize
		{
			get
			{
				return this.InternalList.IsFixedSize;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.Design.DesignerRegionCollection" /> object is read-only.</summary>
		/// <returns>
		///   <see langword="true" />, if the collection cannot be changed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000CDF5 File Offset: 0x0000AFF5
		public bool IsReadOnly
		{
			get
			{
				return this.InternalList.IsReadOnly;
			}
		}

		/// <summary>Gets a value indicating whether access to the <see cref="T:System.Web.UI.Design.DesignerRegionCollection" /> object is synchronized (thread safe).</summary>
		/// <returns>
		///   <see langword="true" />, if access to the <see cref="T:System.Web.UI.Design.DesignerRegionCollection" /> is synchronized; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000CE02 File Offset: 0x0000B002
		public bool IsSynchronized
		{
			get
			{
				return this.InternalList.IsSynchronized;
			}
		}

		/// <summary>Gets the control designer that owns the designer region collection.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Design.ControlDesigner" /> that represents the control designer that owns the <see cref="T:System.Web.UI.Design.DesignerRegionCollection" />.</returns>
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001CA RID: 458 RVA: 0x0000CE0F File Offset: 0x0000B00F
		public ControlDesigner Owner
		{
			get
			{
				return this._owner;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Web.UI.Design.DesignerRegionCollection" /> object.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Web.UI.Design.DesignerRegionCollection" />.</returns>
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001CB RID: 459 RVA: 0x0000CE17 File Offset: 0x0000B017
		public object SyncRoot
		{
			get
			{
				return this.InternalList.SyncRoot;
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Web.UI.Design.DesignerRegion" /> object at the specified index in the collection.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Web.UI.Design.DesignerRegion" /> to get or set in the collection.</param>
		/// <returns>The <see cref="T:System.Web.UI.Design.DesignerRegion" /> at the specified index in the collection.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="value" /> is less than zero.  
		/// -or-
		///  <paramref name="value" /> is greater than the <see cref="P:System.Web.UI.Design.DesignerRegionCollection.Count" /> property.</exception>
		// Token: 0x17000068 RID: 104
		public DesignerRegion this[int index]
		{
			get
			{
				return (DesignerRegion)this.InternalList[index];
			}
			set
			{
				this.InternalList[index] = value;
			}
		}

		/// <summary>Adds the specified <see cref="T:System.Web.UI.Design.DesignerRegion" /> object to the end of the collection.</summary>
		/// <param name="region">The <see cref="T:System.Web.UI.Design.DesignerRegion" /> to add to the collection.</param>
		/// <returns>The index at which the region was added to the collection.</returns>
		// Token: 0x060001CE RID: 462 RVA: 0x0000CE46 File Offset: 0x0000B046
		public int Add(DesignerRegion region)
		{
			return this.InternalList.Add(region);
		}

		/// <summary>Removes all regions from the collection.</summary>
		// Token: 0x060001CF RID: 463 RVA: 0x0000CE54 File Offset: 0x0000B054
		public void Clear()
		{
			this.InternalList.Clear();
		}

		/// <summary>Copies the elements of the collection to an <see cref="T:System.Array" /> object, starting at a particular <see cref="T:System.Array" /> index.</summary>
		/// <param name="array">The <see cref="T:System.Array" /> that is the destination of the copied regions. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x060001D0 RID: 464 RVA: 0x0000CE61 File Offset: 0x0000B061
		public void CopyTo(Array array, int index)
		{
			this.InternalList.CopyTo(array, index);
		}

		/// <summary>Returns an enumerator that iterates through the collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
		// Token: 0x060001D1 RID: 465 RVA: 0x0000CE70 File Offset: 0x0000B070
		public IEnumerator GetEnumerator()
		{
			return this.InternalList.GetEnumerator();
		}

		/// <summary>Gets a value indicating whether the specified region is contained within the collection.</summary>
		/// <param name="region">The <see cref="T:System.Web.UI.Design.DesignerRegion" /> to locate within the collection.</param>
		/// <returns>
		///   <see langword="true" />, if the region is in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x060001D2 RID: 466 RVA: 0x0000CE7D File Offset: 0x0000B07D
		public bool Contains(DesignerRegion region)
		{
			return this.InternalList.Contains(region);
		}

		/// <summary>Returns the index of the specified <see cref="T:System.Web.UI.Design.DesignerRegion" /> object within the collection.</summary>
		/// <param name="region">The <see cref="T:System.Web.UI.Design.DesignerRegion" /> to locate within the collection.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="region" /> within the collection; otherwise, -1, if <paramref name="region" /> is not in the collection.</returns>
		// Token: 0x060001D3 RID: 467 RVA: 0x0000CE8B File Offset: 0x0000B08B
		public int IndexOf(DesignerRegion region)
		{
			return this.InternalList.IndexOf(region);
		}

		/// <summary>Inserts a <see cref="T:System.Web.UI.Design.DesignerRegion" /> object into the collection at the specified index.</summary>
		/// <param name="index">The zero-based index within the collection at which to insert the region.</param>
		/// <param name="region">The <see cref="T:System.Web.UI.Design.DesignerRegion" /> to insert into the collection.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-
		///  <paramref name="index" /> is greater than the <see cref="P:System.Web.UI.Design.DesignerRegionCollection.Count" /> property.</exception>
		// Token: 0x060001D4 RID: 468 RVA: 0x0000CE99 File Offset: 0x0000B099
		public void Insert(int index, DesignerRegion region)
		{
			this.InternalList.Insert(index, region);
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.Design.DesignerRegion" /> object from the collection.</summary>
		/// <param name="region">The <see cref="T:System.Web.UI.Design.DesignerRegion" /> to remove from the collection.</param>
		// Token: 0x060001D5 RID: 469 RVA: 0x0000CEA8 File Offset: 0x0000B0A8
		public void Remove(DesignerRegion region)
		{
			this.InternalList.Remove(region);
		}

		/// <summary>Removes the <see cref="T:System.Web.UI.Design.DesignerRegion" /> object at the specified index within the collection.</summary>
		/// <param name="index">The zero-based index within the collection of the <see cref="T:System.Web.UI.Design.DesignerRegion" /> to remove.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-
		///  <paramref name="index" /> is greater than the <see cref="P:System.Web.UI.Design.DesignerRegionCollection.Count" /> property.</exception>
		// Token: 0x060001D6 RID: 470 RVA: 0x0000CEB6 File Offset: 0x0000B0B6
		public void RemoveAt(int index)
		{
			this.InternalList.RemoveAt(index);
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.ICollection.Count" />.</summary>
		/// <returns>The number of elements in the collection.</returns>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000CEC4 File Offset: 0x0000B0C4
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.IList.IsFixedSize" />.</summary>
		/// <returns>
		///   <see langword="false" />, if the collection dynamically increases in size as new objects are added; otherwise, <see langword="true" />.</returns>
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000CECC File Offset: 0x0000B0CC
		bool IList.IsFixedSize
		{
			get
			{
				return this.IsFixedSize;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.IList.IsReadOnly" />.</summary>
		/// <returns>The value of the <see cref="P:System.Web.UI.Design.DesignerRegionCollection.IsReadOnly" /> property.</returns>
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000CED4 File Offset: 0x0000B0D4
		bool IList.IsReadOnly
		{
			get
			{
				return this.IsReadOnly;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.ICollection.IsSynchronized" />.</summary>
		/// <returns>
		///   <see langword="true" />, if access to the collection is synchronized; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001DA RID: 474 RVA: 0x0000CEDC File Offset: 0x0000B0DC
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.IsSynchronized;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.ICollection.SyncRoot" />.</summary>
		/// <returns>An object that can be used to synchronize access to the collection.</returns>
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0000CEE4 File Offset: 0x0000B0E4
		object ICollection.SyncRoot
		{
			get
			{
				return this.SyncRoot;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.IList.Item(System.Int32)" />.</summary>
		/// <param name="index">The zero-based index of the object to get in the collection.</param>
		/// <returns>The object at the specified index in the collection.</returns>
		// Token: 0x1700006E RID: 110
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				if (!(value is DesignerRegion))
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.GetString("WrongType"), new object[] { "DesignerRegion" }), "value");
				}
				this[index] = (DesignerRegion)value;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Add(System.Object)" />.</summary>
		/// <param name="o">The item to add to the collection.</param>
		/// <returns>The index at which the item was added to the collection.</returns>
		// Token: 0x060001DE RID: 478 RVA: 0x0000CF48 File Offset: 0x0000B148
		int IList.Add(object o)
		{
			if (!(o is DesignerRegion))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.GetString("WrongType"), new object[] { "DesignerRegion" }), "o");
			}
			return this.Add((DesignerRegion)o);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Clear" />.</summary>
		// Token: 0x060001DF RID: 479 RVA: 0x0000CF96 File Offset: 0x0000B196
		void IList.Clear()
		{
			this.Clear();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Contains(System.Object)" />.</summary>
		/// <param name="o">The <see cref="T:System.Web.UI.Design.DesignerRegion" /> to locate within the collection.</param>
		/// <returns>
		///   <see langword="true" />, if the region is in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x060001E0 RID: 480 RVA: 0x0000CFA0 File Offset: 0x0000B1A0
		bool IList.Contains(object o)
		{
			if (!(o is DesignerRegion))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.GetString("WrongType"), new object[] { "DesignerRegion" }), "o");
			}
			return this.Contains((DesignerRegion)o);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.ICollection.CopyTo(System.Array,System.Int32)" />.</summary>
		/// <param name="array">The <see cref="T:System.Array" /> that is the destination of the copied regions. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x060001E1 RID: 481 RVA: 0x0000CFEE File Offset: 0x0000B1EE
		void ICollection.CopyTo(Array array, int index)
		{
			this.CopyTo(array, index);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IEnumerable.GetEnumerator" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
		// Token: 0x060001E2 RID: 482 RVA: 0x0000CFF8 File Offset: 0x0000B1F8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.IndexOf(System.Object)" />.</summary>
		/// <param name="o">The <see cref="T:System.Web.UI.Design.DesignerRegion" /> to locate within the collection.</param>
		/// <returns>The zero-based index of the first occurrence of the object within the collection; otherwise, -1, if the object is not in the collection.</returns>
		// Token: 0x060001E3 RID: 483 RVA: 0x0000D000 File Offset: 0x0000B200
		int IList.IndexOf(object o)
		{
			if (!(o is DesignerRegion))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.GetString("WrongType"), new object[] { "DesignerRegion" }), "o");
			}
			return this.IndexOf((DesignerRegion)o);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Insert(System.Int32,System.Object)" />.</summary>
		/// <param name="index">The zero-based index within the collection at which to insert the object.</param>
		/// <param name="o">The object to insert into the collection.</param>
		// Token: 0x060001E4 RID: 484 RVA: 0x0000D050 File Offset: 0x0000B250
		void IList.Insert(int index, object o)
		{
			if (!(o is DesignerRegion))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.GetString("WrongType"), new object[] { "DesignerRegion" }), "o");
			}
			this.Insert(index, (DesignerRegion)o);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Remove(System.Object)" />.</summary>
		/// <param name="o">The object to remove from the collection.</param>
		// Token: 0x060001E5 RID: 485 RVA: 0x0000D0A0 File Offset: 0x0000B2A0
		void IList.Remove(object o)
		{
			if (!(o is DesignerRegion))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.GetString("WrongType"), new object[] { "DesignerRegion" }), "o");
			}
			this.Remove((DesignerRegion)o);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.RemoveAt(System.Int32)" />.</summary>
		/// <param name="index">The zero-based index within the collection of the object to remove.</param>
		// Token: 0x060001E6 RID: 486 RVA: 0x0000D0EE File Offset: 0x0000B2EE
		void IList.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		// Token: 0x0400012B RID: 299
		private ArrayList _list;

		// Token: 0x0400012C RID: 300
		private ControlDesigner _owner;
	}
}
