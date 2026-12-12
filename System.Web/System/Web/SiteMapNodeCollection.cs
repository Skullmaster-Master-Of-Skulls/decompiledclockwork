using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace System.Web
{
	/// <summary>Provides a strongly typed collection for <see cref="T:System.Web.SiteMapNode" /> objects and implements the <see cref="T:System.Web.UI.IHierarchicalEnumerable" /> interface to support navigating through the collection. </summary>
	// Token: 0x020000F7 RID: 247
	public class SiteMapNodeCollection : IHierarchicalEnumerable, IEnumerable, IList, ICollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.SiteMapNodeCollection" /> class, which is the default instance.</summary>
		// Token: 0x06000ECE RID: 3790 RVA: 0x0002A2E4 File Offset: 0x000284E4
		public SiteMapNodeCollection()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.SiteMapNodeCollection" /> class with the specified initial capacity.</summary>
		/// <param name="capacity">The initial capacity of the <see cref="T:System.Web.SiteMapNodeCollection" />.</param>
		// Token: 0x06000ECF RID: 3791 RVA: 0x0002A2F4 File Offset: 0x000284F4
		public SiteMapNodeCollection(int capacity)
		{
			this._initialSize = capacity;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.SiteMapNodeCollection" /> class and adds the <see cref="T:System.Web.SiteMapNode" /> object to the <see cref="P:System.Collections.CollectionBase.InnerList" /> property for the collection.</summary>
		/// <param name="value">A <see cref="T:System.Web.SiteMapNode" /> to add to the <see cref="T:System.Web.SiteMapNodeCollection" />. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06000ED0 RID: 3792 RVA: 0x0002A30B File Offset: 0x0002850B
		public SiteMapNodeCollection(SiteMapNode value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this._initialSize = 1;
			this.List.Add(value);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.SiteMapNodeCollection" /> class and adds the array of type <see cref="T:System.Web.SiteMapNode" /> to the <see cref="P:System.Collections.CollectionBase.InnerList" /> property for the collection.</summary>
		/// <param name="value">An array of type <see cref="T:System.Web.SiteMapNode" /> to add to the <see cref="T:System.Web.SiteMapNodeCollection" />. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06000ED1 RID: 3793 RVA: 0x0002A33D File Offset: 0x0002853D
		public SiteMapNodeCollection(SiteMapNode[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this._initialSize = value.Length;
			this.AddRangeInternal(value);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.SiteMapNodeCollection" /> class and adds all the list items of the specified <see cref="T:System.Web.SiteMapNodeCollection" /> collection to the <see cref="P:System.Collections.CollectionBase.InnerList" /> property for the collection.</summary>
		/// <param name="value">A <see cref="T:System.Web.SiteMapNodeCollection" /> that contains the <see cref="T:System.Web.SiteMapNode" /> to add to the current <see cref="T:System.Web.SiteMapNodeCollection" />. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06000ED2 RID: 3794 RVA: 0x0002A36B File Offset: 0x0002856B
		public SiteMapNodeCollection(SiteMapNodeCollection value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this._initialSize = value.Count;
			this.AddRangeInternal(value);
		}

		/// <summary>Gets the number of elements contained in the collection.</summary>
		/// <returns>The number of elements in the <see cref="T:System.Web.SiteMapNodeCollection" />.</returns>
		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06000ED3 RID: 3795 RVA: 0x0002A39C File Offset: 0x0002859C
		public virtual int Count
		{
			get
			{
				return this.List.Count;
			}
		}

		/// <summary>Gets a Boolean value indicating whether access to the collection is synchronized (thread safe).</summary>
		/// <returns>
		///     <see langword="true" /> if access is synchronized; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x0002A3A9 File Offset: 0x000285A9
		public virtual bool IsSynchronized
		{
			get
			{
				return this.List.IsSynchronized;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the  collection. </summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Web.SiteMapNodeCollection" />.</returns>
		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06000ED5 RID: 3797 RVA: 0x0002A3B6 File Offset: 0x000285B6
		public virtual object SyncRoot
		{
			get
			{
				return this.List.SyncRoot;
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x0002A3C3 File Offset: 0x000285C3
		private ArrayList List
		{
			get
			{
				if (this._innerList == null)
				{
					this._innerList = new ArrayList(this._initialSize);
				}
				return this._innerList;
			}
		}

		/// <summary>Gets a Boolean value indicating whether nodes can be added to or subtracted from the collection.</summary>
		/// <returns>
		///     <see langword="true" /> if you can add <see cref="T:System.Web.SiteMapNode" /> objects to or remove <see cref="T:System.Web.SiteMapNode" /> objects from the <see cref="T:System.Web.SiteMapNodeCollection" />; otherwise, <see langword="false" />. </returns>
		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06000ED7 RID: 3799 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a Boolean value indicating whether the collection is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if you can modify the <see cref="T:System.Web.SiteMapNodeCollection" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.SiteMapNode" /> object at the specified index in the collection.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.SiteMapNode" /> to find. </param>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents an element in the <see cref="T:System.Web.SiteMapNodeCollection" />.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Web.SiteMapNodeCollection" /> is read-only. </exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than zero.- or -
		///         <paramref name="index" /> is great than the <see cref="P:System.Collections.CollectionBase.Count" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">The value supplied to the setter is <see langword="null" />.</exception>
		// Token: 0x17000529 RID: 1321
		public virtual SiteMapNode this[int index]
		{
			get
			{
				return (SiteMapNode)this.List[index];
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.List[index] = value;
			}
		}

		/// <summary>Adds a single <see cref="T:System.Web.SiteMapNode" /> object to the  collection.</summary>
		/// <param name="value">The <see cref="T:System.Web.SiteMapNode" /> to add to the <see cref="T:System.Web.SiteMapNodeCollection" />. </param>
		/// <returns>The index of the <see cref="P:System.Collections.CollectionBase.InnerList" /> where the <see cref="T:System.Web.SiteMapNode" /> was inserted.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="value" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Web.SiteMapNodeCollection" /> is read-only. </exception>
		// Token: 0x06000EDB RID: 3803 RVA: 0x0002A414 File Offset: 0x00028614
		public virtual int Add(SiteMapNode value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return this.List.Add(value);
		}

		/// <summary>Adds an array of type <see cref="T:System.Web.SiteMapNode" /> to the collection.</summary>
		/// <param name="value">An array of type <see cref="T:System.Web.SiteMapNode" /> to add to the current <see cref="T:System.Web.SiteMapNodeCollection" />. </param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="value" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Web.SiteMapNodeCollection" /> is read-only. </exception>
		// Token: 0x06000EDC RID: 3804 RVA: 0x0002A430 File Offset: 0x00028630
		public virtual void AddRange(SiteMapNode[] value)
		{
			this.AddRangeInternal(value);
		}

		/// <summary>Adds the nodes in the specified  <see cref="T:System.Web.SiteMapNodeCollection" /> to the current collection.</summary>
		/// <param name="value">A <see cref="T:System.Web.SiteMapNodeCollection" /> that contains the <see cref="T:System.Web.SiteMapNode" /> objects to add to the current <see cref="T:System.Web.SiteMapNodeCollection" />. </param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="value" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Web.SiteMapNodeCollection" /> is read-only. </exception>
		// Token: 0x06000EDD RID: 3805 RVA: 0x0002A430 File Offset: 0x00028630
		public virtual void AddRange(SiteMapNodeCollection value)
		{
			this.AddRangeInternal(value);
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x0002A439 File Offset: 0x00028639
		private void AddRangeInternal(IList value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.List.AddRange(value);
		}

		/// <summary>Removes all items from the collection.</summary>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Web.SiteMapNodeCollection" /> is read-only.</exception>
		// Token: 0x06000EDF RID: 3807 RVA: 0x0002A455 File Offset: 0x00028655
		public virtual void Clear()
		{
			this.List.Clear();
		}

		/// <summary>Determines whether the collection contains a specific <see cref="T:System.Web.SiteMapNode" /> object.</summary>
		/// <param name="value">The <see cref="T:System.Web.SiteMapNode" /> to locate in the <see cref="T:System.Web.SiteMapNodeCollection" />. </param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.SiteMapNodeCollection" /> contains the specified <see cref="T:System.Web.SiteMapNode" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000EE0 RID: 3808 RVA: 0x0002A462 File Offset: 0x00028662
		public virtual bool Contains(SiteMapNode value)
		{
			return this.List.Contains(value);
		}

		/// <summary>Copies the entire collection to a compatible one-dimensional array, starting at the specified index of the target array.</summary>
		/// <param name="array">The one-dimensional array that must have zero-based indexing and is the destination of the elements copied from the <see cref="T:System.Web.SiteMapNodeCollection" />. </param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="array" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than zero. </exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="array" /> is multidimensional.-or- The number of <see cref="T:System.Web.SiteMapNode" /> objects in the source <see cref="T:System.Web.SiteMapNodeCollection" /> is greater than the available space from <paramref name="index" /> to the end of <paramref name="array" />. </exception>
		// Token: 0x06000EE1 RID: 3809 RVA: 0x0002A470 File Offset: 0x00028670
		public virtual void CopyTo(SiteMapNode[] array, int index)
		{
			this.CopyToInternal(array, index);
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x0002A47A File Offset: 0x0002867A
		internal virtual void CopyToInternal(Array array, int index)
		{
			this.List.CopyTo(array, index);
		}

		/// <summary>Retrieves the <see cref="T:System.Web.UI.WebControls.SiteMapDataSourceView" /> object that is associated with the nodes in the current collection.</summary>
		/// <param name="owner">A <see cref="T:System.Web.UI.WebControls.SiteMapDataSource" /> control that the view is associated with.</param>
		/// <param name="viewName">The name of the view.</param>
		/// <returns>A named <see cref="T:System.Web.UI.WebControls.SiteMapDataSourceView" /> for the <see cref="T:System.Web.SiteMapNode" /> objects in the current <see cref="T:System.Web.SiteMapNodeCollection" />.</returns>
		// Token: 0x06000EE3 RID: 3811 RVA: 0x0002A489 File Offset: 0x00028689
		public SiteMapDataSourceView GetDataSourceView(SiteMapDataSource owner, string viewName)
		{
			return new SiteMapDataSourceView(owner, viewName, this);
		}

		/// <summary>Retrieves a reference to an enumerator object, which is used to iterate over the collection. </summary>
		/// <returns>An object that implements the <see cref="T:System.Collections.IEnumerator" />.</returns>
		// Token: 0x06000EE4 RID: 3812 RVA: 0x0002A493 File Offset: 0x00028693
		public virtual IEnumerator GetEnumerator()
		{
			return this.List.GetEnumerator();
		}

		/// <summary>Retrieves the <see cref="T:System.Web.UI.WebControls.SiteMapHierarchicalDataSourceView" /> object that is associated with the nodes in the current collection.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.SiteMapHierarchicalDataSourceView" /> for the <see cref="T:System.Web.SiteMapNode" /> objects in the current <see cref="T:System.Web.SiteMapNodeCollection" />.</returns>
		// Token: 0x06000EE5 RID: 3813 RVA: 0x0002A4A0 File Offset: 0x000286A0
		public SiteMapHierarchicalDataSourceView GetHierarchicalDataSourceView()
		{
			return new SiteMapHierarchicalDataSourceView(this);
		}

		/// <summary>Returns a hierarchical data item for the specified enumerated item.</summary>
		/// <param name="enumeratedItem">The object for which to return an <see cref="T:System.Web.UI.IHierarchyData" />.</param>
		/// <returns>An <see cref="T:System.Web.UI.IHierarchyData" /> that represents the object passed to the <see cref="M:System.Web.SiteMapNodeCollection.GetHierarchyData(System.Object)" />.</returns>
		// Token: 0x06000EE6 RID: 3814 RVA: 0x0002A4A8 File Offset: 0x000286A8
		public virtual IHierarchyData GetHierarchyData(object enumeratedItem)
		{
			return enumeratedItem as IHierarchyData;
		}

		/// <summary>Searches for the specified <see cref="T:System.Web.SiteMapNode" /> object, and then returns the zero-based index of the first occurrence within the entire collection.</summary>
		/// <param name="value">The <see cref="T:System.Web.SiteMapNode" /> to locate in the <see cref="T:System.Web.SiteMapNodeCollection" />. </param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="value" /> within the entire <see cref="T:System.Web.SiteMapNodeCollection" />, if found; otherwise, -1.</returns>
		// Token: 0x06000EE7 RID: 3815 RVA: 0x0002A4B0 File Offset: 0x000286B0
		public virtual int IndexOf(SiteMapNode value)
		{
			return this.List.IndexOf(value);
		}

		/// <summary>Inserts the specified <see cref="T:System.Web.SiteMapNode" /> object into the collection at the specified index.</summary>
		/// <param name="index">The zero-based index at which the <see cref="T:System.Web.SiteMapNode" /> is inserted. </param>
		/// <param name="value">The <see cref="T:System.Web.SiteMapNode" /> to insert. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than zero.-or- 
		///         <paramref name="index" /> is greater than the <see cref="P:System.Collections.CollectionBase.Count" />. </exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Web.SiteMapNodeCollection" /> is read-only.-or- The <see cref="T:System.Web.SiteMapNodeCollection" /> has a fixed size. </exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06000EE8 RID: 3816 RVA: 0x0002A4BE File Offset: 0x000286BE
		public virtual void Insert(int index, SiteMapNode value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.List.Insert(index, value);
		}

		/// <summary>Performs additional custom processes when validating a value.</summary>
		/// <param name="value">The <see cref="T:System.Web.SiteMapNode" /> to validate. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="value" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="value" /> is not a <see cref="T:System.Web.SiteMapNode" />.</exception>
		// Token: 0x06000EE9 RID: 3817 RVA: 0x0002A4DB File Offset: 0x000286DB
		protected virtual void OnValidate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is SiteMapNode))
			{
				throw new ArgumentException(SR.GetString("SiteMapNodeCollection_Invalid_Type", new object[] { value.GetType().ToString() }));
			}
		}

		/// <summary>Returns a read-only collection that contains the nodes in the specified <see cref="T:System.Web.SiteMapNodeCollection" /> collection.</summary>
		/// <param name="collection">The <see cref="T:System.Web.SiteMapNodeCollection" /> that contains the <see cref="T:System.Web.SiteMapNode" /> objects to add to the read-only <see cref="T:System.Web.SiteMapNodeCollection" />. </param>
		/// <returns>A read-only <see cref="T:System.Web.SiteMapNodeCollection" /> with the same <see cref="T:System.Web.SiteMapNode" /> elements and structure as the original <see cref="T:System.Web.SiteMapNodeCollection" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="collection" /> is <see langword="null" />.</exception>
		// Token: 0x06000EEA RID: 3818 RVA: 0x0002A517 File Offset: 0x00028717
		public static SiteMapNodeCollection ReadOnly(SiteMapNodeCollection collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			return new SiteMapNodeCollection.ReadOnlySiteMapNodeCollection(collection);
		}

		/// <summary>Removes the specified <see cref="T:System.Web.SiteMapNode" /> object from the collection.</summary>
		/// <param name="value">The <see cref="T:System.Web.SiteMapNode" /> to remove from the <see cref="T:System.Web.SiteMapNodeCollection" />. </param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="value" /> does not exist in the collection. </exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Web.SiteMapNodeCollection" /> is read-only.-or- The <see cref="T:System.Web.SiteMapNodeCollection" /> has a fixed size. </exception>
		// Token: 0x06000EEB RID: 3819 RVA: 0x0002A52D File Offset: 0x0002872D
		public virtual void Remove(SiteMapNode value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.List.Remove(value);
		}

		/// <summary>Removes the <see cref="T:System.Web.SiteMapNode" /> object at the specified index of the  collection.</summary>
		/// <param name="index">The zero-based index of the element to remove. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than zero.- or -
		///         <paramref name="index" /> is greater than the <see cref="P:System.Collections.CollectionBase.Count" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Web.SiteMapNodeCollection" /> is read-only.- or -The <see cref="T:System.Web.SiteMapNodeCollection" /> has a fixed sized.</exception>
		// Token: 0x06000EEC RID: 3820 RVA: 0x0002A549 File Offset: 0x00028749
		public virtual void RemoveAt(int index)
		{
			this.List.RemoveAt(index);
		}

		/// <summary>Gets the number of elements that are contained in the <see cref="T:System.Collections.ICollection" /> interface. This class cannot be inherited.</summary>
		/// <returns>The number of elements contained in the <see cref="T:System.Collections.ICollection" />.</returns>
		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06000EED RID: 3821 RVA: 0x0002A557 File Offset: 0x00028757
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		/// <summary>Gets a <see langword="Boolean" /> value indicating whether access to the <see cref="T:System.Collections.ICollection" /> interface is synchronized (thread safe). This class cannot be inherited.</summary>
		/// <returns>
		///     <see langword="true" /> if access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread safe); otherwise, <see langword="false" />.</returns>
		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06000EEE RID: 3822 RVA: 0x0002A55F File Offset: 0x0002875F
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.IsSynchronized;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" /> interface. This class cannot be inherited.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</returns>
		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06000EEF RID: 3823 RVA: 0x0002A567 File Offset: 0x00028767
		object ICollection.SyncRoot
		{
			get
			{
				return this.SyncRoot;
			}
		}

		/// <summary>Copies the elements of the <see cref="T:System.Collections.ICollection" /> interface to an array, starting at a particular array index. This class cannot be inherited.</summary>
		/// <param name="array">A one-dimensional array that must have zero-based indexing and is the destination of the elements copied from the <see cref="T:System.Collections.CollectionBase" />. </param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="array" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than zero. </exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="array" /> is multidimensional.-or- The number of <see cref="T:System.Web.SiteMapNode" /> objects in the source <see cref="T:System.Web.SiteMapNodeCollection" /> is greater than the available space from <paramref name="index" /> to the end of <paramref name="array" />. </exception>
		// Token: 0x06000EF0 RID: 3824 RVA: 0x0002A470 File Offset: 0x00028670
		void ICollection.CopyTo(Array array, int index)
		{
			this.CopyToInternal(array, index);
		}

		/// <summary>Returns an enumerator that iterates through a collection. For a description of this member, see <see cref="M:System.Collections.IEnumerable.GetEnumerator" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the <see cref="T:System.Web.SiteMapNodeCollection" />.</returns>
		// Token: 0x06000EF1 RID: 3825 RVA: 0x0002A56F File Offset: 0x0002876F
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <summary>Returns a hierarchical data item for the specified enumerated item. For a description of this member, see <see cref="M:System.Web.UI.IHierarchicalEnumerable.GetHierarchyData(System.Object)" />.</summary>
		/// <param name="enumeratedItem">The object for which to return an <see cref="T:System.Web.UI.IHierarchyData" />. </param>
		/// <returns>An <see cref="T:System.Web.UI.IHierarchyData" /> that represents the object passed to the <see cref="M:System.Web.SiteMapNodeCollection.System#Web#UI#IHierarchicalEnumerable#GetHierarchyData(System.Object)" />.</returns>
		// Token: 0x06000EF2 RID: 3826 RVA: 0x0002A577 File Offset: 0x00028777
		IHierarchyData IHierarchicalEnumerable.GetHierarchyData(object enumeratedItem)
		{
			return this.GetHierarchyData(enumeratedItem);
		}

		/// <summary>Gets a <see langword="Boolean" /> value indicating whether the collection has a fixed size. For a description of this member, see <see cref="P:System.Collections.IList.IsFixedSize" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.SiteMapNodeCollection" /> is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x0002A580 File Offset: 0x00028780
		bool IList.IsFixedSize
		{
			get
			{
				return this.IsFixedSize;
			}
		}

		/// <summary>Gets a <see langword="Boolean" /> value indicating whether the collection is read-only. For a description of this member, see <see cref="P:System.Collections.IList.IsReadOnly" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.SiteMapNodeCollection" /> is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06000EF4 RID: 3828 RVA: 0x0002A588 File Offset: 0x00028788
		bool IList.IsReadOnly
		{
			get
			{
				return this.IsReadOnly;
			}
		}

		/// <summary>Gets the <see cref="T:System.Collections.IList" /> element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to get.</param>
		/// <returns>The element at the specified index.</returns>
		// Token: 0x1700052F RID: 1327
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this.OnValidate(value);
				this[index] = (SiteMapNode)value;
			}
		}

		/// <summary>Adds an item to the collection in the <see cref="T:System.Collections.IList" /> interface. For a description of this member, see <see cref="M:System.Collections.IList.Add(System.Object)" />.</summary>
		/// <param name="value">The object to add to the <see cref="T:System.Collections.IList" />.</param>
		/// <returns>The position into which the new element was inserted.</returns>
		// Token: 0x06000EF7 RID: 3831 RVA: 0x0002A5AF File Offset: 0x000287AF
		int IList.Add(object value)
		{
			this.OnValidate(value);
			return this.Add((SiteMapNode)value);
		}

		/// <summary>Removes all items from the collection in the <see cref="T:System.Collections.IList" /> interface. For a description of this member, see <see cref="M:System.Collections.IList.Clear" />.</summary>
		// Token: 0x06000EF8 RID: 3832 RVA: 0x0002A5C4 File Offset: 0x000287C4
		void IList.Clear()
		{
			this.Clear();
		}

		/// <summary>Determines whether the collection in the <see cref="T:System.Collections.IList" /> interface contains the specified Boolean value.</summary>
		/// <param name="value">The object to locate in the <see cref="T:System.Collections.IList" />.</param>
		/// <returns>
		///     <see langword="true" /> if the object is found in the <see cref="T:System.Collections.IList" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000EF9 RID: 3833 RVA: 0x0002A5CC File Offset: 0x000287CC
		bool IList.Contains(object value)
		{
			this.OnValidate(value);
			return this.Contains((SiteMapNode)value);
		}

		/// <summary>Determines the index of the specific item in the collection that is returned by the <see cref="T:System.Collections.IList" /> interface. For a description of this member, see <see cref="M:System.Collections.IList.IndexOf(System.Object)" />.</summary>
		/// <param name="value">The object to locate in the <see cref="T:System.Collections.IList" />.</param>
		/// <returns>The index of the value, in the list, if found; otherwise, -1.</returns>
		// Token: 0x06000EFA RID: 3834 RVA: 0x0002A5E1 File Offset: 0x000287E1
		int IList.IndexOf(object value)
		{
			this.OnValidate(value);
			return this.IndexOf((SiteMapNode)value);
		}

		/// <summary>Inserts an item into the collection in the <see cref="T:System.Collections.IList" /> interface at the specified index. For a description of this member, see <see cref="M:System.Collections.IList.Insert(System.Int32,System.Object)" />.</summary>
		/// <param name="index">The zero-based <paramref name="index" /> at which to insert <paramref name="value" />.</param>
		/// <param name="value">The object to insert into the <see cref="T:System.Collections.IList" />.</param>
		// Token: 0x06000EFB RID: 3835 RVA: 0x0002A5F6 File Offset: 0x000287F6
		void IList.Insert(int index, object value)
		{
			this.OnValidate(value);
			this.Insert(index, (SiteMapNode)value);
		}

		/// <summary>Removes the first occurrence of a specified object from the collection in the <see cref="T:System.Collections.IList" /> interface. For a description of this member, see <see cref="M:System.Collections.IList.Remove(System.Object)" />.</summary>
		/// <param name="value">The object to remove from the <see cref="T:System.Collections.IList" />.</param>
		// Token: 0x06000EFC RID: 3836 RVA: 0x0002A60C File Offset: 0x0002880C
		void IList.Remove(object value)
		{
			this.OnValidate(value);
			this.Remove((SiteMapNode)value);
		}

		/// <summary>Removes the <see cref="T:System.Collections.IList" /> item at the specified index. For a description of this member, see <see cref="M:System.Collections.IList.RemoveAt(System.Int32)" />.</summary>
		/// <param name="index">The zero-based index of the item to remove.</param>
		// Token: 0x06000EFD RID: 3837 RVA: 0x0002A621 File Offset: 0x00028821
		void IList.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		// Token: 0x040005B9 RID: 1465
		internal static SiteMapNodeCollection Empty = new SiteMapNodeCollection.ReadOnlySiteMapNodeCollection(new SiteMapNodeCollection());

		// Token: 0x040005BA RID: 1466
		private int _initialSize = 10;

		// Token: 0x040005BB RID: 1467
		private ArrayList _innerList;

		// Token: 0x020008EA RID: 2282
		private sealed class ReadOnlySiteMapNodeCollection : SiteMapNodeCollection
		{
			// Token: 0x0600685C RID: 26716 RVA: 0x00173A86 File Offset: 0x00171C86
			internal ReadOnlySiteMapNodeCollection(SiteMapNodeCollection collection)
			{
				if (collection == null)
				{
					throw new ArgumentNullException("collection");
				}
				this._internalCollection = collection;
			}

			// Token: 0x17001CFA RID: 7418
			// (get) Token: 0x0600685D RID: 26717 RVA: 0x00173AA3 File Offset: 0x00171CA3
			public override int Count
			{
				get
				{
					return this._internalCollection.Count;
				}
			}

			// Token: 0x17001CFB RID: 7419
			// (get) Token: 0x0600685E RID: 26718 RVA: 0x000097B7 File Offset: 0x000079B7
			public override bool IsFixedSize
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001CFC RID: 7420
			// (get) Token: 0x0600685F RID: 26719 RVA: 0x000097B7 File Offset: 0x000079B7
			public override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001CFD RID: 7421
			// (get) Token: 0x06006860 RID: 26720 RVA: 0x00173AB0 File Offset: 0x00171CB0
			public override bool IsSynchronized
			{
				get
				{
					return this._internalCollection.IsSynchronized;
				}
			}

			// Token: 0x17001CFE RID: 7422
			// (get) Token: 0x06006861 RID: 26721 RVA: 0x00173ABD File Offset: 0x00171CBD
			public override object SyncRoot
			{
				get
				{
					return this._internalCollection.SyncRoot;
				}
			}

			// Token: 0x06006862 RID: 26722 RVA: 0x00173ACA File Offset: 0x00171CCA
			public override int Add(SiteMapNode value)
			{
				throw new NotSupportedException(SR.GetString("Collection_readonly"));
			}

			// Token: 0x06006863 RID: 26723 RVA: 0x00173ACA File Offset: 0x00171CCA
			public override void AddRange(SiteMapNode[] value)
			{
				throw new NotSupportedException(SR.GetString("Collection_readonly"));
			}

			// Token: 0x06006864 RID: 26724 RVA: 0x00173ACA File Offset: 0x00171CCA
			public override void AddRange(SiteMapNodeCollection value)
			{
				throw new NotSupportedException(SR.GetString("Collection_readonly"));
			}

			// Token: 0x06006865 RID: 26725 RVA: 0x00173ACA File Offset: 0x00171CCA
			public override void Clear()
			{
				throw new NotSupportedException(SR.GetString("Collection_readonly"));
			}

			// Token: 0x06006866 RID: 26726 RVA: 0x00173ADB File Offset: 0x00171CDB
			public override bool Contains(SiteMapNode node)
			{
				return this._internalCollection.Contains(node);
			}

			// Token: 0x06006867 RID: 26727 RVA: 0x00173AE9 File Offset: 0x00171CE9
			internal override void CopyToInternal(Array array, int index)
			{
				this._internalCollection.List.CopyTo(array, index);
			}

			// Token: 0x17001CFF RID: 7423
			public override SiteMapNode this[int index]
			{
				get
				{
					return this._internalCollection[index];
				}
				set
				{
					throw new NotSupportedException(SR.GetString("Collection_readonly"));
				}
			}

			// Token: 0x0600686A RID: 26730 RVA: 0x00173B0B File Offset: 0x00171D0B
			public override IEnumerator GetEnumerator()
			{
				return this._internalCollection.GetEnumerator();
			}

			// Token: 0x0600686B RID: 26731 RVA: 0x00173B18 File Offset: 0x00171D18
			public override int IndexOf(SiteMapNode value)
			{
				return this._internalCollection.IndexOf(value);
			}

			// Token: 0x0600686C RID: 26732 RVA: 0x00173ACA File Offset: 0x00171CCA
			public override void Insert(int index, SiteMapNode value)
			{
				throw new NotSupportedException(SR.GetString("Collection_readonly"));
			}

			// Token: 0x0600686D RID: 26733 RVA: 0x00173ACA File Offset: 0x00171CCA
			public override void Remove(SiteMapNode value)
			{
				throw new NotSupportedException(SR.GetString("Collection_readonly"));
			}

			// Token: 0x0600686E RID: 26734 RVA: 0x00173ACA File Offset: 0x00171CCA
			public override void RemoveAt(int index)
			{
				throw new NotSupportedException(SR.GetString("Collection_readonly"));
			}

			// Token: 0x04003655 RID: 13909
			private SiteMapNodeCollection _internalCollection;
		}
	}
}
