using System;
using System.Collections;
using System.ComponentModel;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The collection of columns of RadGrid or its tables. Accessible through
	/// <strong>Columns</strong> property of RadGrid and GridTableView (MasterTableView)
	/// classes.
	/// </summary>
	/// <remarks>
	/// Its items are of the available Grid
	/// <a href="grdColumnTypes.html">column
	/// types</a>.
	/// </remarks>
	/// <example>
	/// <code lang="CS" title="Adding columns into Columns collection of MasterTableView">
	/// GridBoundColumn boundColumn;
	/// boundColumn = new GridBoundColumn();
	/// boundColumn.DataField = "CustomerID";
	/// boundColumn.HeaderText = "CustomerID";
	/// RadGrid1.MasterTableView.Columns.Add(boundColumn);
	/// boundColumn = new GridBoundColumn();
	/// boundColumn.DataField = "ContactName";
	/// boundColumn.HeaderText = "Contact Name";
	/// RadGrid1.MasterTableView.Columns.Add(boundColumn);
	/// RadGrid1.MasterTableView.Columns.Add( new GridExpandColumn() );
	/// </code>
	/// <code lang="VB" title="Adding columns into Columns collection of MasterTableView">
	/// Dim boundColumn As GridBoundColumn
	/// boundColumn = New GridBoundColumn()
	/// boundColumn.DataField = "CustomerID"
	/// boundColumn.HeaderText = "CustomerID"
	/// RadGrid1.MasterTableView.Columns.Add(boundColumn)
	/// boundColumn = New GridBoundColumn()
	/// boundColumn.DataField = "ContactName"
	/// boundColumn.HeaderText = "Contact Name"
	/// RadGrid1.MasterTableView.Columns.Add(boundColumn)
	/// RadGrid1.MasterTableView.Columns.Add(New GridExpandColumn())
	/// </code>
	/// </example>
	// Token: 0x020010AD RID: 4269
	[PersistChildren(false)]
	public class GridColumnCollection : IList, ICollection, IEnumerable, IStateManager
	{
		// Token: 0x0600ADF7 RID: 44535 RVA: 0x00258057 File Offset: 0x00256257
		public GridColumnCollection(GridTableView owner, ArrayList columns)
		{
			this.owner = owner;
			this.columns = columns;
		}

		// Token: 0x0600ADF8 RID: 44536 RVA: 0x0025806D File Offset: 0x0025626D
		public GridColumnCollection(GridTableView owner)
		{
			this.owner = owner;
			this.columns = new ArrayList();
		}

		/// <summary>Adds a column object to the GridColumnCollection.</summary>
		/// <param name="column">The GridColumn object to add to the collection.</param>
		// Token: 0x0600ADF9 RID: 44537 RVA: 0x00258087 File Offset: 0x00256287
		public void Add(GridColumn column)
		{
			this.AddAt(-1, column);
		}

		/// <summary>
		/// Adds an item to the collection.
		/// </summary>
		/// <returns>The position into which the new element was inserted.</returns>
		// Token: 0x0600ADFA RID: 44538 RVA: 0x00258094 File Offset: 0x00256294
		public int Add(object Val)
		{
			this.InitInCollection((GridColumn)Val);
			int num = this.columns.Add(Val);
			this.OnColumnsChanged();
			return num;
		}

		/// <summary>
		/// Determines whether the <b>CridColumnCollection</b> contains the value specified
		/// by the given <strong>GridColumn</strong> object.
		/// </summary>
		/// <returns>
		/// 	<strong>true</strong> if the <b>GridColumn</b> is found in the
		/// <b>GridColumnCollection</b>; otherwise, <b>false</b>.
		/// </returns>
		/// <param name="Val">GridColumn object to locate in the <strong>GridColumnCollection</strong>.</param>
		// Token: 0x0600ADFB RID: 44539 RVA: 0x002580C1 File Offset: 0x002562C1
		public bool Contains(object Val)
		{
			return this.columns.Contains(Val);
		}

		/// <summary>
		/// Determines the index of a specific column in the
		/// <b>GridColumnCollection</b>.
		/// </summary>
		/// <returns>
		/// The index of <span class="parameter">value</span> if found in the collection;
		/// otherwise, -1.
		/// </returns>
		/// <param name="Val">The object to locate in the <strong>GridColumnCollection</strong>.</param>
		// Token: 0x0600ADFC RID: 44540 RVA: 0x002580CF File Offset: 0x002562CF
		public int IndexOf(object Val)
		{
			return this.columns.IndexOf(Val);
		}

		/// <summary>
		/// Inserts a column to the <strong>GridColumnCollectino</strong> at the specified
		/// index.
		/// </summary>
		/// <param name="Index">
		/// The zero-based index at which <span class="parameter">column</span> should be
		/// inserted.
		/// </param>
		/// <param name="Val">
		/// 	<para>
		///         The <see cref="T:Telerik.Web.UI.GridColumn" /> to insert into the collection.
		///     </para>
		/// </param>
		// Token: 0x0600ADFD RID: 44541 RVA: 0x002580DD File Offset: 0x002562DD
		public void Insert(int Index, object Val)
		{
			this.columns.Insert(Index, Val);
			this.InitInCollection((GridColumn)Val);
			if (this.marked)
			{
				((IStateManager)Val).TrackViewState();
			}
			this.OnColumnsChanged();
		}

		/// <summary>
		/// Removes the first occurrence of an object from the
		/// <b>GridColumnCollection</b>.
		/// </summary>
		/// <param name="Val">The object to remove from the collection.</param>
		// Token: 0x0600ADFE RID: 44542 RVA: 0x00258111 File Offset: 0x00256311
		public void Remove(object Val)
		{
			this.columns.Remove(Val);
			this.OnColumnsChanged();
		}

		/// <summary>
		/// Gets a value indicating whether the collection
		/// has a fixed size.
		/// </summary>
		/// <returns>true if the collection has a fixed size;
		/// otherwise, false.</returns>
		/// <value></value>
		// Token: 0x1700383B RID: 14395
		// (get) Token: 0x0600ADFF RID: 44543 RVA: 0x00258125 File Offset: 0x00256325
		public bool IsFixedSize
		{
			get
			{
				return this.columns.IsFixedSize;
			}
		}

		// Token: 0x1700383C RID: 14396
		object IList.this[int Index]
		{
			get
			{
				return this.columns[Index];
			}
			set
			{
				this.columns[Index] = value;
			}
		}

		/// <summary>
		/// Adds a column in the collection at the specified index.
		/// </summary>
		/// <param name="index">The index where the column will be inserted.</param>
		/// <param name="column">The column that will be inserted.</param>
		// Token: 0x0600AE02 RID: 44546 RVA: 0x0025814F File Offset: 0x0025634F
		public void AddAt(int index, GridColumn column)
		{
			if (index == -1)
			{
				this.columns.Add(column);
			}
			else
			{
				this.columns.Insert(index, column);
			}
			this.InitInCollection(column);
			if (this.marked)
			{
				((IStateManager)column).TrackViewState();
			}
			this.OnColumnsChanged();
		}

		/// <summary>
		/// Removes all column from the collection.
		/// </summary>
		// Token: 0x0600AE03 RID: 44547 RVA: 0x0025818C File Offset: 0x0025638C
		public void Clear()
		{
			this.columns.Clear();
			this.OnColumnsChanged();
		}

		/// <summary>
		/// Copies the columns of the collection
		/// to an <see cref="T:System.Array" />, starting at a particular <see cref="T:System.Array" />
		/// index.
		/// </summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is
		/// the destination of the elements copied from <see cref="T:System.Collections.ICollection" />.
		/// The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which
		/// copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="array" /> is null. </exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// <paramref name="index" /> is less than zero. </exception>
		/// <exception cref="T:System.ArgumentException">
		/// <paramref name="array" /> is multidimensional.-or- The number of elements in the
		/// source <see cref="T:System.Collections.ICollection" /> is greater than the available
		/// space from <paramref name="index" /> to the end of the destination <paramref name="array" />.-or-
		/// The type of the source collection cannot
		/// be cast automatically to the type of the destination <paramref name="array" />.
		/// </exception>
		// Token: 0x0600AE04 RID: 44548 RVA: 0x002581A0 File Offset: 0x002563A0
		public void CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		/// <summary>
		/// Returns an enumerator that iterates through a collection.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerator" /> object that can be
		/// used to iterate through the collection.
		/// </returns>
		// Token: 0x0600AE05 RID: 44549 RVA: 0x002581D0 File Offset: 0x002563D0
		public IEnumerator GetEnumerator()
		{
			return this.columns.GetEnumerator();
		}

		/// <summary>
		/// Determines the index of a specific column in the
		/// <b>GridColumnCollection</b>.
		/// </summary>
		/// <returns>
		/// The index of <span class="parameter">value</span> if found in the collection;
		/// otherwise, -1.
		/// </returns>
		/// <param name="column">
		///     The <see cref="T:Telerik.Web.UI.GridColumn" /> to locate in the
		///     <strong>GridColumnCollection</strong>.
		/// </param>
		// Token: 0x0600AE06 RID: 44550 RVA: 0x002581DD File Offset: 0x002563DD
		public int IndexOf(GridColumn column)
		{
			if (column != null)
			{
				return this.columns.IndexOf(column);
			}
			return -1;
		}

		// Token: 0x0600AE07 RID: 44551 RVA: 0x002581F0 File Offset: 0x002563F0
		private void OnColumnsChanged()
		{
			if (this.owner != null)
			{
				this.owner.ResetRenderColumns();
			}
		}

		/// <summary>
		/// Removes the first occurrence of a column from the
		/// <b>GridColumnCollection</b>.
		/// </summary>
		/// <param name="column">The column to remove from the collection.</param>
		// Token: 0x0600AE08 RID: 44552 RVA: 0x00258208 File Offset: 0x00256408
		public void Remove(GridColumn column)
		{
			int num = this.IndexOf(column);
			if (num >= 0)
			{
				this.RemoveAt(num);
			}
		}

		/// <summary>
		/// Removes the <strong>GridColumnCollection</strong> item at the specified
		/// index.
		/// </summary>
		/// <param name="index"><para>The zero-based index of the item(column) to remove.</para></param>
		// Token: 0x0600AE09 RID: 44553 RVA: 0x00258228 File Offset: 0x00256428
		public void RemoveAt(int index)
		{
			if (index >= 0 && index < this.Count)
			{
				this.columns.RemoveAt(index);
				this.OnColumnsChanged();
				return;
			}
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x1700383D RID: 14397
		// (get) Token: 0x0600AE0A RID: 44554 RVA: 0x00258254 File Offset: 0x00256454
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._isTrackViewState;
			}
		}

		// Token: 0x0600AE0B RID: 44555 RVA: 0x0025825C File Offset: 0x0025645C
		protected virtual GridColumn CreateColumnFromTypeName(string columnTypeName)
		{
			GridColumn gridColumn = null;
			switch (columnTypeName)
			{
			case "GridBoundColumn":
				gridColumn = new GridBoundColumn();
				break;
			case "GridTemplateColumn":
				gridColumn = new GridTemplateColumn();
				break;
			case "GridButtonColumn":
				gridColumn = new GridButtonColumn();
				break;
			case "GridCheckBoxColumn":
				gridColumn = new GridCheckBoxColumn();
				break;
			case "GridDropDownColumn":
				gridColumn = new GridDropDownColumn();
				break;
			case "GridExpandColumn":
				gridColumn = new GridExpandColumn();
				break;
			case "GridClientDeleteColumn":
				gridColumn = new GridClientDeleteColumn();
				break;
			case "GridClientSelectColumn":
				gridColumn = new GridClientSelectColumn();
				break;
			case "GridRowIndicatorColumn":
				gridColumn = new GridRowIndicatorColumn();
				break;
			case "GridGroupSplitterColumn":
				gridColumn = new GridGroupSplitterColumn();
				break;
			case "GridHyperLinkColumn":
				gridColumn = new GridHyperLinkColumn();
				break;
			case "GridEditCommandColumn":
				gridColumn = new GridEditCommandColumn();
				break;
			case "GridDateTimeColumn":
				gridColumn = new GridDateTimeColumn();
				break;
			case "GridNumericColumn":
				gridColumn = new GridNumericColumn();
				break;
			case "GridImageColumn":
				gridColumn = new GridImageColumn();
				break;
			case "GridCalculatedColumn":
				gridColumn = new GridCalculatedColumn();
				break;
			case "GridBinaryImageColumn":
				gridColumn = new GridBinaryImageColumn();
				break;
			case "GridAttachmentColumn":
				gridColumn = new GridAttachmentColumn();
				break;
			case "GridDragDropColumn":
				gridColumn = new GridDragDropColumn();
				break;
			case "GridHTMLEditorColumn":
				gridColumn = new GridHTMLEditorColumn();
				break;
			case "GridRatingColumn":
				gridColumn = new GridRatingColumn();
				break;
			case "GridMaskedColumn":
				gridColumn = new GridMaskedColumn();
				break;
			}
			GridColumnCreatingEventArgs e = new GridColumnCreatingEventArgs(gridColumn, this.owner, columnTypeName);
			this.owner.OwnerGrid.CallOnColumnCreating(e);
			gridColumn = e.Column;
			if (gridColumn != null)
			{
				return gridColumn;
			}
			throw new GridException("Cannot create column with the specified type name: " + columnTypeName);
		}

		// Token: 0x0600AE0C RID: 44556 RVA: 0x00258514 File Offset: 0x00256714
		void IStateManager.LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				Pair pair = (Pair)savedState;
				this.viewStateNotManagedCount = (int)pair.First;
				object[] array = (object[])pair.Second;
				for (int i = 0; i < this.viewStateNotManagedCount; i++)
				{
					GridColumn gridColumn = (GridColumn)this.columns[i];
					((IStateManager)gridColumn).LoadViewState(array[i]);
				}
				for (int j = this.viewStateNotManagedCount; j < array.Length; j++)
				{
					Pair pair2 = (Pair)array[j];
					GridColumn gridColumn2 = this.CreateColumnFromTypeName((string)pair2.First);
					this.Add(gridColumn2);
					((IStateManager)gridColumn2).LoadViewState(pair2.Second);
				}
			}
		}

		// Token: 0x0600AE0D RID: 44557 RVA: 0x002585C4 File Offset: 0x002567C4
		object IStateManager.SaveViewState()
		{
			int count = this.columns.Count;
			Pair pair = new Pair();
			pair.First = this.viewStateNotManagedCount;
			object[] array = new object[count];
			pair.Second = array;
			bool flag = false;
			if (!this.owner.EnableColumnsViewState)
			{
				return null;
			}
			for (int i = 0; i < this.viewStateNotManagedCount; i++)
			{
				array[i] = ((IStateManager)this.columns[i]).SaveViewState();
				if (array[i] != null)
				{
					flag = true;
				}
			}
			for (int j = this.viewStateNotManagedCount; j < count; j++)
			{
				array[j] = new Pair(((GridColumn)this.columns[j]).ColumnType, ((IStateManager)this.columns[j]).SaveViewState());
				if (array[j] != null)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return null;
			}
			return pair;
		}

		// Token: 0x0600AE0E RID: 44558 RVA: 0x002586A8 File Offset: 0x002568A8
		void IStateManager.TrackViewState()
		{
			if (this.marked)
			{
				return;
			}
			this._isTrackViewState = true;
			this.marked = true;
			this.viewStateNotManagedCount = this.columns.Count;
			foreach (object obj in this.columns)
			{
				GridColumn gridColumn = (GridColumn)obj;
				((IStateManager)gridColumn).TrackViewState();
			}
		}

		/// <summary>Gets the number of columns added programmatically or declaratively.</summary>
		/// <remarks>
		///     Note that this is not the actual number of column in a
		///     <see cref="T:Telerik.Web.UI.GridTableView" />. See also
		///     <see cref="P:Telerik.Web.UI.GridTableView.RenderColumns" />
		/// </remarks>
		/// <seealso cref="P:Telerik.Web.UI.GridTableView.RenderColumns">RenderColumns Property (Telerik.Web.UI.GridTableView)</seealso>
		// Token: 0x1700383E RID: 14398
		// (get) Token: 0x0600AE0F RID: 44559 RVA: 0x00258728 File Offset: 0x00256928
		[Browsable(false)]
		public int Count
		{
			get
			{
				return this.columns.Count;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the collection
		/// is read-only.
		/// </summary>
		/// <returns>true if the collection is read-only; otherwise,
		/// false.</returns>
		/// <value></value>
		// Token: 0x1700383F RID: 14399
		// (get) Token: 0x0600AE10 RID: 44560 RVA: 0x00258735 File Offset: 0x00256935
		[Browsable(false)]
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Gets a value indicating whether access to the collection
		/// is synchronized (thread safe).
		/// </summary>
		/// <returns>true if access to the collection
		/// is synchronized (thread safe); otherwise, false.</returns>
		/// <value></value>
		// Token: 0x17003840 RID: 14400
		// (get) Token: 0x0600AE11 RID: 44561 RVA: 0x00258738 File Offset: 0x00256938
		[Browsable(false)]
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <remarks>
		/// If the column/detail table structure is created after the control has been
		/// initialized (indicated by <strong>RadGrid.Init</strong> event ) the state of the
		/// columns/detail tables may have been lost. This happens when properties have been set to
		/// <strong>GridColumn</strong>/<strong>GridTableView</strong> instance before it has been
		/// added to the corresponding collection of
		/// <strong>Columns</strong>/<strong>DetailTables</strong>. Then a
		/// <strong>GridException</strong> is thrown with message: <em>"Failed accessing
		/// GridColumn by index. Please verify that you have specified the structure of RadGrid
		/// correctly."</em>
		/// </remarks>
		// Token: 0x17003841 RID: 14401
		[NotifyParentProperty(true)]
		public GridColumn this[int index]
		{
			get
			{
				GridColumn gridColumn;
				try
				{
					gridColumn = (GridColumn)this.columns[index];
				}
				catch (ArgumentOutOfRangeException ex)
				{
					throw new GridException("Failed accessing GridColumn by index. Please verify that you have specified the structure of RadGrid correctly.", ex);
				}
				return gridColumn;
			}
		}

		/// <summary>
		/// Gets an object that can be used to synchronize access to the collection.
		/// </summary>
		/// <returns>An object that can be used to synchronize access to the collection.
		/// </returns>
		/// <value></value>
		// Token: 0x17003842 RID: 14402
		// (get) Token: 0x0600AE13 RID: 44563 RVA: 0x0025877C File Offset: 0x0025697C
		[Browsable(false)]
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>
		/// Gets the first column with UniqueName found. Throws GridException if no column is found.
		/// </summary>
		/// <param name="UniqueName"></param>
		/// <returns></returns>
		// Token: 0x0600AE14 RID: 44564 RVA: 0x00258780 File Offset: 0x00256980
		public GridColumn FindByUniqueName(string UniqueName)
		{
			GridColumn gridColumn = this.FindByUniqueNameSafe(UniqueName);
			if (gridColumn != null)
			{
				return gridColumn;
			}
			throw new GridException("Cannot find column with UniqueName '" + UniqueName + "'");
		}

		/// <summary>
		/// Gets the first column with UniqueName found. Returns null if no column is found.
		/// </summary>
		/// <param name="UniqueName"></param>
		/// <returns></returns>
		// Token: 0x0600AE15 RID: 44565 RVA: 0x002587B0 File Offset: 0x002569B0
		public GridColumn FindByUniqueNameSafe(string UniqueName)
		{
			GridColumn gridColumn = null;
			foreach (object obj in this)
			{
				GridColumn gridColumn2 = (GridColumn)obj;
				if (gridColumn2.UniqueName.Trim().ToUpper() == UniqueName.Trim().ToUpper())
				{
					gridColumn = gridColumn2;
					break;
				}
			}
			return gridColumn;
		}

		/// <summary>
		/// Gets the first column found bound to the DataField. Throws GridException if no column is bound to this DataField
		/// </summary>
		/// <param name="DataField"></param>
		/// <returns></returns>
		// Token: 0x0600AE16 RID: 44566 RVA: 0x00258828 File Offset: 0x00256A28
		public GridColumn FindByDataField(string DataField)
		{
			GridColumn gridColumn = this.FindByDataFieldSafe(DataField);
			if (gridColumn != null)
			{
				return gridColumn;
			}
			throw new GridException("Cannot find column bound to field '" + DataField + "'");
		}

		/// <summary>
		/// Gets the first column found bound to the DataField. Returns null is no column is bound to this DataField
		/// </summary>
		/// <param name="DataField"></param>
		/// <returns></returns>
		// Token: 0x0600AE17 RID: 44567 RVA: 0x00258858 File Offset: 0x00256A58
		public GridColumn FindByDataFieldSafe(string DataField)
		{
			GridColumn gridColumn = null;
			foreach (object obj in this)
			{
				GridColumn gridColumn2 = (GridColumn)obj;
				if (gridColumn2.IsBoundToFieldName(DataField))
				{
					gridColumn = gridColumn2;
					break;
				}
			}
			return gridColumn;
		}

		/// <summary>
		/// Gets all columns found bound to the DataField specified. Returns null is no column is bound to this DataField
		/// </summary>
		/// <param name="DataField"></param>
		/// <returns></returns>
		// Token: 0x0600AE18 RID: 44568 RVA: 0x002588B8 File Offset: 0x00256AB8
		public GridColumn[] FindAllByDataField(string DataField)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this)
			{
				GridColumn gridColumn = (GridColumn)obj;
				if (gridColumn.IsBoundToFieldName(DataField))
				{
					arrayList.Add(gridColumn);
				}
			}
			GridColumn[] array = new GridColumn[arrayList.Count];
			arrayList.CopyTo(array, 0);
			return array;
		}

		// Token: 0x0600AE19 RID: 44569 RVA: 0x00258934 File Offset: 0x00256B34
		private void InitInCollection(GridColumn val)
		{
			val.SetOwner(this.owner);
		}

		// Token: 0x04002DF3 RID: 11763
		private bool _isTrackViewState;

		// Token: 0x04002DF4 RID: 11764
		private ArrayList columns;

		// Token: 0x04002DF5 RID: 11765
		private bool marked;

		// Token: 0x04002DF6 RID: 11766
		private GridTableView owner;

		// Token: 0x04002DF7 RID: 11767
		private int viewStateNotManagedCount;
	}
}
