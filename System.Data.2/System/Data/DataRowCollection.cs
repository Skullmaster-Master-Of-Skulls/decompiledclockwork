using System;
using System.Collections;

namespace System.Data
{
	/// <summary>Represents a collection of rows for a <see cref="T:System.Data.DataTable" />.</summary>
	// Token: 0x020000C2 RID: 194
	public sealed class DataRowCollection : InternalDataCollectionBase
	{
		// Token: 0x06000B57 RID: 2903 RVA: 0x00062D90 File Offset: 0x00062190
		internal DataRowCollection(DataTable table)
		{
			this.table = table;
		}

		/// <summary>Gets the total number of <see cref="T:System.Data.DataRow" /> objects in this collection.</summary>
		/// <returns>The total number of <see cref="T:System.Data.DataRow" /> objects in this collection.</returns>
		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000B58 RID: 2904 RVA: 0x00062DB8 File Offset: 0x000621B8
		public override int Count
		{
			get
			{
				return this.list.Count;
			}
		}

		/// <summary>Gets the row at the specified index.</summary>
		/// <param name="index">The zero-based index of the row to return.</param>
		/// <returns>The specified <see cref="T:System.Data.DataRow" />.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">The index value is greater than the number of items in the collection.</exception>
		// Token: 0x1700019F RID: 415
		public DataRow this[int index]
		{
			get
			{
				return this.list[index];
			}
		}

		/// <summary>Adds the specified <see cref="T:System.Data.DataRow" /> to the <see cref="T:System.Data.DataRowCollection" /> object.</summary>
		/// <param name="row">The <see cref="T:System.Data.DataRow" /> to add.</param>
		/// <exception cref="T:System.ArgumentNullException">The row is null.</exception>
		/// <exception cref="T:System.ArgumentException">The row either belongs to another table or already belongs to this table.</exception>
		/// <exception cref="T:System.Data.ConstraintException">The addition invalidates a constraint.</exception>
		/// <exception cref="T:System.Data.NoNullAllowedException">The addition tries to put a null in a <see cref="T:System.Data.DataColumn" /> where <see cref="P:System.Data.DataColumn.AllowDBNull" /> is false.</exception>
		// Token: 0x06000B5A RID: 2906 RVA: 0x00062DEC File Offset: 0x000621EC
		public void Add(DataRow row)
		{
			this.table.AddRow(row, -1);
		}

