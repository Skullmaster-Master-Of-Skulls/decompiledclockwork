using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;
using System.Text;
using System.Threading;

namespace System.Data
{
	// Token: 0x020000A6 RID: 166
	[DefaultProperty("Table")]
	[Editor("Microsoft.VSDesigner.Data.Design.DataSourceEditor, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[Designer("Microsoft.VSDesigner.Data.VS.DataViewDesigner, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultEvent("PositionChanged")]
	public class DataView : MarshalByValueComponent, IBindingListView, IBindingList, IList, ICollection, IEnumerable, ITypedList, ISupportInitializeNotification, ISupportInitialize
	{
		// Token: 0x06000B0C RID: 2828 RVA: 0x0020B898 File Offset: 0x0020AC98
		internal DataView(DataTable table, bool locked)
		{
			GC.SuppressFinalize(this);
			Bid.Trace("<ds.DataView.DataView|INFO> %d#, table=%d, locked=%d{bool}\n", this.ObjectID, (table != null) ? table.ObjectID : 0, locked);
			this.dvListener = new DataViewListener(this);
			this.locked = locked;
			this.table = table;
			this.dvListener.RegisterMetaDataEvents(this.table);
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0020B968 File Offset: 0x0020AD68
		public DataView()
			: this(null)
		{
			this.SetIndex2("", DataViewRowState.CurrentRows, null, true);
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0020B998 File Offset: 0x0020AD98
		public DataView(DataTable table)
			: this(table, false)
		{
			this.SetIndex2("", DataViewRowState.CurrentRows, null, true);
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0020B9C8 File Offset: 0x0020ADC8
		public DataView(DataTable table, string RowFilter, string Sort, DataViewRowState RowState)
		{
			GC.SuppressFinalize(this);
			Bid.Trace("<ds.DataView.DataView|API> %d#, table=%d, RowFilter='%ls', Sort='%ls', RowState=%d{ds.DataViewRowState}\n", this.ObjectID, (table != null) ? table.ObjectID : 0, RowFilter, Sort, (int)RowState);
			if (table == null)
			{
				throw ExceptionBuilder.CanNotUse();
			}
			this.dvListener = new DataViewListener(this);
			this.locked = false;
			this.table = table;
			this.dvListener.RegisterMetaDataEvents(this.table);
			if ((RowState & ~(DataViewRowState.Unchanged | DataViewRowState.Added | DataViewRowState.Deleted | DataViewRowState.ModifiedCurrent | DataViewRowState.ModifiedOriginal)) != DataViewRowState.None)
			{
				throw ExceptionBuilder.RecordStateRange();
			}
			if ((RowState & DataViewRowState.ModifiedOriginal) != DataViewRowState.None && (RowState & DataViewRowState.ModifiedCurrent) != DataViewRowState.None)
			{
				throw ExceptionBuilder.SetRowStateFilter();
			}
			if (Sort == null)
			{
				Sort = "";
			}
			if (RowFilter == null)
			{
				RowFilter = "";
			}
			DataExpression dataExpression = new DataExpression(table, RowFilter);
			this.SetIndex(Sort, RowState, dataExpression);
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0020BAE8 File Offset: 0x0020AEE8
		internal DataView(DataTable table, Predicate<DataRow> predicate, Comparison<DataRow> comparison, DataViewRowState RowState)
		{
			GC.SuppressFinalize(this);
			Bid.Trace("<ds.DataView.DataView|API> %d#, table=%d, RowState=%d{ds.DataViewRowState}\n", this.ObjectID, (table != null) ? table.ObjectID : 0, (int)RowState);
			if (table == null)
			{
				throw ExceptionBuilder.CanNotUse();
			}
			this.dvListener = new DataViewListener(this);
			this.locked = false;
			this.table = table;
			this.dvListener.RegisterMetaDataEvents(this.table);
			if ((RowState & ~(DataViewRowState.Unchanged | DataViewRowState.Added | DataViewRowState.Deleted | DataViewRowState.ModifiedCurrent | DataViewRowState.ModifiedOriginal)) != DataViewRowState.None)
			{
				throw ExceptionBuilder.RecordStateRange();
			}
			if ((RowState & DataViewRowState.ModifiedOriginal) != DataViewRowState.None && (RowState & DataViewRowState.ModifiedCurrent) != DataViewRowState.None)
			{
				throw ExceptionBuilder.SetRowStateFilter();
			}
			this._comparison = comparison;
			this.SetIndex2("", RowState, (predicate != null) ? new DataView.RowPredicateFilter(predicate) : null, true);
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000B11 RID: 2833 RVA: 0x0020BC08 File Offset: 0x0020B008
		// (set) Token: 0x06000B12 RID: 2834 RVA: 0x0020BC28 File Offset: 0x0020B028
		[ResDescription("DataViewAllowDeleteDescr")]
		[DefaultValue(true)]
		[ResCategory("DataCategory_Data")]
		public bool AllowDelete
		{
			get
			{
				return this.allowDelete;
			}
			set
			{
				if (this.allowDelete != value)
				{
					this.allowDelete = value;
					this.OnListChanged(DataView.ResetEventArgs);
				}
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000B13 RID: 2835 RVA: 0x0020BC58 File Offset: 0x0020B058
		// (set) Token: 0x06000B14 RID: 2836 RVA: 0x0020BC78 File Offset: 0x0020B078
		[DefaultValue(false)]
		[ResCategory("DataCategory_Data")]
		[RefreshProperties(RefreshProperties.All)]
		[ResDescription("DataViewApplyDefaultSortDescr")]
		public bool ApplyDefaultSort
		{
			get
			{
				return this.applyDefaultSort;
			}
			set
			{
				Bid.Trace("<ds.DataView.set_ApplyDefaultSort|API> %d#, %d{bool}\n", this.ObjectID, value);
				if (this.applyDefaultSort != value)
				{
					this._comparison = null;
					this.applyDefaultSort = value;
					this.UpdateIndex(true);
					this.OnListChanged(DataView.ResetEventArgs);
				}
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000B15 RID: 2837 RVA: 0x0020BCC8 File Offset: 0x0020B0C8
		// (set) Token: 0x06000B16 RID: 2838 RVA: 0x0020BCE8 File Offset: 0x0020B0E8
		[DefaultValue(true)]
		[ResDescription("DataViewAllowEditDescr")]
		[ResCategory("DataCategory_Data")]
		public bool AllowEdit
		{
			get
			{
				return this.allowEdit;
			}
			set
			{
				if (this.allowEdit != value)
				{
					this.allowEdit = value;
					this.OnListChanged(DataView.ResetEventArgs);
				}
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000B17 RID: 2839 RVA: 0x0020BD18 File Offset: 0x0020B118
		// (set) Token: 0x06000B18 RID: 2840 RVA: 0x0020BD38 File Offset: 0x0020B138
		[DefaultValue(true)]
		[ResDescription("DataViewAllowNewDescr")]
		[ResCategory("DataCategory_Data")]
		public bool AllowNew
		{
			get
			{
				return this.allowNew;
			}
			set
			{
				if (this.allowNew != value)
				{
					this.allowNew = value;
					this.OnListChanged(DataView.ResetEventArgs);
				}
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000B19 RID: 2841 RVA: 0x0020BD68 File Offset: 0x0020B168
		[Browsable(false)]
		[ResDescription("DataViewCountDescr")]
		public int Count
		{
			get
			{
				return this.rowViewCache.Count;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000B1A RID: 2842 RVA: 0x0020BD88 File Offset: 0x0020B188
		private int CountFromIndex
		{
			get
			{
				return ((this.index != null) ? this.index.RecordCount : 0) + ((this.addNewRow != null) ? 1 : 0);
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000B1B RID: 2843 RVA: 0x0020BDB8 File Offset: 0x0020B1B8
		[ResDescription("DataViewDataViewManagerDescr")]
		[Browsable(false)]
		public DataViewManager DataViewManager
		{
			get
			{
				return this.dataViewManager;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000B1C RID: 2844 RVA: 0x0020BDD8 File Offset: 0x0020B1D8
		[Browsable(false)]
		public bool IsInitialized
		{
			get
			{
				return !this.fInitInProgress;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000B1D RID: 2845 RVA: 0x0020BDF8 File Offset: 0x0020B1F8
		[Browsable(false)]
		[ResDescription("DataViewIsOpenDescr")]
		protected bool IsOpen
		{
			get
			{
				return this.open;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000B1E RID: 2846 RVA: 0x0020BE18 File Offset: 0x0020B218
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x0020BE28 File Offset: 0x0020B228
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x0020BE58 File Offset: 0x0020B258
		[DefaultValue("")]
		[ResCategory("DataCategory_Data")]
		[ResDescription("DataViewRowFilterDescr")]
		public virtual string RowFilter
		{
			get
			{
				DataExpression dataExpression = this.rowFilter as DataExpression;
				if (dataExpression != null)
				{
					return dataExpression.Expression;
				}
				return "";
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				Bid.Trace("<ds.DataView.set_RowFilter|API> %d#, '%ls'\n", this.ObjectID, value);
				if (this.fInitInProgress)
				{
					this.delayedRowFilter = value;
					return;
				}
				CultureInfo cultureInfo = ((this.table != null) ? this.table.Locale : CultureInfo.CurrentCulture);
				if (this.rowFilter == null || string.Compare(this.RowFilter, value, false, cultureInfo) != 0)
				{
					DataExpression dataExpression = new DataExpression(this.table, value);
					this.SetIndex(this.sort, this.recordStates, dataExpression);
				}
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x0020BEE8 File Offset: 0x0020B2E8
		// (set) Token: 0x06000B22 RID: 2850 RVA: 0x0020BF18 File Offset: 0x0020B318
		internal Predicate<DataRow> RowPredicate
		{
			get
			{
				DataView.RowPredicateFilter rowPredicateFilter = this.GetFilter() as DataView.RowPredicateFilter;
				if (rowPredicateFilter == null)
				{
					return null;
				}
				return rowPredicateFilter.PredicateFilter;
			}
			set
			{
				if (!object.ReferenceEquals(this.RowPredicate, value))
				{
					this.SetIndex(this.Sort, this.RowStateFilter, (value != null) ? new DataView.RowPredicateFilter(value) : null);
				}
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x0020BF58 File Offset: 0x0020B358
		// (set) Token: 0x06000B24 RID: 2852 RVA: 0x0020BF78 File Offset: 0x0020B378
		[ResCategory("DataCategory_Data")]
		[ResDescription("DataViewRowStateFilterDescr")]
		[DefaultValue(DataViewRowState.CurrentRows)]
		public DataViewRowState RowStateFilter
		{
			get
			{
				return this.recordStates;
			}
			set
			{
				Bid.Trace("<ds.DataView.set_RowStateFilter|API> %d#, %d{ds.DataViewRowState}\n", this.ObjectID, (int)value);
				if (this.fInitInProgress)
				{
					this.delayedRecordStates = value;
					return;
				}
				if ((value & ~(DataViewRowState.Unchanged | DataViewRowState.Added | DataViewRowState.Deleted | DataViewRowState.ModifiedCurrent | DataViewRowState.ModifiedOriginal)) != DataViewRowState.None)
				{
					throw ExceptionBuilder.RecordStateRange();
				}
				if ((value & DataViewRowState.ModifiedOriginal) != DataViewRowState.None && (value & DataViewRowState.ModifiedCurrent) != DataViewRowState.None)
				{
					throw ExceptionBuilder.SetRowStateFilter();
				}
				if (this.recordStates != value)
				{
					this.SetIndex(this.sort, value, this.rowFilter);
				}
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000B25 RID: 2853 RVA: 0x0020BFE8 File Offset: 0x0020B3E8
		// (set) Token: 0x06000B26 RID: 2854 RVA: 0x0020C048 File Offset: 0x0020B448
		[DefaultValue("")]
		[ResDescription("DataViewSortDescr")]
		[ResCategory("DataCategory_Data")]
		public string Sort
		{
			get
			{
				if (this.sort.Length == 0 && this.applyDefaultSort && this.table != null && this.table._primaryIndex.Length > 0)
				{
					return this.table.FormatSortString(this.table._primaryIndex);
				}
				return this.sort;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				Bid.Trace("<ds.DataView.set_Sort|API> %d#, '%ls'\n", this.ObjectID, value);
				if (this.fInitInProgress)
				{
					this.delayedSort = value;
					return;
				}
				CultureInfo cultureInfo = ((this.table != null) ? this.table.Locale : CultureInfo.CurrentCulture);
				if (string.Compare(this.sort, value, false, cultureInfo) != 0 || this._comparison != null)
				{
					this.CheckSort(value);
					this._comparison = null;
					this.SetIndex(value, this.recordStates, this.rowFilter);
				}
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x0020C0D8 File Offset: 0x0020B4D8
		// (set) Token: 0x06000B28 RID: 2856 RVA: 0x0020C0F8 File Offset: 0x0020B4F8
		internal Comparison<DataRow> SortComparison
		{
			get
			{
				return this._comparison;
			}
			set
			{
				Bid.Trace("<ds.DataView.set_SortComparison|API> %d#\n", this.ObjectID);
				if (!object.ReferenceEquals(this._comparison, value))
				{
					this._comparison = value;
					this.SetIndex("", this.recordStates, this.rowFilter);
				}
			}
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x0020C148 File Offset: 0x0020B548
		private void ResetSort()
		{
			this.sort = "";
			this.SetIndex(this.sort, this.recordStates, this.rowFilter);
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x0020C178 File Offset: 0x0020B578
		private bool ShouldSerializeSort()
		{
			return this.sort != null;
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000B2B RID: 2859 RVA: 0x0020C198 File Offset: 0x0020B598
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000B2C RID: 2860 RVA: 0x0020C1A8 File Offset: 0x0020B5A8
		// (set) Token: 0x06000B2D RID: 2861 RVA: 0x0020C1C8 File Offset: 0x0020B5C8
		[DefaultValue(null)]
		[RefreshProperties(RefreshProperties.All)]
		[ResDescription("DataViewTableDescr")]
		[TypeConverter(typeof(DataTableTypeConverter))]
		[ResCategory("DataCategory_Data")]
		public DataTable Table
		{
			get
			{
				return this.table;
			}
			set
			{
				Bid.Trace("<ds.DataView.set_Table|API> %d#, %d\n", this.ObjectID, (value != null) ? value.ObjectID : 0);
				if (this.fInitInProgress && value != null)
				{
					this.delayedTable = value;
					return;
				}
				if (this.locked)
				{
					throw ExceptionBuilder.SetTable();
				}
				if (this.dataViewManager != null)
				{
					throw ExceptionBuilder.CanNotSetTable();
				}
				if (value != null && value.TableName.Length == 0)
				{
					throw ExceptionBuilder.CanNotBindTable();
				}
				if (this.table != value)
				{
					this.dvListener.UnregisterMetaDataEvents();
					this.table = value;
					if (this.table != null)
					{
						this.dvListener.RegisterMetaDataEvents(this.table);
					}
					this.SetIndex2("", DataViewRowState.CurrentRows, null, false);
					if (this.table != null)
					{
						this.OnListChanged(new ListChangedEventArgs(ListChangedType.PropertyDescriptorChanged, new DataTablePropertyDescriptor(this.table)));
					}
					this.OnListChanged(DataView.ResetEventArgs);
				}
			}
		}

		// Token: 0x17000180 RID: 384
		object IList.this[int recordIndex]
		{
			get
			{
				return this[recordIndex];
			}
			set
			{
				throw ExceptionBuilder.SetIListObject();
			}
		}

		// Token: 0x17000181 RID: 385
		public DataRowView this[int recordIndex]
		{
			get
			{
				return this.GetRowView(this.GetRow(recordIndex));
			}
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x0020C308 File Offset: 0x0020B708
		public virtual DataRowView AddNew()
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataView.AddNew|API> %d#\n", this.ObjectID);
			DataRowView dataRowView2;
			try
			{
				this.CheckOpen();
				if (!this.AllowNew)
				{
					throw ExceptionBuilder.AddNewNotAllowNull();
				}
				if (this.addNewRow != null)
				{
					this.rowViewCache[this.addNewRow].EndEdit();
				}
				this.addNewRow = this.table.NewRow();
				DataRowView dataRowView = new DataRowView(this, this.addNewRow);
				this.rowViewCache.Add(this.addNewRow, dataRowView);
				this.OnListChanged(new ListChangedEventArgs(ListChangedType.ItemAdded, this.IndexOf(dataRowView)));
				dataRowView2 = dataRowView;
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
			return dataRowView2;
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x0020C3C8 File Offset: 0x0020B7C8
		public void BeginInit()
		{
			this.fInitInProgress = true;
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x0020C3E8 File Offset: 0x0020B7E8
		public void EndInit()
		{
			if (this.delayedTable != null && this.delayedTable.fInitInProgress)
			{
				this.delayedTable.delayedViews.Add(this);
				return;
			}
			this.fInitInProgress = false;
			this.fEndInitInProgress = true;
			if (this.delayedTable != null)
			{
				this.Table = this.delayedTable;
				this.delayedTable = null;
			}
			if (this.delayedSort != null)
			{
				this.Sort = this.delayedSort;
				this.delayedSort = null;
			}
			if (this.delayedRowFilter != null)
			{
				this.RowFilter = this.delayedRowFilter;
				this.delayedRowFilter = null;
			}
			if (this.delayedRecordStates != (DataViewRowState)(-1))
			{
				this.RowStateFilter = this.delayedRecordStates;
				this.delayedRecordStates = (DataViewRowState)(-1);
			}
			this.fEndInitInProgress = false;
			this.SetIndex(this.Sort, this.RowStateFilter, this.rowFilter);
			this.OnInitialized();
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x0020C4C8 File Offset: 0x0020B8C8
		private void CheckOpen()
		{
			if (!this.IsOpen)
			{
				throw ExceptionBuilder.NotOpen();
			}
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x0020C4E8 File Offset: 0x0020B8E8
		private void CheckSort(string sort)
		{
			if (this.table == null)
			{
				throw ExceptionBuilder.CanNotUse();
			}
			if (sort.Length == 0)
			{
				return;
			}
			this.table.ParseSortString(sort);
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x0020C528 File Offset: 0x0020B928
		protected void Close()
		{
			this.shouldOpen = false;
			this.UpdateIndex();
			this.dvListener.UnregisterMetaDataEvents();
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x0020C558 File Offset: 0x0020B958
		public void CopyTo(Array array, int index)
		{
			checked
			{
				if (this.index != null)
				{
					RBTree<int>.RBTreeEnumerator enumerator = this.index.GetEnumerator(0);
					while (enumerator.MoveNext())
					{
						int num = enumerator.Current;
						array.SetValue(this.GetRowView(num), index);
						index++;
					}
				}
				if (this.addNewRow != null)
				{
					array.SetValue(this.rowViewCache[this.addNewRow], index);
				}
			}
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0020C5C8 File Offset: 0x0020B9C8
		private void CopyTo(DataRowView[] array, int index)
		{
			checked
			{
				if (this.index != null)
				{
					RBTree<int>.RBTreeEnumerator enumerator = this.index.GetEnumerator(0);
					while (enumerator.MoveNext())
					{
						int num = enumerator.Current;
						array[index] = this.GetRowView(num);
						index++;
					}
				}
				if (this.addNewRow != null)
				{
					array[index] = this.rowViewCache[this.addNewRow];
				}
			}
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x0020C628 File Offset: 0x0020BA28
		public void Delete(int index)
		{
			this.Delete(this.GetRow(index));
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x0020C648 File Offset: 0x0020BA48
		internal void Delete(DataRow row)
		{
			if (row != null)
			{
				IntPtr intPtr;
				Bid.ScopeEnter(out intPtr, "<ds.DataView.Delete|API> %d#, row=%d#", this.ObjectID, row.ObjectID);
				try
				{
					this.CheckOpen();
					if (row == this.addNewRow)
					{
						this.FinishAddNew(false);
					}
					else
					{
						if (!this.AllowDelete)
						{
							throw ExceptionBuilder.CanNotDelete();
						}
						row.Delete();
					}
				}
				finally
				{
					Bid.ScopeLeave(ref intPtr);
				}
			}
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x0020C6C8 File Offset: 0x0020BAC8
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.Close();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0020C6E8 File Offset: 0x0020BAE8
		public int Find(object key)
		{
			return this.FindByKey(key);
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x0020C708 File Offset: 0x0020BB08
		internal virtual int FindByKey(object key)
		{
			return this.index.FindRecordByKey(key);
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x0020C728 File Offset: 0x0020BB28
		public int Find(object[] key)
		{
			return this.FindByKey(key);
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x0020C748 File Offset: 0x0020BB48
		internal virtual int FindByKey(object[] key)
		{
			return this.index.FindRecordByKey(key);
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x0020C768 File Offset: 0x0020BB68
		public DataRowView[] FindRows(object key)
		{
			return this.FindRowsByKey(new object[] { key });
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x0020C788 File Offset: 0x0020BB88
		public DataRowView[] FindRows(object[] key)
		{
			return this.FindRowsByKey(key);
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x0020C7A8 File Offset: 0x0020BBA8
		internal virtual DataRowView[] FindRowsByKey(object[] key)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataView.FindRows|API> %d#\n", this.ObjectID);
			DataRowView[] dataRowViewFromRange;
			try
			{
				Range range = this.index.FindRecords(key);
				dataRowViewFromRange = this.GetDataRowViewFromRange(range);
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
			return dataRowViewFromRange;
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x0020C808 File Offset: 0x0020BC08
		internal Range FindRecords<TKey, TRow>(Index.ComparisonBySelector<TKey, TRow> comparison, TKey key) where TRow : DataRow
		{
			return this.index.FindRecords<TKey, TRow>(comparison, key);
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x0020C828 File Offset: 0x0020BC28
		internal DataRowView[] GetDataRowViewFromRange(Range range)
		{
			if (range.IsNull)
			{
				return new DataRowView[0];
			}
			DataRowView[] array = new DataRowView[range.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = this[i + range.Min];
			}
			return array;
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x0020C878 File Offset: 0x0020BC78
		internal void FinishAddNew(bool success)
		{
			Bid.Trace("<ds.DataView.FinishAddNew|INFO> %d#, success=%d{bool}\n", this.ObjectID, success);
			DataRow dataRow = this.addNewRow;
			if (success)
			{
				if (DataRowState.Detached == dataRow.RowState)
				{
					this.table.Rows.Add(dataRow);
				}
				else
				{
					dataRow.EndEdit();
				}
			}
			if (dataRow == this.addNewRow)
			{
				this.rowViewCache.Remove(this.addNewRow);
				this.addNewRow = null;
				if (!success)
				{
					dataRow.CancelEdit();
				}
				this.OnListChanged(new ListChangedEventArgs(ListChangedType.ItemDeleted, this.Count));
			}
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x0020C908 File Offset: 0x0020BD08
		public IEnumerator GetEnumerator()
		{
			DataRowView[] array = new DataRowView[this.Count];
			this.CopyTo(array, 0);
			return array.GetEnumerator();
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000B47 RID: 2887 RVA: 0x0020C938 File Offset: 0x0020BD38
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x0020C948 File Offset: 0x0020BD48
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x0020C958 File Offset: 0x0020BD58
		int IList.Add(object value)
		{
			if (value == null)
			{
				this.AddNew();
				return this.Count - 1;
			}
			throw ExceptionBuilder.AddExternalObject();
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x0020C988 File Offset: 0x0020BD88
		void IList.Clear()
		{
			throw ExceptionBuilder.CanNotClear();
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x0020C9A8 File Offset: 0x0020BDA8
		bool IList.Contains(object value)
		{
			return 0 <= this.IndexOf(value as DataRowView);
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x0020C9C8 File Offset: 0x0020BDC8
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as DataRowView);
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0020C9E8 File Offset: 0x0020BDE8
		internal int IndexOf(DataRowView rowview)
		{
			if (rowview != null)
			{
				if (object.ReferenceEquals(this.addNewRow, rowview.Row))
				{
					return this.Count - 1;
				}
				DataRowView dataRowView;
				if (this.index != null && DataRowState.Detached != rowview.Row.RowState && this.rowViewCache.TryGetValue(rowview.Row, out dataRowView) && dataRowView == rowview)
				{
					return this.IndexOfDataRowView(rowview);
				}
			}
			return -1;
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0020CA58 File Offset: 0x0020BE58
		private int IndexOfDataRowView(DataRowView rowview)
		{
			return this.index.GetIndex(rowview.GetRecord());
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x0020CA78 File Offset: 0x0020BE78
		void IList.Insert(int index, object value)
		{
			throw ExceptionBuilder.InsertExternalObject();
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x0020CA98 File Offset: 0x0020BE98
		void IList.Remove(object value)
		{
			int num = this.IndexOf(value as DataRowView);
			if (0 <= num)
			{
				((IList)this).RemoveAt(num);
				return;
			}
			throw ExceptionBuilder.RemoveExternalObject();
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0020CAC8 File Offset: 0x0020BEC8
		void IList.RemoveAt(int index)
		{
			this.Delete(index);
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0020CAE8 File Offset: 0x0020BEE8
		internal Index GetFindIndex(string column, bool keepIndex)
		{
			if (this.findIndexes == null)
			{
				this.findIndexes = new Dictionary<string, Index>();
			}
			Index index;
			if (this.findIndexes.TryGetValue(column, out index))
			{
				if (!keepIndex)
				{
					this.findIndexes.Remove(column);
					index.RemoveRef();
					if (index.RefCount == 1)
					{
						index.RemoveRef();
					}
				}
			}
			else if (keepIndex)
			{
				index = this.table.GetIndex(column, this.recordStates, this.GetFilter());
				this.findIndexes[column] = index;
				index.AddRef();
			}
			return index;
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x0020CB78 File Offset: 0x0020BF78
		bool IBindingList.AllowNew
		{
			get
			{
				return this.AllowNew;
			}
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0020CB98 File Offset: 0x0020BF98
		object IBindingList.AddNew()
		{
			return this.AddNew();
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000B55 RID: 2901 RVA: 0x0020CBB8 File Offset: 0x0020BFB8
		bool IBindingList.AllowEdit
		{
			get
			{
				return this.AllowEdit;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000B56 RID: 2902 RVA: 0x0020CBD8 File Offset: 0x0020BFD8
		bool IBindingList.AllowRemove
		{
			get
			{
				return this.AllowDelete;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000B57 RID: 2903 RVA: 0x0020CBF8 File Offset: 0x0020BFF8
		bool IBindingList.SupportsChangeNotification
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000B58 RID: 2904 RVA: 0x0020CC08 File Offset: 0x0020C008
		bool IBindingList.SupportsSearching
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000B59 RID: 2905 RVA: 0x0020CC18 File Offset: 0x0020C018
		bool IBindingList.SupportsSorting
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000B5A RID: 2906 RVA: 0x0020CC28 File Offset: 0x0020C028
		bool IBindingList.IsSorted
		{
			get
			{
				return this.Sort.Length != 0;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000B5B RID: 2907 RVA: 0x0020CC48 File Offset: 0x0020C048
		PropertyDescriptor IBindingList.SortProperty
		{
			get
			{
				return this.GetSortProperty();
			}
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0020CC68 File Offset: 0x0020C068
		internal PropertyDescriptor GetSortProperty()
		{
			if (this.table != null && this.index != null && this.index.IndexFields.Length == 1)
			{
				return new DataColumnPropertyDescriptor(this.index.IndexFields[0].Column);
			}
			return null;
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000B5D RID: 2909 RVA: 0x0020CCB8 File Offset: 0x0020C0B8
		ListSortDirection IBindingList.SortDirection
		{
			get
			{
				if (this.index.IndexFields.Length == 1 && this.index.IndexFields[0].IsDescending)
				{
					return ListSortDirection.Descending;
				}
				return ListSortDirection.Ascending;
			}
		}

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06000B5E RID: 2910 RVA: 0x0020CCF8 File Offset: 0x0020C0F8
		// (remove) Token: 0x06000B5F RID: 2911 RVA: 0x0020CD38 File Offset: 0x0020C138
		[ResCategory("DataCategory_Data")]
		[ResDescription("DataViewListChangedDescr")]
		public event ListChangedEventHandler ListChanged
		{
			add
			{
				Bid.Trace("<ds.DataView.add_ListChanged|API> %d#\n", this.ObjectID);
				this.onListChanged = (ListChangedEventHandler)Delegate.Combine(this.onListChanged, value);
			}
			remove
			{
				Bid.Trace("<ds.DataView.remove_ListChanged|API> %d#\n", this.ObjectID);
				this.onListChanged = (ListChangedEventHandler)Delegate.Remove(this.onListChanged, value);
			}
		}

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06000B60 RID: 2912 RVA: 0x0020CD78 File Offset: 0x0020C178
		// (remove) Token: 0x06000B61 RID: 2913 RVA: 0x0020CDA8 File Offset: 0x0020C1A8
		[ResDescription("DataSetInitializedDescr")]
		[ResCategory("DataCategory_Action")]
		public event EventHandler Initialized
		{
			add
			{
				this.onInitialized = (EventHandler)Delegate.Combine(this.onInitialized, value);
			}
			remove
			{
				this.onInitialized = (EventHandler)Delegate.Remove(this.onInitialized, value);
			}
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x0020CDD8 File Offset: 0x0020C1D8
		void IBindingList.AddIndex(PropertyDescriptor property)
		{
			this.GetFindIndex(property.Name, true);
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0020CDF8 File Offset: 0x0020C1F8
		void IBindingList.ApplySort(PropertyDescriptor property, ListSortDirection direction)
		{
			this.Sort = this.CreateSortString(property, direction);
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0020CE18 File Offset: 0x0020C218
		int IBindingList.Find(PropertyDescriptor property, object key)
		{
			if (property != null)
			{
				bool flag = false;
				Index index = null;
				try
				{
					if (this.findIndexes == null || !this.findIndexes.TryGetValue(property.Name, out index))
					{
						flag = true;
						index = this.table.GetIndex(property.Name, this.recordStates, this.GetFilter());
						index.AddRef();
					}
					Range range = index.FindRecords(key);
					if (!range.IsNull)
					{
						return this.index.GetIndex(index.GetRecord(range.Min));
					}
				}
				finally
				{
					if (flag && index != null)
					{
						index.RemoveRef();
						if (index.RefCount == 1)
						{
							index.RemoveRef();
						}
					}
				}
				return -1;
			}
			return -1;
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x0020CEE8 File Offset: 0x0020C2E8
		void IBindingList.RemoveIndex(PropertyDescriptor property)
		{
			this.GetFindIndex(property.Name, false);
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x0020CF08 File Offset: 0x0020C308
		void IBindingList.RemoveSort()
		{
			Bid.Trace("<ds.DataView.RemoveSort|API> %d#\n", this.ObjectID);
			this.Sort = string.Empty;
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x0020CF38 File Offset: 0x0020C338
		void IBindingListView.ApplySort(ListSortDescriptionCollection sorts)
		{
			if (sorts == null)
			{
				throw ExceptionBuilder.ArgumentNull("sorts");
			}
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			foreach (object obj in ((IEnumerable)sorts))
			{
				ListSortDescription listSortDescription = (ListSortDescription)obj;
				if (listSortDescription == null)
				{
					throw ExceptionBuilder.ArgumentContainsNull("sorts");
				}
				PropertyDescriptor propertyDescriptor = listSortDescription.PropertyDescriptor;
				if (propertyDescriptor == null)
				{
					throw ExceptionBuilder.ArgumentNull("PropertyDescriptor");
				}
				if (!this.table.Columns.Contains(propertyDescriptor.Name))
				{
					throw ExceptionBuilder.ColumnToSortIsOutOfRange(propertyDescriptor.Name);
				}
				ListSortDirection sortDirection = listSortDescription.SortDirection;
				if (flag)
				{
					stringBuilder.Append(',');
				}
				stringBuilder.Append(this.CreateSortString(propertyDescriptor, sortDirection));
				if (!flag)
				{
					flag = true;
				}
			}
			this.Sort = stringBuilder.ToString();
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x0020D038 File Offset: 0x0020C438
		private string CreateSortString(PropertyDescriptor property, ListSortDirection direction)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('[');
			stringBuilder.Append(property.Name);
			stringBuilder.Append(']');
			if (ListSortDirection.Descending == direction)
			{
				stringBuilder.Append(" DESC");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0020D088 File Offset: 0x0020C488
		void IBindingListView.RemoveFilter()
		{
			Bid.Trace("<ds.DataView.RemoveFilter|API> %d#\n", this.ObjectID);
			this.RowFilter = "";
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000B6A RID: 2922 RVA: 0x0020D0B8 File Offset: 0x0020C4B8
		// (set) Token: 0x06000B6B RID: 2923 RVA: 0x0020D0D8 File Offset: 0x0020C4D8
		string IBindingListView.Filter
		{
			get
			{
				return this.RowFilter;
			}
			set
			{
				this.RowFilter = value;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x0020D0F8 File Offset: 0x0020C4F8
		ListSortDescriptionCollection IBindingListView.SortDescriptions
		{
			get
			{
				return this.GetSortDescriptions();
			}
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x0020D118 File Offset: 0x0020C518
		internal ListSortDescriptionCollection GetSortDescriptions()
		{
			ListSortDescription[] array = new ListSortDescription[0];
			if (this.table != null && this.index != null && this.index.IndexFields.Length > 0)
			{
				array = new ListSortDescription[this.index.IndexFields.Length];
				for (int i = 0; i < this.index.IndexFields.Length; i++)
				{
					DataColumnPropertyDescriptor dataColumnPropertyDescriptor = new DataColumnPropertyDescriptor(this.index.IndexFields[i].Column);
					if (this.index.IndexFields[i].IsDescending)
					{
						array[i] = new ListSortDescription(dataColumnPropertyDescriptor, ListSortDirection.Descending);
					}
					else
					{
						array[i] = new ListSortDescription(dataColumnPropertyDescriptor, ListSortDirection.Ascending);
					}
				}
			}
			return new ListSortDescriptionCollection(array);
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x0020D1E8 File Offset: 0x0020C5E8
		bool IBindingListView.SupportsAdvancedSorting
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000B6F RID: 2927 RVA: 0x0020D1F8 File Offset: 0x0020C5F8
		bool IBindingListView.SupportsFiltering
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x0020D208 File Offset: 0x0020C608
		string ITypedList.GetListName(PropertyDescriptor[] listAccessors)
		{
			if (this.table != null)
			{
				if (listAccessors == null || listAccessors.Length == 0)
				{
					return this.table.TableName;
				}
				DataSet dataSet = this.table.DataSet;
				if (dataSet != null)
				{
					DataTable dataTable = dataSet.FindTable(this.table, listAccessors, 0);
					if (dataTable != null)
					{
						return dataTable.TableName;
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x0020D268 File Offset: 0x0020C668
		PropertyDescriptorCollection ITypedList.GetItemProperties(PropertyDescriptor[] listAccessors)
		{
			if (this.table != null)
			{
				if (listAccessors == null || listAccessors.Length == 0)
				{
					return this.table.GetPropertyDescriptorCollection(null);
				}
				DataSet dataSet = this.table.DataSet;
				if (dataSet == null)
				{
					return new PropertyDescriptorCollection(null);
				}
				DataTable dataTable = dataSet.FindTable(this.table, listAccessors, 0);
				if (dataTable != null)
				{
					return dataTable.GetPropertyDescriptorCollection(null);
				}
			}
			return new PropertyDescriptorCollection(null);
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x0020D2C8 File Offset: 0x0020C6C8
		internal virtual IFilter GetFilter()
		{
			return this.rowFilter;
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x0020D2E8 File Offset: 0x0020C6E8
		private int GetRecord(int recordIndex)
		{
			if (this.Count <= recordIndex)
			{
				throw ExceptionBuilder.RowOutOfRange(recordIndex);
			}
			if (recordIndex == this.index.RecordCount)
			{
				return this.addNewRow.GetDefaultRecord();
			}
			return this.index.GetRecord(recordIndex);
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x0020D338 File Offset: 0x0020C738
		internal DataRow GetRow(int index)
		{
			int count = this.Count;
			if (count <= index)
			{
				throw ExceptionBuilder.GetElementIndex(index);
			}
			if (index == count - 1 && this.addNewRow != null)
			{
				return this.addNewRow;
			}
			return this.table.recordManager[this.GetRecord(index)];
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x0020D388 File Offset: 0x0020C788
		private DataRowView GetRowView(int record)
		{
			return this.GetRowView(this.table.recordManager[record]);
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x0020D3B8 File Offset: 0x0020C7B8
		private DataRowView GetRowView(DataRow dr)
		{
			return this.rowViewCache[dr];
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x0020D3D8 File Offset: 0x0020C7D8
		protected virtual void IndexListChanged(object sender, ListChangedEventArgs e)
		{
			if (e.ListChangedType != ListChangedType.Reset)
			{
				this.OnListChanged(e);
			}
			if (this.addNewRow != null && this.index.RecordCount == 0)
			{
				this.FinishAddNew(false);
			}
			if (e.ListChangedType == ListChangedType.Reset)
			{
				this.OnListChanged(e);
			}
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x0020D428 File Offset: 0x0020C828
		internal void IndexListChangedInternal(ListChangedEventArgs e)
		{
			this.rowViewBuffer.Clear();
			if (ListChangedType.ItemAdded == e.ListChangedType && this.addNewMoved != null && this.addNewMoved.NewIndex != this.addNewMoved.OldIndex)
			{
				ListChangedEventArgs e2 = this.addNewMoved;
				this.addNewMoved = null;
				this.IndexListChanged(this, e2);
			}
			this.IndexListChanged(this, e);
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x0020D488 File Offset: 0x0020C888
		internal void MaintainDataView(ListChangedType changedType, DataRow row, bool trackAddRemove)
		{
			DataRowView dataRowView = null;
			switch (changedType)
			{
			case ListChangedType.Reset:
				this.ResetRowViewCache();
				break;
			case ListChangedType.ItemAdded:
				if (trackAddRemove && this.rowViewBuffer.TryGetValue(row, out dataRowView))
				{
					this.rowViewBuffer.Remove(row);
				}
				if (row == this.addNewRow)
				{
					int num = this.IndexOfDataRowView(this.rowViewCache[this.addNewRow]);
					this.addNewRow = null;
					this.addNewMoved = new ListChangedEventArgs(ListChangedType.ItemMoved, num, this.Count - 1);
					return;
				}
				if (!this.rowViewCache.ContainsKey(row))
				{
					this.rowViewCache.Add(row, dataRowView ?? new DataRowView(this, row));
					return;
				}
				break;
			case ListChangedType.ItemDeleted:
				if (trackAddRemove)
				{
					this.rowViewCache.TryGetValue(row, out dataRowView);
					if (dataRowView != null)
					{
						this.rowViewBuffer.Add(row, dataRowView);
					}
				}
				if (!this.rowViewCache.Remove(row))
				{
					return;
				}
				break;
			case ListChangedType.ItemMoved:
			case ListChangedType.ItemChanged:
			case ListChangedType.PropertyDescriptorAdded:
			case ListChangedType.PropertyDescriptorDeleted:
			case ListChangedType.PropertyDescriptorChanged:
				break;
			default:
				return;
			}
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x0020D588 File Offset: 0x0020C988
		protected virtual void OnListChanged(ListChangedEventArgs e)
		{
			Bid.Trace("<ds.DataView.OnListChanged|INFO> %d#, ListChangedType=%d{ListChangedType}\n", this.ObjectID, (int)e.ListChangedType);
			try
			{
				DataColumn dataColumn = null;
				string text = null;
				switch (e.ListChangedType)
				{
				case ListChangedType.ItemMoved:
				case ListChangedType.ItemChanged:
					if (0 <= e.NewIndex)
					{
						DataRow row = this.GetRow(e.NewIndex);
						if (row.HasPropertyChanged)
						{
							dataColumn = row.LastChangedColumn;
							text = ((dataColumn != null) ? dataColumn.ColumnName : string.Empty);
						}
						row.ResetLastChangedColumn();
					}
					break;
				}
				if (this.onListChanged != null)
				{
					if (dataColumn != null && e.NewIndex == e.OldIndex)
					{
						ListChangedEventArgs e2 = new ListChangedEventArgs(e.ListChangedType, e.NewIndex, new DataColumnPropertyDescriptor(dataColumn));
						this.onListChanged(this, e2);
					}
					else
					{
						this.onListChanged(this, e);
					}
				}
				if (text != null)
				{
					this[e.NewIndex].RaisePropertyChangedEvent(text);
				}
			}
			catch (Exception ex)
			{
				if (!ADP.IsCatchableExceptionType(ex))
				{
					throw;
				}
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
			}
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x0020D6B8 File Offset: 0x0020CAB8
		private void OnInitialized()
		{
			if (this.onInitialized != null)
			{
				this.onInitialized(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x0020D6E8 File Offset: 0x0020CAE8
		protected void Open()
		{
			this.shouldOpen = true;
			this.UpdateIndex();
			this.dvListener.RegisterMetaDataEvents(this.table);
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x0020D718 File Offset: 0x0020CB18
		protected void Reset()
		{
			if (this.IsOpen)
			{
				this.index.Reset();
			}
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x0020D738 File Offset: 0x0020CB38
		internal void ResetRowViewCache()
		{
			Dictionary<DataRow, DataRowView> dictionary = new Dictionary<DataRow, DataRowView>(this.CountFromIndex, DataView.DataRowReferenceComparer.Default);
			if (this.index != null)
			{
				RBTree<int>.RBTreeEnumerator enumerator = this.index.GetEnumerator(0);
				while (enumerator.MoveNext())
				{
					int num = enumerator.Current;
					DataRow dataRow = this.table.recordManager[num];
					DataRowView dataRowView;
					if (!this.rowViewCache.TryGetValue(dataRow, out dataRowView))
					{
						dataRowView = new DataRowView(this, dataRow);
					}
					dictionary.Add(dataRow, dataRowView);
				}
			}
			if (this.addNewRow != null)
			{
				DataRowView dataRowView;
				this.rowViewCache.TryGetValue(this.addNewRow, out dataRowView);
				dictionary.Add(this.addNewRow, dataRowView);
			}
			this.rowViewCache = dictionary;
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x0020D7E8 File Offset: 0x0020CBE8
		internal void SetDataViewManager(DataViewManager dataViewManager)
		{
			if (this.table == null)
			{
				throw ExceptionBuilder.CanNotUse();
			}
			if (this.dataViewManager != dataViewManager)
			{
				if (dataViewManager != null)
				{
					dataViewManager.nViews--;
				}
				this.dataViewManager = dataViewManager;
				if (dataViewManager != null)
				{
					dataViewManager.nViews++;
					DataViewSetting dataViewSetting = dataViewManager.DataViewSettings[this.table];
					try
					{
						this.applyDefaultSort = dataViewSetting.ApplyDefaultSort;
						DataExpression dataExpression = new DataExpression(this.table, dataViewSetting.RowFilter);
						this.SetIndex(dataViewSetting.Sort, dataViewSetting.RowStateFilter, dataExpression);
					}
					catch (Exception ex)
					{
						if (!ADP.IsCatchableExceptionType(ex))
						{
							throw;
						}
						ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
					}
					this.locked = true;
					return;
				}
				this.SetIndex("", DataViewRowState.CurrentRows, null);
			}
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x0020D8C8 File Offset: 0x0020CCC8
		internal virtual void SetIndex(string newSort, DataViewRowState newRowStates, IFilter newRowFilter)
		{
			this.SetIndex2(newSort, newRowStates, newRowFilter, true);
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x0020D8E8 File Offset: 0x0020CCE8
		internal void SetIndex2(string newSort, DataViewRowState newRowStates, IFilter newRowFilter, bool fireEvent)
		{
			Bid.Trace("<ds.DataView.SetIndex|INFO> %d#, newSort='%ls', newRowStates=%d{ds.DataViewRowState}\n", this.ObjectID, newSort, (int)newRowStates);
			this.sort = newSort;
			this.recordStates = newRowStates;
			this.rowFilter = newRowFilter;
			if (this.fEndInitInProgress)
			{
				return;
			}
			if (fireEvent)
			{
				this.UpdateIndex(true);
			}
			else
			{
				this.UpdateIndex(true, false);
			}
			if (this.findIndexes != null)
			{
				Dictionary<string, Index> dictionary = this.findIndexes;
				this.findIndexes = null;
				foreach (KeyValuePair<string, Index> keyValuePair in dictionary)
				{
					keyValuePair.Value.RemoveRef();
				}
			}
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x0020D9A8 File Offset: 0x0020CDA8
		protected void UpdateIndex()
		{
			this.UpdateIndex(false);
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x0020D9C8 File Offset: 0x0020CDC8
		protected virtual void UpdateIndex(bool force)
		{
			this.UpdateIndex(force, true);
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x0020D9E8 File Offset: 0x0020CDE8
		internal void UpdateIndex(bool force, bool fireEvent)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataView.UpdateIndex|INFO> %d#, force=%d{bool}\n", this.ObjectID, force);
			try
			{
				if (this.open != this.shouldOpen || force)
				{
					this.open = this.shouldOpen;
					Index index = null;
					if (this.open && this.table != null)
					{
						if (this.SortComparison != null)
						{
							index = new Index(this.table, this.SortComparison, this.recordStates, this.GetFilter());
							index.AddRef();
						}
						else
						{
							index = this.table.GetIndex(this.Sort, this.recordStates, this.GetFilter());
						}
					}
					if (this.index != index)
					{
						if (this.index == null)
						{
							DataTable dataTable = index.Table;
						}
						else
						{
							DataTable dataTable2 = this.index.Table;
						}
						if (this.index != null)
						{
							this.dvListener.UnregisterListChangedEvent();
						}
						this.index = index;
						if (this.index != null)
						{
							this.dvListener.RegisterListChangedEvent(this.index);
						}
						this.ResetRowViewCache();
						if (fireEvent)
						{
							this.OnListChanged(DataView.ResetEventArgs);
						}
					}
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x0020DB28 File Offset: 0x0020CF28
		internal void ChildRelationCollectionChanged(object sender, CollectionChangeEventArgs e)
		{
			DataRelationPropertyDescriptor dataRelationPropertyDescriptor = null;
			this.OnListChanged((e.Action == CollectionChangeAction.Add) ? new ListChangedEventArgs(ListChangedType.PropertyDescriptorAdded, new DataRelationPropertyDescriptor((DataRelation)e.Element)) : ((e.Action == CollectionChangeAction.Refresh) ? new ListChangedEventArgs(ListChangedType.PropertyDescriptorChanged, dataRelationPropertyDescriptor) : ((e.Action == CollectionChangeAction.Remove) ? new ListChangedEventArgs(ListChangedType.PropertyDescriptorDeleted, new DataRelationPropertyDescriptor((DataRelation)e.Element)) : null)));
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x0020DB98 File Offset: 0x0020CF98
		internal void ParentRelationCollectionChanged(object sender, CollectionChangeEventArgs e)
		{
			DataRelationPropertyDescriptor dataRelationPropertyDescriptor = null;
			this.OnListChanged((e.Action == CollectionChangeAction.Add) ? new ListChangedEventArgs(ListChangedType.PropertyDescriptorAdded, new DataRelationPropertyDescriptor((DataRelation)e.Element)) : ((e.Action == CollectionChangeAction.Refresh) ? new ListChangedEventArgs(ListChangedType.PropertyDescriptorChanged, dataRelationPropertyDescriptor) : ((e.Action == CollectionChangeAction.Remove) ? new ListChangedEventArgs(ListChangedType.PropertyDescriptorDeleted, new DataRelationPropertyDescriptor((DataRelation)e.Element)) : null)));
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x0020DC08 File Offset: 0x0020D008
		protected virtual void ColumnCollectionChanged(object sender, CollectionChangeEventArgs e)
		{
			DataColumnPropertyDescriptor dataColumnPropertyDescriptor = null;
			this.OnListChanged((e.Action == CollectionChangeAction.Add) ? new ListChangedEventArgs(ListChangedType.PropertyDescriptorAdded, new DataColumnPropertyDescriptor((DataColumn)e.Element)) : ((e.Action == CollectionChangeAction.Refresh) ? new ListChangedEventArgs(ListChangedType.PropertyDescriptorChanged, dataColumnPropertyDescriptor) : ((e.Action == CollectionChangeAction.Remove) ? new ListChangedEventArgs(ListChangedType.PropertyDescriptorDeleted, new DataColumnPropertyDescriptor((DataColumn)e.Element)) : null)));
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x0020DC78 File Offset: 0x0020D078
		internal void ColumnCollectionChangedInternal(object sender, CollectionChangeEventArgs e)
		{
			this.ColumnCollectionChanged(sender, e);
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x0020DC98 File Offset: 0x0020D098
		public DataTable ToTable()
		{
			return this.ToTable(null, false, new string[0]);
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x0020DCB8 File Offset: 0x0020D0B8
		public DataTable ToTable(string tableName)
		{
			return this.ToTable(tableName, false, new string[0]);
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x0020DCD8 File Offset: 0x0020D0D8
		public DataTable ToTable(bool distinct, params string[] columnNames)
		{
			return this.ToTable(null, distinct, columnNames);
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x0020DCF8 File Offset: 0x0020D0F8
		public DataTable ToTable(string tableName, bool distinct, params string[] columnNames)
		{
			Bid.Trace("<ds.DataView.ToTable|API> %d#, TableName='%ls', distinct=%d{bool}\n", this.ObjectID, tableName, distinct);
			if (columnNames == null)
			{
				throw ExceptionBuilder.ArgumentNull("columnNames");
			}
			DataTable dataTable = new DataTable();
			dataTable.Locale = this.table.Locale;
			dataTable.CaseSensitive = this.table.CaseSensitive;
			dataTable.TableName = ((tableName != null) ? tableName : this.table.TableName);
			dataTable.Namespace = this.table.Namespace;
			dataTable.Prefix = this.table.Prefix;
			if (columnNames.Length == 0)
			{
				columnNames = new string[this.Table.Columns.Count];
				for (int i = 0; i < columnNames.Length; i++)
				{
					columnNames[i] = this.Table.Columns[i].ColumnName;
				}
			}
			int[] array = new int[columnNames.Length];
			List<object[]> list = new List<object[]>();
			for (int j = 0; j < columnNames.Length; j++)
			{
				DataColumn dataColumn = this.Table.Columns[columnNames[j]];
				if (dataColumn == null)
				{
					throw ExceptionBuilder.ColumnNotInTheUnderlyingTable(columnNames[j], this.Table.TableName);
				}
				dataTable.Columns.Add(dataColumn.Clone());
				array[j] = this.Table.Columns.IndexOf(dataColumn);
			}
			foreach (object obj in this)
			{
				DataRowView dataRowView = (DataRowView)obj;
				object[] array2 = new object[columnNames.Length];
				for (int k = 0; k < array.Length; k++)
				{
					array2[k] = dataRowView[array[k]];
				}
				if (!distinct || !this.RowExist(list, array2))
				{
					dataTable.Rows.Add(array2);
					list.Add(array2);
				}
			}
			return dataTable;
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x0020DEE8 File Offset: 0x0020D2E8
		private bool RowExist(List<object[]> arraylist, object[] objectArray)
		{
			for (int i = 0; i < arraylist.Count; i++)
			{
				object[] array = arraylist[i];
				bool flag = true;
				for (int j = 0; j < objectArray.Length; j++)
				{
					flag &= array[j].Equals(objectArray[j]);
				}
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x0020DF38 File Offset: 0x0020D338
		public virtual bool Equals(DataView view)
		{
			return view != null && this.Table == view.Table && this.Count == view.Count && string.Compare(this.RowFilter, view.RowFilter, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(this.Sort, view.Sort, StringComparison.OrdinalIgnoreCase) == 0 && object.ReferenceEquals(this.SortComparison, view.SortComparison) && object.ReferenceEquals(this.RowPredicate, view.RowPredicate) && this.RowStateFilter == view.RowStateFilter && this.DataViewManager == view.DataViewManager && this.AllowDelete == view.AllowDelete && this.AllowNew == view.AllowNew && this.AllowEdit == view.AllowEdit;
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x0020E008 File Offset: 0x0020D408
		internal int ObjectID
		{
			get
			{
				return this._objectID;
			}
		}

		// Token: 0x0400083A RID: 2106
		private DataViewManager dataViewManager;

		// Token: 0x0400083B RID: 2107
		private DataTable table;

		// Token: 0x0400083C RID: 2108
		private bool locked;

		// Token: 0x0400083D RID: 2109
		private Index index;

		// Token: 0x0400083E RID: 2110
		private Dictionary<string, Index> findIndexes;

		// Token: 0x0400083F RID: 2111
		private string sort = "";

		// Token: 0x04000840 RID: 2112
		private Comparison<DataRow> _comparison;

		// Token: 0x04000841 RID: 2113
		private IFilter rowFilter;

		// Token: 0x04000842 RID: 2114
		private DataViewRowState recordStates = DataViewRowState.CurrentRows;

		// Token: 0x04000843 RID: 2115
		private bool shouldOpen = true;

		// Token: 0x04000844 RID: 2116
		private bool open;

		// Token: 0x04000845 RID: 2117
		private bool allowNew = true;

		// Token: 0x04000846 RID: 2118
		private bool allowEdit = true;

		// Token: 0x04000847 RID: 2119
		private bool allowDelete = true;

		// Token: 0x04000848 RID: 2120
		private bool applyDefaultSort;

		// Token: 0x04000849 RID: 2121
		internal DataRow addNewRow;

		// Token: 0x0400084A RID: 2122
		private ListChangedEventArgs addNewMoved;

		// Token: 0x0400084B RID: 2123
		private ListChangedEventHandler onListChanged;

		// Token: 0x0400084C RID: 2124
		private EventHandler onInitialized;

		// Token: 0x0400084D RID: 2125
		internal static ListChangedEventArgs ResetEventArgs = new ListChangedEventArgs(ListChangedType.Reset, -1);

		// Token: 0x0400084E RID: 2126
		private DataTable delayedTable;

		// Token: 0x0400084F RID: 2127
		private string delayedRowFilter;

		// Token: 0x04000850 RID: 2128
		private string delayedSort;

		// Token: 0x04000851 RID: 2129
		private DataViewRowState delayedRecordStates = (DataViewRowState)(-1);

		// Token: 0x04000852 RID: 2130
		private bool fInitInProgress;

		// Token: 0x04000853 RID: 2131
		private bool fEndInitInProgress;

		// Token: 0x04000854 RID: 2132
		private Dictionary<DataRow, DataRowView> rowViewCache = new Dictionary<DataRow, DataRowView>(DataView.DataRowReferenceComparer.Default);

		// Token: 0x04000855 RID: 2133
		private readonly Dictionary<DataRow, DataRowView> rowViewBuffer = new Dictionary<DataRow, DataRowView>(DataView.DataRowReferenceComparer.Default);

		// Token: 0x04000856 RID: 2134
		private DataViewListener dvListener;

		// Token: 0x04000857 RID: 2135
		private static int _objectTypeCount;

		// Token: 0x04000858 RID: 2136
		private readonly int _objectID = Interlocked.Increment(ref DataView._objectTypeCount);

		// Token: 0x020000A7 RID: 167
		private sealed class DataRowReferenceComparer : IEqualityComparer<DataRow>
		{
			// Token: 0x06000B91 RID: 2961 RVA: 0x0020E048 File Offset: 0x0020D448
			private DataRowReferenceComparer()
			{
			}

			// Token: 0x06000B92 RID: 2962 RVA: 0x0020E068 File Offset: 0x0020D468
			public bool Equals(DataRow x, DataRow y)
			{
				return x == y;
			}

			// Token: 0x06000B93 RID: 2963 RVA: 0x0020E088 File Offset: 0x0020D488
			public int GetHashCode(DataRow obj)
			{
				return obj.ObjectID;
			}

			// Token: 0x04000859 RID: 2137
			internal static readonly DataView.DataRowReferenceComparer Default = new DataView.DataRowReferenceComparer();
		}

		// Token: 0x020000A9 RID: 169
		private sealed class RowPredicateFilter : IFilter
		{
			// Token: 0x06000B96 RID: 2966 RVA: 0x0020E0C8 File Offset: 0x0020D4C8
			internal RowPredicateFilter(Predicate<DataRow> predicate)
			{
				this.PredicateFilter = predicate;
			}

			// Token: 0x06000B97 RID: 2967 RVA: 0x0020E0E8 File Offset: 0x0020D4E8
			bool IFilter.Invoke(DataRow row, DataRowVersion version)
			{
				return this.PredicateFilter(row);
			}

			// Token: 0x0400085A RID: 2138
			internal readonly Predicate<DataRow> PredicateFilter;
		}
	}
}
