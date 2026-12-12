using System;
using System.Collections;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;

namespace System.Data
{
	// Token: 0x0200006B RID: 107
	[DefaultEvent("CollectionChanged")]
	[Editor("Microsoft.VSDesigner.Data.Design.ColumnsCollectionEditor, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public sealed class DataColumnCollection : InternalDataCollectionBase
	{
		// Token: 0x0600053B RID: 1339 RVA: 0x001EBB38 File Offset: 0x001EAF38
		internal DataColumnCollection(DataTable table)
		{
			this.table = table;
			this.columnFromName = new Hashtable();
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x001EBB88 File Offset: 0x001EAF88
		protected override ArrayList List
		{
			get
			{
				return this._list;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x001EBBA8 File Offset: 0x001EAFA8
		internal DataColumn[] ColumnsImplementingIChangeTracking
		{
			get
			{
				return this.columnsImplementingIChangeTracking;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x001EBBC8 File Offset: 0x001EAFC8
		internal int ColumnsImplementingIChangeTrackingCount
		{
			get
			{
				return this.nColumnsImplementingIChangeTracking;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x001EBBE8 File Offset: 0x001EAFE8
		internal int ColumnsImplementingIRevertibleChangeTrackingCount
		{
			get
			{
				return this.nColumnsImplementingIRevertibleChangeTracking;
			}
		}

		// Token: 0x170000B7 RID: 183
		public DataColumn this[int index]
		{
			get
			{
				DataColumn dataColumn;
				try
				{
					dataColumn = (DataColumn)this._list[index];
				}
				catch (ArgumentOutOfRangeException)
				{
					throw ExceptionBuilder.ColumnOutOfRange(index);
				}
				return dataColumn;
			}
		}

		// Token: 0x170000B8 RID: 184
		public DataColumn this[string name]
		{
			get
			{
				if (name == null)
				{
					throw ExceptionBuilder.ArgumentNull("name");
				}
				DataColumn dataColumn = this.columnFromName[name] as DataColumn;
				if (dataColumn == null)
				{
					int num = this.IndexOfCaseInsensitive(name);
					if (0 <= num)
					{
						dataColumn = (DataColumn)this._list[num];
					}
					else if (-2 == num)
					{
						throw ExceptionBuilder.CaseInsensitiveNameConflict(name);
					}
				}
				return dataColumn;
			}
		}

		// Token: 0x170000B9 RID: 185
		internal DataColumn this[string name, string ns]
		{
			get
			{
				DataColumn dataColumn = this.columnFromName[name] as DataColumn;
				if (dataColumn != null && dataColumn.Namespace == ns)
				{
					return dataColumn;
				}
				return null;
			}
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x001EBCF8 File Offset: 0x001EB0F8
		public void Add(DataColumn column)
		{
			this.AddAt(-1, column);
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x001EBD18 File Offset: 0x001EB118
		internal void AddAt(int index, DataColumn column)
		{
			if (column != null && column.ColumnMapping == MappingType.SimpleContent)
			{
				if (this.table.XmlText != null && this.table.XmlText != column)
				{
					throw ExceptionBuilder.CannotAddColumn3();
				}
				if (this.table.ElementColumnCount > 0)
				{
					throw ExceptionBuilder.CannotAddColumn4(column.ColumnName);
				}
				this.OnCollectionChanging(new CollectionChangeEventArgs(CollectionChangeAction.Add, column));
				this.BaseAdd(column);
				if (index != -1)
				{
					this.ArrayAdd(index, column);
				}
				else
				{
					this.ArrayAdd(column);
				}
				this.table.XmlText = column;
			}
			else
			{
				this.OnCollectionChanging(new CollectionChangeEventArgs(CollectionChangeAction.Add, column));
				this.BaseAdd(column);
				if (index != -1)
				{
					this.ArrayAdd(index, column);
				}
				else
				{
					this.ArrayAdd(column);
				}
				if (column.ColumnMapping == MappingType.Element)
				{
					this.table.ElementColumnCount++;
				}
			}
			if (!this.table.fInitInProgress && column != null && column.Computed)
			{
				column.Expression = column.Expression;
			}
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, column));
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x001EBE28 File Offset: 0x001EB228
		public void AddRange(DataColumn[] columns)
		{
			if (this.table.fInitInProgress)
			{
				this.delayedAddRangeColumns = columns;
				return;
			}
			if (columns != null)
			{
				foreach (DataColumn dataColumn in columns)
				{
					if (dataColumn != null)
					{
						this.Add(dataColumn);
					}
				}
			}
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x001EBE78 File Offset: 0x001EB278
		public DataColumn Add(string columnName, Type type, string expression)
		{
			DataColumn dataColumn = new DataColumn(columnName, type, expression);
			this.Add(dataColumn);
			return dataColumn;
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x001EBE98 File Offset: 0x001EB298
		public DataColumn Add(string columnName, Type type)
		{
			DataColumn dataColumn = new DataColumn(columnName, type);
			this.Add(dataColumn);
			return dataColumn;
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x001EBEB8 File Offset: 0x001EB2B8
		public DataColumn Add(string columnName)
		{
			DataColumn dataColumn = new DataColumn(columnName);
			this.Add(dataColumn);
			return dataColumn;
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x001EBED8 File Offset: 0x001EB2D8
		public DataColumn Add()
		{
			DataColumn dataColumn = new DataColumn();
			this.Add(dataColumn);
			return dataColumn;
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600054A RID: 1354 RVA: 0x001EBEF8 File Offset: 0x001EB2F8
		// (remove) Token: 0x0600054B RID: 1355 RVA: 0x001EBF28 File Offset: 0x001EB328
		[ResDescription("collectionChangedEventDescr")]
		public event CollectionChangeEventHandler CollectionChanged
		{
			add
			{
				this.onCollectionChangedDelegate = (CollectionChangeEventHandler)Delegate.Combine(this.onCollectionChangedDelegate, value);
			}
			remove
			{
				this.onCollectionChangedDelegate = (CollectionChangeEventHandler)Delegate.Remove(this.onCollectionChangedDelegate, value);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600054C RID: 1356 RVA: 0x001EBF58 File Offset: 0x001EB358
		// (remove) Token: 0x0600054D RID: 1357 RVA: 0x001EBF88 File Offset: 0x001EB388
		internal event CollectionChangeEventHandler CollectionChanging
		{
			add
			{
				this.onCollectionChangingDelegate = (CollectionChangeEventHandler)Delegate.Combine(this.onCollectionChangingDelegate, value);
			}
			remove
			{
				this.onCollectionChangingDelegate = (CollectionChangeEventHandler)Delegate.Remove(this.onCollectionChangingDelegate, value);
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600054E RID: 1358 RVA: 0x001EBFB8 File Offset: 0x001EB3B8
		// (remove) Token: 0x0600054F RID: 1359 RVA: 0x001EBFE8 File Offset: 0x001EB3E8
		internal event CollectionChangeEventHandler ColumnPropertyChanged
		{
			add
			{
				this.onColumnPropertyChangedDelegate = (CollectionChangeEventHandler)Delegate.Combine(this.onColumnPropertyChangedDelegate, value);
			}
			remove
			{
				this.onColumnPropertyChangedDelegate = (CollectionChangeEventHandler)Delegate.Remove(this.onColumnPropertyChangedDelegate, value);
			}
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x001EC018 File Offset: 0x001EB418
		private void ArrayAdd(DataColumn column)
		{
			this._list.Add(column);
			column.SetOrdinalInternal(this._list.Count - 1);
			this.CheckIChangeTracking(column);
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x001EC058 File Offset: 0x001EB458
		private void ArrayAdd(int index, DataColumn column)
		{
			this._list.Insert(index, column);
			this.CheckIChangeTracking(column);
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x001EC088 File Offset: 0x001EB488
		private void ArrayRemove(DataColumn column)
		{
			column.SetOrdinalInternal(-1);
			this._list.Remove(column);
			int count = this._list.Count;
			for (int i = 0; i < count; i++)
			{
				((DataColumn)this._list[i]).SetOrdinalInternal(i);
			}
			if (column.ImplementsIChangeTracking)
			{
				this.RemoveColumnsImplementingIChangeTrackingList(column);
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x001EC0E8 File Offset: 0x001EB4E8
		internal string AssignName()
		{
			string text = this.MakeName(this.defaultNameIndex++);
			while (this.columnFromName[text] != null)
			{
				text = this.MakeName(this.defaultNameIndex++);
			}
			return text;
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x001EC138 File Offset: 0x001EB538
		private void BaseAdd(DataColumn column)
		{
			if (column == null)
			{
				throw ExceptionBuilder.ArgumentNull("column");
			}
			if (column.table == this.table)
			{
				throw ExceptionBuilder.CannotAddColumn1(column.ColumnName);
			}
			if (column.table != null)
			{
				throw ExceptionBuilder.CannotAddColumn2(column.ColumnName);
			}
			if (column.ColumnName.Length == 0)
			{
				column.ColumnName = this.AssignName();
			}
			this.RegisterColumnName(column.ColumnName, column, null);
			try
			{
				column.SetTable(this.table);
				if (!this.table.fInitInProgress && column.Computed && column.DataExpression.DependsOn(column))
				{
					throw ExceptionBuilder.ExpressionCircular();
				}
				if (0 < this.table.RecordCapacity)
				{
					column.SetCapacity(this.table.RecordCapacity);
				}
				for (int i = 0; i < this.table.RecordCapacity; i++)
				{
					column.InitializeRecord(i);
				}
				if (this.table.DataSet != null)
				{
					column.OnSetDataSet();
				}
			}
			catch (Exception ex)
			{
				if (ADP.IsCatchableOrSecurityExceptionType(ex))
				{
					this.UnregisterName(column.ColumnName);
				}
				throw;
			}
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x001EC268 File Offset: 0x001EB668
		private void BaseGroupSwitch(DataColumn[] oldArray, int oldLength, DataColumn[] newArray, int newLength)
		{
			int num = 0;
			for (int i = 0; i < oldLength; i++)
			{
				bool flag = false;
				for (int j = num; j < newLength; j++)
				{
					if (oldArray[i] == newArray[j])
					{
						if (num == j)
						{
							num++;
						}
						flag = true;
						break;
					}
				}
				if (!flag && oldArray[i].Table == this.table)
				{
					this.BaseRemove(oldArray[i]);
					this._list.Remove(oldArray[i]);
					oldArray[i].SetOrdinalInternal(-1);
				}
			}
			for (int k = 0; k < newLength; k++)
			{
				if (newArray[k].Table != this.table)
				{
					this.BaseAdd(newArray[k]);
					this._list.Add(newArray[k]);
				}
				newArray[k].SetOrdinalInternal(k);
			}
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x001EC328 File Offset: 0x001EB728
		private void BaseRemove(DataColumn column)
		{
			if (this.CanRemove(column, true))
			{
				if (column.errors > 0)
				{
					for (int i = 0; i < this.table.Rows.Count; i++)
					{
						this.table.Rows[i].ClearError(column);
					}
				}
				this.UnregisterName(column.ColumnName);
				column.SetTable(null);
			}
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x001EC398 File Offset: 0x001EB798
		public bool CanRemove(DataColumn column)
		{
			return this.CanRemove(column, false);
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x001EC3B8 File Offset: 0x001EB7B8
		internal bool CanRemove(DataColumn column, bool fThrowException)
		{
			if (column == null)
			{
				if (!fThrowException)
				{
					return false;
				}
				throw ExceptionBuilder.ArgumentNull("column");
			}
			else if (column.table != this.table)
			{
				if (!fThrowException)
				{
					return false;
				}
				throw ExceptionBuilder.CannotRemoveColumn();
			}
			else
			{
				this.table.OnRemoveColumnInternal(column);
				if (this.table.primaryKey == null || !this.table.primaryKey.Key.ContainsColumn(column))
				{
					int i = 0;
					while (i < this.table.ParentRelations.Count)
					{
						if (this.table.ParentRelations[i].ChildKey.ContainsColumn(column))
						{
							if (!fThrowException)
							{
								return false;
							}
							throw ExceptionBuilder.CannotRemoveChildKey(this.table.ParentRelations[i].RelationName);
						}
						else
						{
							i++;
						}
					}
					int j = 0;
					while (j < this.table.ChildRelations.Count)
					{
						if (this.table.ChildRelations[j].ParentKey.ContainsColumn(column))
						{
							if (!fThrowException)
							{
								return false;
							}
							throw ExceptionBuilder.CannotRemoveChildKey(this.table.ChildRelations[j].RelationName);
						}
						else
						{
							j++;
						}
					}
					int k = 0;
					while (k < this.table.Constraints.Count)
					{
						if (this.table.Constraints[k].ContainsColumn(column))
						{
							if (!fThrowException)
							{
								return false;
							}
							throw ExceptionBuilder.CannotRemoveConstraint(this.table.Constraints[k].ConstraintName, this.table.Constraints[k].Table.TableName);
						}
						else
						{
							k++;
						}
					}
					if (this.table.DataSet != null)
					{
						ParentForeignKeyConstraintEnumerator parentForeignKeyConstraintEnumerator = new ParentForeignKeyConstraintEnumerator(this.table.DataSet, this.table);
						while (parentForeignKeyConstraintEnumerator.GetNext())
						{
							Constraint constraint = parentForeignKeyConstraintEnumerator.GetConstraint();
							if (((ForeignKeyConstraint)constraint).ParentKey.ContainsColumn(column))
							{
								if (!fThrowException)
								{
									return false;
								}
								throw ExceptionBuilder.CannotRemoveConstraint(constraint.ConstraintName, constraint.Table.TableName);
							}
						}
					}
					if (column.dependentColumns != null)
					{
						for (int l = 0; l < column.dependentColumns.Count; l++)
						{
							DataColumn dataColumn = column.dependentColumns[l];
							if ((!this.fInClear || (dataColumn.Table != this.table && dataColumn.Table != null)) && dataColumn.Table != null)
							{
								DataExpression dataExpression = dataColumn.DataExpression;
								if (dataExpression != null && dataExpression.DependsOn(column))
								{
									if (!fThrowException)
									{
										return false;
									}
									throw ExceptionBuilder.CannotRemoveExpression(dataColumn.ColumnName, dataColumn.Expression);
								}
							}
						}
					}
					foreach (Index index in this.table.LiveIndexes)
					{
					}
					return true;
				}
				if (!fThrowException)
				{
					return false;
				}
				throw ExceptionBuilder.CannotRemovePrimaryKey();
			}
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x001EC6A8 File Offset: 0x001EBAA8
		private void CheckIChangeTracking(DataColumn column)
		{
			if (column.ImplementsIRevertibleChangeTracking)
			{
				this.nColumnsImplementingIRevertibleChangeTracking++;
				this.nColumnsImplementingIChangeTracking++;
				this.AddColumnsImplementingIChangeTrackingList(column);
				return;
			}
			if (column.ImplementsIChangeTracking)
			{
				this.nColumnsImplementingIChangeTracking++;
				this.AddColumnsImplementingIChangeTrackingList(column);
			}
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x001EC708 File Offset: 0x001EBB08
		public void Clear()
		{
			int count = this._list.Count;
			DataColumn[] array = new DataColumn[this._list.Count];
			this._list.CopyTo(array, 0);
			this.OnCollectionChanging(InternalDataCollectionBase.RefreshEventArgs);
			if (this.table.fInitInProgress && this.delayedAddRangeColumns != null)
			{
				this.delayedAddRangeColumns = null;
			}
			try
			{
				this.fInClear = true;
				this.BaseGroupSwitch(array, count, null, 0);
				this.fInClear = false;
			}
			catch (Exception ex)
			{
				if (ADP.IsCatchableOrSecurityExceptionType(ex))
				{
					this.fInClear = false;
					this.BaseGroupSwitch(null, 0, array, count);
					this._list.Clear();
					for (int i = 0; i < count; i++)
					{
						this._list.Add(array[i]);
					}
				}
				throw;
			}
			this._list.Clear();
			this.table.ElementColumnCount = 0;
			this.OnCollectionChanged(InternalDataCollectionBase.RefreshEventArgs);
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x001EC808 File Offset: 0x001EBC08
		public bool Contains(string name)
		{
			DataColumn dataColumn = this.columnFromName[name] as DataColumn;
			return dataColumn != null || this.IndexOfCaseInsensitive(name) >= 0;
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x001EC848 File Offset: 0x001EBC48
		internal bool Contains(string name, bool caseSensitive)
		{
			DataColumn dataColumn = this.columnFromName[name] as DataColumn;
			return dataColumn != null || (!caseSensitive && this.IndexOfCaseInsensitive(name) >= 0);
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x001EC888 File Offset: 0x001EBC88
		public void CopyTo(DataColumn[] array, int index)
		{
			if (array == null)
			{
				throw ExceptionBuilder.ArgumentNull("array");
			}
			if (index < 0)
			{
				throw ExceptionBuilder.ArgumentOutOfRange("index");
			}
			if (array.Length - index < this._list.Count)
			{
				throw ExceptionBuilder.InvalidOffsetLength();
			}
			for (int i = 0; i < this._list.Count; i++)
			{
				array[index + i] = (DataColumn)this._list[i];
			}
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x001EC8F8 File Offset: 0x001EBCF8
		public int IndexOf(DataColumn column)
		{
			int count = this._list.Count;
			for (int i = 0; i < count; i++)
			{
				if (column == (DataColumn)this._list[i])
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x001EC938 File Offset: 0x001EBD38
		public int IndexOf(string columnName)
		{
			if (columnName != null && 0 < columnName.Length)
			{
				int count = this.Count;
				DataColumn dataColumn = this.columnFromName[columnName] as DataColumn;
				if (dataColumn != null)
				{
					for (int i = 0; i < count; i++)
					{
						if (dataColumn == this._list[i])
						{
							return i;
						}
					}
				}
				else
				{
					int num = this.IndexOfCaseInsensitive(columnName);
					if (num >= 0)
					{
						return num;
					}
					return -1;
				}
			}
			return -1;
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x001EC9A8 File Offset: 0x001EBDA8
		internal int IndexOfCaseInsensitive(string name)
		{
			int specialHashCode = this.table.GetSpecialHashCode(name);
			int num = -1;
			for (int i = 0; i < this.Count; i++)
			{
				DataColumn dataColumn = (DataColumn)this._list[i];
				if ((specialHashCode == 0 || dataColumn._hashCode == 0 || dataColumn._hashCode == specialHashCode) && base.NamesEqual(dataColumn.ColumnName, name, false, this.table.Locale) != 0)
				{
					if (num != -1)
					{
						return -2;
					}
					num = i;
				}
			}
			return num;
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x001ECA28 File Offset: 0x001EBE28
		internal void FinishInitCollection()
		{
			if (this.delayedAddRangeColumns != null)
			{
				foreach (DataColumn dataColumn in this.delayedAddRangeColumns)
				{
					if (dataColumn != null)
					{
						this.Add(dataColumn);
					}
				}
				foreach (DataColumn dataColumn2 in this.delayedAddRangeColumns)
				{
					if (dataColumn2 != null)
					{
						dataColumn2.FinishInitInProgress();
					}
				}
				this.delayedAddRangeColumns = null;
			}
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x001ECA98 File Offset: 0x001EBE98
		private string MakeName(int index)
		{
			if (1 == index)
			{
				return "Column1";
			}
			return "Column" + index.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x001ECAC8 File Offset: 0x001EBEC8
		internal void MoveTo(DataColumn column, int newPosition)
		{
			if (0 > newPosition || newPosition > this.Count - 1)
			{
				throw ExceptionBuilder.InvalidOrdinal("ordinal", newPosition);
			}
			if (column.ImplementsIChangeTracking)
			{
				this.RemoveColumnsImplementingIChangeTrackingList(column);
			}
			this._list.Remove(column);
			this._list.Insert(newPosition, column);
			int count = this._list.Count;
			for (int i = 0; i < count; i++)
			{
				((DataColumn)this._list[i]).SetOrdinalInternal(i);
			}
			this.CheckIChangeTracking(column);
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, column));
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x001ECB68 File Offset: 0x001EBF68
		private void OnCollectionChanged(CollectionChangeEventArgs ccevent)
		{
			this.table.UpdatePropertyDescriptorCollectionCache();
			if (ccevent != null && !this.table.SchemaLoading && !this.table.fInitInProgress)
			{
				DataColumn dataColumn = (DataColumn)ccevent.Element;
			}
			if (this.onCollectionChangedDelegate != null)
			{
				this.onCollectionChangedDelegate(this, ccevent);
			}
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x001ECBC8 File Offset: 0x001EBFC8
		private void OnCollectionChanging(CollectionChangeEventArgs ccevent)
		{
			if (this.onCollectionChangingDelegate != null)
			{
				this.onCollectionChangingDelegate(this, ccevent);
			}
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x001ECBF8 File Offset: 0x001EBFF8
		internal void OnColumnPropertyChanged(CollectionChangeEventArgs ccevent)
		{
			this.table.UpdatePropertyDescriptorCollectionCache();
			if (this.onColumnPropertyChangedDelegate != null)
			{
				this.onColumnPropertyChangedDelegate(this, ccevent);
			}
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x001ECC28 File Offset: 0x001EC028
		internal void RegisterColumnName(string name, DataColumn column, DataTable table)
		{
			object obj = this.columnFromName[name];
			if (obj != null)
			{
				if (!(obj is DataColumn))
				{
					throw ExceptionBuilder.CannotAddDuplicate2(name);
				}
				if (column != null)
				{
					throw ExceptionBuilder.CannotAddDuplicate(name);
				}
				throw ExceptionBuilder.CannotAddDuplicate3(name);
			}
			else
			{
				if (table != null && base.NamesEqual(name, this.MakeName(this.defaultNameIndex), true, this.table.Locale) != 0)
				{
					do
					{
						this.defaultNameIndex++;
					}
					while (this.Contains(this.MakeName(this.defaultNameIndex)));
				}
				if (column != null)
				{
					column._hashCode = this.table.GetSpecialHashCode(name);
					this.columnFromName.Add(name, column);
					return;
				}
				this.columnFromName.Add(name, table);
				return;
			}
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x001ECCE8 File Offset: 0x001EC0E8
		internal bool CanRegisterName(string name)
		{
			return null == this.columnFromName[name];
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x001ECD08 File Offset: 0x001EC108
		public void Remove(DataColumn column)
		{
			this.OnCollectionChanging(new CollectionChangeEventArgs(CollectionChangeAction.Remove, column));
			this.BaseRemove(column);
			this.ArrayRemove(column);
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Remove, column));
			if (column.ColumnMapping == MappingType.Element)
			{
				this.table.ElementColumnCount--;
			}
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x001ECD68 File Offset: 0x001EC168
		public void RemoveAt(int index)
		{
			DataColumn dataColumn = this[index];
			if (dataColumn == null)
			{
				throw ExceptionBuilder.ColumnOutOfRange(index);
			}
			this.Remove(dataColumn);
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x001ECD98 File Offset: 0x001EC198
		public void Remove(string name)
		{
			DataColumn dataColumn = this[name];
			if (dataColumn == null)
			{
				throw ExceptionBuilder.ColumnNotInTheTable(name, this.table.TableName);
			}
			this.Remove(dataColumn);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x001ECDD8 File Offset: 0x001EC1D8
		internal void UnregisterName(string name)
		{
			object obj = this.columnFromName[name];
			if (obj != null)
			{
				this.columnFromName.Remove(name);
			}
			if (base.NamesEqual(name, this.MakeName(this.defaultNameIndex - 1), true, this.table.Locale) != 0)
			{
				do
				{
					this.defaultNameIndex--;
				}
				while (this.defaultNameIndex > 1 && !this.Contains(this.MakeName(this.defaultNameIndex - 1)));
			}
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x001ECE58 File Offset: 0x001EC258
		private void AddColumnsImplementingIChangeTrackingList(DataColumn dataColumn)
		{
			DataColumn[] array = this.columnsImplementingIChangeTracking;
			DataColumn[] array2 = new DataColumn[array.Length + 1];
			array.CopyTo(array2, 0);
			array2[array.Length] = dataColumn;
			this.columnsImplementingIChangeTracking = array2;
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x001ECE98 File Offset: 0x001EC298
		private void RemoveColumnsImplementingIChangeTrackingList(DataColumn dataColumn)
		{
			DataColumn[] array = this.columnsImplementingIChangeTracking;
			DataColumn[] array2 = new DataColumn[array.Length - 1];
			int i = 0;
			int num = 0;
			while (i < array.Length)
			{
				if (array[i] != dataColumn)
				{
					array2[num++] = array[i];
				}
				i++;
			}
			this.columnsImplementingIChangeTracking = array2;
		}

		// Token: 0x0400070C RID: 1804
		private readonly DataTable table;

		// Token: 0x0400070D RID: 1805
		private readonly ArrayList _list = new ArrayList();

		// Token: 0x0400070E RID: 1806
		private int defaultNameIndex = 1;

		// Token: 0x0400070F RID: 1807
		private DataColumn[] delayedAddRangeColumns;

		// Token: 0x04000710 RID: 1808
		private readonly Hashtable columnFromName;

		// Token: 0x04000711 RID: 1809
		private CollectionChangeEventHandler onCollectionChangedDelegate;

		// Token: 0x04000712 RID: 1810
		private CollectionChangeEventHandler onCollectionChangingDelegate;

		// Token: 0x04000713 RID: 1811
		private CollectionChangeEventHandler onColumnPropertyChangedDelegate;

		// Token: 0x04000714 RID: 1812
		private bool fInClear;

		// Token: 0x04000715 RID: 1813
		private DataColumn[] columnsImplementingIChangeTracking = DataTable.zeroColumns;

		// Token: 0x04000716 RID: 1814
		private int nColumnsImplementingIChangeTracking;

		// Token: 0x04000717 RID: 1815
		private int nColumnsImplementingIRevertibleChangeTracking;
	}
}