		/// <summary>Inserts a new row into the collection at the specified location.</summary>
		/// <param name="row">The <see cref="T:System.Data.DataRow" /> to add.</param>
		/// <param name="pos">The (zero-based) location in the collection where you want to add the <see langword="DataRow" />.</param>
		/// <exception cref="T:System.IndexOutOfRangeException">The <paramref name="pos" /> is less than 0.</exception>
		// Token: 0x06000B5B RID: 2907 RVA: 0x00062E08 File Offset: 0x00062208
		public void InsertAt(DataRow row, int pos)
		{
			if (pos < 0)
			{
				throw ExceptionBuilder.RowInsertOutOfRange(pos);
			}
			if (pos >= this.list.Count)
			{
				this.table.AddRow(row, -1);
				return;
			}
			this.table.InsertRow(row, -1, pos);
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x00062E4C File Offset: 0x0006224C
		internal void DiffInsertAt(DataRow row, int pos)
		{
			if (pos < 0 || pos == this.list.Count)
			{
				this.table.AddRow(row, (pos > -1) ? (pos + 1) : (-1));
				return;
			}
			if (this.table.NestedParentRelations.Length == 0)
			{
				this.table.InsertRow(row, pos + 1, (pos > this.list.Count) ? (-1) : pos);
				return;
			}
			if (pos >= this.list.Count)
			{
				while (pos > this.list.Count)
				{
					this.list.Add(null);
					this.nullInList++;
				}
				this.table.AddRow(row, pos + 1);
				return;
			}
			if (this.list[pos] != null)
			{
				throw ExceptionBuilder.RowInsertTwice(pos, this.table.TableName);
			}
			this.list.RemoveAt(pos);
			this.nullInList--;
			this.table.InsertRow(row, pos + 1, pos);
		}

		/// <summary>Gets the index of the specified <see cref="T:System.Data.DataRow" /> object.</summary>
		/// <param name="row">The <see langword="DataRow" /> to search for.</param>
		/// <returns>The zero-based index of the row, or -1 if the row is not found in the collection.</returns>
		// Token: 0x06000B5D RID: 2909 RVA: 0x00062F48 File Offset: 0x00062348
		public int IndexOf(DataRow row)
		{
			if (row == null || row.Table != this.table || (row.RBTreeNodeId == 0 && row.RowState == DataRowState.Detached))
			{
				return -1;
			}
			return this.list.IndexOf(row.RBTreeNodeId, row);
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x00062F8C File Offset: 0x0006238C
		internal DataRow AddWithColumnEvents(params object[] values)
		{
			DataRow dataRow = this.table.NewRow(-1);
			dataRow.ItemArray = values;
			this.table.AddRow(dataRow, -1);
			return dataRow;
		}

		/// <summary>Creates a row using specified values and adds it to the <see cref="T:System.Data.DataRowCollection" />.</summary>
		/// <param name="values">The array of values that are used to create the new row.</param>
		/// <returns>None.</returns>
		/// <exception cref="T:System.ArgumentException">The array is larger than the number of columns in the table.</exception>
		/// <exception cref="T:System.InvalidCastException">A value does not match its respective column type.</exception>
		/// <exception cref="T:System.Data.ConstraintException">Adding the row invalidates a constraint.</exception>
		/// <exception cref="T:System.Data.NoNullAllowedException">Trying to put a null in a column where <see cref="P:System.Data.DataColumn.AllowDBNull" /> is false.</exception>
		// Token: 0x06000B5F RID: 2911 RVA: 0x00062FBC File Offset: 0x000623BC
		public DataRow Add(params object[] values)
		{
			int num = this.table.NewRecordFromArray(values);
			DataRow dataRow = this.table.NewRow(num);
			this.table.AddRow(dataRow, -1);
			return dataRow;
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00062FF4 File Offset: 0x000623F4
		internal void ArrayAdd(DataRow row)
		{
			row.RBTreeNodeId = this.list.Add(row);
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x00063014 File Offset: 0x00062414
		internal void ArrayInsert(DataRow row, int pos)
		{
			row.RBTreeNodeId = this.list.Insert(pos, row);
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x00063034 File Offset: 0x00062434
		internal void ArrayClear()
		{
			this.list.Clear();
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0006304C File Offset: 0x0006244C
		internal void ArrayRemove(DataRow row)
		{
			if (row.RBTreeNodeId == 0)
			{
				throw ExceptionBuilder.InternalRBTreeError(RBTreeError.AttachedNodeWithZerorbTreeNodeId);
			}
			this.list.RBDelete(row.RBTreeNodeId);
			row.RBTreeNodeId = 0;
		}

		/// <summary>Gets the row specified by the primary key value.</summary>
		/// <param name="key">The primary key value of the <see cref="T:System.Data.DataRow" /> to find.</param>
		/// <returns>A <see cref="T:System.Data.DataRow" /> that contains the primary key value specified; otherwise a null value if the primary key value does not exist in the <see cref="T:System.Data.DataRowCollection" />.</returns>
		/// <exception cref="T:System.Data.MissingPrimaryKeyException">The table does not have a primary key.</exception>
		// Token: 0x06000B64 RID: 2916 RVA: 0x00063084 File Offset: 0x00062484
		public DataRow Find(object key)
		{
			return this.table.FindByPrimaryKey(key);
		}

		/// <summary>Gets the row that contains the specified primary key values.</summary>
		/// <param name="keys">An array of primary key values to find. The type of the array is <see langword="Object" />.</param>
		/// <returns>A <see cref="T:System.Data.DataRow" /> object that contains the primary key values specified; otherwise a null value if the primary key value does not exist in the <see cref="T:System.Data.DataRowCollection" />.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">No row corresponds to that index value.</exception>
		/// <exception cref="T:System.Data.MissingPrimaryKeyException">The table does not have a primary key.</exception>
		// Token: 0x06000B65 RID: 2917 RVA: 0x000630A0 File Offset: 0x000624A0
		public DataRow Find(object[] keys)
		{
			return this.table.FindByPrimaryKey(keys);
		}

		/// <summary>Clears the collection of all rows.</summary>
		/// <exception cref="T:System.Data.InvalidConstraintException">A <see cref="T:System.Data.ForeignKeyConstraint" /> is enforced on the <see cref="T:System.Data.DataRowCollection" />.</exception>
		// Token: 0x06000B66 RID: 2918 RVA: 0x000630BC File Offset: 0x000624BC
		public void Clear()
		{
			this.table.Clear(false);
		}

		/// <summary>Gets a value that indicates whether the primary key of any row in the collection contains the specified value.</summary>
		/// <param name="key">The value of the primary key to test for.</param>
		/// <returns>
		///   <see langword="true" /> if the collection contains a <see cref="T:System.Data.DataRow" /> with the specified primary key value; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Data.MissingPrimaryKeyException">The table does not have a primary key.</exception>
		// Token: 0x06000B67 RID: 2919 RVA: 0x000630D8 File Offset: 0x000624D8
		public bool Contains(object key)
		{
			return this.table.FindByPrimaryKey(key) != null;
		}

		/// <summary>Gets a value that indicates whether the primary key columns of any row in the collection contain the values specified in the object array.</summary>
		/// <param name="keys">An array of primary key values to test for.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Data.DataRowCollection" /> contains a <see cref="T:System.Data.DataRow" /> with the specified key values; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Data.MissingPrimaryKeyException">The table does not have a primary key.</exception>
		// Token: 0x06000B68 RID: 2920 RVA: 0x000630F4 File Offset: 0x000624F4
		public bool Contains(object[] keys)
		{
			return this.table.FindByPrimaryKey(keys) != null;
		}

		/// <summary>Copies all the <see cref="T:System.Data.DataRow" /> objects from the collection into the given array, starting at the given destination array index.</summary>
		/// <param name="ar">The one-dimensional array that is the destination of the elements copied from the <see langword="DataRowCollection" />. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in the array at which copying begins.</param>
		// Token: 0x06000B69 RID: 2921 RVA: 0x00063110 File Offset: 0x00062510
		public override void CopyTo(Array ar, int index)
		{
			this.list.CopyTo(ar, index);
		}

		/// <summary>Copies all the <see cref="T:System.Data.DataRow" /> objects from the collection into the given array, starting at the given destination array index.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from the <see langword="DataRowCollection" />. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in the array at which copying begins.</param>
		// Token: 0x06000B6A RID: 2922 RVA: 0x0006312C File Offset: 0x0006252C
		public void CopyTo(DataRow[] array, int index)
		{
			this.list.CopyTo(array, index);
		}

		/// <summary>Gets an <see cref="T:System.Collections.IEnumerator" /> for this collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for this collection.</returns>
		// Token: 0x06000B6B RID: 2923 RVA: 0x00063148 File Offset: 0x00062548
		public override IEnumerator GetEnumerator()
		{
			return this.list.GetEnumerator();
		}

		/// <summary>Removes the specified <see cref="T:System.Data.DataRow" /> from the collection.</summary>
		/// <param name="row">The <see cref="T:System.Data.DataRow" /> to remove.</param>
		// Token: 0x06000B6C RID: 2924 RVA: 0x00063160 File Offset: 0x00062560
		public void Remove(DataRow row)
		{
			if (row == null || row.Table != this.table || -1L == row.rowID)
			{
				throw ExceptionBuilder.RowOutOfRange();
			}
			if (row.RowState != DataRowState.Deleted && row.RowState != DataRowState.Detached)
			{
				row.Delete();
			}
			if (row.RowState != DataRowState.Detached)
			{
				row.AcceptChanges();
			}
		}

		/// <summary>Removes the row at the specified index from the collection.</summary>
		/// <param name="index">The index of the row to remove.</param>
		// Token: 0x06000B6D RID: 2925 RVA: 0x000631B8 File Offset: 0x000625B8
		public void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x04000365 RID: 869
		private readonly DataTable table;

		// Token: 0x04000366 RID: 870
		private readonly DataRowCollection.DataRowTree list = new DataRowCollection.DataRowTree();

		// Token: 0x04000367 RID: 871
		internal int nullInList;

		// Token: 0x02000349 RID: 841
		private sealed class DataRowTree : RBTree<DataRow>
		{
			// Token: 0x060033F6 RID: 13302 RVA: 0x0013FC88 File Offset: 0x0013F088
			internal DataRowTree()
				: base(TreeAccessMethod.INDEX_ONLY)
			{
			}

			// Token: 0x060033F7 RID: 13303 RVA: 0x0013FC9C File Offset: 0x0013F09C
			protected override int CompareNode(DataRow record1, DataRow record2)
			{
				throw ExceptionBuilder.InternalRBTreeError(RBTreeError.CompareNodeInDataRowTree);
			}

			// Token: 0x060033F8 RID: 13304 RVA: 0x0013FCB0 File Offset: 0x0013F0B0
			protected override int CompareSateliteTreeNode(DataRow record1, DataRow record2)
			{
				throw ExceptionBuilder.InternalRBTreeError(RBTreeError.CompareSateliteTreeNodeInDataRowTree);
			}
		}
	}
}
