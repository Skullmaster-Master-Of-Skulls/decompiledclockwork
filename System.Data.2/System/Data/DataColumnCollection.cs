using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;

namespace System.Data
{
	/// <summary>Represents a collection of <see cref="T:System.Data.DataColumn" /> objects for a <see cref="T:System.Data.DataTable" />.</summary>
	// Token: 0x020000AA RID: 170
	[DefaultEvent("CollectionChanged")]
	[Editor("Microsoft.VSDesigner.Data.Design.ColumnsCollectionEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public sealed class DataColumnCollection : InternalDataCollectionBase
	{
		// Token: 0x060008E1 RID: 2273 RVA: 0x0005AB28 File Offset: 0x00059F28
		internal DataColumnCollection(DataTable table)
		{
			this.table = table;
			this.columnFromName = new Dictionary<string, DataColumn>();
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060008E2 RID: 2274 RVA: 0x0005AB6C File Offset: 0x00059F6C
		protected override ArrayList List
		{
			get
			{
				return this._list;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060008E3 RID: 2275 RVA: 0x0005AB80 File Offset: 0x00059F80
		internal DataColumn[] ColumnsImplementingIChangeTracking
		{
			get
			{
				return this.columnsImplementingIChangeTracking;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060008E4 RID: 2276 RVA: 0x0005AB94 File Offset: 0x00059F94
		internal int ColumnsImplementingIChangeTrackingCount
		{
			get
			{
				return this.nColumnsImplementingIChangeTracking;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060008E5 RID: 2277 RVA: 0x0005ABA8 File Offset: 0x00059FA8
		internal int ColumnsImplementingIRevertibleChangeTrackingCount
		{
			get
			{
				return this.nColumnsImplementingIRevertibleChangeTracking;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.DataColumn" /> from the collection at the specified index.</summary>
		/// <param name="index">The zero-based index of the column to return.</param>
		/// <returns>The <see cref="T:System.Data.DataColumn" /> at the specified index.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">The index value is greater than the number of items in the collection.</exception>
		// Token: 0x17000165 RID: 357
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

		/// <summary>Gets the <see cref="T:System.Data.DataColumn" /> from the collection with the specified name.</summary>
		/// <param name="name">The <see cref="P:System.Data.DataColumn.ColumnName" /> of the column to return.</param>
		/// <returns>The <see cref="T:System.Data.DataColumn" /> in the collection with the specified <see cref="P:System.Data.DataColumn.ColumnName" />; otherwise a null value if the <see cref="T:System.Data.DataColumn" /> does not exist.</returns>
		// Token: 0x17000166 RID: 358
		public DataColumn this[string name]
		{
			get
			{
				if (name == null)
				{
					throw ExceptionBuilder.ArgumentNull("name");
				}
				DataColumn dataColumn;
				if (!this.columnFromName.TryGetValue(name, out dataColumn) || dataColumn == null)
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

		// Token: 0x17000167 RID: 359
		internal DataColumn this[string name, string ns]
		{
			get
			{
				DataColumn dataColumn;
				if (this.columnFromName.TryGetValue(name, out dataColumn) && dataColumn != null && dataColumn.Namespace == ns)
				{
					return dataColumn;
				}
				return null;
			}
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x0005AC94 File Offset: 0x0005A094
		internal void EnsureAdditionalCapacity(int capacity)
		{
			if (this._list.Capacity < capacity + this._list.Count)
			{
				this._list.Capacity = capacity + this._list.Count;
			}
		}

		/// <summary>Creates and adds the specified <see cref="T:System.Data.DataColumn" /> object to the <see cref="T:System.Data.DataColumnCollection" />.</summary>
		/// <param name="column">The <see cref="T:System.Data.DataColumn" /> to add.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="column" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The column already belongs to this collection, or to another collection.</exception>
		/// <exception cref="T:System.Data.DuplicateNameException">The collection already has a column with the specified name. (The comparison is not case-sensitive.)</exception>
		/// <exception cref="T:System.Data.InvalidExpressionException">The expression is invalid. See the <see cref="P:System.Data.DataColumn.Expression" /> property for more information about how to create expressions.</exception>
		// Token: 0x060008EA RID: 2282 RVA: 0x0005ACD4 File Offset: 0x0005A0D4
		public void Add(DataColumn column)
		{
			this.AddAt(-1, column);
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x0005ACEC File Offset: 0x0005A0EC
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
					DataTable dataTable = this.table;
					int elementColumnCount = dataTable.ElementColumnCount;
					dataTable.ElementColumnCount = elementColumnCount + 1;
				}
			}
			if (!this.table.fInitInProgress && column != null && column.Computed)
			{
				column.Expression = column.Expression;
			}
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, column));
		}

		/// <summary>Copies the elements of the specified <see cref="T:System.Data.DataColumn" /> array to the end of the collection.</summary>
		/// <param name="columns">The array of <see cref="T:System.Data.DataColumn" /> objects to add to the collection.</param>
		// Token: 0x060008EC RID: 2284 RVA: 0x0005ADF4 File Offset: 0x0005A1F4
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

		/// <summary>Creates and adds a <see cref="T:System.Data.DataColumn" /> object that has the specified name, type, and expression to the <see cref="T:System.Data.DataColumnCollection" />.</summary>
		/// <param name="columnName">The name to use when you create the column.</param>
		/// <param name="type">The <see cref="P:System.Data.DataColumn.DataType" /> of the new column.</param>
		/// <param name="expression">The expression to assign to the <see cref="P:System.Data.DataColumn.Expression" /> property.</param>
		/// <returns>The newly created <see cref="T:System.Data.DataColumn" />.</returns>
		/// <exception cref="T:System.Data.DuplicateNameException">The collection already has a column with the specified name. (The comparison is not case-sensitive.)</exception>
		/// <exception cref="T:System.Data.InvalidExpressionException">The expression is invalid. See the <see cref="P:System.Data.DataColumn.Expression" /> property for more information about how to create expressions.</exception>
		// Token: 0x060008ED RID: 2285 RVA: 0x0005AE38 File Offset: 0x0005A238
		public DataColumn Add(string columnName, Type type, string expression)
		{
			DataColumn dataColumn = new DataColumn(columnName, type, expression);
			this.Add(dataColumn);
			return dataColumn;
		}

		/// <summary>Creates and adds a <see cref="T:System.Data.DataColumn" /> object that has the specified name and type to the <see cref="T:System.Data.DataColumnCollection" />.</summary>
		/// <param name="columnName">The <see cref="P:System.Data.DataColumn.ColumnName" /> to use when you create the column.</param>
		/// <param name="type">The <see cref="P:System.Data.DataColumn.DataType" /> of the new column.</param>
		/// <returns>The newly created <see cref="T:System.Data.DataColumn" />.</returns>
		/// <exception cref="T:System.Data.DuplicateNameException">The collection already has a column with the specified name. (The comparison is not case-sensitive.)</exception>
		/// <exception cref="T:System.Data.InvalidExpressionException">The expression is invalid. See the <see cref="P:System.Data.DataColumn.Expression" /> property for more information about how to create expressions.</exception>
		// Token: 0x060008EE RID: 2286 RVA: 0x0005AE58 File Offset: 0x0005A258
		public DataColumn Add(string columnName, Type type)
		{
			DataColumn dataColumn = new DataColumn(columnName, type);
			this.Add(dataColumn);
			return dataColumn;
		}

		/// <summary>Creates and adds a <see cref="T:System.Data.DataColumn" /> object that has the specified name to the <see cref="T:System.Data.DataColumnCollection" />.</summary>
		/// <param name="columnName">The name of the column.</param>
		/// <returns>The newly created <see cref="T:System.Data.DataColumn" />.</returns>
		/// <exception cref="T:System.Data.DuplicateNameException">The collection already has a column with the specified name. (The comparison is not case-sensitive.)</exception>
		// Token: 0x060008EF RID: 2287 RVA: 0x0005AE78 File Offset: 0x0005A278
		public DataColumn Add(string columnName)
		{
			DataColumn dataColumn = new DataColumn(columnName);
			this.Add(dataColumn);
			return dataColumn;
		}

		/// <summary>Creates and adds a <see cref="T:System.Data.DataColumn" /> object to the <see cref="T:System.Data.DataColumnCollection" />.</summary>
		/// <returns>The newly created <see cref="T:System.Data.DataColumn" />.</returns>
		// Token: 0x060008F0 RID: 2288 RVA: 0x0005AE94 File Offset: 0x0005A294
		public DataColumn Add()
		{
			DataColumn dataColumn = new DataColumn();
			this.Add(dataColumn);
			return dataColumn;
		}

		/// <summary>Occurs when the columns collection changes, either by adding or removing a column.</summary>
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060008F1 RID: 2289 RVA: 0x0005AEB0 File Offset: 0x0005A2B0
		// (remove) Token: 0x060008F2 RID: 2290 RVA: 0x0005AED4 File Offset: 0x0005A2D4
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
		// (add) Token: 0x060008F3 RID: 2291 RVA: 0x0005AEF8 File Offset: 0x0005A2F8
		// (remove) Token: 0x060008F4 RID: 2292 RVA: 0x0005AF1C File Offset: 0x0005A31C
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
		// (add) Token: 0x060008F5 RID: 2293 RVA: 0x0005AF40 File Offset: 0x0005A340
		// (remove) Token: 0x060008F6 RID: 2294 RVA: 0x0005AF64 File Offset: 0x0005A364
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

		// Token: 0x060008F7 RID: 2295 RVA: 0x0005AF88 File Offset: 0x0005A388
		private void ArrayAdd(DataColumn column)
		{
			this._list.Add(column);
			column.SetOrdinalInternal(this._list.Count - 1);
			this.CheckIChangeTracking(column);
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x0005AFBC File Offset: 0x0005A3BC
		private void ArrayAdd(int index, DataColumn column)
		{
			this._list.Insert(index, column);
			this.CheckIChangeTracking(column);
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0005AFE0 File Offset: 0x0005A3E0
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

		// Token: 0x060008FA RID: 2298 RVA: 0x0005B040 File Offset: 0x0005A440
		internal string AssignName()
		{
			int num = this.defaultNameIndex;
			this.defaultNameIndex = num + 1;
			string text = this.MakeName(num);
			while (this.columnFromName.ContainsKey(text))
			{
				num = this.defaultNameIndex;
				this.defaultNameIndex = num + 1;
				text = this.MakeName(num);
			}
			return text;
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x0005B090 File Offset: 0x0005A490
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
			this.RegisterColumnName(column.ColumnName, column);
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

		// Token: 0x060008FC RID: 2300 RVA: 0x0005B1BC File Offset: 0x0005A5BC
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

		// Token: 0x060008FD RID: 2301 RVA: 0x0005B270 File Offset: 0x0005A670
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

		/// <summary>Checks whether a specific column can be removed from the collection.</summary>
		/// <param name="column">A <see cref="T:System.Data.DataColumn" /> in the collection.</param>
		/// <returns>
		///   <see langword="true" /> if the column can be removed. <see langword="false" /> if,  
		///
		/// The <paramref name="column" /> parameter is <see langword="null" />.  
		///
		/// The column does not belong to this collection.  
		///
		/// The column is part of a relationship.  
		///
		/// Another column's expression depends on this column.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="column" /> parameter is null.</exception>
		/// <exception cref="T:System.ArgumentException">The column does not belong to this collection.
		/// -or-
		/// The column is part of a relationship.
		/// -or-
		/// Another column's expression depends on this column.</exception>
		// Token: 0x060008FE RID: 2302 RVA: 0x0005B2D8 File Offset: 0x0005A6D8
		public bool CanRemove(DataColumn column)
		{
			return this.CanRemove(column, false);
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x0005B2F0 File Offset: 0x0005A6F0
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

		// Token: 0x06000900 RID: 2304 RVA: 0x0005B5E0 File Offset: 0x0005A9E0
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

		/// <summary>Clears the collection of any columns.</summary>
		// Token: 0x06000901 RID: 2305 RVA: 0x0005B638 File Offset: 0x0005AA38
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

		/// <summary>Checks whether the collection contains a column with the specified name.</summary>
		/// <param name="name">The <see cref="P:System.Data.DataColumn.ColumnName" /> of the column to look for.</param>
		/// <returns>
		///   <see langword="true" /> if a column exists with this name; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000902 RID: 2306 RVA: 0x0005B734 File Offset: 0x0005AB34
		public bool Contains(string name)
		{
			DataColumn dataColumn;
			return (this.columnFromName.TryGetValue(name, out dataColumn) && dataColumn != null) || this.IndexOfCaseInsensitive(name) >= 0;
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x0005B764 File Offset: 0x0005AB64
		internal bool Contains(string name, bool caseSensitive)
		{
			DataColumn dataColumn;
			return (this.columnFromName.TryGetValue(name, out dataColumn) && dataColumn != null) || (!caseSensitive && this.IndexOfCaseInsensitive(name) >= 0);
		}

		/// <summary>Copies the entire collection into an existing array, starting at a specified index within the array.</summary>
		/// <param name="array">An array of <see cref="T:System.Data.DataColumn" /> objects to copy the collection into.</param>
		/// <param name="index">The index to start from.</param>
		// Token: 0x06000904 RID: 2308 RVA: 0x0005B798 File Offset: 0x0005AB98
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

		/// <summary>Gets the index of a column specified by name.</summary>
		/// <param name="column">The name of the column to return.</param>
		/// <returns>The index of the column specified by <paramref name="column" /> if it is found; otherwise, -1.</returns>
		// Token: 0x06000905 RID: 2309 RVA: 0x0005B808 File Offset: 0x0005AC08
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

		/// <summary>Gets the index of the column with the specific name (the name is not case sensitive).</summary>
		/// <param name="columnName">The name of the column to find.</param>
		/// <returns>The zero-based index of the column with the specified name, or -1 if the column does not exist in the collection.</returns>
		// Token: 0x06000906 RID: 2310 RVA: 0x0005B844 File Offset: 0x0005AC44
		public int IndexOf(string columnName)
		{
			if (columnName != null && 0 < columnName.Length)
			{
				int count = this.Count;
				DataColumn dataColumn;
				if (this.columnFromName.TryGetValue(columnName, out dataColumn) && dataColumn != null)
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

		// Token: 0x06000907 RID: 2311 RVA: 0x0005B8A8 File Offset: 0x0005ACA8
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

		// Token: 0x06000908 RID: 2312 RVA: 0x0005B924 File Offset: 0x0005AD24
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

		// Token: 0x06000909 RID: 2313 RVA: 0x0005B98C File Offset: 0x0005AD8C
		private string MakeName(int index)
		{
			if (1 == index)
			{
				return "Column1";
			}
			return "Column" + index.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x0005B9BC File Offset: 0x0005ADBC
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

		// Token: 0x0600090B RID: 2315 RVA: 0x0005BA50 File Offset: 0x0005AE50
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

		// Token: 0x0600090C RID: 2316 RVA: 0x0005BAA8 File Offset: 0x0005AEA8
		private void OnCollectionChanging(CollectionChangeEventArgs ccevent)
		{
			if (this.onCollectionChangingDelegate != null)
			{
				this.onCollectionChangingDelegate(this, ccevent);
			}
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x0005BACC File Offset: 0x0005AECC
		internal void OnColumnPropertyChanged(CollectionChangeEventArgs ccevent)
		{
			this.table.UpdatePropertyDescriptorCollectionCache();
			if (this.onColumnPropertyChangedDelegate != null)
			{
				this.onColumnPropertyChangedDelegate(this, ccevent);
			}
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x0005BAFC File Offset: 0x0005AEFC
		internal void RegisterColumnName(string name, DataColumn column)
		{
			try
			{
				this.columnFromName.Add(name, column);
				if (column != null)
				{
					column._hashCode = this.table.GetSpecialHashCode(name);
				}
			}
			catch (ArgumentException)
			{
				if (this.columnFromName[name] == null)
				{
					throw ExceptionBuilder.CannotAddDuplicate2(name);
				}
				if (column != null)
				{
					throw ExceptionBuilder.CannotAddDuplicate(name);
				}
				throw ExceptionBuilder.CannotAddDuplicate3(name);
			}
			if (column == null && base.NamesEqual(name, this.MakeName(this.defaultNameIndex), true, this.table.Locale) != 0)
			{
				do
				{
					this.defaultNameIndex++;
				}
				while (this.Contains(this.MakeName(this.defaultNameIndex)));
			}
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x0005BBB8 File Offset: 0x0005AFB8
		internal bool CanRegisterName(string name)
		{
			return !this.columnFromName.ContainsKey(name);
		}

		/// <summary>Removes the specified <see cref="T:System.Data.DataColumn" /> object from the collection.</summary>
		/// <param name="column">The <see cref="T:System.Data.DataColumn" /> to remove.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="column" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The column does not belong to this collection.  
		///  -Or-  
		///  The column is part of a relationship.  
		///  -Or-  
		///  Another column's expression depends on this column.</exception>
		// Token: 0x06000910 RID: 2320 RVA: 0x0005BBD4 File Offset: 0x0005AFD4
		public void Remove(DataColumn column)
		{
			this.OnCollectionChanging(new CollectionChangeEventArgs(CollectionChangeAction.Remove, column));
			this.BaseRemove(column);
			this.ArrayRemove(column);
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Remove, column));
			if (column.ColumnMapping == MappingType.Element)
			{
				DataTable dataTable = this.table;
				int elementColumnCount = dataTable.ElementColumnCount;
				dataTable.ElementColumnCount = elementColumnCount - 1;
			}
		}

		/// <summary>Removes the column at the specified index from the collection.</summary>
		/// <param name="index">The index of the column to remove.</param>
		/// <exception cref="T:System.ArgumentException">The collection does not have a column at the specified index.</exception>
		// Token: 0x06000911 RID: 2321 RVA: 0x0005BC28 File Offset: 0x0005B028
		public void RemoveAt(int index)
		{
			DataColumn dataColumn = this[index];
			if (dataColumn == null)
			{
				throw ExceptionBuilder.ColumnOutOfRange(index);
			}
			this.Remove(dataColumn);
		}

		/// <summary>Removes the <see cref="T:System.Data.DataColumn" /> object that has the specified name from the collection.</summary>
		/// <param name="name">The name of the column to remove.</param>
		/// <exception cref="T:System.ArgumentException">The collection does not have a column with the specified name.</exception>
		// Token: 0x06000912 RID: 2322 RVA: 0x0005BC50 File Offset: 0x0005B050
		public void Remove(string name)
		{
			DataColumn dataColumn = this[name];
			if (dataColumn == null)
			{
				throw ExceptionBuilder.ColumnNotInTheTable(name, this.table.TableName);
			}
			this.Remove(dataColumn);
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x0005BC84 File Offset: 0x0005B084
		internal void UnregisterName(string name)
		{
			this.columnFromName.Remove(name);
			if (base.NamesEqual(name, this.MakeName(this.defaultNameIndex - 1), true, this.table.Locale) != 0)
			{
				do
				{
					this.defaultNameIndex--;
				}
				while (this.defaultNameIndex > 1 && !this.Contains(this.MakeName(this.defaultNameIndex - 1)));
			}
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x0005BCF0 File Offset: 0x0005B0F0
		private void AddColumnsImplementingIChangeTrackingList(DataColumn dataColumn)
		{
			DataColumn[] array = this.columnsImplementingIChangeTracking;
			DataColumn[] array2 = new DataColumn[array.Length + 1];
			array.CopyTo(array2, 0);
			array2[array.Length] = dataColumn;
			this.columnsImplementingIChangeTracking = array2;
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x0005BD24 File Offset: 0x0005B124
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

		// Token: 0x0400031A RID: 794
		private readonly DataTable table;

		// Token: 0x0400031B RID: 795
		private readonly ArrayList _list = new ArrayList();

		// Token: 0x0400031C RID: 796
		private int defaultNameIndex = 1;

		// Token: 0x0400031D RID: 797
		private DataColumn[] delayedAddRangeColumns;

		// Token: 0x0400031E RID: 798
		private readonly Dictionary<string, DataColumn> columnFromName;

		// Token: 0x0400031F RID: 799
		private CollectionChangeEventHandler onCollectionChangedDelegate;

		// Token: 0x04000320 RID: 800
		private CollectionChangeEventHandler onCollectionChangingDelegate;

		// Token: 0x04000321 RID: 801
		private CollectionChangeEventHandler onColumnPropertyChangedDelegate;

		// Token: 0x04000322 RID: 802
		private bool fInClear;

		// Token: 0x04000323 RID: 803
		private DataColumn[] columnsImplementingIChangeTracking = DataTable.zeroColumns;

		// Token: 0x04000324 RID: 804
		private int nColumnsImplementingIChangeTracking;

		// Token: 0x04000325 RID: 805
		private int nColumnsImplementingIRevertibleChangeTracking;
	}
}
