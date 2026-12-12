using System;
using System.Collections;
using System.Data.Common;
using System.Globalization;

namespace System.Data
{
	/// <summary>The <see cref="T:System.Data.DataTableReader" /> obtains the contents of one or more <see cref="T:System.Data.DataTable" /> objects in the form of one or more read-only, forward-only result sets.</summary>
	// Token: 0x020000D5 RID: 213
	public sealed class DataTableReader : DbDataReader
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataTableReader" /> class by using data from the supplied <see cref="T:System.Data.DataTable" />.</summary>
		/// <param name="dataTable">The <see cref="T:System.Data.DataTable" /> from which the new <see cref="T:System.Data.DataTableReader" /> obtains its result set.</param>
		// Token: 0x06000DDC RID: 3548 RVA: 0x00073CA8 File Offset: 0x000730A8
		public DataTableReader(DataTable dataTable)
		{
			if (dataTable == null)
			{
				throw ExceptionBuilder.ArgumentNull("DataTable");
			}
			this.tables = new DataTable[] { dataTable };
			this.init();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataTableReader" /> class using the supplied array of <see cref="T:System.Data.DataTable" /> objects.</summary>
		/// <param name="dataTables">The array of <see cref="T:System.Data.DataTable" /> objects that supplies the results for the new <see cref="T:System.Data.DataTableReader" /> object.</param>
		// Token: 0x06000DDD RID: 3549 RVA: 0x00073CFC File Offset: 0x000730FC
		public DataTableReader(DataTable[] dataTables)
		{
			if (dataTables == null)
			{
				throw ExceptionBuilder.ArgumentNull("DataTable");
			}
			if (dataTables.Length == 0)
			{
				throw ExceptionBuilder.DataTableReaderArgumentIsEmpty();
			}
			this.tables = new DataTable[dataTables.Length];
			for (int i = 0; i < dataTables.Length; i++)
			{
				if (dataTables[i] == null)
				{
					throw ExceptionBuilder.ArgumentNull("DataTable");
				}
				this.tables[i] = dataTables[i];
			}
			this.init();
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000DDE RID: 3550 RVA: 0x00073D80 File Offset: 0x00073180
		// (set) Token: 0x06000DDF RID: 3551 RVA: 0x00073D94 File Offset: 0x00073194
		private bool ReaderIsInvalid
		{
			get
			{
				return this.readerIsInvalid;
			}
			set
			{
				if (this.readerIsInvalid == value)
				{
					return;
				}
				this.readerIsInvalid = value;
				if (this.readerIsInvalid && this.listener != null)
				{
					this.listener.CleanUp();
				}
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x00073DD0 File Offset: 0x000731D0
		// (set) Token: 0x06000DE1 RID: 3553 RVA: 0x00073DE4 File Offset: 0x000731E4
		private bool IsSchemaChanged
		{
			get
			{
				return this.schemaIsChanged;
			}
			set
			{
				if (!value || this.schemaIsChanged == value)
				{
					return;
				}
				this.schemaIsChanged = value;
				if (this.listener != null)
				{
					this.listener.CleanUp();
				}
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x00073E18 File Offset: 0x00073218
		internal DataTable CurrentDataTable
		{
			get
			{
				return this.currentDataTable;
			}
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x00073E2C File Offset: 0x0007322C
		private void init()
		{
			this.tableCounter = 0;
			this.reachEORows = false;
			this.schemaIsChanged = false;
			this.currentDataTable = this.tables[this.tableCounter];
			this.hasRows = this.currentDataTable.Rows.Count > 0;
			this.ReaderIsInvalid = false;
			this.listener = new DataTableReaderListener(this);
		}

		/// <summary>Closes the current <see cref="T:System.Data.DataTableReader" />.</summary>
		// Token: 0x06000DE4 RID: 3556 RVA: 0x00073E90 File Offset: 0x00073290
		public override void Close()
		{
			if (!this.isOpen)
			{
				return;
			}
			if (this.listener != null)
			{
				this.listener.CleanUp();
			}
			this.listener = null;
			this.schemaTable = null;
			this.isOpen = false;
		}

		/// <summary>Returns a <see cref="T:System.Data.DataTable" /> that describes the column metadata of the <see cref="T:System.Data.DataTableReader" />.</summary>
		/// <returns>A <see cref="T:System.Data.DataTable" /> that describes the column metadata.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Data.DataTableReader" /> is closed.</exception>
		// Token: 0x06000DE5 RID: 3557 RVA: 0x00073ED0 File Offset: 0x000732D0
		public override DataTable GetSchemaTable()
		{
			this.ValidateOpen("GetSchemaTable");
			this.ValidateReader();
			if (this.schemaTable == null)
			{
				this.schemaTable = DataTableReader.GetSchemaTableFromDataTable(this.currentDataTable);
			}
			return this.schemaTable;
		}

		/// <summary>Advances the <see cref="T:System.Data.DataTableReader" /> to the next result set, if any.</summary>
		/// <returns>
		///   <see langword="true" /> if there was another result set; otherwise <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to navigate within a closed <see cref="T:System.Data.DataTableReader" />.</exception>
		// Token: 0x06000DE6 RID: 3558 RVA: 0x00073F10 File Offset: 0x00073310
		public override bool NextResult()
		{
			this.ValidateOpen("NextResult");
			if (this.tableCounter == this.tables.Length - 1)
			{
				return false;
			}
			DataTable[] array = this.tables;
			int num = this.tableCounter + 1;
			this.tableCounter = num;
			this.currentDataTable = array[num];
			if (this.listener != null)
			{
				this.listener.UpdataTable(this.currentDataTable);
			}
			this.schemaTable = null;
			this.rowCounter = -1;
			this.currentRowRemoved = false;
			this.reachEORows = false;
			this.schemaIsChanged = false;
			this.started = false;
			this.ReaderIsInvalid = false;
			this.tableCleared = false;
			this.hasRows = this.currentDataTable.Rows.Count > 0;
			return true;
		}

		/// <summary>Advances the <see cref="T:System.Data.DataTableReader" /> to the next record.</summary>
		/// <returns>
		///   <see langword="true" /> if there was another row to read; otherwise <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see cref="T:System.Data.DataTableReader" /> .</exception>
		// Token: 0x06000DE7 RID: 3559 RVA: 0x00073FC8 File Offset: 0x000733C8
		public override bool Read()
		{
			if (!this.started)
			{
				this.started = true;
			}
			this.ValidateOpen("Read");
			this.ValidateReader();
			if (this.reachEORows)
			{
				return false;
			}
			if (this.rowCounter >= this.currentDataTable.Rows.Count - 1)
			{
				this.reachEORows = true;
				if (this.listener != null)
				{
					this.listener.CleanUp();
				}
				return false;
			}
			this.rowCounter++;
			this.ValidateRow(this.rowCounter);
			this.currentDataRow = this.currentDataTable.Rows[this.rowCounter];
			while (this.currentDataRow.RowState == DataRowState.Deleted)
			{
				this.rowCounter++;
				if (this.rowCounter == this.currentDataTable.Rows.Count)
				{
					this.reachEORows = true;
					if (this.listener != null)
					{
						this.listener.CleanUp();
					}
					return false;
				}
				this.ValidateRow(this.rowCounter);
				this.currentDataRow = this.currentDataTable.Rows[this.rowCounter];
			}
			if (this.currentRowRemoved)
			{
				this.currentRowRemoved = false;
			}
			return true;
		}

		/// <summary>The depth of nesting for the current row of the <see cref="T:System.Data.DataTableReader" />.</summary>
		/// <returns>The depth of nesting for the current row; always zero.</returns>
		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x000740F8 File Offset: 0x000734F8
		public override int Depth
		{
			get
			{
				this.ValidateOpen("Depth");
				this.ValidateReader();
				return 0;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Data.DataTableReader" /> is closed.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Data.DataTableReader" /> is closed; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x00074118 File Offset: 0x00073518
		public override bool IsClosed
		{
			get
			{
				return !this.isOpen;
			}
		}

		/// <summary>Gets the number of rows inserted, changed, or deleted by execution of the SQL statement.</summary>
		/// <returns>The <see cref="T:System.Data.DataTableReader" /> does not support this property and always returns 0.</returns>
		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x00074130 File Offset: 0x00073530
		public override int RecordsAffected
		{
			get
			{
				this.ValidateReader();
				return 0;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Data.DataTableReader" /> contains one or more rows.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Data.DataTableReader" /> contains one or more rows; otherwise <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to retrieve information about a closed <see cref="T:System.Data.DataTableReader" />.</exception>
		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000DEB RID: 3563 RVA: 0x00074144 File Offset: 0x00073544
		public override bool HasRows
		{
			get
			{
				this.ValidateOpen("HasRows");
				this.ValidateReader();
				return this.hasRows;
			}
		}

		/// <summary>Gets the value of the specified column in its native format given the column ordinal.</summary>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		/// <returns>The value of the specified column in its native format.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		// Token: 0x17000200 RID: 512
		public override object this[int ordinal]
		{
			get
			{
				this.ValidateOpen("Item");
				this.ValidateReader();
				if (this.currentDataRow == null || this.currentDataRow.RowState == DataRowState.Deleted)
				{
					this.ReaderIsInvalid = true;
					throw ExceptionBuilder.InvalidDataTableReader(this.currentDataTable.TableName);
				}
				object obj;
				try
				{
					obj = this.currentDataRow[ordinal];
				}
				catch (IndexOutOfRangeException ex)
				{
					ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
					throw ExceptionBuilder.ArgumentOutOfRange("ordinal");
				}
				return obj;
			}
		}

		/// <summary>Gets the value of the specified column in its native format given the column name.</summary>
		/// <param name="name">The name of the column.</param>
		/// <returns>The value of the specified column in its native format.</returns>
		/// <exception cref="T:System.ArgumentException">The name specified is not a valid column name.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see cref="T:System.Data.DataTableReader" />.</exception>
		// Token: 0x17000201 RID: 513
		public override object this[string name]
		{
			get
			{
				this.ValidateOpen("Item");
				this.ValidateReader();
				if (this.currentDataRow == null || this.currentDataRow.RowState == DataRowState.Deleted)
				{
					this.ReaderIsInvalid = true;
					throw ExceptionBuilder.InvalidDataTableReader(this.currentDataTable.TableName);
				}
				return this.currentDataRow[name];
			}
		}

		/// <summary>Returns the number of columns in the current row.</summary>
		/// <returns>When not positioned in a valid result set, 0; otherwise the number of columns in the current row.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to retrieve the field count in a closed <see cref="T:System.Data.DataTableReader" />.</exception>
		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x00074250 File Offset: 0x00073650
		public override int FieldCount
		{
			get
			{
				this.ValidateOpen("FieldCount");
				this.ValidateReader();
				return this.currentDataTable.Columns.Count;
			}
		}

		/// <summary>Gets the type of the specified column in provider-specific format.</summary>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		/// <returns>The <see cref="T:System.Type" /> that is the data type of the object.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see cref="T:System.Data.DataTableReader" />.</exception>
		// Token: 0x06000DEF RID: 3567 RVA: 0x00074280 File Offset: 0x00073680
		public override Type GetProviderSpecificFieldType(int ordinal)
		{
			this.ValidateOpen("GetProviderSpecificFieldType");
			this.ValidateReader();
			return this.GetFieldType(ordinal);
		}

		/// <summary>Gets the value of the specified column in provider-specific format.</summary>
		/// <param name="ordinal">The zero-based number of the column whose value is retrieved.</param>
		/// <returns>The value of the specified column in provider-specific format.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see cref="T:System.Data.DataTableReader" /></exception>
		// Token: 0x06000DF0 RID: 3568 RVA: 0x000742A8 File Offset: 0x000736A8
		public override object GetProviderSpecificValue(int ordinal)
		{
			this.ValidateOpen("GetProviderSpecificValue");
			this.ValidateReader();
			return this.GetValue(ordinal);
		}

		/// <summary>Fills the supplied array with provider-specific type information for all the columns in the <see cref="T:System.Data.DataTableReader" />.</summary>
		/// <param name="values">An array of objects to be filled in with type information for the columns in the <see cref="T:System.Data.DataTableReader" />.</param>
		/// <returns>The number of column values copied into the array.</returns>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see cref="T:System.Data.DataTableReader" />.</exception>
		// Token: 0x06000DF1 RID: 3569 RVA: 0x000742D0 File Offset: 0x000736D0
		public override int GetProviderSpecificValues(object[] values)
		{
			this.ValidateOpen("GetProviderSpecificValues");
			this.ValidateReader();
			return this.GetValues(values);
		}

		/// <summary>Gets the value of the specified column as a <see cref="T:System.Boolean" />.</summary>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		/// <returns>The value of the specified column.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see cref="T:System.Data.DataTableReader" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The specified column does not contain a <see langword="Boolean" />.</exception>
		// Token: 0x06000DF2 RID: 3570 RVA: 0x000742F8 File Offset: 0x000736F8
		public override bool GetBoolean(int ordinal)
		{
			this.ValidateState("GetBoolean");
			this.ValidateReader();
			bool flag;
			try
			{
				flag = (bool)this.currentDataRow[ordinal];
			}
			catch (IndexOutOfRangeException ex)
			{
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				throw ExceptionBuilder.ArgumentOutOfRange("ordinal");
			}
			return flag;
		}

		/// <summary>Gets the value of the specified column as a byte.</summary>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		/// <returns>The value of the specified column.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see langword="DataTableReader" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The specified column does not contain a byte.</exception>
		// Token: 0x06000DF3 RID: 3571 RVA: 0x0007435C File Offset: 0x0007375C
		public override byte GetByte(int ordinal)
		{
			this.ValidateState("GetByte");
			this.ValidateReader();
			byte b;
			try
			{
				b = (byte)this.currentDataRow[ordinal];
			}
			catch (IndexOutOfRangeException ex)
			{
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				throw ExceptionBuilder.ArgumentOutOfRange("ordinal");
			}
			return b;
		}

		/// <summary>Reads a stream of bytes starting at the specified column offset into the buffer as an array starting at the specified buffer offset.</summary>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		/// <param name="dataIndex">The index within the field from which to start the read operation.</param>
		/// <param name="buffer">The buffer into which to read the stream of bytes.</param>
		/// <param name="bufferIndex">The index within the buffer at which to start placing the data.</param>
		/// <param name="length">The maximum length to copy into the buffer.</param>
		/// <returns>The actual number of bytes read.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see langword="DataTableReader" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The specified column does not contain a byte array.</exception>
		// Token: 0x06000DF4 RID: 3572 RVA: 0x000743C0 File Offset: 0x000737C0
		public override long GetBytes(int ordinal, long dataIndex, byte[] buffer, int bufferIndex, int length)
		{
			this.ValidateState("GetBytes");
			this.ValidateReader();
			byte[] array;
			try
			{
				array = (byte[])this.currentDataRow[ordinal];
			}
			catch (IndexOutOfRangeException ex)
			{
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				throw ExceptionBuilder.ArgumentOutOfRange("ordinal");
			}
			if (buffer == null)
			{
				return (long)array.Length;
			}
			int num = (int)dataIndex;
			int num2 = Math.Min(array.Length - num, length);
			if (num < 0)
			{
				throw ADP.InvalidSourceBufferIndex(array.Length, (long)num, "dataIndex");
			}
			if (bufferIndex < 0 || (bufferIndex > 0 && bufferIndex >= buffer.Length))
			{
				throw ADP.InvalidDestinationBufferIndex(buffer.Length, bufferIndex, "bufferIndex");
			}
			if (0 < num2)
			{
				Array.Copy(array, dataIndex, buffer, (long)bufferIndex, (long)num2);
			}
			else
			{
				if (length < 0)
				{
					throw ADP.InvalidDataLength((long)length);
				}
				num2 = 0;
			}
			return (long)num2;
		}

		/// <summary>Gets the value of the specified column as a character.</summary>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		/// <returns>The value of the column.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see langword="DataTableReader" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The specified field does not contain a character.</exception>
		// Token: 0x06000DF5 RID: 3573 RVA: 0x00074494 File Offset: 0x00073894
		public override char GetChar(int ordinal)
		{
			this.ValidateState("GetChar");
			this.ValidateReader();
			char c;
			try
			{
				c = (char)this.currentDataRow[ordinal];
			}
			catch (IndexOutOfRangeException ex)
			{
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				throw ExceptionBuilder.ArgumentOutOfRange("ordinal");
			}
			return c;
		}

		/// <summary>Returns the value of the specified column as a character array.</summary>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		/// <param name="dataIndex">The index within the field from which to start the read operation.</param>
		/// <param name="buffer">The buffer into which to read the stream of chars.</param>
		/// <param name="bufferIndex">The index within the buffer at which to start placing the data.</param>
		/// <param name="length">The maximum length to copy into the buffer.</param>
		/// <returns>The actual number of characters read.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see langword="DataTableReader" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The specified column does not contain a character array.</exception>
		// Token: 0x06000DF6 RID: 3574 RVA: 0x000744F8 File Offset: 0x000738F8
		public override long GetChars(int ordinal, long dataIndex, char[] buffer, int bufferIndex, int length)
		{
			this.ValidateState("GetChars");
			this.ValidateReader();
			char[] array;
			try
			{
				array = (char[])this.currentDataRow[ordinal];
			}
			catch (IndexOutOfRangeException ex)
			{
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				throw ExceptionBuilder.ArgumentOutOfRange("ordinal");
			}
			if (buffer == null)
			{
				return (long)array.Length;
			}
			int num = (int)dataIndex;
			int num2 = Math.Min(array.Length - num, length);
			if (num < 0)
			{
				throw ADP.InvalidSourceBufferIndex(array.Length, (long)num, "dataIndex");
			}
			if (bufferIndex < 0 || (bufferIndex > 0 && bufferIndex >= buffer.Length))
			{
				throw ADP.InvalidDestinationBufferIndex(buffer.Length, bufferIndex, "bufferIndex");
			}
			if (0 < num2)
			{
				Array.Copy(array, dataIndex, buffer, (long)bufferIndex, (long)num2);
			}
			else
			{
				if (length < 0)
				{
					throw ADP.InvalidDataLength((long)length);
				}
				num2 = 0;
			}
			return (long)num2;
		}

		/// <summary>Gets a string representing the data type of the specified column.</summary>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		/// <returns>A string representing the column's data type.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see cref="T:System.Data.DataTableReader" />.</exception>
		// Token: 0x06000DF7 RID: 3575 RVA: 0x000745CC File Offset: 0x000739CC
		public override string GetDataTypeName(int ordinal)
		{
			this.ValidateOpen("GetDataTypeName");
			this.ValidateReader();
			return this.GetFieldType(ordinal).Name;
		}

		/// <summary>Gets the value of the specified column as a <see cref="T:System.DateTime" /> object.</summary>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		/// <returns>The value of the specified column.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see langword="DataTableReader" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The specified column does not contain a DateTime value.</exception>
		// Token: 0x06000DF8 RID: 3576 RVA: 0x000745F8 File Offset: 0x000739F8
		public override DateTime GetDateTime(int ordinal)
		{
			this.ValidateState("GetDateTime");
			this.ValidateReader();
			DateTime dateTime;
			try
			{
				dateTime = (DateTime)this.currentDataRow[ordinal];
			}
			catch (IndexOutOfRangeException ex)
			{
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				throw ExceptionBuilder.ArgumentOutOfRange("ordinal");
			}
			return dateTime;
		}

		/// <summary>Gets the value of the specified column as a <see cref="T:System.Decimal" />.</summary>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		/// <returns>The value of the specified column.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see langword="DataTableReader" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The specified column does not contain a <see langword="Decimal" /> value.</exception>
		// Token: 0x06000DF9 RID: 3577 RVA: 0x0007465C File Offset: 0x00073A5C
		public override decimal GetDecimal(int ordinal)
		{
			this.ValidateState("GetDecimal");
			this.ValidateReader();
			decimal num;
			try
			{
				num = (decimal)this.currentDataRow[ordinal];
			}
			catch (IndexOutOfRangeException ex)
			{
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				throw ExceptionBuilder.ArgumentOutOfRange("ordinal");
			}
			return num;
		}

		/// <summary>Gets the value of the column as a double-precision floating point number.</summary>
		/// <param name="ordinal">The zero-based ordinal of the column.</param>
		/// <returns>The value of the specified column.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see langword="DataTableReader" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The specified column does not contain a double-precision floating point number.</exception>
		// Token: 0x06000DFA RID: 3578 RVA: 0x000746C0 File Offset: 0x00073AC0
		public override double GetDouble(int ordinal)
		{
			this.ValidateState("GetDouble");
			this.ValidateReader();
			double num;
			try
			{
				num = (double)this.currentDataRow[ordinal];
			}
			catch (IndexOutOfRangeException ex)
			{
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				throw ExceptionBuilder.ArgumentOutOfRange("ordinal");
			}
			return num;
		}

		/// <summary>Gets the <see cref="T:System.Type" /> that is the data type of the object.</summary>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		/// <returns>The <see cref="T:System.Type" /> that is the data type of the object.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see cref="T:System.Data.DataTableReader" /> .</exception>
		// Token: 0x06000DFB RID: 3579 RVA: 0x00074724 File Offset: 0x00073B24
		public override Type GetFieldType(int ordinal)
		{
			this.ValidateOpen("GetFieldType");
			this.ValidateReader();
			Type dataType;
			try
			{
				dataType = this.currentDataTable.Columns[ordinal].DataType;
			}
			catch (IndexOutOfRangeException ex)
			{
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				throw ExceptionBuilder.ArgumentOutOfRange("ordinal");
			}
			return dataType;
		}

		/// <summary>Gets the value of the specified column as a single-precision floating point number.</summary>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		/// <returns>The value of the column.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see cref="T:System.Data.DataTableReader" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The specified column does not contain a single-precision floating point number.</exception>
		// Token: 0x06000DFC RID: 3580 RVA: 0x0007478C File Offset: 0x00073B8C
		public override float GetFloat(int ordinal)
		{
			this.ValidateState("GetFloat");
			this.ValidateReader();
			float num;
			try
			{
				num = (float)this.currentDataRow[ordinal];
			}
			catch (IndexOutOfRangeException ex)
			{
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				throw ExceptionBuilder.ArgumentOutOfRange("ordinal");
			}
			return num;
		}

		/// <summary>Gets the value of the specified column as a globally-unique identifier (GUID).</summary>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		/// <returns>The value of the specified column.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see cref="T:System.Data.DataTableReader" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The specified column does not contain a GUID.</exception>
		// Token: 0x06000DFD RID: 3581 RVA: 0x000747F0 File Offset: 0x00073BF0
		public override Guid GetGuid(int ordinal)
		{
			this.ValidateState("GetGuid");
			this.ValidateReader();
			Guid guid;
			try
			{
				guid = (Guid)this.currentDataRow[ordinal];
			}
			catch (IndexOutOfRangeException ex)
			{
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				throw ExceptionBuilder.ArgumentOutOfRange("ordinal");
			}
			return guid;
		}

		/// <summary>Gets the value of the specified column as a 16-bit signed integer.</summary>
		/// <param name="ordinal">The zero-based column ordinal</param>
		/// <returns>The value of the specified column.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see cref="T:System.Data.DataTableReader" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The specified column does not contain a 16-bit signed integer.</exception>
		// Token: 0x06000DFE RID: 3582 RVA: 0x00074854 File Offset: 0x00073C54
		public override short GetInt16(int ordinal)
		{
			this.ValidateState("GetInt16");
			this.ValidateReader();
			short num;
			try
			{
				num = (short)this.currentDataRow[ordinal];
			}
			catch (IndexOutOfRangeException ex)
			{
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				throw ExceptionBuilder.ArgumentOutOfRange("ordinal");
			}
			return num;
		}

		/// <summary>Gets the value of the specified column as a 32-bit signed integer.</summary>
		/// <param name="ordinal">The zero-based column ordinal</param>
		/// <returns>The value of the specified column.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see cref="T:System.Data.DataTableReader" /> .</exception>
		/// <exception cref="T:System.InvalidCastException">The specified column does not contain a 32-bit signed integer value.</exception>
		// Token: 0x06000DFF RID: 3583 RVA: 0x000748B8 File Offset: 0x00073CB8
		public override int GetInt32(int ordinal)
		{
			this.ValidateState("GetInt32");
			this.ValidateReader();
			int num;
			try
			{
				num = (int)this.currentDataRow[ordinal];
			}
			catch (IndexOutOfRangeException ex)
			{
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				throw ExceptionBuilder.ArgumentOutOfRange("ordinal");
			}
			return num;
		}

		/// <summary>Gets the value of the specified column as a 64-bit signed integer.</summary>
		/// <param name="ordinal">The zero-based column ordinal</param>
		/// <returns>The value of the specified column.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see cref="T:System.Data.DataTableReader" /> .</exception>
		/// <exception cref="T:System.InvalidCastException">The specified column does not contain a 64-bit signed integer value.</exception>
		// Token: 0x06000E00 RID: 3584 RVA: 0x0007491C File Offset: 0x00073D1C
		public override long GetInt64(int ordinal)
		{
			this.ValidateState("GetInt64");
			this.ValidateReader();
			long num;
			try
			{
				num = (long)this.currentDataRow[ordinal];
			}
			catch (IndexOutOfRangeException ex)
			{
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				throw ExceptionBuilder.ArgumentOutOfRange("ordinal");
			}
			return num;
		}

		/// <summary>Gets the value of the specified column as a <see cref="T:System.String" />.</summary>
		/// <param name="ordinal">The zero-based column ordinal</param>
		/// <returns>The name of the specified column.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see cref="T:System.Data.DataTableReader" />.</exception>
		// Token: 0x06000E01 RID: 3585 RVA: 0x00074980 File Offset: 0x00073D80
		public override string GetName(int ordinal)
		{
			this.ValidateOpen("GetName");
			this.ValidateReader();
			string columnName;
			try
			{
				columnName = this.currentDataTable.Columns[ordinal].ColumnName;
			}
			catch (IndexOutOfRangeException ex)
			{
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				throw ExceptionBuilder.ArgumentOutOfRange("ordinal");
			}
			return columnName;
		}

		/// <summary>Gets the column ordinal, given the name of the column.</summary>
		/// <param name="name">The name of the column.</param>
		/// <returns>The zero-based column ordinal.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see cref="T:System.Data.DataTableReader" />.</exception>
		/// <exception cref="T:System.ArgumentException">The name specified is not a valid column name.</exception>
		// Token: 0x06000E02 RID: 3586 RVA: 0x000749E8 File Offset: 0x00073DE8
		public override int GetOrdinal(string name)
		{
			this.ValidateOpen("GetOrdinal");
			this.ValidateReader();
			DataColumn dataColumn = this.currentDataTable.Columns[name];
			if (dataColumn != null)
			{
				return dataColumn.Ordinal;
			}
			throw ExceptionBuilder.ColumnNotInTheTable(name, this.currentDataTable.TableName);
		}

		/// <summary>Gets the value of the specified column as a string.</summary>
		/// <param name="ordinal">The zero-based column ordinal</param>
		/// <returns>The value of the specified column.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see cref="T:System.Data.DataTableReader" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The specified column does not contain a string.</exception>
		// Token: 0x06000E03 RID: 3587 RVA: 0x00074A34 File Offset: 0x00073E34
		public override string GetString(int ordinal)
		{
			this.ValidateState("GetString");
			this.ValidateReader();
			string text;
			try
			{
				text = (string)this.currentDataRow[ordinal];
			}
			catch (IndexOutOfRangeException ex)
			{
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				throw ExceptionBuilder.ArgumentOutOfRange("ordinal");
			}
			return text;
		}

		/// <summary>Gets the value of the specified column in its native format.</summary>
		/// <param name="ordinal">The zero-based column ordinal</param>
		/// <returns>The value of the specified column. This method returns <see langword="DBNull" /> for null columns.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access columns in a closed <see cref="T:System.Data.DataTableReader" /> .</exception>
		// Token: 0x06000E04 RID: 3588 RVA: 0x00074A98 File Offset: 0x00073E98
		public override object GetValue(int ordinal)
		{
			this.ValidateState("GetValue");
			this.ValidateReader();
			object obj;
			try
			{
				obj = this.currentDataRow[ordinal];
			}
			catch (IndexOutOfRangeException ex)
			{
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				throw ExceptionBuilder.ArgumentOutOfRange("ordinal");
			}
			return obj;
		}

		/// <summary>Populates an array of objects with the column values of the current row.</summary>
		/// <param name="values">An array of <see cref="T:System.Object" /> into which to copy the column values from the <see cref="T:System.Data.DataTableReader" />.</param>
		/// <returns>The number of column values copied into the array.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see cref="T:System.Data.DataTableReader" /> .</exception>
		// Token: 0x06000E05 RID: 3589 RVA: 0x00074AF8 File Offset: 0x00073EF8
		public override int GetValues(object[] values)
		{
			this.ValidateState("GetValues");
			this.ValidateReader();
			if (values == null)
			{
				throw ExceptionBuilder.ArgumentNull("values");
			}
			Array.Copy(this.currentDataRow.ItemArray, values, (this.currentDataRow.ItemArray.Length > values.Length) ? values.Length : this.currentDataRow.ItemArray.Length);
			if (this.currentDataRow.ItemArray.Length <= values.Length)
			{
				return this.currentDataRow.ItemArray.Length;
			}
			return values.Length;
		}

		/// <summary>Gets a value that indicates whether the column contains non-existent or missing values.</summary>
		/// <param name="ordinal">The zero-based column ordinal</param>
		/// <returns>
		///   <see langword="true" /> if the specified column value is equivalent to <see cref="T:System.DBNull" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The index passed was outside the range of 0 to <see cref="P:System.Data.DataTableReader.FieldCount" /> - 1.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to retrieve data from a deleted row.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see cref="T:System.Data.DataTableReader" /> .</exception>
		// Token: 0x06000E06 RID: 3590 RVA: 0x00074B7C File Offset: 0x00073F7C
		public override bool IsDBNull(int ordinal)
		{
			this.ValidateState("IsDBNull");
			this.ValidateReader();
			bool flag;
			try
			{
				flag = this.currentDataRow.IsNull(ordinal);
			}
			catch (IndexOutOfRangeException ex)
			{
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				throw ExceptionBuilder.ArgumentOutOfRange("ordinal");
			}
			return flag;
		}

		/// <summary>Returns an enumerator that can be used to iterate through the item collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> object that represents the item collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to read or access a column in a closed <see cref="T:System.Data.DataTableReader" />.</exception>
		// Token: 0x06000E07 RID: 3591 RVA: 0x00074BDC File Offset: 0x00073FDC
		public override IEnumerator GetEnumerator()
		{
			this.ValidateOpen("GetEnumerator");
			return new DbEnumerator(this);
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x00074BFC File Offset: 0x00073FFC
		internal static DataTable GetSchemaTableFromDataTable(DataTable table)
		{
			if (table == null)
			{
				throw ExceptionBuilder.ArgumentNull("DataTable");
			}
			DataTable dataTable = new DataTable("SchemaTable");
			dataTable.Locale = CultureInfo.InvariantCulture;
			DataColumn dataColumn = new DataColumn(SchemaTableColumn.ColumnName, typeof(string));
			DataColumn dataColumn2 = new DataColumn(SchemaTableColumn.ColumnOrdinal, typeof(int));
			DataColumn dataColumn3 = new DataColumn(SchemaTableColumn.ColumnSize, typeof(int));
			DataColumn dataColumn4 = new DataColumn(SchemaTableColumn.NumericPrecision, typeof(short));
			DataColumn dataColumn5 = new DataColumn(SchemaTableColumn.NumericScale, typeof(short));
			DataColumn dataColumn6 = new DataColumn(SchemaTableColumn.DataType, typeof(Type));
			DataColumn dataColumn7 = new DataColumn(SchemaTableColumn.ProviderType, typeof(int));
			DataColumn dataColumn8 = new DataColumn(SchemaTableColumn.IsLong, typeof(bool));
			DataColumn dataColumn9 = new DataColumn(SchemaTableColumn.AllowDBNull, typeof(bool));
			DataColumn dataColumn10 = new DataColumn(SchemaTableOptionalColumn.IsReadOnly, typeof(bool));
			DataColumn dataColumn11 = new DataColumn(SchemaTableOptionalColumn.IsRowVersion, typeof(bool));
			DataColumn dataColumn12 = new DataColumn(SchemaTableColumn.IsUnique, typeof(bool));
			DataColumn dataColumn13 = new DataColumn(SchemaTableColumn.IsKey, typeof(bool));
			DataColumn dataColumn14 = new DataColumn(SchemaTableOptionalColumn.IsAutoIncrement, typeof(bool));
			DataColumn dataColumn15 = new DataColumn(SchemaTableColumn.BaseSchemaName, typeof(string));
			DataColumn dataColumn16 = new DataColumn(SchemaTableOptionalColumn.BaseCatalogName, typeof(string));
			DataColumn dataColumn17 = new DataColumn(SchemaTableColumn.BaseTableName, typeof(string));
			DataColumn dataColumn18 = new DataColumn(SchemaTableColumn.BaseColumnName, typeof(string));
			DataColumn dataColumn19 = new DataColumn(SchemaTableOptionalColumn.AutoIncrementSeed, typeof(long));
			DataColumn dataColumn20 = new DataColumn(SchemaTableOptionalColumn.AutoIncrementStep, typeof(long));
			DataColumn dataColumn21 = new DataColumn(SchemaTableOptionalColumn.DefaultValue, typeof(object));
			DataColumn dataColumn22 = new DataColumn(SchemaTableOptionalColumn.Expression, typeof(string));
			DataColumn dataColumn23 = new DataColumn(SchemaTableOptionalColumn.ColumnMapping, typeof(MappingType));
			DataColumn dataColumn24 = new DataColumn(SchemaTableOptionalColumn.BaseTableNamespace, typeof(string));
			DataColumn dataColumn25 = new DataColumn(SchemaTableOptionalColumn.BaseColumnNamespace, typeof(string));
			dataColumn3.DefaultValue = -1;
			if (table.DataSet != null)
			{
				dataColumn16.DefaultValue = table.DataSet.DataSetName;
			}
			dataColumn17.DefaultValue = table.TableName;
			dataColumn24.DefaultValue = table.Namespace;
			dataColumn11.DefaultValue = false;
			dataColumn8.DefaultValue = false;
			dataColumn10.DefaultValue = false;
			dataColumn13.DefaultValue = false;
			dataColumn14.DefaultValue = false;
			dataColumn19.DefaultValue = 0;
			dataColumn20.DefaultValue = 1;
			dataTable.Columns.Add(dataColumn);
			dataTable.Columns.Add(dataColumn2);
			dataTable.Columns.Add(dataColumn3);
			dataTable.Columns.Add(dataColumn4);
			dataTable.Columns.Add(dataColumn5);
			dataTable.Columns.Add(dataColumn6);
			dataTable.Columns.Add(dataColumn7);
			dataTable.Columns.Add(dataColumn8);
			dataTable.Columns.Add(dataColumn9);
			dataTable.Columns.Add(dataColumn10);
			dataTable.Columns.Add(dataColumn11);
			dataTable.Columns.Add(dataColumn12);
			dataTable.Columns.Add(dataColumn13);
			dataTable.Columns.Add(dataColumn14);
			dataTable.Columns.Add(dataColumn16);
			dataTable.Columns.Add(dataColumn15);
			dataTable.Columns.Add(dataColumn17);
			dataTable.Columns.Add(dataColumn18);
			dataTable.Columns.Add(dataColumn19);
			dataTable.Columns.Add(dataColumn20);
			dataTable.Columns.Add(dataColumn21);
			dataTable.Columns.Add(dataColumn22);
			dataTable.Columns.Add(dataColumn23);
			dataTable.Columns.Add(dataColumn24);
			dataTable.Columns.Add(dataColumn25);
			foreach (object obj in table.Columns)
			{
				DataColumn dataColumn26 = (DataColumn)obj;
				DataRow dataRow = dataTable.NewRow();
				dataRow[dataColumn] = dataColumn26.ColumnName;
				dataRow[dataColumn2] = dataColumn26.Ordinal;
				dataRow[dataColumn6] = dataColumn26.DataType;
				if (dataColumn26.DataType == typeof(string))
				{
					dataRow[dataColumn3] = dataColumn26.MaxLength;
				}
				dataRow[dataColumn9] = dataColumn26.AllowDBNull;
				dataRow[dataColumn10] = dataColumn26.ReadOnly;
				dataRow[dataColumn12] = dataColumn26.Unique;
				if (dataColumn26.AutoIncrement)
				{
					dataRow[dataColumn14] = true;
					dataRow[dataColumn19] = dataColumn26.AutoIncrementSeed;
					dataRow[dataColumn20] = dataColumn26.AutoIncrementStep;
				}
				if (dataColumn26.DefaultValue != DBNull.Value)
				{
					dataRow[dataColumn21] = dataColumn26.DefaultValue;
				}
				if (dataColumn26.Expression.Length != 0)
				{
					bool flag = false;
					DataColumn[] dependency = dataColumn26.DataExpression.GetDependency();
					for (int i = 0; i < dependency.Length; i++)
					{
						if (dependency[i].Table != table)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						dataRow[dataColumn22] = dataColumn26.Expression;
					}
				}
				dataRow[dataColumn23] = dataColumn26.ColumnMapping;
				dataRow[dataColumn18] = dataColumn26.ColumnName;
				dataRow[dataColumn25] = dataColumn26.Namespace;
				dataTable.Rows.Add(dataRow);
			}
			foreach (DataColumn dataColumn27 in table.PrimaryKey)
			{
				dataTable.Rows[dataColumn27.Ordinal][dataColumn13] = true;
			}
			dataTable.AcceptChanges();
			return dataTable;
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x00075254 File Offset: 0x00074654
		private void ValidateOpen(string caller)
		{
			if (!this.isOpen)
			{
				throw ADP.DataReaderClosed(caller);
			}
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x00075270 File Offset: 0x00074670
		private void ValidateReader()
		{
			if (this.ReaderIsInvalid)
			{
				throw ExceptionBuilder.InvalidDataTableReader(this.currentDataTable.TableName);
			}
			if (this.IsSchemaChanged)
			{
				throw ExceptionBuilder.DataTableReaderSchemaIsInvalid(this.currentDataTable.TableName);
			}
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x000752B0 File Offset: 0x000746B0
		private void ValidateState(string caller)
		{
			this.ValidateOpen(caller);
			if (this.tableCleared)
			{
				throw ExceptionBuilder.EmptyDataTableReader(this.currentDataTable.TableName);
			}
			if (this.currentDataRow == null || this.currentDataTable == null)
			{
				this.ReaderIsInvalid = true;
				throw ExceptionBuilder.InvalidDataTableReader(this.currentDataTable.TableName);
			}
			if (this.currentDataRow.RowState == DataRowState.Deleted || this.currentDataRow.RowState == DataRowState.Detached || this.currentRowRemoved)
			{
				throw ExceptionBuilder.InvalidCurrentRowInDataTableReader();
			}
			if (0 > this.rowCounter || this.currentDataTable.Rows.Count <= this.rowCounter)
			{
				this.ReaderIsInvalid = true;
				throw ExceptionBuilder.InvalidDataTableReader(this.currentDataTable.TableName);
			}
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x00075368 File Offset: 0x00074768
		private void ValidateRow(int rowPosition)
		{
			if (this.ReaderIsInvalid)
			{
				throw ExceptionBuilder.InvalidDataTableReader(this.currentDataTable.TableName);
			}
			if (0 > rowPosition || this.currentDataTable.Rows.Count <= rowPosition)
			{
				this.ReaderIsInvalid = true;
				throw ExceptionBuilder.InvalidDataTableReader(this.currentDataTable.TableName);
			}
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x000753C0 File Offset: 0x000747C0
		internal void SchemaChanged()
		{
			this.IsSchemaChanged = true;
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x000753D4 File Offset: 0x000747D4
		internal void DataTableCleared()
		{
			if (!this.started)
			{
				return;
			}
			this.rowCounter = -1;
			if (!this.reachEORows)
			{
				this.currentRowRemoved = true;
			}
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x00075400 File Offset: 0x00074800
		internal void DataChanged(DataRowChangeEventArgs args)
		{
			if (!this.started || (this.rowCounter == -1 && !this.tableCleared))
			{
				return;
			}
			DataRowAction action = args.Action;
			if (action <= DataRowAction.Rollback)
			{
				if (action != DataRowAction.Delete && action != DataRowAction.Rollback)
				{
					return;
				}
			}
			else if (action != DataRowAction.Commit)
			{
				if (action != DataRowAction.Add)
				{
					return;
				}
				this.ValidateRow(this.rowCounter + 1);
				if (this.currentDataRow == this.currentDataTable.Rows[this.rowCounter + 1])
				{
					this.rowCounter++;
					return;
				}
				return;
			}
			if (args.Row.RowState == DataRowState.Detached)
			{
				if (args.Row != this.currentDataRow)
				{
					if (this.rowCounter != 0)
					{
						this.ValidateRow(this.rowCounter - 1);
						if (this.currentDataRow == this.currentDataTable.Rows[this.rowCounter - 1])
						{
							this.rowCounter--;
							return;
						}
					}
				}
				else
				{
					this.currentRowRemoved = true;
					if (this.rowCounter > 0)
					{
						this.rowCounter--;
						this.currentDataRow = this.currentDataTable.Rows[this.rowCounter];
						return;
					}
					this.rowCounter = -1;
					this.currentDataRow = null;
				}
			}
		}

		// Token: 0x04000406 RID: 1030
		private readonly DataTable[] tables;

		// Token: 0x04000407 RID: 1031
		private bool isOpen = true;

		// Token: 0x04000408 RID: 1032
		private DataTable schemaTable;

		// Token: 0x04000409 RID: 1033
		private int tableCounter = -1;

		// Token: 0x0400040A RID: 1034
		private int rowCounter = -1;

		// Token: 0x0400040B RID: 1035
		private DataTable currentDataTable;

		// Token: 0x0400040C RID: 1036
		private DataRow currentDataRow;

		// Token: 0x0400040D RID: 1037
		private bool hasRows = true;

		// Token: 0x0400040E RID: 1038
		private bool reachEORows;

		// Token: 0x0400040F RID: 1039
		private bool currentRowRemoved;

		// Token: 0x04000410 RID: 1040
		private bool schemaIsChanged;

		// Token: 0x04000411 RID: 1041
		private bool started;

		// Token: 0x04000412 RID: 1042
		private bool readerIsInvalid;

		// Token: 0x04000413 RID: 1043
		private DataTableReaderListener listener;

		// Token: 0x04000414 RID: 1044
		private bool tableCleared;
	}
}
