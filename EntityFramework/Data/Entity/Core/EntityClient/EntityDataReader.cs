using System;
using System.Collections;
using System.ComponentModel;
using System.Data.Common;
using System.Data.Entity.Core.Common;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Entity.Core.EntityClient
{
	/// <summary>
	/// A data reader class for the entity client provider
	/// </summary>
	// Token: 0x0200033C RID: 828
	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix")]
	[SuppressMessage("Microsoft.Design", "CA1010:CollectionsShouldImplementGenericInterface")]
	public class EntityDataReader : DbDataReader, IExtendedDataRecord, IDataRecord
	{
		// Token: 0x06001D39 RID: 7481 RVA: 0x0008E1B2 File Offset: 0x0008C3B2
		internal EntityDataReader(EntityCommand command, DbDataReader storeDataReader, CommandBehavior behavior)
		{
			this._command = command;
			this._storeDataReader = storeDataReader;
			this._storeExtendedDataRecord = storeDataReader as IExtendedDataRecord;
			this._behavior = behavior;
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x0008E1DB File Offset: 0x0008C3DB
		internal EntityDataReader()
		{
		}

		/// <summary>Gets a value indicating the depth of nesting for the current row.</summary>
		/// <returns>The depth of nesting for the current row.</returns>
		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06001D3B RID: 7483 RVA: 0x0008E1E3 File Offset: 0x0008C3E3
		public override int Depth
		{
			get
			{
				return this._storeDataReader.Depth;
			}
		}

		/// <summary>Gets the number of columns in the current row.</summary>
		/// <returns>The number of columns in the current row.</returns>
		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06001D3C RID: 7484 RVA: 0x0008E1F0 File Offset: 0x0008C3F0
		public override int FieldCount
		{
			get
			{
				return this._storeDataReader.FieldCount;
			}
		}

		/// <summary>
		/// Gets a value that indicates whether this <see cref="T:System.Data.Entity.Core.EntityClient.EntityDataReader" /> contains one or more rows.
		/// </summary>
		/// <returns>
		/// true if the <see cref="T:System.Data.Entity.Core.EntityClient.EntityDataReader" /> contains one or more rows; otherwise, false.
		/// </returns>
		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06001D3D RID: 7485 RVA: 0x0008E1FD File Offset: 0x0008C3FD
		public override bool HasRows
		{
			get
			{
				return this._storeDataReader.HasRows;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the <see cref="T:System.Data.Entity.Core.EntityClient.EntityDataReader" /> is closed.
		/// </summary>
		/// <returns>
		/// true if the <see cref="T:System.Data.Entity.Core.EntityClient.EntityDataReader" /> is closed; otherwise, false.
		/// </returns>
		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06001D3E RID: 7486 RVA: 0x0008E20A File Offset: 0x0008C40A
		public override bool IsClosed
		{
			get
			{
				return this._storeDataReader.IsClosed;
			}
		}

		/// <summary>Gets the number of rows changed, inserted, or deleted by execution of the SQL statement.</summary>
		/// <returns>The number of rows changed, inserted, or deleted. Returns -1 for SELECT statements; 0 if no rows were affected or the statement failed.</returns>
		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06001D3F RID: 7487 RVA: 0x0008E217 File Offset: 0x0008C417
		public override int RecordsAffected
		{
			get
			{
				return this._storeDataReader.RecordsAffected;
			}
		}

		/// <summary>
		/// Gets the value of the specified column as an instance of <see cref="T:System.Object" />.
		/// </summary>
		/// <returns>The value of the specified column.</returns>
		/// <param name="ordinal">The zero-based column ordinal</param>
		// Token: 0x1700034A RID: 842
		public override object this[int ordinal]
		{
			get
			{
				return this._storeDataReader[ordinal];
			}
		}

		/// <summary>
		/// Gets the value of the specified column as an instance of <see cref="T:System.Object" />.
		/// </summary>
		/// <returns>The value of the specified column.</returns>
		/// <param name="name">The name of the column.</param>
		// Token: 0x1700034B RID: 843
		public override object this[string name]
		{
			get
			{
				Check.NotNull<string>(name, "name");
				return this._storeDataReader[name];
			}
		}

		/// <summary>
		/// Gets the number of fields in the <see cref="T:System.Data.Entity.Core.EntityClient.EntityDataReader" /> that are not hidden.
		/// </summary>
		/// <returns>The number of fields that are not hidden.</returns>
		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06001D42 RID: 7490 RVA: 0x0008E24C File Offset: 0x0008C44C
		public override int VisibleFieldCount
		{
			get
			{
				return this._storeDataReader.VisibleFieldCount;
			}
		}

		/// <summary>
		/// Gets <see cref="T:System.Data.Entity.Core.Common.DataRecordInfo" /> for this
		/// <see cref="T:System.Data.Entity.Core.IExtendedDataRecord" />
		/// .
		/// </summary>
		/// <returns>The information of a data record.</returns>
		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06001D43 RID: 7491 RVA: 0x0008E259 File Offset: 0x0008C459
		public DataRecordInfo DataRecordInfo
		{
			get
			{
				if (this._storeExtendedDataRecord == null)
				{
					return null;
				}
				return this._storeExtendedDataRecord.DataRecordInfo;
			}
		}

		/// <summary>
		/// Closes the <see cref="T:System.Data.Entity.Core.EntityClient.EntityDataReader" /> object.
		/// </summary>
		// Token: 0x06001D44 RID: 7492 RVA: 0x0008E270 File Offset: 0x0008C470
		public override void Close()
		{
			if (this._command != null)
			{
				this._storeDataReader.Close();
				this._command.NotifyDataReaderClosing();
				if ((this._behavior & CommandBehavior.CloseConnection) == CommandBehavior.CloseConnection)
				{
					this._command.Connection.Close();
				}
				this._command = null;
			}
		}

		/// <summary>
		/// Releases the resources consumed by this <see cref="T:System.Data.Entity.Core.EntityClient.EntityDataReader" /> and calls
		/// <see cref="M:System.Data.Entity.Core.EntityClient.EntityDataReader.Close" />
		/// .
		/// </summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
		// Token: 0x06001D45 RID: 7493 RVA: 0x0008E2BF File Offset: 0x0008C4BF
		protected override void Dispose(bool disposing)
		{
			if (!this._disposed && disposing)
			{
				this._storeDataReader.Dispose();
			}
			this._disposed = true;
			base.Dispose(disposing);
		}

		/// <summary>Gets the value of the specified column as a Boolean.</summary>
		/// <returns>The value of the specified column.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D46 RID: 7494 RVA: 0x0008E2E5 File Offset: 0x0008C4E5
		public override bool GetBoolean(int ordinal)
		{
			return this._storeDataReader.GetBoolean(ordinal);
		}

		/// <summary>Gets the value of the specified column as a byte.</summary>
		/// <returns>The value of the specified column.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D47 RID: 7495 RVA: 0x0008E2F3 File Offset: 0x0008C4F3
		public override byte GetByte(int ordinal)
		{
			return this._storeDataReader.GetByte(ordinal);
		}

		/// <summary>Reads a stream of bytes from the specified column, starting at location indicated by  dataIndex , into the buffer, starting at the location indicated by  bufferIndex .</summary>
		/// <returns>The actual number of bytes read.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		/// <param name="dataOffset">The index within the row from which to begin the read operation.</param>
		/// <param name="buffer">The buffer into which to copy the data.</param>
		/// <param name="bufferOffset">The index with the buffer to which the data will be copied.</param>
		/// <param name="length">The maximum number of characters to read.</param>
		// Token: 0x06001D48 RID: 7496 RVA: 0x0008E301 File Offset: 0x0008C501
		public override long GetBytes(int ordinal, long dataOffset, byte[] buffer, int bufferOffset, int length)
		{
			return this._storeDataReader.GetBytes(ordinal, dataOffset, buffer, bufferOffset, length);
		}

		/// <summary>Gets the value of the specified column as a single character.</summary>
		/// <returns>The value of the specified column.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D49 RID: 7497 RVA: 0x0008E315 File Offset: 0x0008C515
		public override char GetChar(int ordinal)
		{
			return this._storeDataReader.GetChar(ordinal);
		}

		/// <summary>Reads a stream of characters from the specified column, starting at location indicated by  dataIndex , into the buffer, starting at the location indicated by  bufferIndex .</summary>
		/// <returns>The actual number of characters read.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		/// <param name="dataOffset">The index within the row from which to begin the read operation.</param>
		/// <param name="buffer">The buffer into which to copy the data.</param>
		/// <param name="bufferOffset">The index with the buffer to which the data will be copied.</param>
		/// <param name="length">The maximum number of characters to read.</param>
		// Token: 0x06001D4A RID: 7498 RVA: 0x0008E323 File Offset: 0x0008C523
		public override long GetChars(int ordinal, long dataOffset, char[] buffer, int bufferOffset, int length)
		{
			return this._storeDataReader.GetChars(ordinal, dataOffset, buffer, bufferOffset, length);
		}

		/// <summary>Gets the name of the data type of the specified column.</summary>
		/// <returns>The name of the data type.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D4B RID: 7499 RVA: 0x0008E337 File Offset: 0x0008C537
		public override string GetDataTypeName(int ordinal)
		{
			return this._storeDataReader.GetDataTypeName(ordinal);
		}

		/// <summary>
		/// Gets the value of the specified column as a <see cref="T:System.DateTime" /> object.
		/// </summary>
		/// <returns>The value of the specified column.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D4C RID: 7500 RVA: 0x0008E345 File Offset: 0x0008C545
		public override DateTime GetDateTime(int ordinal)
		{
			return this._storeDataReader.GetDateTime(ordinal);
		}

		/// <summary>
		/// Returns a <see cref="T:System.Data.Common.DbDataReader" /> object for the requested column ordinal that can be overridden with a provider-specific implementation.
		/// </summary>
		/// <returns>A data reader.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D4D RID: 7501 RVA: 0x0008E353 File Offset: 0x0008C553
		protected override DbDataReader GetDbDataReader(int ordinal)
		{
			return this._storeDataReader.GetData(ordinal);
		}

		/// <summary>
		/// Gets the value of the specified column as a <see cref="T:System.Decimal" /> object.
		/// </summary>
		/// <returns>The value of the specified column.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D4E RID: 7502 RVA: 0x0008E361 File Offset: 0x0008C561
		public override decimal GetDecimal(int ordinal)
		{
			return this._storeDataReader.GetDecimal(ordinal);
		}

		/// <summary>Gets the value of the specified column as a double-precision floating point number.</summary>
		/// <returns>The value of the specified column.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D4F RID: 7503 RVA: 0x0008E36F File Offset: 0x0008C56F
		public override double GetDouble(int ordinal)
		{
			return this._storeDataReader.GetDouble(ordinal);
		}

		/// <summary>Gets the data type of the specified column.</summary>
		/// <returns>The data type of the specified column.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D50 RID: 7504 RVA: 0x0008E37D File Offset: 0x0008C57D
		public override Type GetFieldType(int ordinal)
		{
			return this._storeDataReader.GetFieldType(ordinal);
		}

		/// <summary>Gets the value of the specified column as a single-precision floating point number.</summary>
		/// <returns>The value of the specified column.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D51 RID: 7505 RVA: 0x0008E38B File Offset: 0x0008C58B
		public override float GetFloat(int ordinal)
		{
			return this._storeDataReader.GetFloat(ordinal);
		}

		/// <summary>Gets the value of the specified column as a globally-unique identifier (GUID).</summary>
		/// <returns>The value of the specified column.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D52 RID: 7506 RVA: 0x0008E399 File Offset: 0x0008C599
		public override Guid GetGuid(int ordinal)
		{
			return this._storeDataReader.GetGuid(ordinal);
		}

		/// <summary>Gets the value of the specified column as a 16-bit signed integer.</summary>
		/// <returns>The value of the specified column.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D53 RID: 7507 RVA: 0x0008E3A7 File Offset: 0x0008C5A7
		public override short GetInt16(int ordinal)
		{
			return this._storeDataReader.GetInt16(ordinal);
		}

		/// <summary>Gets the value of the specified column as a 32-bit signed integer.</summary>
		/// <returns>The value of the specified column.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D54 RID: 7508 RVA: 0x0008E3B5 File Offset: 0x0008C5B5
		public override int GetInt32(int ordinal)
		{
			return this._storeDataReader.GetInt32(ordinal);
		}

		/// <summary>Gets the value of the specified column as a 64-bit signed integer.</summary>
		/// <returns>The value of the specified column.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D55 RID: 7509 RVA: 0x0008E3C3 File Offset: 0x0008C5C3
		public override long GetInt64(int ordinal)
		{
			return this._storeDataReader.GetInt64(ordinal);
		}

		/// <summary>Gets the name of the column, given the zero-based column ordinal.</summary>
		/// <returns>The name of the specified column.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D56 RID: 7510 RVA: 0x0008E3D1 File Offset: 0x0008C5D1
		public override string GetName(int ordinal)
		{
			return this._storeDataReader.GetName(ordinal);
		}

		/// <summary>Gets the column ordinal given the name of the column.</summary>
		/// <returns>The zero-based column ordinal.</returns>
		/// <param name="name">The name of the column.</param>
		/// <exception cref="T:System.IndexOutOfRangeException">The name specified is not a valid column name.</exception>
		// Token: 0x06001D57 RID: 7511 RVA: 0x0008E3DF File Offset: 0x0008C5DF
		public override int GetOrdinal(string name)
		{
			Check.NotNull<string>(name, "name");
			return this._storeDataReader.GetOrdinal(name);
		}

		/// <summary>Returns the provider-specific field type of the specified column.</summary>
		/// <returns>
		/// The <see cref="T:System.Type" /> object that describes the data type of the specified column.
		/// </returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D58 RID: 7512 RVA: 0x0008E3F9 File Offset: 0x0008C5F9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Type GetProviderSpecificFieldType(int ordinal)
		{
			return this._storeDataReader.GetProviderSpecificFieldType(ordinal);
		}

		/// <summary>
		/// Gets the value of the specified column as an instance of <see cref="T:System.Object" />.
		/// </summary>
		/// <returns>The value of the specified column.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D59 RID: 7513 RVA: 0x0008E407 File Offset: 0x0008C607
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override object GetProviderSpecificValue(int ordinal)
		{
			return this._storeDataReader.GetProviderSpecificValue(ordinal);
		}

		/// <summary>Gets all provider-specific attribute columns in the collection for the current row.</summary>
		/// <returns>
		/// The number of instances of <see cref="T:System.Object" /> in the array.
		/// </returns>
		/// <param name="values">
		/// An array of <see cref="T:System.Object" /> into which to copy the attribute columns.
		/// </param>
		// Token: 0x06001D5A RID: 7514 RVA: 0x0008E415 File Offset: 0x0008C615
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetProviderSpecificValues(object[] values)
		{
			return this._storeDataReader.GetProviderSpecificValues(values);
		}

		/// <summary>
		/// Returns a <see cref="T:System.Data.DataTable" /> that describes the column metadata of the
		/// <see cref="T:System.Data.Common.DbDataReader" />
		/// .
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Data.DataTable" /> that describes the column metadata.
		/// </returns>
		// Token: 0x06001D5B RID: 7515 RVA: 0x0008E423 File Offset: 0x0008C623
		public override DataTable GetSchemaTable()
		{
			return this._storeDataReader.GetSchemaTable();
		}

		/// <summary>
		/// Gets the value of the specified column as an instance of <see cref="T:System.String" />.
		/// </summary>
		/// <returns>The value of the specified column.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D5C RID: 7516 RVA: 0x0008E430 File Offset: 0x0008C630
		public override string GetString(int ordinal)
		{
			return this._storeDataReader.GetString(ordinal);
		}

		/// <summary>
		/// Gets the value of the specified column as an instance of <see cref="T:System.Object" />.
		/// </summary>
		/// <returns>The value of the specified column.</returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D5D RID: 7517 RVA: 0x0008E43E File Offset: 0x0008C63E
		public override object GetValue(int ordinal)
		{
			return this._storeDataReader.GetValue(ordinal);
		}

		/// <summary>Populates an array of objects with the column values of the current row.</summary>
		/// <returns>
		/// The number of instances of <see cref="T:System.Object" /> in the array.
		/// </returns>
		/// <param name="values">
		/// An array of <see cref="T:System.Object" /> into which to copy the attribute columns.
		/// </param>
		// Token: 0x06001D5E RID: 7518 RVA: 0x0008E44C File Offset: 0x0008C64C
		public override int GetValues(object[] values)
		{
			return this._storeDataReader.GetValues(values);
		}

		/// <summary>Gets a value that indicates whether the column contains nonexistent or missing values.</summary>
		/// <returns>
		/// true if the specified column is equivalent to <see cref="T:System.DBNull" />; otherwise, false.
		/// </returns>
		/// <param name="ordinal">The zero-based column ordinal.</param>
		// Token: 0x06001D5F RID: 7519 RVA: 0x0008E45A File Offset: 0x0008C65A
		public override bool IsDBNull(int ordinal)
		{
			return this._storeDataReader.IsDBNull(ordinal);
		}

		/// <summary>Advances the reader to the next result when reading the results of a batch of statements.</summary>
		/// <returns>true if there are more result sets; otherwise, false.</returns>
		// Token: 0x06001D60 RID: 7520 RVA: 0x0008E468 File Offset: 0x0008C668
		public override bool NextResult()
		{
			bool flag;
			try
			{
				flag = this._storeDataReader.NextResult();
			}
			catch (Exception ex)
			{
				throw new EntityCommandExecutionException(Strings.EntityClient_StoreReaderFailed, ex);
			}
			return flag;
		}

		/// <summary>
		/// Asynchronously moves the reader to the next result set when reading a batch of statements
		/// </summary>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains true if there are more result sets; false otherwise.
		/// </returns>
		// Token: 0x06001D61 RID: 7521 RVA: 0x0008E5C0 File Offset: 0x0008C7C0
		public override async Task<bool> NextResultAsync(CancellationToken cancellationToken)
		{
			cancellationToken.ThrowIfCancellationRequested();
			bool flag;
			try
			{
				flag = await this._storeDataReader.NextResultAsync(cancellationToken).WithCurrentCulture<bool>();
			}
			catch (Exception ex)
			{
				throw new EntityCommandExecutionException(Strings.EntityClient_StoreReaderFailed, ex);
			}
			return flag;
		}

		/// <summary>Advances the reader to the next record in a result set.</summary>
		/// <returns>true if there are more rows; otherwise, false.</returns>
		// Token: 0x06001D62 RID: 7522 RVA: 0x0008E60E File Offset: 0x0008C80E
		public override bool Read()
		{
			return this._storeDataReader.Read();
		}

		/// <summary>
		/// Asynchronously moves the reader to the next row of the current result set
		/// </summary>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains true if there are more rows; false otherwise.
		/// </returns>
		// Token: 0x06001D63 RID: 7523 RVA: 0x0008E61B File Offset: 0x0008C81B
		public override Task<bool> ReadAsync(CancellationToken cancellationToken)
		{
			cancellationToken.ThrowIfCancellationRequested();
			return this._storeDataReader.ReadAsync(cancellationToken);
		}

		/// <summary>
		/// Returns an <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the rows in the data reader.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the rows in the data reader.
		/// </returns>
		// Token: 0x06001D64 RID: 7524 RVA: 0x0008E630 File Offset: 0x0008C830
		public override IEnumerator GetEnumerator()
		{
			return this._storeDataReader.GetEnumerator();
		}

		/// <summary>
		/// Returns a nested <see cref="T:System.Data.Common.DbDataRecord" />.
		/// </summary>
		/// <returns>The nested data record.</returns>
		/// <param name="i">The number of the DbDataRecord to return.</param>
		// Token: 0x06001D65 RID: 7525 RVA: 0x0008E63D File Offset: 0x0008C83D
		public DbDataRecord GetDataRecord(int i)
		{
			if (this._storeExtendedDataRecord == null)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			return this._storeExtendedDataRecord.GetDataRecord(i);
		}

		/// <summary>
		/// Returns nested readers as <see cref="T:System.Data.Common.DbDataReader" /> objects.
		/// </summary>
		/// <returns>
		/// The nested readers as <see cref="T:System.Data.Common.DbDataReader" /> objects.
		/// </returns>
		/// <param name="i">The ordinal of the column.</param>
		// Token: 0x06001D66 RID: 7526 RVA: 0x0008E65E File Offset: 0x0008C85E
		public DbDataReader GetDataReader(int i)
		{
			return this.GetDbDataReader(i);
		}

		// Token: 0x04000A06 RID: 2566
		private EntityCommand _command;

		// Token: 0x04000A07 RID: 2567
		private readonly CommandBehavior _behavior;

		// Token: 0x04000A08 RID: 2568
		private readonly DbDataReader _storeDataReader;

		// Token: 0x04000A09 RID: 2569
		private readonly IExtendedDataRecord _storeExtendedDataRecord;

		// Token: 0x04000A0A RID: 2570
		private bool _disposed;
	}
}
