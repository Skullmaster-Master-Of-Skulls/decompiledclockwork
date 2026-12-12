using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.ProviderBase;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace System.Data.Odbc
{
	/// <summary>Provides a way of reading a forward-only stream of data rows from a data source. This class cannot be inherited.</summary>
	// Token: 0x02000298 RID: 664
	public sealed class OdbcDataReader : DbDataReader
	{
		// Token: 0x06002870 RID: 10352 RVA: 0x0010D718 File Offset: 0x0010CB18
		internal OdbcDataReader(OdbcCommand command, CMDWrapper cmdWrapper, CommandBehavior commandbehavior)
		{
			this.command = command;
			this._commandBehavior = commandbehavior;
			this._cmdText = command.CommandText;
			this._cmdWrapper = cmdWrapper;
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06002871 RID: 10353 RVA: 0x0010D774 File Offset: 0x0010CB74
		private CNativeBuffer Buffer
		{
			get
			{
				CNativeBuffer dataReaderBuf = this._cmdWrapper._dataReaderBuf;
				if (dataReaderBuf == null)
				{
					throw new ObjectDisposedException(base.GetType().Name);
				}
				return dataReaderBuf;
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06002872 RID: 10354 RVA: 0x0010D7A4 File Offset: 0x0010CBA4
		private OdbcConnection Connection
		{
			get
			{
				if (this._cmdWrapper != null)
				{
					return this._cmdWrapper.Connection;
				}
				return null;
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06002873 RID: 10355 RVA: 0x0010D7C8 File Offset: 0x0010CBC8
		// (set) Token: 0x06002874 RID: 10356 RVA: 0x0010D7DC File Offset: 0x0010CBDC
		internal OdbcCommand Command
		{
			get
			{
				return this.command;
			}
			set
			{
				this.command = value;
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06002875 RID: 10357 RVA: 0x0010D7F0 File Offset: 0x0010CBF0
		private OdbcStatementHandle StatementHandle
		{
			get
			{
				return this._cmdWrapper.StatementHandle;
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06002876 RID: 10358 RVA: 0x0010D808 File Offset: 0x0010CC08
		private OdbcStatementHandle KeyInfoStatementHandle
		{
			get
			{
				return this._cmdWrapper.KeyInfoStatement;
			}
		}

		// Token: 0x06002877 RID: 10359 RVA: 0x0010D820 File Offset: 0x0010CC20
		internal bool IsBehavior(CommandBehavior behavior)
		{
			return this.IsCommandBehavior(behavior);
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06002878 RID: 10360 RVA: 0x0010D834 File Offset: 0x0010CC34
		internal bool IsCancelingCommand
		{
			get
			{
				return this.command != null && this.command.Canceling;
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06002879 RID: 10361 RVA: 0x0010D858 File Offset: 0x0010CC58
		internal bool IsNonCancelingCommand
		{
			get
			{
				return this.command != null && !this.command.Canceling;
			}
		}

		/// <summary>Gets a value that indicates the depth of nesting for the current row.</summary>
		/// <returns>The depth of nesting for the current row.</returns>
		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x0600287A RID: 10362 RVA: 0x0010D880 File Offset: 0x0010CC80
		public override int Depth
		{
			get
			{
				if (this.IsClosed)
				{
					throw ADP.DataReaderClosed("Depth");
				}
				return 0;
			}
		}

		/// <summary>Gets the number of columns in the current row.</summary>
		/// <returns>When not positioned in a valid record set, 0; otherwise the number of columns in the current record. The default is -1.</returns>
		/// <exception cref="T:System.NotSupportedException">There is no current connection to a data source.</exception>
		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x0600287B RID: 10363 RVA: 0x0010D8A4 File Offset: 0x0010CCA4
		public override int FieldCount
		{
			get
			{
				if (this.IsClosed)
				{
					throw ADP.DataReaderClosed("FieldCount");
				}
				if (this._noMoreResults)
				{
					return 0;
				}
				if (this.dataCache == null)
				{
					short num;
					ODBC32.RetCode retCode = this.FieldCountNoThrow(out num);
					if (retCode != ODBC32.RetCode.SUCCESS)
					{
						this.Connection.HandleError(this.StatementHandle, retCode);
					}
				}
				if (this.dataCache == null)
				{
					return 0;
				}
				return this.dataCache._count;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Data.Odbc.OdbcDataReader" /> contains one or more rows.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Data.Odbc.OdbcDataReader" /> contains one or more rows; otherwise <see langword="false" />.</returns>
		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x0600287C RID: 10364 RVA: 0x0010D90C File Offset: 0x0010CD0C
		public override bool HasRows
		{
			get
			{
				if (this.IsClosed)
				{
					throw ADP.DataReaderClosed("HasRows");
				}
				if (this._hasRows == OdbcDataReader.HasRowsStatus.DontKnow)
				{
					this.Read();
					this._skipReadOnce = true;
				}
				return this._hasRows == OdbcDataReader.HasRowsStatus.HasRows;
			}
		}

		// Token: 0x0600287D RID: 10365 RVA: 0x0010D94C File Offset: 0x0010CD4C
		internal ODBC32.RetCode FieldCountNoThrow(out short cColsAffected)
		{
			if (this.IsCancelingCommand)
			{
				cColsAffected = 0;
				return ODBC32.RetCode.ERROR;
			}
			ODBC32.RetCode retCode = this.StatementHandle.NumberOfResultColumns(out cColsAffected);
			if (retCode == ODBC32.RetCode.SUCCESS)
			{
				this._hiddenColumns = 0;
				if (this.IsCommandBehavior(CommandBehavior.KeyInfo) && !this.Connection.ProviderInfo.NoSqlSoptSSNoBrowseTable && !this.Connection.ProviderInfo.NoSqlSoptSSHiddenColumns)
				{
					for (int i = 0; i < (int)cColsAffected; i++)
					{
						if (this.GetColAttribute(i, (ODBC32.SQL_DESC)1211, (ODBC32.SQL_COLUMN)(-1), ODBC32.HANDLER.IGNORE).ToInt64() == 1L)
						{
							this._hiddenColumns = (int)cColsAffected - i;
							cColsAffected = (short)i;
							break;
						}
					}
				}
				this.dataCache = new DbCache(this, (int)cColsAffected);
			}
			else
			{
				cColsAffected = 0;
			}
			return retCode;
		}

		/// <summary>Indicates whether the <see cref="T:System.Data.Odbc.OdbcDataReader" /> is closed.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Data.Odbc.OdbcDataReader" /> is closed; otherwise <see langword="false" />.</returns>
		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x0600287E RID: 10366 RVA: 0x0010D9F8 File Offset: 0x0010CDF8
		public override bool IsClosed
		{
			get
			{
				return this._isClosed;
			}
		}

		// Token: 0x0600287F RID: 10367 RVA: 0x0010DA0C File Offset: 0x0010CE0C
		private SQLLEN GetRowCount()
		{
			if (!this.IsClosed)
			{
				SQLLEN sqllen;
				ODBC32.RetCode retCode = this.StatementHandle.RowCount(out sqllen);
				if (retCode == ODBC32.RetCode.SUCCESS || ODBC32.RetCode.SUCCESS_WITH_INFO == retCode)
				{
					return sqllen;
				}
			}
			return -1;
		}

		// Token: 0x06002880 RID: 10368 RVA: 0x0010DA40 File Offset: 0x0010CE40
		internal int CalculateRecordsAffected(int cRowsAffected)
		{
			if (0 <= cRowsAffected)
			{
				if (-1 == this.recordAffected)
				{
					this.recordAffected = cRowsAffected;
				}
				else
				{
					this.recordAffected += cRowsAffected;
				}
			}
			return this.recordAffected;
		}

		/// <summary>Gets the number of rows changed, inserted, or deleted by execution of the SQL statement.</summary>
		/// <returns>The number of rows changed, inserted, or deleted. -1 for SELECT statements; 0 if no rows were affected, or the statement failed.</returns>
		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06002881 RID: 10369 RVA: 0x0010DA78 File Offset: 0x0010CE78
		public override int RecordsAffected
		{
			get
			{
				return this.recordAffected;
			}
		}

		/// <summary>Gets the value of the specified column in its native format given the column ordinal.</summary>
		/// <param name="i">The column ordinal.</param>
		/// <returns>The value of the specified column in its native format.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">The index passed was outside the range of 0 through <see cref="P:System.Data.IDataRecord.FieldCount" />.</exception>
		// Token: 0x170006A2 RID: 1698
		public override object this[int i]
		{
			get
			{
				return this.GetValue(i);
			}
		}

		/// <summary>Gets the value of the specified column in its native format given the column name.</summary>
		/// <param name="value">The column name.</param>
		/// <returns>The value of the specified column in its native format.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">No column with the specified name was found.</exception>
		// Token: 0x170006A3 RID: 1699
		public override object this[string value]
		{
			get
			{
				return this.GetValue(this.GetOrdinal(value));
			}
		}

		/// <summary>Closes the <see cref="T:System.Data.Odbc.OdbcDataReader" /> object.</summary>
		// Token: 0x06002884 RID: 10372 RVA: 0x0010DABC File Offset: 0x0010CEBC
		public override void Close()
		{
			this.Close(false);
		}

		// Token: 0x06002885 RID: 10373 RVA: 0x0010DAD0 File Offset: 0x0010CED0
		private void Close(bool disposing)
		{
			Exception ex = null;
			CMDWrapper cmdWrapper = this._cmdWrapper;
			if (cmdWrapper != null && cmdWrapper.StatementHandle != null)
			{
				if (this.IsNonCancelingCommand)
				{
					this.NextResult(disposing, !disposing);
					if (this.command != null)
					{
						if (this.command.HasParameters)
						{
							this.command.Parameters.GetOutputValues(this._cmdWrapper);
						}
						cmdWrapper.FreeStatementHandle(ODBC32.STMT.CLOSE);
						this.command.CloseFromDataReader();
					}
				}
				cmdWrapper.FreeKeyInfoStatementHandle(ODBC32.STMT.CLOSE);
			}
			if (this.command != null)
			{
				this.command.CloseFromDataReader();
				if (this.IsCommandBehavior(CommandBehavior.CloseConnection))
				{
					this.command.Parameters.RebindCollection = true;
					this.Connection.Close();
				}
			}
			else if (cmdWrapper != null)
			{
				cmdWrapper.Dispose();
			}
			this.command = null;
			this._isClosed = true;
			this.dataCache = null;
			this.metadata = null;
			this.schemaTable = null;
			this._isRead = false;
			this._hasRows = OdbcDataReader.HasRowsStatus.DontKnow;
			this._isValidResult = false;
			this._noMoreResults = true;
			this._noMoreRows = true;
			this._fieldNameLookup = null;
			this.SetCurrentRowColumnInfo(-1, 0);
			if (ex != null && !disposing)
			{
				throw ex;
			}
			this._cmdWrapper = null;
		}

		// Token: 0x06002886 RID: 10374 RVA: 0x0010DBF4 File Offset: 0x0010CFF4
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.Close(true);
			}
		}

		/// <summary>Gets the name of the source data type.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>The name of the source data type.</returns>
		// Token: 0x06002887 RID: 10375 RVA: 0x0010DC0C File Offset: 0x0010D00C
		public override string GetDataTypeName(int i)
		{
			if (this.dataCache != null)
			{
				DbSchemaInfo schema = this.dataCache.GetSchema(i);
				if (schema._typename == null)
				{
					schema._typename = this.GetColAttributeStr(i, ODBC32.SQL_DESC.TYPE_NAME, ODBC32.SQL_COLUMN.TYPE_NAME, ODBC32.HANDLER.THROW);
				}
				return schema._typename;
			}
			throw ADP.DataReaderNoData();
		}

		/// <summary>Returns an <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the rows in the data reader.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the rows in the data reader.</returns>
		// Token: 0x06002888 RID: 10376 RVA: 0x0010DC54 File Offset: 0x0010D054
		public override IEnumerator GetEnumerator()
		{
			return new DbEnumerator(this, this.IsCommandBehavior(CommandBehavior.CloseConnection));
		}

		/// <summary>Gets the <see cref="T:System.Type" /> that is the data type of the object.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>The <see cref="T:System.Type" /> that is the data type of the object.</returns>
		// Token: 0x06002889 RID: 10377 RVA: 0x0010DC70 File Offset: 0x0010D070
		public override Type GetFieldType(int i)
		{
			if (this.dataCache != null)
			{
				DbSchemaInfo schema = this.dataCache.GetSchema(i);
				if (schema._type == null)
				{
					schema._type = this.GetSqlType(i)._type;
				}
				return schema._type;
			}
			throw ADP.DataReaderNoData();
		}

		/// <summary>Gets the name of the specified column.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>A string that is the name of the specified column.</returns>
		// Token: 0x0600288A RID: 10378 RVA: 0x0010DCC0 File Offset: 0x0010D0C0
		public override string GetName(int i)
		{
			if (this.dataCache != null)
			{
				DbSchemaInfo schema = this.dataCache.GetSchema(i);
				if (schema._name == null)
				{
					schema._name = this.GetColAttributeStr(i, ODBC32.SQL_DESC.NAME, ODBC32.SQL_COLUMN.NAME, ODBC32.HANDLER.THROW);
					if (schema._name == null)
					{
						schema._name = "";
					}
				}
				return schema._name;
			}
			throw ADP.DataReaderNoData();
		}

		/// <summary>Gets the column ordinal, given the name of the column.</summary>
		/// <param name="value">The name of the column.</param>
		/// <returns>The zero-based column ordinal.</returns>
		// Token: 0x0600288B RID: 10379 RVA: 0x0010DD20 File Offset: 0x0010D120
		public override int GetOrdinal(string value)
		{
			if (this._fieldNameLookup == null)
			{
				if (this.dataCache == null)
				{
					throw ADP.DataReaderNoData();
				}
				this._fieldNameLookup = new FieldNameLookup(this, -1);
			}
			return this._fieldNameLookup.GetOrdinal(value);
		}

		// Token: 0x0600288C RID: 10380 RVA: 0x0010DD5C File Offset: 0x0010D15C
		private int IndexOf(string value)
		{
			if (this._fieldNameLookup == null)
			{
				if (this.dataCache == null)
				{
					throw ADP.DataReaderNoData();
				}
				this._fieldNameLookup = new FieldNameLookup(this, -1);
			}
			return this._fieldNameLookup.IndexOf(value);
		}

		// Token: 0x0600288D RID: 10381 RVA: 0x0010DD98 File Offset: 0x0010D198
		private bool IsCommandBehavior(CommandBehavior condition)
		{
			return condition == (condition & this._commandBehavior);
		}

		// Token: 0x0600288E RID: 10382 RVA: 0x0010DDB0 File Offset: 0x0010D1B0
		internal object GetValue(int i, TypeMap typemap)
		{
			ODBC32.SQL_TYPE sql_type = typemap._sql_type;
			if (sql_type != ODBC32.SQL_TYPE.SS_VARIANT)
			{
				switch (sql_type)
				{
				case ODBC32.SQL_TYPE.GUID:
					return this.internalGetGuid(i);
				case ODBC32.SQL_TYPE.WLONGVARCHAR:
				case ODBC32.SQL_TYPE.WVARCHAR:
				case ODBC32.SQL_TYPE.WCHAR:
				case ODBC32.SQL_TYPE.LONGVARCHAR:
				case ODBC32.SQL_TYPE.CHAR:
				case ODBC32.SQL_TYPE.VARCHAR:
					return this.internalGetString(i);
				case ODBC32.SQL_TYPE.BIT:
					return this.internalGetBoolean(i);
				case ODBC32.SQL_TYPE.TINYINT:
					return this.internalGetByte(i);
				case ODBC32.SQL_TYPE.BIGINT:
					return this.internalGetInt64(i);
				case ODBC32.SQL_TYPE.LONGVARBINARY:
				case ODBC32.SQL_TYPE.VARBINARY:
				case ODBC32.SQL_TYPE.BINARY:
					return this.internalGetBytes(i);
				case (ODBC32.SQL_TYPE)0:
				case (ODBC32.SQL_TYPE)9:
				case (ODBC32.SQL_TYPE)10:
				case ODBC32.SQL_TYPE.TIMESTAMP:
					break;
				case ODBC32.SQL_TYPE.NUMERIC:
				case ODBC32.SQL_TYPE.DECIMAL:
					return this.internalGetDecimal(i);
				case ODBC32.SQL_TYPE.INTEGER:
					return this.internalGetInt32(i);
				case ODBC32.SQL_TYPE.SMALLINT:
					return this.internalGetInt16(i);
				case ODBC32.SQL_TYPE.FLOAT:
				case ODBC32.SQL_TYPE.DOUBLE:
					return this.internalGetDouble(i);
				case ODBC32.SQL_TYPE.REAL:
					return this.internalGetFloat(i);
				default:
					switch (sql_type)
					{
					case ODBC32.SQL_TYPE.TYPE_DATE:
						return this.internalGetDate(i);
					case ODBC32.SQL_TYPE.TYPE_TIME:
						return this.internalGetTime(i);
					case ODBC32.SQL_TYPE.TYPE_TIMESTAMP:
						return this.internalGetDateTime(i);
					}
					break;
				}
				return this.internalGetBytes(i);
			}
			if (this._isRead)
			{
				if (this.dataCache.AccessIndex(i) == null)
				{
					int num;
					bool flag = this.QueryFieldInfo(i, ODBC32.SQL_C.BINARY, out num);
					if (flag)
					{
						ODBC32.SQL_TYPE sql_TYPE = (ODBC32.SQL_TYPE)this.GetColAttribute(i, (ODBC32.SQL_DESC)1216, (ODBC32.SQL_COLUMN)(-1), ODBC32.HANDLER.THROW);
						return this.GetValue(i, TypeMap.FromSqlType(sql_TYPE));
					}
				}
				return this.dataCache[i];
			}
			throw ADP.DataReaderNoData();
		}

		/// <summary>Gets the value of the column at the specified ordinal in its native format.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>The value to return.</returns>
		// Token: 0x0600288F RID: 10383 RVA: 0x0010DF24 File Offset: 0x0010D324
		public override object GetValue(int i)
		{
			if (this._isRead)
			{
				if (this.dataCache.AccessIndex(i) == null)
				{
					this.dataCache[i] = this.GetValue(i, this.GetSqlType(i));
				}
				return this.dataCache[i];
			}
			throw ADP.DataReaderNoData();
		}

		/// <summary>Populates an array of objects with the column values of the current row.</summary>
		/// <param name="values">An array of type <see cref="T:System.Object" /> into which to copy the attribute columns.</param>
		/// <returns>The number of instances of <see cref="T:System.Object" /> in the array.</returns>
		// Token: 0x06002890 RID: 10384 RVA: 0x0010DF74 File Offset: 0x0010D374
		public override int GetValues(object[] values)
		{
			if (this._isRead)
			{
				int num = Math.Min(values.Length, this.FieldCount);
				for (int i = 0; i < num; i++)
				{
					values[i] = this.GetValue(i);
				}
				return num;
			}
			throw ADP.DataReaderNoData();
		}

		// Token: 0x06002891 RID: 10385 RVA: 0x0010DFB8 File Offset: 0x0010D3B8
		private TypeMap GetSqlType(int i)
		{
			DbSchemaInfo schema = this.dataCache.GetSchema(i);
			TypeMap typeMap;
			if (schema._dbtype == null)
			{
				schema._dbtype = new ODBC32.SQL_TYPE?((ODBC32.SQL_TYPE)this.GetColAttribute(i, ODBC32.SQL_DESC.CONCISE_TYPE, ODBC32.SQL_COLUMN.TYPE, ODBC32.HANDLER.THROW));
				typeMap = TypeMap.FromSqlType(schema._dbtype.Value);
				if (typeMap._signType)
				{
					bool flag = this.GetColAttribute(i, ODBC32.SQL_DESC.UNSIGNED, ODBC32.SQL_COLUMN.UNSIGNED, ODBC32.HANDLER.THROW).ToInt64() != 0L;
					typeMap = TypeMap.UpgradeSignedType(typeMap, flag);
					schema._dbtype = new ODBC32.SQL_TYPE?(typeMap._sql_type);
				}
			}
			else
			{
				typeMap = TypeMap.FromSqlType(schema._dbtype.Value);
			}
			this.Connection.SetSupportedType(schema._dbtype.Value);
			return typeMap;
		}

		/// <summary>Gets a value that indicates whether the column contains nonexistent or missing values.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>
		///   <see langword="true" /> if the specified column value is equivalent to <see cref="T:System.DBNull" />; otherwise <see langword="false" />.</returns>
		// Token: 0x06002892 RID: 10386 RVA: 0x0010E070 File Offset: 0x0010D470
		public override bool IsDBNull(int i)
		{
			if (!this.IsCommandBehavior(CommandBehavior.SequentialAccess))
			{
				return Convert.IsDBNull(this.GetValue(i));
			}
			object obj = this.dataCache[i];
			if (obj != null)
			{
				return Convert.IsDBNull(obj);
			}
			TypeMap sqlType = this.GetSqlType(i);
			if (sqlType._bufferSize > 0)
			{
				return Convert.IsDBNull(this.GetValue(i));
			}
			int num;
			return !this.QueryFieldInfo(i, sqlType._sql_c, out num);
		}

		/// <summary>Gets the value of the specified column as a byte.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>The value of the specified column as a byte.</returns>
		/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
		// Token: 0x06002893 RID: 10387 RVA: 0x0010E0DC File Offset: 0x0010D4DC
		public override byte GetByte(int i)
		{
			return (byte)this.internalGetByte(i);
		}

		// Token: 0x06002894 RID: 10388 RVA: 0x0010E0F8 File Offset: 0x0010D4F8
		private object internalGetByte(int i)
		{
			if (this._isRead)
			{
				if (this.dataCache.AccessIndex(i) == null && this.GetData(i, ODBC32.SQL_C.UTINYINT))
				{
					this.dataCache[i] = this.Buffer.ReadByte(0);
				}
				return this.dataCache[i];
			}
			throw ADP.DataReaderNoData();
		}

		/// <summary>Gets the value of the specified column as a character.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>The value of the specified column as a character.</returns>
		/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
		// Token: 0x06002895 RID: 10389 RVA: 0x0010E158 File Offset: 0x0010D558
		public override char GetChar(int i)
		{
			return (char)this.internalGetChar(i);
		}

		// Token: 0x06002896 RID: 10390 RVA: 0x0010E174 File Offset: 0x0010D574
		private object internalGetChar(int i)
		{
			if (this._isRead)
			{
				if (this.dataCache.AccessIndex(i) == null && this.GetData(i, ODBC32.SQL_C.WCHAR))
				{
					this.dataCache[i] = this.Buffer.ReadChar(0);
				}
				return this.dataCache[i];
			}
			throw ADP.DataReaderNoData();
		}

		/// <summary>Gets the value of the specified column as a 16-bit signed integer.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>The value of the specified column as a 16-bit signed integer.</returns>
		/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
		// Token: 0x06002897 RID: 10391 RVA: 0x0010E1D4 File Offset: 0x0010D5D4
		public override short GetInt16(int i)
		{
			return (short)this.internalGetInt16(i);
		}

		// Token: 0x06002898 RID: 10392 RVA: 0x0010E1F0 File Offset: 0x0010D5F0
		private object internalGetInt16(int i)
		{
			if (this._isRead)
			{
				if (this.dataCache.AccessIndex(i) == null && this.GetData(i, ODBC32.SQL_C.SSHORT))
				{
					this.dataCache[i] = this.Buffer.ReadInt16(0);
				}
				return this.dataCache[i];
			}
			throw ADP.DataReaderNoData();
		}

		/// <summary>Gets the value of the specified column as a 32-bit signed integer.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>The value of the specified column as a 32-bit signed integer.</returns>
		/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
		// Token: 0x06002899 RID: 10393 RVA: 0x0010E250 File Offset: 0x0010D650
		public override int GetInt32(int i)
		{
			return (int)this.internalGetInt32(i);
		}

		// Token: 0x0600289A RID: 10394 RVA: 0x0010E26C File Offset: 0x0010D66C
		private object internalGetInt32(int i)
		{
			if (this._isRead)
			{
				if (this.dataCache.AccessIndex(i) == null && this.GetData(i, ODBC32.SQL_C.SLONG))
				{
					this.dataCache[i] = this.Buffer.ReadInt32(0);
				}
				return this.dataCache[i];
			}
			throw ADP.DataReaderNoData();
		}

		/// <summary>Gets the value of the specified column as a 64-bit signed integer.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>The value of the specified column as a 64-bit signed integer.</returns>
		/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
		// Token: 0x0600289B RID: 10395 RVA: 0x0010E2CC File Offset: 0x0010D6CC
		public override long GetInt64(int i)
		{
			return (long)this.internalGetInt64(i);
		}

		// Token: 0x0600289C RID: 10396 RVA: 0x0010E2E8 File Offset: 0x0010D6E8
		private object internalGetInt64(int i)
		{
			if (this._isRead)
			{
				if (this.dataCache.AccessIndex(i) == null && this.GetData(i, ODBC32.SQL_C.WCHAR))
				{
					string text = (string)this.Buffer.MarshalToManaged(0, ODBC32.SQL_C.WCHAR, -3);
					this.dataCache[i] = long.Parse(text, CultureInfo.InvariantCulture);
				}
				return this.dataCache[i];
			}
			throw ADP.DataReaderNoData();
		}

		/// <summary>Gets the value of the specified column as a Boolean.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>A Boolean that is the value of the column.</returns>
		/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
		// Token: 0x0600289D RID: 10397 RVA: 0x0010E35C File Offset: 0x0010D75C
		public override bool GetBoolean(int i)
		{
			return (bool)this.internalGetBoolean(i);
		}

		// Token: 0x0600289E RID: 10398 RVA: 0x0010E378 File Offset: 0x0010D778
		private object internalGetBoolean(int i)
		{
			if (this._isRead)
			{
				if (this.dataCache.AccessIndex(i) == null && this.GetData(i, ODBC32.SQL_C.BIT))
				{
					this.dataCache[i] = this.Buffer.MarshalToManaged(0, ODBC32.SQL_C.BIT, -1);
				}
				return this.dataCache[i];
			}
			throw ADP.DataReaderNoData();
		}

		/// <summary>Gets the value of the specified column as a single-precision floating-point number.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>The value of the specified column as a single-precision floating-point number.</returns>
		/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
		// Token: 0x0600289F RID: 10399 RVA: 0x0010E3D4 File Offset: 0x0010D7D4
		public override float GetFloat(int i)
		{
			return (float)this.internalGetFloat(i);
		}

		// Token: 0x060028A0 RID: 10400 RVA: 0x0010E3F0 File Offset: 0x0010D7F0
		private object internalGetFloat(int i)
		{
			if (this._isRead)
			{
				if (this.dataCache.AccessIndex(i) == null && this.GetData(i, ODBC32.SQL_C.REAL))
				{
					this.dataCache[i] = this.Buffer.ReadSingle(0);
				}
				return this.dataCache[i];
			}
			throw ADP.DataReaderNoData();
		}

		/// <summary>Gets the value of the specified column as a <see cref="T:System.DateTime" /> object.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>The value of the specified column as a <see cref="T:System.DateTime" /> object.</returns>
		// Token: 0x060028A1 RID: 10401 RVA: 0x0010E44C File Offset: 0x0010D84C
		public DateTime GetDate(int i)
		{
			return (DateTime)this.internalGetDate(i);
		}

		// Token: 0x060028A2 RID: 10402 RVA: 0x0010E468 File Offset: 0x0010D868
		private object internalGetDate(int i)
		{
			if (this._isRead)
			{
				if (this.dataCache.AccessIndex(i) == null && this.GetData(i, ODBC32.SQL_C.TYPE_DATE))
				{
					this.dataCache[i] = this.Buffer.MarshalToManaged(0, ODBC32.SQL_C.TYPE_DATE, -1);
				}
				return this.dataCache[i];
			}
			throw ADP.DataReaderNoData();
		}

		/// <summary>Gets the value of the specified column as a <see cref="T:System.DateTime" /> object.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>The value of the specified column as a <see cref="T:System.DateTime" /> object.</returns>
		/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
		// Token: 0x060028A3 RID: 10403 RVA: 0x0010E4C4 File Offset: 0x0010D8C4
		public override DateTime GetDateTime(int i)
		{
			return (DateTime)this.internalGetDateTime(i);
		}

		// Token: 0x060028A4 RID: 10404 RVA: 0x0010E4E0 File Offset: 0x0010D8E0
		private object internalGetDateTime(int i)
		{
			if (this._isRead)
			{
				if (this.dataCache.AccessIndex(i) == null && this.GetData(i, ODBC32.SQL_C.TYPE_TIMESTAMP))
				{
					this.dataCache[i] = this.Buffer.MarshalToManaged(0, ODBC32.SQL_C.TYPE_TIMESTAMP, -1);
				}
				return this.dataCache[i];
			}
			throw ADP.DataReaderNoData();
		}

		/// <summary>Gets the value of the specified column as a <see cref="T:System.Decimal" /> object.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>The value of the specified column as a <see cref="T:System.Decimal" /> object.</returns>
		/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
		// Token: 0x060028A5 RID: 10405 RVA: 0x0010E53C File Offset: 0x0010D93C
		public override decimal GetDecimal(int i)
		{
			return (decimal)this.internalGetDecimal(i);
		}

		// Token: 0x060028A6 RID: 10406 RVA: 0x0010E558 File Offset: 0x0010D958
		private object internalGetDecimal(int i)
		{
			if (this._isRead)
			{
				if (this.dataCache.AccessIndex(i) == null && this.GetData(i, ODBC32.SQL_C.WCHAR))
				{
					string text = null;
					try
					{
						text = (string)this.Buffer.MarshalToManaged(0, ODBC32.SQL_C.WCHAR, -3);
						this.dataCache[i] = decimal.Parse(text, CultureInfo.InvariantCulture);
					}
					catch (OverflowException ex)
					{
						this.dataCache[i] = text;
						throw ex;
					}
				}
				return this.dataCache[i];
			}
			throw ADP.DataReaderNoData();
		}

		/// <summary>Gets the value of the specified column as a double-precision floating-point number.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>The value of the specified column as a double-precision floating-point number.</returns>
		/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
		// Token: 0x060028A7 RID: 10407 RVA: 0x0010E5FC File Offset: 0x0010D9FC
		public override double GetDouble(int i)
		{
			return (double)this.internalGetDouble(i);
		}

		// Token: 0x060028A8 RID: 10408 RVA: 0x0010E618 File Offset: 0x0010DA18
		private object internalGetDouble(int i)
		{
			if (this._isRead)
			{
				if (this.dataCache.AccessIndex(i) == null && this.GetData(i, ODBC32.SQL_C.DOUBLE))
				{
					this.dataCache[i] = this.Buffer.ReadDouble(0);
				}
				return this.dataCache[i];
			}
			throw ADP.DataReaderNoData();
		}

		/// <summary>Gets the value of the specified column as a globally unique identifier (GUID).</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>The value of the specified column as a GUID.</returns>
		/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
		// Token: 0x060028A9 RID: 10409 RVA: 0x0010E674 File Offset: 0x0010DA74
		public override Guid GetGuid(int i)
		{
			return (Guid)this.internalGetGuid(i);
		}

		// Token: 0x060028AA RID: 10410 RVA: 0x0010E690 File Offset: 0x0010DA90
		private object internalGetGuid(int i)
		{
			if (this._isRead)
			{
				if (this.dataCache.AccessIndex(i) == null && this.GetData(i, ODBC32.SQL_C.GUID))
				{
					this.dataCache[i] = this.Buffer.ReadGuid(0);
				}
				return this.dataCache[i];
			}
			throw ADP.DataReaderNoData();
		}

		/// <summary>Gets the value of the specified column as a <see cref="T:System.String" />.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>The value of the specified column as a <see cref="T:System.String" />.</returns>
		/// <exception cref="T:System.InvalidCastException">The specified cast is not valid.</exception>
		// Token: 0x060028AB RID: 10411 RVA: 0x0010E6F0 File Offset: 0x0010DAF0
		public override string GetString(int i)
		{
			return (string)this.internalGetString(i);
		}

		// Token: 0x060028AC RID: 10412 RVA: 0x0010E70C File Offset: 0x0010DB0C
		private object internalGetString(int i)
		{
			if (this._isRead)
			{
				if (this.dataCache.AccessIndex(i) == null)
				{
					CNativeBuffer buffer = this.Buffer;
					int num = buffer.Length - 4;
					int num2;
					if (this.GetData(i, ODBC32.SQL_C.WCHAR, buffer.Length - 2, out num2))
					{
						if (num2 <= num && -4 != num2)
						{
							string text = buffer.PtrToStringUni(0, Math.Min(num2, num) / 2);
							this.dataCache[i] = text;
							return text;
						}
						char[] array = new char[num / 2];
						int num3 = ((num2 == -4) ? num : num2);
						StringBuilder stringBuilder = new StringBuilder(num3 / 2);
						int num4 = num;
						int num5 = ((-4 == num2) ? (-1) : (num2 - num4));
						bool data;
						do
						{
							int num6 = num4 / 2;
							buffer.ReadChars(0, array, 0, num6);
							stringBuilder.Append(array, 0, num6);
							if (num5 == 0)
							{
								break;
							}
							data = this.GetData(i, ODBC32.SQL_C.WCHAR, buffer.Length - 2, out num2);
							if (-4 != num2)
							{
								num4 = Math.Min(num2, num);
								if (0 < num5)
								{
									num5 -= num4;
								}
								else
								{
									num5 = 0;
								}
							}
						}
						while (data);
						this.dataCache[i] = stringBuilder.ToString();
					}
				}
				return this.dataCache[i];
			}
			throw ADP.DataReaderNoData();
		}

		/// <summary>Gets the value of the specified column as a <see cref="T:System.TimeSpan" /> object.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>The value of the specified column as a <see cref="T:System.TimeSpan" /> object.</returns>
		// Token: 0x060028AD RID: 10413 RVA: 0x0010E838 File Offset: 0x0010DC38
		public TimeSpan GetTime(int i)
		{
			return (TimeSpan)this.internalGetTime(i);
		}

		// Token: 0x060028AE RID: 10414 RVA: 0x0010E854 File Offset: 0x0010DC54
		private object internalGetTime(int i)
		{
			if (this._isRead)
			{
				if (this.dataCache.AccessIndex(i) == null && this.GetData(i, ODBC32.SQL_C.TYPE_TIME))
				{
					this.dataCache[i] = this.Buffer.MarshalToManaged(0, ODBC32.SQL_C.TYPE_TIME, -1);
				}
				return this.dataCache[i];
			}
			throw ADP.DataReaderNoData();
		}

		// Token: 0x060028AF RID: 10415 RVA: 0x0010E8B0 File Offset: 0x0010DCB0
		private void SetCurrentRowColumnInfo(int row, int column)
		{
			if (this._row != row || this._column != column)
			{
				this._row = row;
				this._column = column;
				this._sequentialBytesRead = 0L;
			}
		}

		/// <summary>Reads a stream of bytes from the specified column offset into the buffer as an array, starting at the particular buffer offset.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <param name="dataIndex">The index within the field where the read operation is to start.</param>
		/// <param name="buffer">The buffer into which to read the stream of bytes.</param>
		/// <param name="bufferIndex">The index within the <paramref name="buffer" /> where the write operation is to start.</param>
		/// <param name="length">The number of bytes to read.</param>
		/// <returns>The actual number of bytes read.</returns>
		// Token: 0x060028B0 RID: 10416 RVA: 0x0010E8E8 File Offset: 0x0010DCE8
		public override long GetBytes(int i, long dataIndex, byte[] buffer, int bufferIndex, int length)
		{
			return this.GetBytesOrChars(i, dataIndex, buffer, false, bufferIndex, length);
		}

		/// <summary>Reads a stream of characters from the specified column offset into the buffer as an array, starting at the particular buffer offset.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <param name="dataIndex">The index within the row where the read operation is to start.</param>
		/// <param name="buffer">The buffer into which to copy data.</param>
		/// <param name="bufferIndex">The index within the <paramref name="buffer" /> where the write operation is to start.</param>
		/// <param name="length">The number of characters to read.</param>
		/// <returns>The actual number of characters read.</returns>
		// Token: 0x060028B1 RID: 10417 RVA: 0x0010E904 File Offset: 0x0010DD04
		public override long GetChars(int i, long dataIndex, char[] buffer, int bufferIndex, int length)
		{
			return this.GetBytesOrChars(i, dataIndex, buffer, true, bufferIndex, length);
		}

		// Token: 0x060028B2 RID: 10418 RVA: 0x0010E920 File Offset: 0x0010DD20
		private long GetBytesOrChars(int i, long dataIndex, Array buffer, bool isCharsBuffer, int bufferIndex, int length)
		{
			if (this.IsClosed)
			{
				throw ADP.DataReaderNoData();
			}
			if (!this._isRead)
			{
				throw ADP.DataReaderNoData();
			}
			if (dataIndex < 0L)
			{
				throw ADP.ArgumentOutOfRange("dataIndex");
			}
			if (bufferIndex < 0)
			{
				throw ADP.ArgumentOutOfRange("bufferIndex");
			}
			if (length < 0)
			{
				throw ADP.ArgumentOutOfRange("length");
			}
			string text = (isCharsBuffer ? "GetChars" : "GetBytes");
			this.SetCurrentRowColumnInfo(this._row, i);
			object obj;
			if (isCharsBuffer)
			{
				obj = (string)this.dataCache[i];
			}
			else
			{
				obj = (byte[])this.dataCache[i];
			}
			if (!this.IsCommandBehavior(CommandBehavior.SequentialAccess) || obj != null)
			{
				if (2147483647L < dataIndex)
				{
					throw ADP.ArgumentOutOfRange("dataIndex");
				}
				if (obj == null)
				{
					if (isCharsBuffer)
					{
						obj = (string)this.internalGetString(i);
					}
					else
					{
						obj = (byte[])this.internalGetBytes(i);
					}
				}
				int num = (isCharsBuffer ? ((string)obj).Length : ((byte[])obj).Length);
				if (buffer == null)
				{
					return (long)num;
				}
				if (length == 0)
				{
					return 0L;
				}
				if (dataIndex >= (long)num)
				{
					return 0L;
				}
				int num2 = num - (int)dataIndex;
				int num3 = Math.Min(num2, length);
				num3 = Math.Min(num3, buffer.Length - bufferIndex);
				if (num3 <= 0)
				{
					return 0L;
				}
				if (isCharsBuffer)
				{
					((string)obj).CopyTo((int)dataIndex, (char[])buffer, bufferIndex, num3);
				}
				else
				{
					Array.Copy((byte[])obj, (int)dataIndex, (byte[])buffer, bufferIndex, num3);
				}
				return (long)num3;
			}
			else if (buffer == null)
			{
				ODBC32.SQL_C sql_C = (isCharsBuffer ? ODBC32.SQL_C.WCHAR : ODBC32.SQL_C.BINARY);
				int num4;
				bool flag = !this.QueryFieldInfo(i, sql_C, out num4);
				if (flag)
				{
					if (isCharsBuffer)
					{
						throw ADP.InvalidCast();
					}
					return -1L;
				}
				else
				{
					if (isCharsBuffer)
					{
						return (long)(num4 / 2);
					}
					return (long)num4;
				}
			}
			else
			{
				if ((isCharsBuffer && dataIndex < this._sequentialBytesRead / 2L) || (!isCharsBuffer && dataIndex < this._sequentialBytesRead))
				{
					throw ADP.NonSeqByteAccess(dataIndex, this._sequentialBytesRead, text);
				}
				if (isCharsBuffer)
				{
					dataIndex -= this._sequentialBytesRead / 2L;
				}
				else
				{
					dataIndex -= this._sequentialBytesRead;
				}
				if (dataIndex > 0L)
				{
					int num5 = this.readBytesOrCharsSequentialAccess(i, null, isCharsBuffer, 0, dataIndex);
					if ((long)num5 < dataIndex)
					{
						return 0L;
					}
				}
				length = Math.Min(length, buffer.Length - bufferIndex);
				if (length <= 0)
				{
					if (isCharsBuffer)
					{
						int num6;
						bool flag2 = !this.QueryFieldInfo(i, ODBC32.SQL_C.WCHAR, out num6);
						if (flag2)
						{
							throw ADP.InvalidCast();
						}
					}
					return 0L;
				}
				return (long)this.readBytesOrCharsSequentialAccess(i, buffer, isCharsBuffer, bufferIndex, (long)length);
			}
		}

		// Token: 0x060028B3 RID: 10419 RVA: 0x0010EB88 File Offset: 0x0010DF88
		private int readBytesOrCharsSequentialAccess(int i, Array buffer, bool isCharsBuffer, int bufferIndex, long bytesOrCharsLength)
		{
			int num = 0;
			string text = (isCharsBuffer ? "GetChars" : "GetBytes");
			long num2 = (isCharsBuffer ? checked(bytesOrCharsLength * 2L) : bytesOrCharsLength);
			CNativeBuffer buffer2 = this.Buffer;
			while (num2 > 0L)
			{
				int num3;
				int num4;
				bool flag;
				if (isCharsBuffer)
				{
					num3 = (int)Math.Min(num2, (long)(buffer2.Length - 4));
					flag = this.GetData(i, ODBC32.SQL_C.WCHAR, num3 + 2, out num4);
				}
				else
				{
					num3 = (int)Math.Min(num2, (long)(buffer2.Length - 2));
					flag = this.GetData(i, ODBC32.SQL_C.BINARY, num3, out num4);
				}
				if (!flag)
				{
					throw ADP.InvalidCast();
				}
				bool flag2 = false;
				if (num4 == 0)
				{
					break;
				}
				int num5;
				if (-4 == num4)
				{
					num5 = num3;
				}
				else if (num4 > num3)
				{
					num5 = num3;
				}
				else
				{
					num5 = num4;
					flag2 = true;
				}
				this._sequentialBytesRead += (long)num5;
				if (isCharsBuffer)
				{
					int num6 = num5 / 2;
					if (buffer != null)
					{
						buffer2.ReadChars(0, (char[])buffer, bufferIndex, num6);
						bufferIndex += num6;
					}
					num += num6;
				}
				else
				{
					if (buffer != null)
					{
						buffer2.ReadBytes(0, (byte[])buffer, bufferIndex, num5);
						bufferIndex += num5;
					}
					num += num5;
				}
				num2 -= (long)num5;
				if (flag2)
				{
					break;
				}
			}
			return num;
		}

		// Token: 0x060028B4 RID: 10420 RVA: 0x0010ECA4 File Offset: 0x0010E0A4
		private object internalGetBytes(int i)
		{
			if (this.dataCache.AccessIndex(i) == null)
			{
				int num = this.Buffer.Length - 4;
				int num2 = 0;
				int j;
				if (this.GetData(i, ODBC32.SQL_C.BINARY, num, out j))
				{
					CNativeBuffer buffer = this.Buffer;
					byte[] array;
					if (-4 != j)
					{
						array = new byte[j];
						this.Buffer.ReadBytes(0, array, num2, Math.Min(j, num));
						while (j > num)
						{
							bool data = this.GetData(i, ODBC32.SQL_C.BINARY, num, out j);
							num2 += num;
							buffer.ReadBytes(0, array, num2, Math.Min(j, num));
						}
					}
					else
					{
						List<byte[]> list = new List<byte[]>();
						int num3 = 0;
						do
						{
							int num4 = ((-4 != j) ? j : num);
							array = new byte[num4];
							num3 += num4;
							buffer.ReadBytes(0, array, 0, num4);
							list.Add(array);
						}
						while (-4 == j && this.GetData(i, ODBC32.SQL_C.BINARY, num, out j));
						array = new byte[num3];
						foreach (byte[] array2 in list)
						{
							array2.CopyTo(array, num2);
							num2 += array2.Length;
						}
					}
					this.dataCache[i] = array;
				}
			}
			return this.dataCache[i];
		}

		// Token: 0x060028B5 RID: 10421 RVA: 0x0010EE04 File Offset: 0x0010E204
		private SQLLEN GetColAttribute(int iColumn, ODBC32.SQL_DESC v3FieldId, ODBC32.SQL_COLUMN v2FieldId, ODBC32.HANDLER handler)
		{
			short num = 0;
			if (this.Connection == null || this._cmdWrapper.Canceling)
			{
				return -1;
			}
			OdbcStatementHandle statementHandle = this.StatementHandle;
			SQLLEN sqllen;
			ODBC32.RetCode retCode;
			if (this.Connection.IsV3Driver)
			{
				retCode = statementHandle.ColumnAttribute(iColumn + 1, (short)v3FieldId, this.Buffer, out num, out sqllen);
			}
			else
			{
				if (v2FieldId == (ODBC32.SQL_COLUMN)(-1))
				{
					return 0;
				}
				retCode = statementHandle.ColumnAttribute(iColumn + 1, (short)v2FieldId, this.Buffer, out num, out sqllen);
			}
			if (retCode != ODBC32.RetCode.SUCCESS)
			{
				if (retCode == ODBC32.RetCode.ERROR && "HY091" == this.Command.GetDiagSqlState())
				{
					this.Connection.FlagUnsupportedColAttr(v3FieldId, v2FieldId);
				}
				if (handler == ODBC32.HANDLER.THROW)
				{
					this.Connection.HandleError(statementHandle, retCode);
				}
				return -1;
			}
			return sqllen;
		}

		// Token: 0x060028B6 RID: 10422 RVA: 0x0010EEC4 File Offset: 0x0010E2C4
		private string GetColAttributeStr(int i, ODBC32.SQL_DESC v3FieldId, ODBC32.SQL_COLUMN v2FieldId, ODBC32.HANDLER handler)
		{
			short num = 0;
			CNativeBuffer buffer = this.Buffer;
			buffer.WriteInt16(0, 0);
			OdbcStatementHandle statementHandle = this.StatementHandle;
			if (this.Connection == null || this._cmdWrapper.Canceling || statementHandle == null)
			{
				return "";
			}
			ODBC32.RetCode retCode;
			if (this.Connection.IsV3Driver)
			{
				SQLLEN sqllen;
				retCode = statementHandle.ColumnAttribute(i + 1, (short)v3FieldId, buffer, out num, out sqllen);
			}
			else
			{
				if (v2FieldId == (ODBC32.SQL_COLUMN)(-1))
				{
					return null;
				}
				SQLLEN sqllen;
				retCode = statementHandle.ColumnAttribute(i + 1, (short)v2FieldId, buffer, out num, out sqllen);
			}
			if (retCode != ODBC32.RetCode.SUCCESS || num == 0)
			{
				if (retCode == ODBC32.RetCode.ERROR && "HY091" == this.Command.GetDiagSqlState())
				{
					this.Connection.FlagUnsupportedColAttr(v3FieldId, v2FieldId);
				}
				if (handler == ODBC32.HANDLER.THROW)
				{
					this.Connection.HandleError(statementHandle, retCode);
				}
				return null;
			}
			return buffer.PtrToStringUni(0, (int)(num / 2));
		}

		// Token: 0x060028B7 RID: 10423 RVA: 0x0010EF90 File Offset: 0x0010E390
		private string GetDescFieldStr(int i, ODBC32.SQL_DESC attribute, ODBC32.HANDLER handler)
		{
			int num = 0;
			if (this.Connection == null || this._cmdWrapper.Canceling)
			{
				return "";
			}
			if (!this.Connection.IsV3Driver)
			{
				return null;
			}
			CNativeBuffer buffer = this.Buffer;
			using (OdbcDescriptorHandle odbcDescriptorHandle = new OdbcDescriptorHandle(this.StatementHandle, ODBC32.SQL_ATTR.APP_PARAM_DESC))
			{
				ODBC32.RetCode descriptionField = odbcDescriptorHandle.GetDescriptionField(i + 1, attribute, buffer, out num);
				if (descriptionField != ODBC32.RetCode.SUCCESS || num == 0)
				{
					if (descriptionField == ODBC32.RetCode.ERROR && "HY091" == this.Command.GetDiagSqlState())
					{
						this.Connection.FlagUnsupportedColAttr(attribute, ODBC32.SQL_COLUMN.COUNT);
					}
					if (handler == ODBC32.HANDLER.THROW)
					{
						this.Connection.HandleError(this.StatementHandle, descriptionField);
					}
					return null;
				}
			}
			return buffer.PtrToStringUni(0, num / 2);
		}

		// Token: 0x060028B8 RID: 10424 RVA: 0x0010F074 File Offset: 0x0010E474
		private bool QueryFieldInfo(int i, ODBC32.SQL_C sqlctype, out int cbLengthOrIndicator)
		{
			int num = 0;
			if (sqlctype == ODBC32.SQL_C.WCHAR)
			{
				num = 2;
			}
			return this.GetData(i, sqlctype, num, out cbLengthOrIndicator);
		}

		// Token: 0x060028B9 RID: 10425 RVA: 0x0010F094 File Offset: 0x0010E494
		private bool GetData(int i, ODBC32.SQL_C sqlctype)
		{
			int num;
			return this.GetData(i, sqlctype, this.Buffer.Length - 4, out num);
		}

		// Token: 0x060028BA RID: 10426 RVA: 0x0010F0B8 File Offset: 0x0010E4B8
		private bool GetData(int i, ODBC32.SQL_C sqlctype, int cb, out int cbLengthOrIndicator)
		{
			IntPtr intPtr = IntPtr.Zero;
			if (this.IsCancelingCommand)
			{
				throw ADP.DataReaderNoData();
			}
			CNativeBuffer buffer = this.Buffer;
			ODBC32.RetCode data = this.StatementHandle.GetData(i + 1, sqlctype, buffer, cb, out intPtr);
			if (data != ODBC32.RetCode.SUCCESS)
			{
				if (data != ODBC32.RetCode.SUCCESS_WITH_INFO)
				{
					if (data != ODBC32.RetCode.NO_DATA)
					{
						this.Connection.HandleError(this.StatementHandle, data);
					}
					else
					{
						if (sqlctype != ODBC32.SQL_C.WCHAR && sqlctype != ODBC32.SQL_C.BINARY)
						{
							this.Connection.HandleError(this.StatementHandle, data);
						}
						if (intPtr == (IntPtr)(-4))
						{
							intPtr = (IntPtr)0;
						}
					}
				}
				else if ((int)intPtr == -4)
				{
				}
			}
			this.SetCurrentRowColumnInfo(this._row, i);
			if (intPtr == (IntPtr)(-1))
			{
				this.dataCache[i] = DBNull.Value;
				cbLengthOrIndicator = 0;
				return false;
			}
			cbLengthOrIndicator = (int)intPtr;
			return true;
		}

		/// <summary>Advances the <see cref="T:System.Data.Odbc.OdbcDataReader" /> to the next record.</summary>
		/// <returns>
		///   <see langword="true" /> if there are more rows; otherwise <see langword="false" />.</returns>
		// Token: 0x060028BB RID: 10427 RVA: 0x0010F190 File Offset: 0x0010E590
		public override bool Read()
		{
			if (this.IsClosed)
			{
				throw ADP.DataReaderClosed("Read");
			}
			if (this.IsCancelingCommand)
			{
				this._isRead = false;
				return false;
			}
			if (this._skipReadOnce)
			{
				this._skipReadOnce = false;
				return this._isRead;
			}
			if (this._noMoreRows || this._noMoreResults || this.IsCommandBehavior(CommandBehavior.SchemaOnly))
			{
				return false;
			}
			if (!this._isValidResult)
			{
				return false;
			}
			ODBC32.RetCode retCode = this.StatementHandle.Fetch();
			if (retCode != ODBC32.RetCode.SUCCESS)
			{
				if (retCode != ODBC32.RetCode.SUCCESS_WITH_INFO)
				{
					if (retCode != ODBC32.RetCode.NO_DATA)
					{
						this.Connection.HandleError(this.StatementHandle, retCode);
					}
					else
					{
						this._isRead = false;
						if (this._hasRows == OdbcDataReader.HasRowsStatus.DontKnow)
						{
							this._hasRows = OdbcDataReader.HasRowsStatus.HasNoRows;
						}
					}
				}
				else
				{
					this.Connection.HandleErrorNoThrow(this.StatementHandle, retCode);
					this._hasRows = OdbcDataReader.HasRowsStatus.HasRows;
					this._isRead = true;
				}
			}
			else
			{
				this._hasRows = OdbcDataReader.HasRowsStatus.HasRows;
				this._isRead = true;
			}
			this.dataCache.FlushValues();
			if (this.IsCommandBehavior(CommandBehavior.SingleRow))
			{
				this._noMoreRows = true;
				this.SetCurrentRowColumnInfo(-1, 0);
			}
			else
			{
				this.SetCurrentRowColumnInfo(this._row + 1, 0);
			}
			return this._isRead;
		}

		// Token: 0x060028BC RID: 10428 RVA: 0x0010F2B0 File Offset: 0x0010E6B0
		internal void FirstResult()
		{
			SQLLEN rowCount = this.GetRowCount();
			this.CalculateRecordsAffected(rowCount);
			short num;
			if (this.FieldCountNoThrow(out num) == ODBC32.RetCode.SUCCESS && num == 0)
			{
				this.NextResult();
				return;
			}
			this._isValidResult = true;
		}

		/// <summary>Advances the <see cref="T:System.Data.Odbc.OdbcDataReader" /> to the next result when reading the results of batch SQL statements.</summary>
		/// <returns>
		///   <see langword="true" /> if there are more result sets; otherwise <see langword="false" />.</returns>
		// Token: 0x060028BD RID: 10429 RVA: 0x0010F2F0 File Offset: 0x0010E6F0
		public override bool NextResult()
		{
			return this.NextResult(false, false);
		}

		// Token: 0x060028BE RID: 10430 RVA: 0x0010F308 File Offset: 0x0010E708
		private bool NextResult(bool disposing, bool allresults)
		{
			ODBC32.RetCode retCode = ODBC32.RetCode.SUCCESS;
			bool flag = false;
			bool flag2 = this.IsCommandBehavior(CommandBehavior.SingleResult);
			if (this.IsClosed)
			{
				throw ADP.DataReaderClosed("NextResult");
			}
			this._fieldNameLookup = null;
			if (this.IsCancelingCommand || this._noMoreResults)
			{
				return false;
			}
			this._isRead = false;
			this._hasRows = OdbcDataReader.HasRowsStatus.DontKnow;
			this._fieldNameLookup = null;
			this.metadata = null;
			this.schemaTable = null;
			int num = 0;
			OdbcErrorCollection odbcErrorCollection = null;
			ODBC32.RetCode retCode2;
			bool flag3;
			do
			{
				this._isValidResult = false;
				retCode2 = this.StatementHandle.MoreResults();
				flag3 = retCode2 == ODBC32.RetCode.SUCCESS || retCode2 == ODBC32.RetCode.SUCCESS_WITH_INFO;
				if (retCode2 == ODBC32.RetCode.SUCCESS_WITH_INFO)
				{
					this.Connection.HandleErrorNoThrow(this.StatementHandle, retCode2);
				}
				else if (!disposing && retCode2 != ODBC32.RetCode.NO_DATA && retCode2 != ODBC32.RetCode.SUCCESS)
				{
					if (odbcErrorCollection == null)
					{
						retCode = retCode2;
						odbcErrorCollection = new OdbcErrorCollection();
					}
					ODBC32.GetDiagErrors(odbcErrorCollection, null, this.StatementHandle, retCode2);
					num++;
				}
				if (!disposing && flag3)
				{
					num = 0;
					SQLLEN rowCount = this.GetRowCount();
					this.CalculateRecordsAffected(rowCount);
					if (!flag2)
					{
						short num2;
						this.FieldCountNoThrow(out num2);
						flag = num2 != 0;
						this._isValidResult = flag;
					}
				}
			}
			while ((!flag2 && flag3 && !flag) || (ODBC32.RetCode.NO_DATA != retCode2 && allresults && num < 2000) || (flag2 && flag3));
			if (2000 <= num)
			{
				Bid.Trace("<odbc.OdbcDataReader.NextResult|INFO> 2000 consecutive failed results");
			}
			if (retCode2 == ODBC32.RetCode.NO_DATA)
			{
				this.dataCache = null;
				this._noMoreResults = true;
			}
			if (odbcErrorCollection != null)
			{
				odbcErrorCollection.SetSource(this.Connection.Driver);
				OdbcException ex = OdbcException.CreateException(odbcErrorCollection, retCode);
				this.Connection.ConnectionIsAlive(ex);
				throw ex;
			}
			return flag3;
		}

		// Token: 0x060028BF RID: 10431 RVA: 0x0010F498 File Offset: 0x0010E898
		private void BuildMetaDataInfo()
		{
			int fieldCount = this.FieldCount;
			OdbcDataReader.MetaData[] array = new OdbcDataReader.MetaData[fieldCount];
			bool flag = this.IsCommandBehavior(CommandBehavior.KeyInfo);
			List<string> list;
			if (flag)
			{
				list = new List<string>();
			}
			else
			{
				list = null;
			}
			for (int i = 0; i < fieldCount; i++)
			{
				array[i] = new OdbcDataReader.MetaData();
				array[i].ordinal = i;
				TypeMap typeMap = TypeMap.FromSqlType((ODBC32.SQL_TYPE)this.GetColAttribute(i, ODBC32.SQL_DESC.CONCISE_TYPE, ODBC32.SQL_COLUMN.TYPE, ODBC32.HANDLER.THROW));
				if (typeMap._signType)
				{
					bool flag2 = this.GetColAttribute(i, ODBC32.SQL_DESC.UNSIGNED, ODBC32.SQL_COLUMN.UNSIGNED, ODBC32.HANDLER.THROW).ToInt64() != 0L;
					typeMap = TypeMap.UpgradeSignedType(typeMap, flag2);
				}
				array[i].typemap = typeMap;
				array[i].size = this.GetColAttribute(i, ODBC32.SQL_DESC.OCTET_LENGTH, ODBC32.SQL_COLUMN.LENGTH, ODBC32.HANDLER.IGNORE);
				ODBC32.SQL_TYPE sql_type = array[i].typemap._sql_type;
				if (sql_type - ODBC32.SQL_TYPE.WLONGVARCHAR <= 2)
				{
					OdbcDataReader.MetaData metaData = array[i];
					metaData.size /= 2;
				}
				array[i].precision = (byte)this.GetColAttribute(i, (ODBC32.SQL_DESC)4, ODBC32.SQL_COLUMN.PRECISION, ODBC32.HANDLER.IGNORE);
				array[i].scale = (byte)this.GetColAttribute(i, (ODBC32.SQL_DESC)5, ODBC32.SQL_COLUMN.SCALE, ODBC32.HANDLER.IGNORE);
				array[i].isAutoIncrement = this.GetColAttribute(i, ODBC32.SQL_DESC.AUTO_UNIQUE_VALUE, ODBC32.SQL_COLUMN.AUTO_INCREMENT, ODBC32.HANDLER.IGNORE) == 1;
				array[i].isReadOnly = this.GetColAttribute(i, ODBC32.SQL_DESC.UPDATABLE, ODBC32.SQL_COLUMN.UPDATABLE, ODBC32.HANDLER.IGNORE) == 0;
				ODBC32.SQL_NULLABILITY sql_NULLABILITY = (ODBC32.SQL_NULLABILITY)this.GetColAttribute(i, ODBC32.SQL_DESC.NULLABLE, ODBC32.SQL_COLUMN.NULLABLE, ODBC32.HANDLER.IGNORE);
				array[i].isNullable = sql_NULLABILITY == ODBC32.SQL_NULLABILITY.NULLABLE;
				ODBC32.SQL_TYPE sql_type2 = array[i].typemap._sql_type;
				if (sql_type2 == ODBC32.SQL_TYPE.WLONGVARCHAR || sql_type2 == ODBC32.SQL_TYPE.LONGVARBINARY || sql_type2 == ODBC32.SQL_TYPE.LONGVARCHAR)
				{
					array[i].isLong = true;
				}
				else
				{
					array[i].isLong = false;
				}
				if (this.IsCommandBehavior(CommandBehavior.KeyInfo))
				{
					if (!this.Connection.ProviderInfo.NoSqlCASSColumnKey)
					{
						bool flag3 = this.GetColAttribute(i, (ODBC32.SQL_DESC)1212, (ODBC32.SQL_COLUMN)(-1), ODBC32.HANDLER.IGNORE) == 1;
						if (flag3)
						{
							array[i].isKeyColumn = flag3;
							array[i].isUnique = true;
							flag = false;
						}
					}
					array[i].baseSchemaName = this.GetColAttributeStr(i, ODBC32.SQL_DESC.SCHEMA_NAME, ODBC32.SQL_COLUMN.OWNER_NAME, ODBC32.HANDLER.IGNORE);
					array[i].baseCatalogName = this.GetColAttributeStr(i, ODBC32.SQL_DESC.CATALOG_NAME, (ODBC32.SQL_COLUMN)(-1), ODBC32.HANDLER.IGNORE);
					array[i].baseTableName = this.GetColAttributeStr(i, ODBC32.SQL_DESC.BASE_TABLE_NAME, ODBC32.SQL_COLUMN.TABLE_NAME, ODBC32.HANDLER.IGNORE);
					array[i].baseColumnName = this.GetColAttributeStr(i, ODBC32.SQL_DESC.BASE_COLUMN_NAME, ODBC32.SQL_COLUMN.NAME, ODBC32.HANDLER.IGNORE);
					if (this.Connection.IsV3Driver)
					{
						if (array[i].baseTableName == null || array[i].baseTableName.Length == 0)
						{
							array[i].baseTableName = this.GetDescFieldStr(i, ODBC32.SQL_DESC.BASE_TABLE_NAME, ODBC32.HANDLER.IGNORE);
						}
						if (array[i].baseColumnName == null || array[i].baseColumnName.Length == 0)
						{
							array[i].baseColumnName = this.GetDescFieldStr(i, ODBC32.SQL_DESC.BASE_COLUMN_NAME, ODBC32.HANDLER.IGNORE);
						}
					}
					if (array[i].baseTableName != null && !list.Contains(array[i].baseTableName))
					{
						list.Add(array[i].baseTableName);
					}
				}
				if ((array[i].isKeyColumn || array[i].isAutoIncrement) && sql_NULLABILITY == ODBC32.SQL_NULLABILITY.UNKNOWN)
				{
					array[i].isNullable = false;
				}
			}
			if (!this.Connection.ProviderInfo.NoSqlCASSColumnKey)
			{
				for (int j = fieldCount; j < fieldCount + this._hiddenColumns; j++)
				{
					bool flag3 = this.GetColAttribute(j, (ODBC32.SQL_DESC)1212, (ODBC32.SQL_COLUMN)(-1), ODBC32.HANDLER.IGNORE) == 1;
					if (flag3)
					{
						bool flag4 = this.GetColAttribute(j, (ODBC32.SQL_DESC)1211, (ODBC32.SQL_COLUMN)(-1), ODBC32.HANDLER.IGNORE) == 1;
						if (flag4)
						{
							for (int k = 0; k < fieldCount; k++)
							{
								array[k].isKeyColumn = false;
								array[k].isUnique = false;
							}
						}
					}
				}
			}
			this.metadata = array;
			if (this.IsCommandBehavior(CommandBehavior.KeyInfo))
			{
				if (list != null && list.Count > 0)
				{
					List<string>.Enumerator enumerator = list.GetEnumerator();
					OdbcDataReader.QualifiedTableName qualifiedTableName = new OdbcDataReader.QualifiedTableName(this.Connection.QuoteChar("GetSchemaTable"));
					while (enumerator.MoveNext())
					{
						string text = enumerator.Current;
						qualifiedTableName.Table = text;
						if (this.RetrieveKeyInfo(flag, qualifiedTableName, false) <= 0)
						{
							this.RetrieveKeyInfo(flag, qualifiedTableName, true);
						}
					}
					return;
				}
				OdbcDataReader.QualifiedTableName qualifiedTableName2 = new OdbcDataReader.QualifiedTableName(this.Connection.QuoteChar("GetSchemaTable"), this.GetTableNameFromCommandText());
				if (!ADP.IsEmpty(qualifiedTableName2.Table))
				{
					this.SetBaseTableNames(qualifiedTableName2);
					if (this.RetrieveKeyInfo(flag, qualifiedTableName2, false) <= 0)
					{
						this.RetrieveKeyInfo(flag, qualifiedTableName2, true);
					}
				}
			}
		}

		// Token: 0x060028C0 RID: 10432 RVA: 0x0010F8D4 File Offset: 0x0010ECD4
		private DataTable NewSchemaTable()
		{
			DataTable dataTable = new DataTable("SchemaTable");
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.MinimumCapacity = this.FieldCount;
			DataColumnCollection columns = dataTable.Columns;
			columns.Add(new DataColumn("ColumnName", typeof(string)));
			columns.Add(new DataColumn("ColumnOrdinal", typeof(int)));
			columns.Add(new DataColumn("ColumnSize", typeof(int)));
			columns.Add(new DataColumn("NumericPrecision", typeof(short)));
			columns.Add(new DataColumn("NumericScale", typeof(short)));
			columns.Add(new DataColumn("DataType", typeof(object)));
			columns.Add(new DataColumn("ProviderType", typeof(int)));
			columns.Add(new DataColumn("IsLong", typeof(bool)));
			columns.Add(new DataColumn("AllowDBNull", typeof(bool)));
			columns.Add(new DataColumn("IsReadOnly", typeof(bool)));
			columns.Add(new DataColumn("IsRowVersion", typeof(bool)));
			columns.Add(new DataColumn("IsUnique", typeof(bool)));
			columns.Add(new DataColumn("IsKey", typeof(bool)));
			columns.Add(new DataColumn("IsAutoIncrement", typeof(bool)));
			columns.Add(new DataColumn("BaseSchemaName", typeof(string)));
			columns.Add(new DataColumn("BaseCatalogName", typeof(string)));
			columns.Add(new DataColumn("BaseTableName", typeof(string)));
			columns.Add(new DataColumn("BaseColumnName", typeof(string)));
			foreach (object obj in columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				dataColumn.ReadOnly = true;
			}
			return dataTable;
		}

		/// <summary>Returns a <see cref="T:System.Data.DataTable" /> that describes the column metadata of the <see cref="T:System.Data.Odbc.OdbcDataReader" />.</summary>
		/// <returns>A <see cref="T:System.Data.DataTable" /> that describes the column metadata.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Data.Odbc.OdbcDataReader" /> is closed.</exception>
		// Token: 0x060028C1 RID: 10433 RVA: 0x0010FB34 File Offset: 0x0010EF34
		public override DataTable GetSchemaTable()
		{
			if (this.IsClosed)
			{
				throw ADP.DataReaderClosed("GetSchemaTable");
			}
			if (this._noMoreResults)
			{
				return null;
			}
			if (this.schemaTable != null)
			{
				return this.schemaTable;
			}
			DataTable dataTable = this.NewSchemaTable();
			if (this.FieldCount == 0)
			{
				return dataTable;
			}
			if (this.metadata == null)
			{
				this.BuildMetaDataInfo();
			}
			DataColumn dataColumn = dataTable.Columns["ColumnName"];
			DataColumn dataColumn2 = dataTable.Columns["ColumnOrdinal"];
			DataColumn dataColumn3 = dataTable.Columns["ColumnSize"];
			DataColumn dataColumn4 = dataTable.Columns["NumericPrecision"];
			DataColumn dataColumn5 = dataTable.Columns["NumericScale"];
			DataColumn dataColumn6 = dataTable.Columns["DataType"];
			DataColumn dataColumn7 = dataTable.Columns["ProviderType"];
			DataColumn dataColumn8 = dataTable.Columns["IsLong"];
			DataColumn dataColumn9 = dataTable.Columns["AllowDBNull"];
			DataColumn dataColumn10 = dataTable.Columns["IsReadOnly"];
			DataColumn dataColumn11 = dataTable.Columns["IsRowVersion"];
			DataColumn dataColumn12 = dataTable.Columns["IsUnique"];
			DataColumn dataColumn13 = dataTable.Columns["IsKey"];
			DataColumn dataColumn14 = dataTable.Columns["IsAutoIncrement"];
			DataColumn dataColumn15 = dataTable.Columns["BaseSchemaName"];
			DataColumn dataColumn16 = dataTable.Columns["BaseCatalogName"];
			DataColumn dataColumn17 = dataTable.Columns["BaseTableName"];
			DataColumn dataColumn18 = dataTable.Columns["BaseColumnName"];
			int fieldCount = this.FieldCount;
			for (int i = 0; i < fieldCount; i++)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow[dataColumn] = this.GetName(i);
				dataRow[dataColumn2] = i;
				dataRow[dataColumn3] = (int)Math.Min(Math.Max(-2147483648L, this.metadata[i].size.ToInt64()), 2147483647L);
				dataRow[dataColumn4] = (short)this.metadata[i].precision;
				dataRow[dataColumn5] = (short)this.metadata[i].scale;
				dataRow[dataColumn6] = this.metadata[i].typemap._type;
				dataRow[dataColumn7] = this.metadata[i].typemap._odbcType;
				dataRow[dataColumn8] = this.metadata[i].isLong;
				dataRow[dataColumn9] = this.metadata[i].isNullable;
				dataRow[dataColumn10] = this.metadata[i].isReadOnly;
				dataRow[dataColumn11] = this.metadata[i].isRowVersion;
				dataRow[dataColumn12] = this.metadata[i].isUnique;
				dataRow[dataColumn13] = this.metadata[i].isKeyColumn;
				dataRow[dataColumn14] = this.metadata[i].isAutoIncrement;
				dataRow[dataColumn15] = this.metadata[i].baseSchemaName;
				dataRow[dataColumn16] = this.metadata[i].baseCatalogName;
				dataRow[dataColumn17] = this.metadata[i].baseTableName;
				dataRow[dataColumn18] = this.metadata[i].baseColumnName;
				dataTable.Rows.Add(dataRow);
				dataRow.AcceptChanges();
			}
			this.schemaTable = dataTable;
			return dataTable;
		}

		// Token: 0x060028C2 RID: 10434 RVA: 0x0010FED4 File Offset: 0x0010F2D4
		internal int RetrieveKeyInfo(bool needkeyinfo, OdbcDataReader.QualifiedTableName qualifiedTableName, bool quoted)
		{
			int num = 0;
			IntPtr intPtr = IntPtr.Zero;
			if (this.IsClosed || this._cmdWrapper == null)
			{
				return 0;
			}
			this._cmdWrapper.CreateKeyInfoStatementHandle();
			CNativeBuffer buffer = this.Buffer;
			bool flag = false;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				buffer.DangerousAddRef(ref flag);
				ODBC32.RetCode retCode;
				if (needkeyinfo)
				{
					if (!this.Connection.ProviderInfo.NoSqlPrimaryKeys)
					{
						retCode = this.KeyInfoStatementHandle.PrimaryKeys(qualifiedTableName.Catalog, qualifiedTableName.Schema, qualifiedTableName.GetTable(quoted));
						if (retCode == ODBC32.RetCode.SUCCESS || retCode == ODBC32.RetCode.SUCCESS_WITH_INFO)
						{
							bool flag2 = false;
							buffer.WriteInt16(0, 0);
							retCode = this.KeyInfoStatementHandle.BindColumn2(4, ODBC32.SQL_C.WCHAR, buffer.PtrOffset(0, 256), (IntPtr)256, buffer.PtrOffset(256, IntPtr.Size).Handle);
							while (this.KeyInfoStatementHandle.Fetch() == ODBC32.RetCode.SUCCESS)
							{
								intPtr = buffer.ReadIntPtr(256);
								string text = buffer.PtrToStringUni(0, (int)intPtr / 2);
								int num2 = this.GetOrdinalFromBaseColName(text);
								if (num2 == -1)
								{
									flag2 = true;
									break;
								}
								num++;
								this.metadata[num2].isKeyColumn = true;
								this.metadata[num2].isUnique = true;
								this.metadata[num2].isNullable = false;
								this.metadata[num2].baseTableName = qualifiedTableName.Table;
								if (this.metadata[num2].baseColumnName == null)
								{
									this.metadata[num2].baseColumnName = text;
								}
							}
							if (flag2)
							{
								foreach (OdbcDataReader.MetaData metaData in this.metadata)
								{
									metaData.isKeyColumn = false;
								}
							}
							retCode = this.KeyInfoStatementHandle.BindColumn3(4, ODBC32.SQL_C.WCHAR, buffer.DangerousGetHandle());
						}
						else if ("IM001" == this.Command.GetDiagSqlState())
						{
							this.Connection.ProviderInfo.NoSqlPrimaryKeys = true;
						}
					}
					if (num == 0)
					{
						this.KeyInfoStatementHandle.MoreResults();
						num += this.RetrieveKeyInfoFromStatistics(qualifiedTableName, quoted);
					}
					this.KeyInfoStatementHandle.MoreResults();
				}
				retCode = this.KeyInfoStatementHandle.SpecialColumns(qualifiedTableName.GetTable(quoted));
				if (retCode == ODBC32.RetCode.SUCCESS || retCode == ODBC32.RetCode.SUCCESS_WITH_INFO)
				{
					intPtr = IntPtr.Zero;
					buffer.WriteInt16(0, 0);
					retCode = this.KeyInfoStatementHandle.BindColumn2(2, ODBC32.SQL_C.WCHAR, buffer.PtrOffset(0, 256), (IntPtr)256, buffer.PtrOffset(256, IntPtr.Size).Handle);
					while (this.KeyInfoStatementHandle.Fetch() == ODBC32.RetCode.SUCCESS)
					{
						intPtr = buffer.ReadIntPtr(256);
						string text = buffer.PtrToStringUni(0, (int)intPtr / 2);
						int num2 = this.GetOrdinalFromBaseColName(text);
						if (num2 != -1)
						{
							this.metadata[num2].isRowVersion = true;
							if (this.metadata[num2].baseColumnName == null)
							{
								this.metadata[num2].baseColumnName = text;
							}
						}
					}
					retCode = this.KeyInfoStatementHandle.BindColumn3(2, ODBC32.SQL_C.WCHAR, buffer.DangerousGetHandle());
					retCode = this.KeyInfoStatementHandle.MoreResults();
				}
			}
			finally
			{
				if (flag)
				{
					buffer.DangerousRelease();
				}
			}
			return num;
		}

		// Token: 0x060028C3 RID: 10435 RVA: 0x00110208 File Offset: 0x0010F608
		private int RetrieveKeyInfoFromStatistics(OdbcDataReader.QualifiedTableName qualifiedTableName, bool quoted)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			int[] array = new int[16];
			int[] array2 = new int[16];
			int num = 0;
			int num2 = 0;
			bool flag = false;
			IntPtr intPtr = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			int num3 = 0;
			string text4 = string.Copy(qualifiedTableName.GetTable(quoted));
			ODBC32.RetCode retCode = this.KeyInfoStatementHandle.Statistics(text4);
			if (retCode != ODBC32.RetCode.SUCCESS)
			{
				return 0;
			}
			CNativeBuffer buffer = this.Buffer;
			bool flag2 = false;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				buffer.DangerousAddRef(ref flag2);
				HandleRef handleRef = buffer.PtrOffset(0, 256);
				HandleRef handleRef2 = buffer.PtrOffset(256, 256);
				HandleRef handleRef3 = buffer.PtrOffset(512, 4);
				IntPtr handle = buffer.PtrOffset(520, IntPtr.Size).Handle;
				IntPtr handle2 = buffer.PtrOffset(528, IntPtr.Size).Handle;
				IntPtr handle3 = buffer.PtrOffset(536, IntPtr.Size).Handle;
				buffer.WriteInt16(256, 0);
				retCode = this.KeyInfoStatementHandle.BindColumn2(6, ODBC32.SQL_C.WCHAR, handleRef2, (IntPtr)256, handle2);
				retCode = this.KeyInfoStatementHandle.BindColumn2(8, ODBC32.SQL_C.SSHORT, handleRef3, (IntPtr)4, handle3);
				buffer.WriteInt16(512, 0);
				retCode = this.KeyInfoStatementHandle.BindColumn2(9, ODBC32.SQL_C.WCHAR, handleRef, (IntPtr)256, handle);
				while (this.KeyInfoStatementHandle.Fetch() == ODBC32.RetCode.SUCCESS)
				{
					intPtr2 = buffer.ReadIntPtr(520);
					intPtr = buffer.ReadIntPtr(528);
					if (buffer.ReadInt16(256) != 0)
					{
						text = buffer.PtrToStringUni(0, (int)intPtr2 / 2);
						text2 = buffer.PtrToStringUni(256, (int)intPtr / 2);
						int num4 = (int)buffer.ReadInt16(512);
						if (this.SameIndexColumn(text3, text2, num4, num2))
						{
							if (!flag)
							{
								num4 = this.GetOrdinalFromBaseColName(text, qualifiedTableName.Table);
								if (num4 == -1)
								{
									flag = true;
								}
								else if (num2 < 16)
								{
									array[num2++] = num4;
								}
								else
								{
									flag = true;
								}
							}
						}
						else
						{
							if (!flag && num2 != 0 && (num == 0 || num > num2))
							{
								num = num2;
								for (int i = 0; i < num2; i++)
								{
									array2[i] = array[i];
								}
							}
							num2 = 0;
							text3 = text2;
							flag = false;
							num4 = this.GetOrdinalFromBaseColName(text, qualifiedTableName.Table);
							if (num4 == -1)
							{
								flag = true;
							}
							else
							{
								array[num2++] = num4;
							}
						}
					}
				}
				if (!flag && num2 != 0 && (num == 0 || num > num2))
				{
					num = num2;
					for (int j = 0; j < num2; j++)
					{
						array2[j] = array[j];
					}
				}
				if (num != 0)
				{
					for (int k = 0; k < num; k++)
					{
						int num5 = array2[k];
						num3++;
						this.metadata[num5].isKeyColumn = true;
						this.metadata[num5].isNullable = false;
						this.metadata[num5].isUnique = true;
						if (this.metadata[num5].baseTableName == null)
						{
							this.metadata[num5].baseTableName = qualifiedTableName.Table;
						}
						if (this.metadata[num5].baseColumnName == null)
						{
							this.metadata[num5].baseColumnName = text;
						}
					}
				}
				this._cmdWrapper.FreeKeyInfoStatementHandle(ODBC32.STMT.UNBIND);
			}
			finally
			{
				if (flag2)
				{
					buffer.DangerousRelease();
				}
			}
			return num3;
		}

		// Token: 0x060028C4 RID: 10436 RVA: 0x00110584 File Offset: 0x0010F984
		internal bool SameIndexColumn(string currentindexname, string indexname, int ordinal, int ncols)
		{
			return !ADP.IsEmpty(currentindexname) && (currentindexname == indexname && ordinal == ncols + 1);
		}

		// Token: 0x060028C5 RID: 10437 RVA: 0x001105B0 File Offset: 0x0010F9B0
		internal int GetOrdinalFromBaseColName(string columnname)
		{
			return this.GetOrdinalFromBaseColName(columnname, null);
		}

		// Token: 0x060028C6 RID: 10438 RVA: 0x001105C8 File Offset: 0x0010F9C8
		internal int GetOrdinalFromBaseColName(string columnname, string tablename)
		{
			if (ADP.IsEmpty(columnname))
			{
				return -1;
			}
			if (this.metadata != null)
			{
				int fieldCount = this.FieldCount;
				for (int i = 0; i < fieldCount; i++)
				{
					if (this.metadata[i].baseColumnName != null && columnname == this.metadata[i].baseColumnName)
					{
						if (ADP.IsEmpty(tablename))
						{
							return i;
						}
						if (tablename == this.metadata[i].baseTableName)
						{
							return i;
						}
					}
				}
			}
			return this.IndexOf(columnname);
		}

		// Token: 0x060028C7 RID: 10439 RVA: 0x00110648 File Offset: 0x0010FA48
		internal string GetTableNameFromCommandText()
		{
			if (this.command == null)
			{
				return null;
			}
			string text = this._cmdText;
			if (ADP.IsEmpty(text))
			{
				return null;
			}
			CStringTokenizer cstringTokenizer = new CStringTokenizer(text, this.Connection.QuoteChar("GetSchemaTable")[0], this.Connection.EscapeChar("GetSchemaTable"));
			int num;
			if (cstringTokenizer.StartsWith("select"))
			{
				num = cstringTokenizer.FindTokenIndex("from");
			}
			else if (cstringTokenizer.StartsWith("insert") || cstringTokenizer.StartsWith("update") || cstringTokenizer.StartsWith("delete"))
			{
				num = cstringTokenizer.CurrentPosition;
			}
			else
			{
				num = -1;
			}
			if (num == -1)
			{
				return null;
			}
			string text2 = cstringTokenizer.NextToken();
			text = cstringTokenizer.NextToken();
			if (text.Length > 0 && text[0] == ',')
			{
				return null;
			}
			if (text.Length == 2 && (text[0] == 'a' || text[0] == 'A') && (text[1] == 's' || text[1] == 'S'))
			{
				text = cstringTokenizer.NextToken();
				text = cstringTokenizer.NextToken();
				if (text.Length > 0 && text[0] == ',')
				{
					return null;
				}
			}
			return text2;
		}

		// Token: 0x060028C8 RID: 10440 RVA: 0x00110770 File Offset: 0x0010FB70
		internal void SetBaseTableNames(OdbcDataReader.QualifiedTableName qualifiedTableName)
		{
			int fieldCount = this.FieldCount;
			for (int i = 0; i < fieldCount; i++)
			{
				if (this.metadata[i].baseTableName == null)
				{
					this.metadata[i].baseTableName = qualifiedTableName.Table;
					this.metadata[i].baseSchemaName = qualifiedTableName.Schema;
					this.metadata[i].baseCatalogName = qualifiedTableName.Catalog;
				}
			}
		}

		// Token: 0x04001A89 RID: 6793
		private OdbcCommand command;

		// Token: 0x04001A8A RID: 6794
		private int recordAffected = -1;

		// Token: 0x04001A8B RID: 6795
		private FieldNameLookup _fieldNameLookup;

		// Token: 0x04001A8C RID: 6796
		private DbCache dataCache;

		// Token: 0x04001A8D RID: 6797
		private OdbcDataReader.HasRowsStatus _hasRows;

		// Token: 0x04001A8E RID: 6798
		private bool _isClosed;

		// Token: 0x04001A8F RID: 6799
		private bool _isRead;

		// Token: 0x04001A90 RID: 6800
		private bool _isValidResult;

		// Token: 0x04001A91 RID: 6801
		private bool _noMoreResults;

		// Token: 0x04001A92 RID: 6802
		private bool _noMoreRows;

		// Token: 0x04001A93 RID: 6803
		private bool _skipReadOnce;

		// Token: 0x04001A94 RID: 6804
		private int _hiddenColumns;

		// Token: 0x04001A95 RID: 6805
		private CommandBehavior _commandBehavior;

		// Token: 0x04001A96 RID: 6806
		private int _row = -1;

		// Token: 0x04001A97 RID: 6807
		private int _column = -1;

		// Token: 0x04001A98 RID: 6808
		private long _sequentialBytesRead;

		// Token: 0x04001A99 RID: 6809
		private static int _objectTypeCount;

		// Token: 0x04001A9A RID: 6810
		internal readonly int ObjectID = Interlocked.Increment(ref OdbcDataReader._objectTypeCount);

		// Token: 0x04001A9B RID: 6811
		private OdbcDataReader.MetaData[] metadata;

		// Token: 0x04001A9C RID: 6812
		private DataTable schemaTable;

		// Token: 0x04001A9D RID: 6813
		private string _cmdText;

		// Token: 0x04001A9E RID: 6814
		private CMDWrapper _cmdWrapper;

		// Token: 0x0200041E RID: 1054
		private enum HasRowsStatus
		{
			// Token: 0x040022BC RID: 8892
			DontKnow,
			// Token: 0x040022BD RID: 8893
			HasRows,
			// Token: 0x040022BE RID: 8894
			HasNoRows
		}

		// Token: 0x0200041F RID: 1055
		internal sealed class QualifiedTableName
		{
			// Token: 0x17000865 RID: 2149
			// (get) Token: 0x060035E7 RID: 13799 RVA: 0x00147ACC File Offset: 0x00146ECC
			internal string Catalog
			{
				get
				{
					return this._catalogName;
				}
			}

			// Token: 0x17000866 RID: 2150
			// (get) Token: 0x060035E8 RID: 13800 RVA: 0x00147AE0 File Offset: 0x00146EE0
			internal string Schema
			{
				get
				{
					return this._schemaName;
				}
			}

			// Token: 0x17000867 RID: 2151
			// (get) Token: 0x060035E9 RID: 13801 RVA: 0x00147AF4 File Offset: 0x00146EF4
			// (set) Token: 0x060035EA RID: 13802 RVA: 0x00147B08 File Offset: 0x00146F08
			internal string Table
			{
				get
				{
					return this._tableName;
				}
				set
				{
					this._quotedTableName = value;
					this._tableName = this.UnQuote(value);
				}
			}

			// Token: 0x17000868 RID: 2152
			// (get) Token: 0x060035EB RID: 13803 RVA: 0x00147B2C File Offset: 0x00146F2C
			internal string QuotedTable
			{
				get
				{
					return this._quotedTableName;
				}
			}

			// Token: 0x060035EC RID: 13804 RVA: 0x00147B40 File Offset: 0x00146F40
			internal string GetTable(bool flag)
			{
				if (!flag)
				{
					return this.Table;
				}
				return this.QuotedTable;
			}

			// Token: 0x060035ED RID: 13805 RVA: 0x00147B60 File Offset: 0x00146F60
			internal QualifiedTableName(string quoteChar)
			{
				this._quoteChar = quoteChar;
			}

			// Token: 0x060035EE RID: 13806 RVA: 0x00147B7C File Offset: 0x00146F7C
			internal QualifiedTableName(string quoteChar, string qualifiedname)
			{
				this._quoteChar = quoteChar;
				string[] array = DbCommandBuilder.ParseProcedureName(qualifiedname, quoteChar, quoteChar);
				this._catalogName = this.UnQuote(array[1]);
				this._schemaName = this.UnQuote(array[2]);
				this._quotedTableName = array[3];
				this._tableName = this.UnQuote(array[3]);
			}

			// Token: 0x060035EF RID: 13807 RVA: 0x00147BD8 File Offset: 0x00146FD8
			private string UnQuote(string str)
			{
				if (str != null && str.Length > 0)
				{
					char c = this._quoteChar[0];
					if (str[0] == c && str.Length > 1 && str[str.Length - 1] == c)
					{
						str = str.Substring(1, str.Length - 2);
					}
				}
				return str;
			}

			// Token: 0x040022BF RID: 8895
			private string _catalogName;

			// Token: 0x040022C0 RID: 8896
			private string _schemaName;

			// Token: 0x040022C1 RID: 8897
			private string _tableName;

			// Token: 0x040022C2 RID: 8898
			private string _quotedTableName;

			// Token: 0x040022C3 RID: 8899
			private string _quoteChar;
		}

		// Token: 0x02000420 RID: 1056
		private sealed class MetaData
		{
			// Token: 0x040022C4 RID: 8900
			internal int ordinal;

			// Token: 0x040022C5 RID: 8901
			internal TypeMap typemap;

			// Token: 0x040022C6 RID: 8902
			internal SQLLEN size;

			// Token: 0x040022C7 RID: 8903
			internal byte precision;

			// Token: 0x040022C8 RID: 8904
			internal byte scale;

			// Token: 0x040022C9 RID: 8905
			internal bool isAutoIncrement;

			// Token: 0x040022CA RID: 8906
			internal bool isUnique;

			// Token: 0x040022CB RID: 8907
			internal bool isReadOnly;

			// Token: 0x040022CC RID: 8908
			internal bool isNullable;

			// Token: 0x040022CD RID: 8909
			internal bool isRowVersion;

			// Token: 0x040022CE RID: 8910
			internal bool isLong;

			// Token: 0x040022CF RID: 8911
			internal bool isKeyColumn;

			// Token: 0x040022D0 RID: 8912
			internal string baseSchemaName;

			// Token: 0x040022D1 RID: 8913
			internal string baseCatalogName;

			// Token: 0x040022D2 RID: 8914
			internal string baseTableName;

			// Token: 0x040022D3 RID: 8915
			internal string baseColumnName;
		}
	}
}
