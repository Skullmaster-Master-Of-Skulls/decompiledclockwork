using System;
using System.Collections;
using System.ComponentModel;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	<para>A collection that stores <see cref="T:Telerik.Web.UI.GridTableView" /> objects. You can access
	/// this collection through <see cref="P:Telerik.Web.UI.GridTableView.DetailTables" /> property of a
	/// parent <see cref="T:Telerik.Web.UI.GridTableView" />.</para>
	/// </summary>
	/// <seealso cref="T:Telerik.Web.UI.GridTableViewCollection" />
	// Token: 0x020010EA RID: 4330
	public class GridTableViewCollection : CollectionBase
	{
		/// <summary>
		/// <para>
		///  Initializes a new instance of <see cref="T:Telerik.Web.UI.GridTableViewCollection" />.
		/// </para>
		/// </summary>
		/// <param name="Owner"><see cref="T:Telerik.Web.UI.RadGrid" /> that would aggregate this instance</param>
		/// <param name="OwnerTableView"><see cref="T:Telerik.Web.UI.GridTableView" /> which owns the collection</param>
		// Token: 0x0600B14F RID: 45391 RVA: 0x0026618C File Offset: 0x0026438C
		public GridTableViewCollection(RadGrid Owner, GridTableView OwnerTableView)
		{
			this._ownerGrid = Owner;
			this._ownerTableView = OwnerTableView;
		}

		// Token: 0x0600B150 RID: 45392 RVA: 0x002661A2 File Offset: 0x002643A2
		internal void SetOwnerGrid(RadGrid owner)
		{
			this._ownerGrid = owner;
		}

		// Token: 0x0600B151 RID: 45393 RVA: 0x002661AB File Offset: 0x002643AB
		internal void SetOwnerTableView(GridTableView ownerTableView)
		{
			this._ownerTableView = ownerTableView;
		}

		/// <summary>
		///     <para>
		///       Initializes a new instance of <see cref="T:Telerik.Web.UI.GridTableViewCollection" /> based on another <see cref="T:Telerik.Web.UI.GridTableViewCollection" />.
		///    </para>
		/// </summary>
		/// <param name="value">
		///       A <see cref="T:Telerik.Web.UI.GridTableViewCollection" /> from which the contents are copied
		/// </param>
		// Token: 0x0600B152 RID: 45394 RVA: 0x002661B4 File Offset: 0x002643B4
		public GridTableViewCollection(GridTableViewCollection value)
		{
			this.AddRange(value);
		}

		/// <summary>
		///     <para>
		///       Initializes a new instance of <see cref="T:Telerik.Web.UI.GridTableViewCollection" /> containing any array of <see cref="T:Telerik.Web.UI.GridTableView" /> objects.
		///    </para>
		/// </summary>
		/// <param name="value">
		///       An array of <see cref="T:Telerik.Web.UI.GridTableView" /> objects with which to intialize the collection
		/// </param>
		// Token: 0x0600B153 RID: 45395 RVA: 0x002661C3 File Offset: 0x002643C3
		public GridTableViewCollection(GridTableView[] value)
		{
			this.AddRange(value);
		}

		/// <summary>
		/// Get the instance of <see cref="T:Telerik.Web.UI.RadGrid" /> that owns this instance
		/// </summary>
		// Token: 0x17003974 RID: 14708
		// (get) Token: 0x0600B154 RID: 45396 RVA: 0x002661D2 File Offset: 0x002643D2
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public RadGrid OwnerGrid
		{
			get
			{
				return this._ownerGrid;
			}
		}

		// Token: 0x0600B155 RID: 45397 RVA: 0x002661DA File Offset: 0x002643DA
		private void InitInCollection(GridTableView tableView)
		{
			tableView.Initialize(this.OwnerGrid);
			if (this._ownerTableView != null)
			{
				this._ownerTableView.AddedChildTable(tableView);
				return;
			}
			throw new GridException("GridTableViewCollection not initialized");
		}

		/// <summary>
		/// <para>Represents the entry at the specified index of the <see cref="T:Telerik.Web.UI.GridTableView" />.</para>
		/// </summary>
		/// <param name="index"><para>The zero-based index of the entry to locate in the collection.</para></param>
		/// <value>
		///    <para> The entry at the specified index of the collection.</para>
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="index" /> is outside the valid range of indexes for the collection.</exception>
		// Token: 0x17003975 RID: 14709
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public GridTableView this[int index]
		{
			get
			{
				return (GridTableView)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x0600B158 RID: 45400 RVA: 0x00266229 File Offset: 0x00264429
		protected override void OnValidate(object value)
		{
			this.InitInCollection((GridTableView)value);
		}

		/// <summary>
		///    <para>Adds a <see cref="T:Telerik.Web.UI.GridTableView" /> with the specified value to the 
		///    <see cref="T:Telerik.Web.UI.GridTableViewCollection" /> .</para>
		/// </summary>
		/// <param name="value">The <see cref="T:Telerik.Web.UI.GridTableView" /> to add.</param>
		/// <returns>
		///    <para>The index at which the new element was inserted.</para>
		/// </returns>
		/// <seealso cref="M:Telerik.Web.UI.GridTableViewCollection.AddRange(Telerik.Web.UI.GridTableViewCollection)" />
		// Token: 0x0600B159 RID: 45401 RVA: 0x00266237 File Offset: 0x00264437
		public int Add(GridTableView value)
		{
			return base.List.Add(value);
		}

		/// <summary>
		/// <para>Copies the elements of an array to the end of the <see cref="T:Telerik.Web.UI.GridTableViewCollection" />.</para>
		/// </summary>
		/// <param name="value">
		///    An array of type <see cref="T:Telerik.Web.UI.GridTableView" /> containing the objects to add to the collection.
		/// </param>
		/// <returns>
		///   <para>None.</para>
		/// </returns>
		/// <seealso cref="M:Telerik.Web.UI.GridTableViewCollection.Add(Telerik.Web.UI.GridTableView)" />
		// Token: 0x0600B15A RID: 45402 RVA: 0x00266248 File Offset: 0x00264448
		public void AddRange(GridTableView[] value)
		{
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		/// <summary>
		///     <para>
		///       Adds the contents of another <see cref="T:Telerik.Web.UI.GridTableViewCollection" /> to the end of the collection.
		///    </para>
		/// </summary>
		/// <param name="value">
		///    A <see cref="T:Telerik.Web.UI.GridTableViewCollection" /> containing the objects to add to the collection.
		/// </param>
		/// <returns>
		///   <para>None.</para>
		/// </returns>
		/// <seealso cref="M:Telerik.Web.UI.GridTableViewCollection.Add(Telerik.Web.UI.GridTableView)" />
		// Token: 0x0600B15B RID: 45403 RVA: 0x00266270 File Offset: 0x00264470
		public void AddRange(GridTableViewCollection value)
		{
			for (int i = 0; i < value.Count; i++)
			{
				this.Add(value[i]);
			}
		}

		/// <summary>
		/// <para>Gets a value indicating whether the 
		///    <see cref="T:Telerik.Web.UI.GridTableViewCollection" /> contains the specified <see cref="T:Telerik.Web.UI.GridTableView" />.</para>
		/// </summary>
		/// <param name="value">The <see cref="T:Telerik.Web.UI.GridTableView" /> to locate.</param>
		/// <returns>
		/// <para><see langword="true" /> if the <see cref="T:Telerik.Web.UI.GridTableView" /> is contained in the collection; 
		///   otherwise, <see langword="false" />.</para>
		/// </returns>
		/// <seealso cref="M:Telerik.Web.UI.GridTableViewCollection.IndexOf(Telerik.Web.UI.GridTableView)" />
		// Token: 0x0600B15C RID: 45404 RVA: 0x0026629C File Offset: 0x0026449C
		public bool Contains(GridTableView value)
		{
			return base.List.Contains(value);
		}

		/// <summary>
		/// <para>Copies the <see cref="T:Telerik.Web.UI.GridTableViewCollection" /> values to a one-dimensional <see cref="T:System.Array" /> instance at the 
		///    specified index.</para>
		/// </summary>
		/// <param name="array"><para>The one-dimensional <see cref="T:System.Array" /> that is the destination of the values copied from <see cref="T:Telerik.Web.UI.GridTableViewCollection" /> .</para></param>
		/// <param name="index">The index in <paramref name="array" /> where copying begins.</param>
		/// <returns>
		///   <para>None.</para>
		/// </returns>
		/// <exception cref="T:System.ArgumentException"><para><paramref name="array" /> is multidimensional.</para> <para>-or-</para> <para>The number of elements in the <see cref="T:Telerik.Web.UI.GridTableViewCollection" /> is greater than the available space between <paramref name="array" /> and the end of <paramref name="array" />.</para></exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="array" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="array" /> is less than <paramref name="array" />"s lowbound. </exception>
		/// <seealso cref="T:System.Array" />
		// Token: 0x0600B15D RID: 45405 RVA: 0x002662AA File Offset: 0x002644AA
		public void CopyTo(GridTableView[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>
		///    <para>Returns the index of a <see cref="T:Telerik.Web.UI.GridTableView" /> in 
		///       the <see cref="T:Telerik.Web.UI.GridTableViewCollection" /> .</para>
		/// </summary>
		/// <param name="value">The <see cref="T:Telerik.Web.UI.GridTableView" /> to locate.</param>
		/// <returns>
		/// <para>The index of the <see cref="T:Telerik.Web.UI.GridTableView" /> of <paramref name="value" /> in the 
		/// <see cref="T:Telerik.Web.UI.GridTableViewCollection" />, if found; otherwise, -1.</para>
		/// </returns>
		/// <seealso cref="M:Telerik.Web.UI.GridTableViewCollection.Contains(Telerik.Web.UI.GridTableView)" />
		// Token: 0x0600B15E RID: 45406 RVA: 0x002662B9 File Offset: 0x002644B9
		public int IndexOf(GridTableView value)
		{
			return base.List.IndexOf(value);
		}

		/// <summary>
		/// <para>Inserts a <see cref="T:Telerik.Web.UI.GridTableView" /> into the <see cref="T:Telerik.Web.UI.GridTableViewCollection" /> at the specified index.</para>
		/// </summary>
		/// <param name="index">The zero-based index where <paramref name="value" /> should be inserted.</param>
		/// <param name=" value">The <see cref="T:Telerik.Web.UI.GridTableView" /> to insert.</param>
		/// <returns><para>None.</para></returns>
		/// <seealso cref="M:Telerik.Web.UI.GridTableViewCollection.Add(Telerik.Web.UI.GridTableView)" />
		// Token: 0x0600B15F RID: 45407 RVA: 0x002662C7 File Offset: 0x002644C7
		public void Insert(int index, GridTableView value)
		{
			base.List.Insert(index, value);
		}

		/// <summary>
		///    <para>Returns an enumerator that can iterate through 
		///       the <see cref="T:Telerik.Web.UI.GridTableViewCollection" /> .</para>
		/// </summary>
		/// <returns><para>None.</para></returns>
		/// <seealso cref="T:System.Collections.IEnumerator" />
		// Token: 0x0600B160 RID: 45408 RVA: 0x002662D6 File Offset: 0x002644D6
		public new GridTableViewCollection.GridDataTableEnumerator GetEnumerator()
		{
			return new GridTableViewCollection.GridDataTableEnumerator(this);
		}

		// Token: 0x0600B161 RID: 45409 RVA: 0x002662E0 File Offset: 0x002644E0
		protected override void OnInsertComplete(int index, object newValue)
		{
			base.OnInsertComplete(index, newValue);
			GridTableView gridTableView = newValue as GridTableView;
			if (gridTableView != null)
			{
				gridTableView.SetDetailIndex(index);
			}
		}

		// Token: 0x0600B162 RID: 45410 RVA: 0x00266308 File Offset: 0x00264508
		protected override void OnSetComplete(int index, object oldValue, object newValue)
		{
			base.OnSetComplete(index, oldValue, newValue);
			GridTableView gridTableView = newValue as GridTableView;
			if (gridTableView != null)
			{
				gridTableView.SetDetailIndex(index);
			}
		}

		/// <summary>
		///    <para> Removes a specific <see cref="T:Telerik.Web.UI.GridTableView" /> from the 
		///    <see cref="T:Telerik.Web.UI.GridTableViewCollection" /> .</para>
		/// </summary>
		/// <param name="value">The <see cref="T:Telerik.Web.UI.GridTableView" /> to remove from the <see cref="T:Telerik.Web.UI.GridTableViewCollection" /> .</param>
		/// <returns><para>None.</para></returns>
		/// <exception cref="T:System.ArgumentException"><paramref name="value" /> is not found in the Collection. </exception>
		// Token: 0x0600B163 RID: 45411 RVA: 0x0026632F File Offset: 0x0026452F
		public void Remove(GridTableView value)
		{
			base.List.Remove(value);
		}

		// Token: 0x04002E82 RID: 11906
		private RadGrid _ownerGrid;

		// Token: 0x04002E83 RID: 11907
		private GridTableView _ownerTableView;

		/// <exclude />
		/// <excludetoc />
		// Token: 0x020010EB RID: 4331
		public class GridDataTableEnumerator : IEnumerator
		{
			// Token: 0x0600B164 RID: 45412 RVA: 0x0026633D File Offset: 0x0026453D
			public GridDataTableEnumerator(GridTableViewCollection mappings)
			{
				this.temp = mappings;
				this.baseEnumerator = this.temp.GetEnumerator();
			}

			/// <exclude />
			/// <excludetoc />
			// Token: 0x17003976 RID: 14710
			// (get) Token: 0x0600B165 RID: 45413 RVA: 0x0026635D File Offset: 0x0026455D
			public GridTableView Current
			{
				get
				{
					return (GridTableView)this.baseEnumerator.Current;
				}
			}

			// Token: 0x17003977 RID: 14711
			// (get) Token: 0x0600B166 RID: 45414 RVA: 0x0026636F File Offset: 0x0026456F
			object IEnumerator.Current
			{
				get
				{
					return this.baseEnumerator.Current;
				}
			}

			/// <exclude />
			/// <excludetoc />
			// Token: 0x0600B167 RID: 45415 RVA: 0x0026637C File Offset: 0x0026457C
			public bool MoveNext()
			{
				return this.baseEnumerator.MoveNext();
			}

			// Token: 0x0600B168 RID: 45416 RVA: 0x00266389 File Offset: 0x00264589
			bool IEnumerator.MoveNext()
			{
				return this.baseEnumerator.MoveNext();
			}

			/// <exclude />
			/// <excludetoc />
			// Token: 0x0600B169 RID: 45417 RVA: 0x00266396 File Offset: 0x00264596
			public void Reset()
			{
				this.baseEnumerator.Reset();
			}

			// Token: 0x0600B16A RID: 45418 RVA: 0x002663A3 File Offset: 0x002645A3
			void IEnumerator.Reset()
			{
				this.baseEnumerator.Reset();
			}

			// Token: 0x04002E84 RID: 11908
			private IEnumerator baseEnumerator;

			// Token: 0x04002E85 RID: 11909
			private IEnumerable temp;
		}
	}
}
