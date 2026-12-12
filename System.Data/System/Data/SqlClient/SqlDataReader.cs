using System;
using System.Collections;
using System.ComponentModel;
using System.Data.Common;
using System.Data.ProviderBase;
using System.Data.SqlTypes;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.SqlServer.Server;

namespace System.Data.SqlClient
{
	// Token: 0x020002DE RID: 734
	public class SqlDataReader : DbDataReader, IDataReader, IDisposable, IDataRecord
	{
		// Token: 0x060025C4 RID: 9668 RVA: 0x0029D428 File Offset: 0x0029C828
		internal SqlDataReader(SqlCommand command, CommandBehavior behavior)
		{
			this._command = command;
			this._commandBehavior = behavior;
			if (this._command != null)
			{
				this._timeoutSeconds = command.CommandTimeout;
				this._connection = command.Connection;
				if (this._connection != null)
				{
					this._statistics = this._connection.Statistics;
					this._typeSystem = this._connection.TypeSystem;
				}
			}
			this._dataReady = false;
			this._metaDataConsumed = false;
			this._hasRows = false;
			this._browseModeInfoConsumed = false;
		}

		// Token: 0x170005F4 RID: 1524
		// (set) Token: 0x060025C5 RID: 9669 RVA: 0x0029D4C8 File Offset: 0x0029C8C8
		internal bool BrowseModeInfoConsumed
		{
			set
			{
				this._browseModeInfoConsumed = value;
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x060025C6 RID: 9670 RVA: 0x0029D4E8 File Offset: 0x0029C8E8
		internal SqlCommand Command
		{
			get
			{
				return this._command;
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x060025C7 RID: 9671 RVA: 0x0029D508 File Offset: 0x0029C908
		protected SqlConnection Connection
		{
			get
			{
				return this._connection;
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x060025C8 RID: 9672 RVA: 0x0029D528 File Offset: 0x0029C928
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

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x060025C9 RID: 9673 RVA: 0x0029D558 File Offset: 0x0029C958
		public override int FieldCount
		{
			get
			{
				if (this.IsClosed)
				{
					throw ADP.DataReaderClosed("FieldCount");
				}
				if (this.MetaData == null)
				{
					return 0;
				}
				return this._metaData.Length;
			}
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x060025CA RID: 9674 RVA: 0x0029D598 File Offset: 0x0029C998
		public override bool HasRows
		{
			get
			{
				if (this.IsClosed)
				{
					throw ADP.DataReaderClosed("HasRows");
				}
				return this._hasRows;
			}
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x060025CB RID: 9675 RVA: 0x0029D5C8 File Offset: 0x0029C9C8
		public override bool IsClosed
		{
			get
			{
				return this._isClosed;
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x060025CC RID: 9676 RVA: 0x0029D5E8 File Offset: 0x0029C9E8
		// (set) Token: 0x060025CD RID: 9677 RVA: 0x0029D608 File Offset: 0x0029CA08
		internal bool IsInitialized
		{
			get
			{
				return this._isInitialized;
			}
			set
			{
				this._isInitialized = value;
			}
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x060025CE RID: 9678 RVA: 0x0029D628 File Offset: 0x0029CA28
		internal _SqlMetaDataSet MetaData
		{
			get
			{
				if (this.IsClosed)
				{
					throw ADP.DataReaderClosed("MetaData");
				}
				if (this._metaData == null && !this._metaDataConsumed)
				{
					RuntimeHelpers.PrepareConstrainedRegions();
					try
					{
						this.ConsumeMetaData();
					}
					catch (OutOfMemoryException ex)
					{
						this._isClosed = true;
						if (this._connection != null)
						{
							this._connection.Abort(ex);
						}
						throw;
					}
					catch (StackOverflowException ex2)
					{
						this._isClosed = true;
						if (this._connection != null)
						{
							this._connection.Abort(ex2);
						}
						throw;
					}
					catch (ThreadAbortException ex3)
					{
						this._isClosed = true;
						if (this._connection != null)
						{
							this._connection.Abort(ex3);
						}
						throw;
					}
				}
				return this._metaData;
			}
		}

		// Token: 0x060025CF RID: 9679 RVA: 0x0029D728 File Offset: 0x0029CB28
		internal virtual SmiExtendedMetaData[] GetInternalSmiMetaData()
		{
			SmiExtendedMetaData[] array = null;
			_SqlMetaDataSet metaData = this.MetaData;
			if (metaData != null && 0 < metaData.Length)
			{
				array = new SmiExtendedMetaData[metaData.visibleColumns];
				for (int i = 0; i < metaData.Length; i++)
				{
					_SqlMetaData sqlMetaData = metaData[i];
					if (!sqlMetaData.isHidden)
					{
						SqlCollation collation = sqlMetaData.collation;
						string text = null;
						string text2 = null;
						string text3 = null;
						if (SqlDbType.Xml == sqlMetaData.type)
						{
							text = sqlMetaData.xmlSchemaCollectionDatabase;
							text2 = sqlMetaData.xmlSchemaCollectionOwningSchema;
							text3 = sqlMetaData.xmlSchemaCollectionName;
						}
						else if (SqlDbType.Udt == sqlMetaData.type)
						{
							SqlConnection.CheckGetExtendedUDTInfo(sqlMetaData, true);
							text = sqlMetaData.udtDatabaseName;
							text2 = sqlMetaData.udtSchemaName;
							text3 = sqlMetaData.udtTypeName;
						}
						int num = sqlMetaData.length;
						if (num > 8000)
						{
							num = -1;
						}
						else if (SqlDbType.NChar == sqlMetaData.type || SqlDbType.NVarChar == sqlMetaData.type)
						{
							num /= ADP.CharSize;
						}
						array[i] = new SmiQueryMetaData(sqlMetaData.type, (long)num, sqlMetaData.precision, sqlMetaData.scale, (long)((collation != null) ? collation.LCID : this._defaultLCID), (collation != null) ? collation.SqlCompareOptions : SqlCompareOptions.None, sqlMetaData.udtType, false, null, null, sqlMetaData.column, text, text2, text3, sqlMetaData.isNullable, sqlMetaData.serverName, sqlMetaData.catalogName, sqlMetaData.schemaName, sqlMetaData.tableName, sqlMetaData.baseColumn, sqlMetaData.isKey, sqlMetaData.isIdentity, 0 == sqlMetaData.updatability, sqlMetaData.isExpression, sqlMetaData.isDifferentName, sqlMetaData.isHidden);
					}
				}
			}
			return array;
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x060025D0 RID: 9680 RVA: 0x0029D8D8 File Offset: 0x0029CCD8
		public override int RecordsAffected
		{
			get
			{
				if (this._command != null)
				{
					return this._command.InternalRecordsAffected;
				}
				return this._recordsAffected;
			}
		}

		// Token: 0x170005FE RID: 1534
		// (set) Token: 0x060025D1 RID: 9681 RVA: 0x0029D908 File Offset: 0x0029CD08
		internal string ResetOptionsString
		{
			set
			{
				this._resetOptionsString = value;
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x060025D2 RID: 9682 RVA: 0x0029D928 File Offset: 0x0029CD28
		private SqlStatistics Statistics
		{
			get
			{
				return this._statistics;
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x060025D3 RID: 9683 RVA: 0x0029D948 File Offset: 0x0029CD48
		// (set) Token: 0x060025D4 RID: 9684 RVA: 0x0029D968 File Offset: 0x0029CD68
		internal MultiPartTableName[] TableNames
		{
			get
			{
				return this._tableNames;
			}
			set
			{
				this._tableNames = value;
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x060025D5 RID: 9685 RVA: 0x0029D988 File Offset: 0x0029CD88
		public override int VisibleFieldCount
		{
			get
			{
				if (this.IsClosed)
				{
					throw ADP.DataReaderClosed("VisibleFieldCount");
				}
				if (this.MetaData == null)
				{
					return 0;
				}
				return this.MetaData.visibleColumns;
			}
		}

		// Token: 0x17000602 RID: 1538
		public override object this[int i]
		{
			get
			{
				return this.GetValue(i);
			}
		}

		// Token: 0x17000603 RID: 1539
		public override object this[string name]
		{
			get
			{
				return this.GetValue(this.GetOrdinal(name));
			}
		}

		// Token: 0x060025D8 RID: 9688 RVA: 0x0029DA08 File Offset: 0x0029CE08
		internal void Bind(TdsParserStateObject stateObj)
		{
			stateObj.Owner = this;
			this._stateObj = stateObj;
			this._parser = stateObj.Parser;
			this._defaultLCID = this._parser.DefaultLCID;
		}

		// Token: 0x060025D9 RID: 9689 RVA: 0x0029DA48 File Offset: 0x0029CE48
		internal DataTable BuildSchemaTable()
		{
			_SqlMetaDataSet metaData = this.MetaData;
			DataTable dataTable = new DataTable("SchemaTable");
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.MinimumCapacity = metaData.Length;
			DataColumn dataColumn = new DataColumn(SchemaTableColumn.ColumnName, typeof(string));
			DataColumn dataColumn2 = new DataColumn(SchemaTableColumn.ColumnOrdinal, typeof(int));
			DataColumn dataColumn3 = new DataColumn(SchemaTableColumn.ColumnSize, typeof(int));
			DataColumn dataColumn4 = new DataColumn(SchemaTableColumn.NumericPrecision, typeof(short));
			DataColumn dataColumn5 = new DataColumn(SchemaTableColumn.NumericScale, typeof(short));
			DataColumn dataColumn6 = new DataColumn(SchemaTableColumn.DataType, typeof(Type));
			DataColumn dataColumn7 = new DataColumn(SchemaTableOptionalColumn.ProviderSpecificDataType, typeof(Type));
			DataColumn dataColumn8 = new DataColumn(SchemaTableColumn.NonVersionedProviderType, typeof(int));
			DataColumn dataColumn9 = new DataColumn(SchemaTableColumn.ProviderType, typeof(int));
			DataColumn dataColumn10 = new DataColumn(SchemaTableColumn.IsLong, typeof(bool));
			DataColumn dataColumn11 = new DataColumn(SchemaTableColumn.AllowDBNull, typeof(bool));
			DataColumn dataColumn12 = new DataColumn(SchemaTableOptionalColumn.IsReadOnly, typeof(bool));
			DataColumn dataColumn13 = new DataColumn(SchemaTableOptionalColumn.IsRowVersion, typeof(bool));
			DataColumn dataColumn14 = new DataColumn(SchemaTableColumn.IsUnique, typeof(bool));
			DataColumn dataColumn15 = new DataColumn(SchemaTableColumn.IsKey, typeof(bool));
			DataColumn dataColumn16 = new DataColumn(SchemaTableOptionalColumn.IsAutoIncrement, typeof(bool));
			DataColumn dataColumn17 = new DataColumn(SchemaTableOptionalColumn.IsHidden, typeof(bool));
			DataColumn dataColumn18 = new DataColumn(SchemaTableOptionalColumn.BaseCatalogName, typeof(string));
			DataColumn dataColumn19 = new DataColumn(SchemaTableColumn.BaseSchemaName, typeof(string));
			DataColumn dataColumn20 = new DataColumn(SchemaTableColumn.BaseTableName, typeof(string));
			DataColumn dataColumn21 = new DataColumn(SchemaTableColumn.BaseColumnName, typeof(string));
			DataColumn dataColumn22 = new DataColumn(SchemaTableOptionalColumn.BaseServerName, typeof(string));
			DataColumn dataColumn23 = new DataColumn(SchemaTableColumn.IsAliased, typeof(bool));
			DataColumn dataColumn24 = new DataColumn(SchemaTableColumn.IsExpression, typeof(bool));
			DataColumn dataColumn25 = new DataColumn("IsIdentity", typeof(bool));
			DataColumn dataColumn26 = new DataColumn("DataTypeName", typeof(string));
			DataColumn dataColumn27 = new DataColumn("UdtAssemblyQualifiedName", typeof(string));
			DataColumn dataColumn28 = new DataColumn("XmlSchemaCollectionDatabase", typeof(string));
			DataColumn dataColumn29 = new DataColumn("XmlSchemaCollectionOwningSchema", typeof(string));
			DataColumn dataColumn30 = new DataColumn("XmlSchemaCollectionName", typeof(string));
			DataColumn dataColumn31 = new DataColumn("IsColumnSet", typeof(bool));
			dataColumn2.DefaultValue = 0;
			dataColumn10.DefaultValue = false;
			DataColumnCollection columns = dataTable.Columns;
			columns.Add(dataColumn);
			columns.Add(dataColumn2);
			columns.Add(dataColumn3);
			columns.Add(dataColumn4);
			columns.Add(dataColumn5);
			columns.Add(dataColumn14);
			columns.Add(dataColumn15);
			columns.Add(dataColumn22);
			columns.Add(dataColumn18);
			columns.Add(dataColumn21);
			columns.Add(dataColumn19);
			columns.Add(dataColumn20);
			columns.Add(dataColumn6);
			columns.Add(dataColumn11);
			columns.Add(dataColumn9);
			columns.Add(dataColumn23);
			columns.Add(dataColumn24);
			columns.Add(dataColumn25);
			columns.Add(dataColumn16);
			columns.Add(dataColumn13);
			columns.Add(dataColumn17);
			columns.Add(dataColumn10);
			columns.Add(dataColumn12);
			columns.Add(dataColumn7);
			columns.Add(dataColumn26);
			columns.Add(dataColumn28);
			columns.Add(dataColumn29);
			columns.Add(dataColumn30);
			columns.Add(dataColumn27);
			columns.Add(dataColumn8);
			columns.Add(dataColumn31);
			for (int i = 0; i < metaData.Length; i++)
			{
				_SqlMetaData sqlMetaData = metaData[i];
				DataRow dataRow = dataTable.NewRow();
				dataRow[dataColumn] = sqlMetaData.column;
				dataRow[dataColumn2] = sqlMetaData.ordinal;
				dataRow[dataColumn3] = ((sqlMetaData.metaType.IsSizeInCharacters && sqlMetaData.length != int.MaxValue) ? (sqlMetaData.length / 2) : sqlMetaData.length);
				dataRow[dataColumn6] = this.GetFieldTypeInternal(sqlMetaData);
				dataRow[dataColumn7] = this.GetProviderSpecificFieldTypeInternal(sqlMetaData);
				dataRow[dataColumn8] = (int)sqlMetaData.type;
				dataRow[dataColumn26] = this.GetDataTypeNameInternal(sqlMetaData);
				if (this._typeSystem <= SqlConnectionString.TypeSystem.SQLServer2005 && sqlMetaData.IsNewKatmaiDateTimeType)
				{
					dataRow[dataColumn9] = SqlDbType.NVarChar;
					switch (sqlMetaData.type)
					{
					case SqlDbType.Date:
						dataRow[dataColumn3] = 10;
						break;
					case SqlDbType.Time:
						dataRow[dataColumn3] = TdsEnums.WHIDBEY_TIME_LENGTH[(int)((byte.MaxValue != sqlMetaData.scale) ? sqlMetaData.scale : sqlMetaData.metaType.Scale)];
						break;
					case SqlDbType.DateTime2:
						dataRow[dataColumn3] = TdsEnums.WHIDBEY_DATETIME2_LENGTH[(int)((byte.MaxValue != sqlMetaData.scale) ? sqlMetaData.scale : sqlMetaData.metaType.Scale)];
						break;
					case SqlDbType.DateTimeOffset:
						dataRow[dataColumn3] = TdsEnums.WHIDBEY_DATETIMEOFFSET_LENGTH[(int)((byte.MaxValue != sqlMetaData.scale) ? sqlMetaData.scale : sqlMetaData.metaType.Scale)];
						break;
					}
				}
				else if (this._typeSystem <= SqlConnectionString.TypeSystem.SQLServer2005 && sqlMetaData.IsLargeUdt)
				{
					if (this._typeSystem == SqlConnectionString.TypeSystem.SQLServer2005)
					{
						dataRow[dataColumn9] = SqlDbType.VarBinary;
					}
					else
					{
						dataRow[dataColumn9] = SqlDbType.Image;
					}
				}
				else if (this._typeSystem != SqlConnectionString.TypeSystem.SQLServer2000)
				{
					dataRow[dataColumn9] = (int)sqlMetaData.type;
					if (sqlMetaData.type == SqlDbType.Udt)
					{
						dataRow[dataColumn27] = sqlMetaData.udtAssemblyQualifiedName;
					}
					else if (sqlMetaData.type == SqlDbType.Xml)
					{
						dataRow[dataColumn28] = sqlMetaData.xmlSchemaCollectionDatabase;
						dataRow[dataColumn29] = sqlMetaData.xmlSchemaCollectionOwningSchema;
						dataRow[dataColumn30] = sqlMetaData.xmlSchemaCollectionName;
					}
				}
				else
				{
					dataRow[dataColumn9] = this.GetVersionedMetaType(sqlMetaData.metaType).SqlDbType;
				}
				if (255 != sqlMetaData.precision)
				{
					dataRow[dataColumn4] = sqlMetaData.precision;
				}
				else
				{
					dataRow[dataColumn4] = sqlMetaData.metaType.Precision;
				}
				if (this._typeSystem <= SqlConnectionString.TypeSystem.SQLServer2005 && sqlMetaData.IsNewKatmaiDateTimeType)
				{
					dataRow[dataColumn5] = MetaType.MetaNVarChar.Scale;
				}
				else if (255 != sqlMetaData.scale)
				{
					dataRow[dataColumn5] = sqlMetaData.scale;
				}
				else
				{
					dataRow[dataColumn5] = sqlMetaData.metaType.Scale;
				}
				dataRow[dataColumn11] = sqlMetaData.isNullable;
				if (this._browseModeInfoConsumed)
				{
					dataRow[dataColumn23] = sqlMetaData.isDifferentName;
					dataRow[dataColumn15] = sqlMetaData.isKey;
					dataRow[dataColumn17] = sqlMetaData.isHidden;
					dataRow[dataColumn24] = sqlMetaData.isExpression;
				}
				dataRow[dataColumn25] = sqlMetaData.isIdentity;
				dataRow[dataColumn16] = sqlMetaData.isIdentity;
				dataRow[dataColumn10] = sqlMetaData.metaType.IsLong;
				if (SqlDbType.Timestamp == sqlMetaData.type)
				{
					dataRow[dataColumn14] = true;
					dataRow[dataColumn13] = true;
				}
				else
				{
					dataRow[dataColumn14] = false;
					dataRow[dataColumn13] = false;
				}
				dataRow[dataColumn12] = 0 == sqlMetaData.updatability;
				dataRow[dataColumn31] = sqlMetaData.isColumnSet;
				if (!ADP.IsEmpty(sqlMetaData.serverName))
				{
					dataRow[dataColumn22] = sqlMetaData.serverName;
				}
				if (!ADP.IsEmpty(sqlMetaData.catalogName))
				{
					dataRow[dataColumn18] = sqlMetaData.catalogName;
				}
				if (!ADP.IsEmpty(sqlMetaData.schemaName))
				{
					dataRow[dataColumn19] = sqlMetaData.schemaName;
				}
				if (!ADP.IsEmpty(sqlMetaData.tableName))
				{
					dataRow[dataColumn20] = sqlMetaData.tableName;
				}
				if (!ADP.IsEmpty(sqlMetaData.baseColumn))
				{
					dataRow[dataColumn21] = sqlMetaData.baseColumn;
				}
				else if (!ADP.IsEmpty(sqlMetaData.column))
				{
					dataRow[dataColumn21] = sqlMetaData.column;
				}
				dataTable.Rows.Add(dataRow);
				dataRow.AcceptChanges();
			}
			foreach (object obj in columns)
			{
				DataColumn dataColumn32 = (DataColumn)obj;
				dataColumn32.ReadOnly = true;
			}
			return dataTable;
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x0029E3B8 File Offset: 0x0029D7B8
		internal void Cancel(int objectID)
		{
			TdsParserStateObject stateObj = this._stateObj;
			if (stateObj != null)
			{
				stateObj.Cancel(objectID);
			}
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x0029E3D8 File Offset: 0x0029D7D8
		private void CleanPartialRead()
		{
			if (this._nextColumnHeaderToRead == 0)
			{
				this._stateObj.Parser.SkipRow(this._metaData, this._stateObj);
				return;
			}
			this.ResetBlobState();
			this._stateObj.Parser.SkipRow(this._metaData, this._nextColumnHeaderToRead, this._stateObj);
		}

		// Token: 0x060025DC RID: 9692 RVA: 0x0029E438 File Offset: 0x0029D838
		public override void Close()
		{
			SqlStatistics sqlStatistics = null;
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlDataReader.Close|API> %d#", this.ObjectID);
			try
			{
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				if (!this.IsClosed)
				{
					this.SetTimeout();
					this.CloseInternal(true);
				}
			}
			finally
			{
				SqlStatistics.StopTimer(sqlStatistics);
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x060025DD RID: 9693 RVA: 0x0029E4A8 File Offset: 0x0029D8A8
		private void CloseInternal(bool closeReader)
		{
			TdsParser parser = this._parser;
			TdsParserStateObject stateObj = this._stateObj;
			bool flag = this.IsCommandBehavior(CommandBehavior.CloseConnection);
			this._parser = null;
			bool flag2 = false;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				if (parser != null && stateObj != null && stateObj._pendingData && parser.State == TdsParserState.OpenLoggedIn)
				{
					if (this._altRowStatus == SqlDataReader.ALTROWSTATUS.AltRow)
					{
						this._dataReady = true;
					}
					if (this._dataReady)
					{
						this.CleanPartialRead();
					}
					parser.Run(RunBehavior.Clean, this._command, this, null, stateObj);
				}
				this.RestoreServerSettings(parser, stateObj);
			}
			catch (OutOfMemoryException ex)
			{
				this._isClosed = true;
				flag2 = true;
				if (this._connection != null)
				{
					this._connection.Abort(ex);
				}
				throw;
			}
			catch (StackOverflowException ex2)
			{
				this._isClosed = true;
				flag2 = true;
				if (this._connection != null)
				{
					this._connection.Abort(ex2);
				}
				throw;
			}
			catch (ThreadAbortException ex3)
			{
				this._isClosed = true;
				flag2 = true;
				if (this._connection != null)
				{
					this._connection.Abort(ex3);
				}
				throw;
			}
			finally
			{
				if (flag2)
				{
					this._isClosed = true;
					this._command = null;
					this._connection = null;
					this._statistics = null;
				}
				else if (closeReader)
				{
					this._stateObj = null;
					this._data = null;
					if (this.Connection != null)
					{
						this.Connection.RemoveWeakReference(this);
					}
					RuntimeHelpers.PrepareConstrainedRegions();
					try
					{
						if (this._command != null && stateObj != null)
						{
							stateObj.CloseSession();
						}
					}
					catch (OutOfMemoryException ex4)
					{
						this._isClosed = true;
						flag2 = true;
						if (this._connection != null)
						{
							this._connection.Abort(ex4);
						}
						throw;
					}
					catch (StackOverflowException ex5)
					{
						this._isClosed = true;
						flag2 = true;
						if (this._connection != null)
						{
							this._connection.Abort(ex5);
						}
						throw;
					}
					catch (ThreadAbortException ex6)
					{
						this._isClosed = true;
						flag2 = true;
						if (this._connection != null)
						{
							this._connection.Abort(ex6);
						}
						throw;
					}
					this.SetMetaData(null, false);
					this._dataReady = false;
					this._isClosed = true;
					this._fieldNameLookup = null;
					if (flag && this.Connection != null)
					{
						this.Connection.Close();
					}
					if (this._command != null)
					{
						this._recordsAffected = this._command.InternalRecordsAffected;
					}
					this._command = null;
					this._connection = null;
					this._statistics = null;
				}
			}
		}

		// Token: 0x060025DE RID: 9694 RVA: 0x0029E788 File Offset: 0x0029DB88
		internal void CloseReaderFromConnection()
		{
			this.Close();
		}

		// Token: 0x060025DF RID: 9695 RVA: 0x0029E7A8 File Offset: 0x0029DBA8
		private void ConsumeMetaData()
		{
			while (this._parser != null && this._stateObj != null && this._stateObj._pendingData && !this._metaDataConsumed)
			{
				if (this._parser.State == TdsParserState.Broken || this._parser.State == TdsParserState.Closed)
				{
					if (this._parser.Connection != null)
					{
						this._parser.Connection.DoomThisConnection();
					}
					throw SQL.ConnectionDoomed();
				}
				this._parser.Run(RunBehavior.ReturnImmediately, this._command, this, null, this._stateObj);
			}
			if (this._metaData != null)
			{
				this._metaData.visibleColumns = 0;
				int[] array = new int[this._metaData.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = this._metaData.visibleColumns;
					if (!this._metaData[i].isHidden)
					{
						this._metaData.visibleColumns++;
					}
				}
				this._metaData.indexMap = array;
			}
		}

		// Token: 0x060025E0 RID: 9696 RVA: 0x0029E8A8 File Offset: 0x0029DCA8
		public override string GetDataTypeName(int i)
		{
			SqlStatistics sqlStatistics = null;
			string dataTypeNameInternal;
			try
			{
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				if (this.MetaData == null)
				{
					throw SQL.InvalidRead();
				}
				dataTypeNameInternal = this.GetDataTypeNameInternal(this._metaData[i]);
			}
			finally
			{
				SqlStatistics.StopTimer(sqlStatistics);
			}
			return dataTypeNameInternal;
		}

		// Token: 0x060025E1 RID: 9697 RVA: 0x0029E918 File Offset: 0x0029DD18
		private string GetDataTypeNameInternal(_SqlMetaData metaData)
		{
			string text;
			if (this._typeSystem <= SqlConnectionString.TypeSystem.SQLServer2005 && metaData.IsNewKatmaiDateTimeType)
			{
				text = MetaType.MetaNVarChar.TypeName;
			}
			else if (this._typeSystem <= SqlConnectionString.TypeSystem.SQLServer2005 && metaData.IsLargeUdt)
			{
				if (this._typeSystem == SqlConnectionString.TypeSystem.SQLServer2005)
				{
					text = MetaType.MetaMaxVarBinary.TypeName;
				}
				else
				{
					text = MetaType.MetaImage.TypeName;
				}
			}
			else if (this._typeSystem != SqlConnectionString.TypeSystem.SQLServer2000)
			{
				if (metaData.type == SqlDbType.Udt)
				{
					text = string.Concat(new string[] { metaData.udtDatabaseName, ".", metaData.udtSchemaName, ".", metaData.udtTypeName });
				}
				else
				{
					text = metaData.metaType.TypeName;
				}
			}
			else
			{
				text = this.GetVersionedMetaType(metaData.metaType).TypeName;
			}
			return text;
		}

		// Token: 0x060025E2 RID: 9698 RVA: 0x0029EA08 File Offset: 0x0029DE08
		public override IEnumerator GetEnumerator()
		{
			return new DbEnumerator(this, this.IsCommandBehavior(CommandBehavior.CloseConnection));
		}

		// Token: 0x060025E3 RID: 9699 RVA: 0x0029EA28 File Offset: 0x0029DE28
		public override Type GetFieldType(int i)
		{
			SqlStatistics sqlStatistics = null;
			Type fieldTypeInternal;
			try
			{
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				if (this.MetaData == null)
				{
					throw SQL.InvalidRead();
				}
				fieldTypeInternal = this.GetFieldTypeInternal(this._metaData[i]);
			}
			finally
			{
				SqlStatistics.StopTimer(sqlStatistics);
			}
			return fieldTypeInternal;
		}

		// Token: 0x060025E4 RID: 9700 RVA: 0x0029EA98 File Offset: 0x0029DE98
		private Type GetFieldTypeInternal(_SqlMetaData metaData)
		{
			Type type;
			if (this._typeSystem <= SqlConnectionString.TypeSystem.SQLServer2005 && metaData.IsNewKatmaiDateTimeType)
			{
				type = MetaType.MetaNVarChar.ClassType;
			}
			else if (this._typeSystem <= SqlConnectionString.TypeSystem.SQLServer2005 && metaData.IsLargeUdt)
			{
				if (this._typeSystem == SqlConnectionString.TypeSystem.SQLServer2005)
				{
					type = MetaType.MetaMaxVarBinary.ClassType;
				}
				else
				{
					type = MetaType.MetaImage.ClassType;
				}
			}
			else if (this._typeSystem != SqlConnectionString.TypeSystem.SQLServer2000)
			{
				if (metaData.type == SqlDbType.Udt)
				{
					SqlConnection.CheckGetExtendedUDTInfo(metaData, false);
					type = metaData.udtType;
				}
				else
				{
					type = metaData.metaType.ClassType;
				}
			}
			else
			{
				type = this.GetVersionedMetaType(metaData.metaType).ClassType;
			}
			return type;
		}

		// Token: 0x060025E5 RID: 9701 RVA: 0x0029EB58 File Offset: 0x0029DF58
		internal virtual int GetLocaleId(int i)
		{
			_SqlMetaData sqlMetaData = this.MetaData[i];
			int num;
			if (sqlMetaData.collation != null)
			{
				num = sqlMetaData.collation.LCID;
			}
			else
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x060025E6 RID: 9702 RVA: 0x0029EB98 File Offset: 0x0029DF98
		public override string GetName(int i)
		{
			if (this.MetaData == null)
			{
				throw SQL.InvalidRead();
			}
			return this._metaData[i].column;
		}

		// Token: 0x060025E7 RID: 9703 RVA: 0x0029EBC8 File Offset: 0x0029DFC8
		public override Type GetProviderSpecificFieldType(int i)
		{
			SqlStatistics sqlStatistics = null;
			Type providerSpecificFieldTypeInternal;
			try
			{
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				if (this.MetaData == null)
				{
					throw SQL.InvalidRead();
				}
				providerSpecificFieldTypeInternal = this.GetProviderSpecificFieldTypeInternal(this._metaData[i]);
			}
			finally
			{
				SqlStatistics.StopTimer(sqlStatistics);
			}
			return providerSpecificFieldTypeInternal;
		}

		// Token: 0x060025E8 RID: 9704 RVA: 0x0029EC38 File Offset: 0x0029E038
		private Type GetProviderSpecificFieldTypeInternal(_SqlMetaData metaData)
		{
			Type type;
			if (this._typeSystem <= SqlConnectionString.TypeSystem.SQLServer2005 && metaData.IsNewKatmaiDateTimeType)
			{
				type = MetaType.MetaNVarChar.SqlType;
			}
			else if (this._typeSystem <= SqlConnectionString.TypeSystem.SQLServer2005 && metaData.IsLargeUdt)
			{
				if (this._typeSystem == SqlConnectionString.TypeSystem.SQLServer2005)
				{
					type = MetaType.MetaMaxVarBinary.SqlType;
				}
				else
				{
					type = MetaType.MetaImage.SqlType;
				}
			}
			else if (this._typeSystem != SqlConnectionString.TypeSystem.SQLServer2000)
			{
				if (metaData.type == SqlDbType.Udt)
				{
					SqlConnection.CheckGetExtendedUDTInfo(metaData, false);
					type = metaData.udtType;
				}
				else
				{
					type = metaData.metaType.SqlType;
				}
			}
			else
			{
				type = this.GetVersionedMetaType(metaData.metaType).SqlType;
			}
			return type;
		}

		// Token: 0x060025E9 RID: 9705 RVA: 0x0029ECF8 File Offset: 0x0029E0F8
		public override int GetOrdinal(string name)
		{
			SqlStatistics sqlStatistics = null;
			int ordinal;
			try
			{
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				if (this._fieldNameLookup == null)
				{
					if (this.MetaData == null)
					{
						throw SQL.InvalidRead();
					}
					this._fieldNameLookup = new FieldNameLookup(this, this._defaultLCID);
				}
				ordinal = this._fieldNameLookup.GetOrdinal(name);
			}
			finally
			{
				SqlStatistics.StopTimer(sqlStatistics);
			}
			return ordinal;
		}

		// Token: 0x060025EA RID: 9706 RVA: 0x0029ED78 File Offset: 0x0029E178
		public override object GetProviderSpecificValue(int i)
		{
			return this.GetSqlValue(i);
		}

		// Token: 0x060025EB RID: 9707 RVA: 0x0029ED98 File Offset: 0x0029E198
		public override int GetProviderSpecificValues(object[] values)
		{
			return this.GetSqlValues(values);
		}

		// Token: 0x060025EC RID: 9708 RVA: 0x0029EDB8 File Offset: 0x0029E1B8
		public override DataTable GetSchemaTable()
		{
			SqlStatistics sqlStatistics = null;
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlDataReader.GetSchemaTable|API> %d#", this.ObjectID);
			DataTable dataTable;
			try
			{
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				if ((this._metaData == null || this._metaData.schemaTable == null) && this.MetaData != null)
				{
					this._metaData.schemaTable = this.BuildSchemaTable();
				}
				if (this._metaData != null)
				{
					dataTable = this._metaData.schemaTable;
				}
				else
				{
					dataTable = null;
				}
			}
			finally
			{
				SqlStatistics.StopTimer(sqlStatistics);
				Bid.ScopeLeave(ref intPtr);
			}
			return dataTable;
		}

		// Token: 0x060025ED RID: 9709 RVA: 0x0029EE58 File Offset: 0x0029E258
		public override bool GetBoolean(int i)
		{
			this.ReadColumn(i);
			return this._data[i].Boolean;
		}

		// Token: 0x060025EE RID: 9710 RVA: 0x0029EE88 File Offset: 0x0029E288
		public override byte GetByte(int i)
		{
			this.ReadColumn(i);
			return this._data[i].Byte;
		}

		// Token: 0x060025EF RID: 9711 RVA: 0x0029EEB8 File Offset: 0x0029E2B8
		public override long GetBytes(int i, long dataIndex, byte[] buffer, int bufferIndex, int length)
		{
			SqlStatistics sqlStatistics = null;
			long num = 0L;
			if (this.MetaData == null || !this._dataReady)
			{
				throw SQL.InvalidRead();
			}
			MetaType metaType = this._metaData[i].metaType;
			if ((!metaType.IsLong && !metaType.IsBinType) || SqlDbType.Xml == metaType.SqlDbType)
			{
				throw SQL.NonBlobColumn(this._metaData[i].column);
			}
			try
			{
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				this.SetTimeout();
				num = this.GetBytesInternal(i, dataIndex, buffer, bufferIndex, length);
			}
			finally
			{
				SqlStatistics.StopTimer(sqlStatistics);
			}
			return num;
		}

		// Token: 0x060025F0 RID: 9712 RVA: 0x0029EF78 File Offset: 0x0029E378
		internal virtual long GetBytesInternal(int i, long dataIndex, byte[] buffer, int bufferIndex, int length)
		{
			RuntimeHelpers.PrepareConstrainedRegions();
			long num2;
			try
			{
				int num = 0;
				if (this.IsCommandBehavior(CommandBehavior.SequentialAccess))
				{
					if (0 > i || i >= this._metaData.Length)
					{
						throw new IndexOutOfRangeException();
					}
					if (this._nextColumnDataToRead > i)
					{
						throw ADP.NonSequentialColumnAccess(i, this._nextColumnDataToRead);
					}
					if (this._nextColumnHeaderToRead <= i)
					{
						this.ReadColumnHeader(i);
					}
					if (this._data[i] != null && this._data[i].IsNull)
					{
						throw new SqlNullValueException();
					}
					if (0L == this._columnDataBytesRemaining)
					{
						num2 = 0L;
					}
					else if (buffer == null)
					{
						if (this._metaData[i].metaType.IsPlp)
						{
							num2 = (long)this._parser.PlpBytesTotalLength(this._stateObj);
						}
						else
						{
							num2 = this._columnDataBytesRemaining;
						}
					}
					else
					{
						if (dataIndex < 0L)
						{
							throw ADP.NegativeParameter("dataIndex");
						}
						if (dataIndex < this._columnDataBytesRead)
						{
							throw ADP.NonSeqByteAccess(dataIndex, this._columnDataBytesRead, "GetBytes");
						}
						long num3 = dataIndex - this._columnDataBytesRead;
						if (num3 > this._columnDataBytesRemaining && !this._metaData[i].metaType.IsPlp)
						{
							num2 = 0L;
						}
						else
						{
							if (bufferIndex < 0 || bufferIndex >= buffer.Length)
							{
								throw ADP.InvalidDestinationBufferIndex(buffer.Length, bufferIndex, "bufferIndex");
							}
							if (length + bufferIndex > buffer.Length)
							{
								throw ADP.InvalidBufferSizeOrIndex(length, bufferIndex);
							}
							if (length < 0)
							{
								throw ADP.InvalidDataLength((long)length);
							}
							if (this._metaData[i].metaType.IsPlp)
							{
								if (num3 > 0L)
								{
									num3 = (long)this._parser.SkipPlpValue((ulong)num3, this._stateObj);
									this._columnDataBytesRead += num3;
								}
								num3 = (long)this._stateObj.ReadPlpBytes(ref buffer, bufferIndex, length);
								this._columnDataBytesRead += num3;
								this._columnDataBytesRemaining = (long)this._parser.PlpBytesLeft(this._stateObj);
								num2 = num3;
							}
							else
							{
								if (num3 > 0L)
								{
									this._parser.SkipLongBytes((ulong)num3, this._stateObj);
									this._columnDataBytesRead += num3;
									this._columnDataBytesRemaining -= num3;
								}
								num3 = ((this._columnDataBytesRemaining < (long)length) ? this._columnDataBytesRemaining : ((long)length));
								this._stateObj.ReadByteArray(buffer, bufferIndex, (int)num3);
								this._columnDataBytesRead += num3;
								this._columnDataBytesRemaining -= num3;
								num2 = num3;
							}
						}
					}
				}
				else
				{
					if (dataIndex < 0L)
					{
						throw ADP.NegativeParameter("dataIndex");
					}
					if (dataIndex > 2147483647L)
					{
						throw ADP.InvalidSourceBufferIndex(num, dataIndex, "dataIndex");
					}
					int num4 = (int)dataIndex;
					byte[] array;
					if (this._metaData[i].metaType.IsBinType)
					{
						array = this.GetSqlBinary(i).Value;
					}
					else
					{
						SqlString sqlString = this.GetSqlString(i);
						if (this._metaData[i].metaType.IsNCharType)
						{
							array = sqlString.GetUnicodeBytes();
						}
						else
						{
							array = sqlString.GetNonUnicodeBytes();
						}
					}
					num = array.Length;
					if (buffer == null)
					{
						num2 = (long)num;
					}
					else if (num4 < 0 || num4 >= num)
					{
						num2 = 0L;
					}
					else
					{
						try
						{
							if (num4 < num)
							{
								if (num4 + length > num)
								{
									num -= num4;
								}
								else
								{
									num = length;
								}
							}
							Array.Copy(array, num4, buffer, bufferIndex, num);
						}
						catch (Exception ex)
						{
							if (!ADP.IsCatchableExceptionType(ex))
							{
								throw;
							}
							num = array.Length;
							if (length < 0)
							{
								throw ADP.InvalidDataLength((long)length);
							}
							if (bufferIndex < 0 || bufferIndex >= buffer.Length)
							{
								throw ADP.InvalidDestinationBufferIndex(buffer.Length, bufferIndex, "bufferIndex");
							}
							if (num + bufferIndex > buffer.Length)
							{
								throw ADP.InvalidBufferSizeOrIndex(num, bufferIndex);
							}
							throw;
						}
						num2 = (long)num;
					}
				}
			}
			catch (OutOfMemoryException ex2)
			{
				this._isClosed = true;
				if (this._connection != null)
				{
					this._connection.Abort(ex2);
				}
				throw;
			}
			catch (StackOverflowException ex3)
			{
				this._isClosed = true;
				if (this._connection != null)
				{
					this._connection.Abort(ex3);
				}
				throw;
			}
			catch (ThreadAbortException ex4)
			{
				this._isClosed = true;
				if (this._connection != null)
				{
					this._connection.Abort(ex4);
				}
				throw;
			}
			return num2;
		}

		// Token: 0x060025F1 RID: 9713 RVA: 0x0029F3D8 File Offset: 0x0029E7D8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override char GetChar(int i)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x060025F2 RID: 9714 RVA: 0x0029F3F8 File Offset: 0x0029E7F8
		public override long GetChars(int i, long dataIndex, char[] buffer, int bufferIndex, int length)
		{
			SqlStatistics sqlStatistics = null;
			if (this.MetaData == null || !this._dataReady)
			{
				throw SQL.InvalidRead();
			}
			if (0 > i || i >= this._metaData.Length)
			{
				throw new IndexOutOfRangeException();
			}
			long num;
			try
			{
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				this.SetTimeout();
				if (this._metaData[i].metaType.IsPlp && this.IsCommandBehavior(CommandBehavior.SequentialAccess))
				{
					if (length < 0)
					{
						throw ADP.InvalidDataLength((long)length);
					}
					if (bufferIndex < 0 || (buffer != null && bufferIndex >= buffer.Length))
					{
						throw ADP.InvalidDestinationBufferIndex(buffer.Length, bufferIndex, "bufferIndex");
					}
					if (buffer != null && length + bufferIndex > buffer.Length)
					{
						throw ADP.InvalidBufferSizeOrIndex(length, bufferIndex);
					}
					if (this._metaData[i].type == SqlDbType.Xml)
					{
						num = this.GetStreamingXmlChars(i, dataIndex, buffer, bufferIndex, length);
					}
					else
					{
						num = this.GetCharsFromPlpData(i, dataIndex, buffer, bufferIndex, length);
					}
				}
				else
				{
					if (this._nextColumnDataToRead == i + 1 && this._nextColumnHeaderToRead == i + 1 && this._columnDataChars != null)
					{
						if (this.IsCommandBehavior(CommandBehavior.SequentialAccess) && dataIndex < this._columnDataCharsRead)
						{
							throw ADP.NonSeqByteAccess(dataIndex, this._columnDataCharsRead, "GetChars");
						}
					}
					else
					{
						string value = this.GetSqlString(i).Value;
						this._columnDataChars = value.ToCharArray();
						this._columnDataCharsRead = 0L;
					}
					int num2 = this._columnDataChars.Length;
					if (dataIndex > 2147483647L)
					{
						throw ADP.InvalidSourceBufferIndex(num2, dataIndex, "dataIndex");
					}
					int num3 = (int)dataIndex;
					if (buffer == null)
					{
						num = (long)num2;
					}
					else if (num3 < 0 || num3 >= num2)
					{
						num = 0L;
					}
					else
					{
						try
						{
							if (num3 < num2)
							{
								if (num3 + length > num2)
								{
									num2 -= num3;
								}
								else
								{
									num2 = length;
								}
							}
							Array.Copy(this._columnDataChars, num3, buffer, bufferIndex, num2);
							this._columnDataCharsRead += (long)num2;
						}
						catch (Exception ex)
						{
							if (!ADP.IsCatchableExceptionType(ex))
							{
								throw;
							}
							num2 = this._columnDataChars.Length;
							if (length < 0)
							{
								throw ADP.InvalidDataLength((long)length);
							}
							if (bufferIndex < 0 || bufferIndex >= buffer.Length)
							{
								throw ADP.InvalidDestinationBufferIndex(buffer.Length, bufferIndex, "bufferIndex");
							}
							if (num2 + bufferIndex > buffer.Length)
							{
								throw ADP.InvalidBufferSizeOrIndex(num2, bufferIndex);
							}
							throw;
						}
						num = (long)num2;
					}
				}
			}
			finally
			{
				SqlStatistics.StopTimer(sqlStatistics);
			}
			return num;
		}

		// Token: 0x060025F3 RID: 9715 RVA: 0x0029F668 File Offset: 0x0029EA68
		private long GetCharsFromPlpData(int i, long dataIndex, char[] buffer, int bufferIndex, int length)
		{
			RuntimeHelpers.PrepareConstrainedRegions();
			long num;
			try
			{
				if (this.MetaData == null || !this._dataReady)
				{
					throw SQL.InvalidRead();
				}
				if (this._nextColumnDataToRead > i)
				{
					throw ADP.NonSequentialColumnAccess(i, this._nextColumnDataToRead);
				}
				if (!this._metaData[i].metaType.IsCharType)
				{
					throw SQL.NonCharColumn(this._metaData[i].column);
				}
				if (this._nextColumnHeaderToRead <= i)
				{
					this.ReadColumnHeader(i);
				}
				if (this._data[i] != null && this._data[i].IsNull)
				{
					throw new SqlNullValueException();
				}
				if (dataIndex < this._columnDataCharsRead)
				{
					throw ADP.NonSeqByteAccess(dataIndex, this._columnDataCharsRead, "GetChars");
				}
				bool isNCharType = this._metaData[i].metaType.IsNCharType;
				if (0L == this._columnDataBytesRemaining)
				{
					num = 0L;
				}
				else if (buffer == null)
				{
					long num2 = (long)this._parser.PlpBytesTotalLength(this._stateObj);
					num = ((isNCharType && num2 > 0L) ? (num2 >> 1) : num2);
				}
				else
				{
					long num2;
					if (dataIndex > this._columnDataCharsRead)
					{
						num2 = dataIndex - this._columnDataCharsRead;
						num2 = (isNCharType ? (num2 << 1) : num2);
						num2 = (long)this._parser.SkipPlpValue((ulong)num2, this._stateObj);
						this._columnDataBytesRead += num2;
						this._columnDataCharsRead += ((isNCharType && num2 > 0L) ? (num2 >> 1) : num2);
					}
					num2 = (long)length;
					if (isNCharType)
					{
						num2 = (long)this._parser.ReadPlpUnicodeChars(ref buffer, bufferIndex, length, this._stateObj);
						this._columnDataBytesRead += num2 << 1;
					}
					else
					{
						num2 = (long)this._parser.ReadPlpAnsiChars(ref buffer, bufferIndex, length, this._metaData[i], this._stateObj);
						this._columnDataBytesRead += num2 << 1;
					}
					this._columnDataCharsRead += num2;
					this._columnDataBytesRemaining = (long)this._parser.PlpBytesLeft(this._stateObj);
					num = num2;
				}
			}
			catch (OutOfMemoryException ex)
			{
				this._isClosed = true;
				if (this._connection != null)
				{
					this._connection.Abort(ex);
				}
				throw;
			}
			catch (StackOverflowException ex2)
			{
				this._isClosed = true;
				if (this._connection != null)
				{
					this._connection.Abort(ex2);
				}
				throw;
			}
			catch (ThreadAbortException ex3)
			{
				this._isClosed = true;
				if (this._connection != null)
				{
					this._connection.Abort(ex3);
				}
				throw;
			}
			return num;
		}

		// Token: 0x060025F4 RID: 9716 RVA: 0x0029F918 File Offset: 0x0029ED18
		internal long GetStreamingXmlChars(int i, long dataIndex, char[] buffer, int bufferIndex, int length)
		{
			if (this._streamingXml != null && this._streamingXml.ColumnOrdinal != i)
			{
				this._streamingXml.Close();
				this._streamingXml = null;
			}
			SqlStreamingXml sqlStreamingXml;
			if (this._streamingXml == null)
			{
				sqlStreamingXml = new SqlStreamingXml(i, this);
			}
			else
			{
				sqlStreamingXml = this._streamingXml;
			}
			long chars = sqlStreamingXml.GetChars(dataIndex, buffer, bufferIndex, length);
			if (this._streamingXml == null)
			{
				this._streamingXml = sqlStreamingXml;
			}
			return chars;
		}

		// Token: 0x060025F5 RID: 9717 RVA: 0x0029F988 File Offset: 0x0029ED88
		[EditorBrowsable(EditorBrowsableState.Never)]
		IDataReader IDataRecord.GetData(int i)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x060025F6 RID: 9718 RVA: 0x0029F9A8 File Offset: 0x0029EDA8
		public override DateTime GetDateTime(int i)
		{
			this.ReadColumn(i);
			DateTime dateTime = this._data[i].DateTime;
			if (this._typeSystem <= SqlConnectionString.TypeSystem.SQLServer2005 && this._metaData[i].IsNewKatmaiDateTimeType)
			{
				object @string = this._data[i].String;
				dateTime = (DateTime)@string;
			}
			return dateTime;
		}

		// Token: 0x060025F7 RID: 9719 RVA: 0x0029FA08 File Offset: 0x0029EE08
		public override decimal GetDecimal(int i)
		{
			this.ReadColumn(i);
			return this._data[i].Decimal;
		}

		// Token: 0x060025F8 RID: 9720 RVA: 0x0029FA38 File Offset: 0x0029EE38
		public override double GetDouble(int i)
		{
			this.ReadColumn(i);
			return this._data[i].Double;
		}

		// Token: 0x060025F9 RID: 9721 RVA: 0x0029FA68 File Offset: 0x0029EE68
		public override float GetFloat(int i)
		{
			this.ReadColumn(i);
			return this._data[i].Single;
		}

		// Token: 0x060025FA RID: 9722 RVA: 0x0029FA98 File Offset: 0x0029EE98
		public override Guid GetGuid(int i)
		{
			this.ReadColumn(i);
			return this._data[i].SqlGuid.Value;
		}

		// Token: 0x060025FB RID: 9723 RVA: 0x0029FAC8 File Offset: 0x0029EEC8
		public override short GetInt16(int i)
		{
			this.ReadColumn(i);
			return this._data[i].Int16;
		}

		// Token: 0x060025FC RID: 9724 RVA: 0x0029FAF8 File Offset: 0x0029EEF8
		public override int GetInt32(int i)
		{
			this.ReadColumn(i);
			return this._data[i].Int32;
		}

		// Token: 0x060025FD RID: 9725 RVA: 0x0029FB28 File Offset: 0x0029EF28
		public override long GetInt64(int i)
		{
			this.ReadColumn(i);
			return this._data[i].Int64;
		}

		// Token: 0x060025FE RID: 9726 RVA: 0x0029FB58 File Offset: 0x0029EF58
		public virtual SqlBoolean GetSqlBoolean(int i)
		{
			this.ReadColumn(i);
			return this._data[i].SqlBoolean;
		}

		// Token: 0x060025FF RID: 9727 RVA: 0x0029FB88 File Offset: 0x0029EF88
		public virtual SqlBinary GetSqlBinary(int i)
		{
			this.ReadColumn(i);
			return this._data[i].SqlBinary;
		}

		// Token: 0x06002600 RID: 9728 RVA: 0x0029FBB8 File Offset: 0x0029EFB8
		public virtual SqlByte GetSqlByte(int i)
		{
			this.ReadColumn(i);
			return this._data[i].SqlByte;
		}

		// Token: 0x06002601 RID: 9729 RVA: 0x0029FBE8 File Offset: 0x0029EFE8
		public virtual SqlBytes GetSqlBytes(int i)
		{
			if (this.MetaData == null)
			{
				throw SQL.InvalidRead();
			}
			this.ReadColumn(i);
			SqlBinary sqlBinary = this._data[i].SqlBinary;
			return new SqlBytes(sqlBinary);
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x0029FC28 File Offset: 0x0029F028
		public virtual SqlChars GetSqlChars(int i)
		{
			this.ReadColumn(i);
			SqlString sqlString;
			if (this._typeSystem <= SqlConnectionString.TypeSystem.SQLServer2005 && this._metaData[i].IsNewKatmaiDateTimeType)
			{
				sqlString = this._data[i].KatmaiDateTimeSqlString;
			}
			else
			{
				sqlString = this._data[i].SqlString;
			}
			return new SqlChars(sqlString);
		}

		// Token: 0x06002603 RID: 9731 RVA: 0x0029FC88 File Offset: 0x0029F088
		public virtual SqlDateTime GetSqlDateTime(int i)
		{
			this.ReadColumn(i);
			return this._data[i].SqlDateTime;
		}

		// Token: 0x06002604 RID: 9732 RVA: 0x0029FCB8 File Offset: 0x0029F0B8
		public virtual SqlDecimal GetSqlDecimal(int i)
		{
			this.ReadColumn(i);
			return this._data[i].SqlDecimal;
		}

		// Token: 0x06002605 RID: 9733 RVA: 0x0029FCE8 File Offset: 0x0029F0E8
		public virtual SqlGuid GetSqlGuid(int i)
		{
			this.ReadColumn(i);
			return this._data[i].SqlGuid;
		}

		// Token: 0x06002606 RID: 9734 RVA: 0x0029FD18 File Offset: 0x0029F118
		public virtual SqlDouble GetSqlDouble(int i)
		{
			this.ReadColumn(i);
			return this._data[i].SqlDouble;
		}

		// Token: 0x06002607 RID: 9735 RVA: 0x0029FD48 File Offset: 0x0029F148
		public virtual SqlInt16 GetSqlInt16(int i)
		{
			this.ReadColumn(i);
			return this._data[i].SqlInt16;
		}

		// Token: 0x06002608 RID: 9736 RVA: 0x0029FD78 File Offset: 0x0029F178
		public virtual SqlInt32 GetSqlInt32(int i)
		{
			this.ReadColumn(i);
			return this._data[i].SqlInt32;
		}

		// Token: 0x06002609 RID: 9737 RVA: 0x0029FDA8 File Offset: 0x0029F1A8
		public virtual SqlInt64 GetSqlInt64(int i)
		{
			this.ReadColumn(i);
			return this._data[i].SqlInt64;
		}

		// Token: 0x0600260A RID: 9738 RVA: 0x0029FDD8 File Offset: 0x0029F1D8
		public virtual SqlMoney GetSqlMoney(int i)
		{
			this.ReadColumn(i);
			return this._data[i].SqlMoney;
		}

		// Token: 0x0600260B RID: 9739 RVA: 0x0029FE08 File Offset: 0x0029F208
		public virtual SqlSingle GetSqlSingle(int i)
		{
			this.ReadColumn(i);
			return this._data[i].SqlSingle;
		}

		// Token: 0x0600260C RID: 9740 RVA: 0x0029FE38 File Offset: 0x0029F238
		public virtual SqlString GetSqlString(int i)
		{
			this.ReadColumn(i);
			if (this._typeSystem <= SqlConnectionString.TypeSystem.SQLServer2005 && this._metaData[i].IsNewKatmaiDateTimeType)
			{
				return this._data[i].KatmaiDateTimeSqlString;
			}
			return this._data[i].SqlString;
		}

		// Token: 0x0600260D RID: 9741 RVA: 0x0029FE88 File Offset: 0x0029F288
		public virtual SqlXml GetSqlXml(int i)
		{
			this.ReadColumn(i);
			SqlXml sqlXml;
			if (this._typeSystem != SqlConnectionString.TypeSystem.SQLServer2000)
			{
				sqlXml = (this._data[i].IsNull ? SqlXml.Null : this._data[i].SqlCachedBuffer.ToSqlXml());
			}
			else
			{
				SqlXml sqlXml2 = (this._data[i].IsNull ? SqlXml.Null : this._data[i].SqlCachedBuffer.ToSqlXml());
				object @string = this._data[i].String;
				sqlXml = (SqlXml)@string;
			}
			return sqlXml;
		}

		// Token: 0x0600260E RID: 9742 RVA: 0x0029FF18 File Offset: 0x0029F318
		public virtual object GetSqlValue(int i)
		{
			SqlStatistics sqlStatistics = null;
			object obj;
			try
			{
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				if (this.MetaData == null || !this._dataReady)
				{
					throw SQL.InvalidRead();
				}
				this.SetTimeout();
				object sqlValueInternal = this.GetSqlValueInternal(i);
				obj = sqlValueInternal;
			}
			finally
			{
				SqlStatistics.StopTimer(sqlStatistics);
			}
			return obj;
		}

		// Token: 0x0600260F RID: 9743 RVA: 0x0029FF88 File Offset: 0x0029F388
		private object GetSqlValueInternal(int i)
		{
			this.ReadColumn(i, false);
			if (this._typeSystem <= SqlConnectionString.TypeSystem.SQLServer2005 && this._metaData[i].IsNewKatmaiDateTimeType)
			{
				return this._data[i].KatmaiDateTimeSqlString;
			}
			object obj;
			if (this._typeSystem <= SqlConnectionString.TypeSystem.SQLServer2005 && this._metaData[i].IsLargeUdt)
			{
				obj = this._data[i].SqlValue;
			}
			else if (this._typeSystem != SqlConnectionString.TypeSystem.SQLServer2000)
			{
				if (this._metaData[i].type == SqlDbType.Udt)
				{
					SqlConnection.CheckGetExtendedUDTInfo(this._metaData[i], true);
					obj = this.Connection.GetUdtValue(this._data[i].Value, this._metaData[i], false);
				}
				else
				{
					obj = this._data[i].SqlValue;
				}
			}
			else if (this._metaData[i].type == SqlDbType.Xml)
			{
				obj = this._data[i].SqlString;
			}
			else
			{
				obj = this._data[i].SqlValue;
			}
			return obj;
		}

		// Token: 0x06002610 RID: 9744 RVA: 0x002A00A8 File Offset: 0x0029F4A8
		public virtual int GetSqlValues(object[] values)
		{
			SqlStatistics sqlStatistics = null;
			int num2;
			try
			{
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				if (this.MetaData == null || !this._dataReady)
				{
					throw SQL.InvalidRead();
				}
				if (values == null)
				{
					throw ADP.ArgumentNull("values");
				}
				this.SetTimeout();
				int num = ((values.Length < this._metaData.visibleColumns) ? values.Length : this._metaData.visibleColumns);
				for (int i = 0; i < num; i++)
				{
					values[this._metaData.indexMap[i]] = this.GetSqlValueInternal(i);
				}
				num2 = num;
			}
			finally
			{
				SqlStatistics.StopTimer(sqlStatistics);
			}
			return num2;
		}

		// Token: 0x06002611 RID: 9745 RVA: 0x002A0158 File Offset: 0x0029F558
		public override string GetString(int i)
		{
			this.ReadColumn(i);
			if (this._typeSystem <= SqlConnectionString.TypeSystem.SQLServer2005 && this._metaData[i].IsNewKatmaiDateTimeType)
			{
				return this._data[i].KatmaiDateTimeString;
			}
			return this._data[i].String;
		}

		// Token: 0x06002612 RID: 9746 RVA: 0x002A01A8 File Offset: 0x0029F5A8
		public override object GetValue(int i)
		{
			SqlStatistics sqlStatistics = null;
			object obj;
			try
			{
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				if (this.MetaData == null || !this._dataReady)
				{
					throw SQL.InvalidRead();
				}
				this.SetTimeout();
				object valueInternal = this.GetValueInternal(i);
				obj = valueInternal;
			}
			finally
			{
				SqlStatistics.StopTimer(sqlStatistics);
			}
			return obj;
		}

		// Token: 0x06002613 RID: 9747 RVA: 0x002A0218 File Offset: 0x0029F618
		public virtual TimeSpan GetTimeSpan(int i)
		{
			this.ReadColumn(i);
			TimeSpan timeSpan = this._data[i].Time;
			if (this._typeSystem <= SqlConnectionString.TypeSystem.SQLServer2005)
			{
				object @string = this._data[i].String;
				timeSpan = (TimeSpan)@string;
			}
			return timeSpan;
		}

		// Token: 0x06002614 RID: 9748 RVA: 0x002A0268 File Offset: 0x0029F668
		public virtual DateTimeOffset GetDateTimeOffset(int i)
		{
			this.ReadColumn(i);
			DateTimeOffset dateTimeOffset = this._data[i].DateTimeOffset;
			if (this._typeSystem <= SqlConnectionString.TypeSystem.SQLServer2005)
			{
				object @string = this._data[i].String;
				dateTimeOffset = (DateTimeOffset)@string;
			}
			return dateTimeOffset;
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x002A02B8 File Offset: 0x0029F6B8
		private object GetValueInternal(int i)
		{
			this.ReadColumn(i, false);
			if (this._typeSystem > SqlConnectionString.TypeSystem.SQLServer2005 || !this._metaData[i].IsNewKatmaiDateTimeType)
			{
				object obj;
				if (this._typeSystem <= SqlConnectionString.TypeSystem.SQLServer2005 && this._metaData[i].IsLargeUdt)
				{
					obj = this._data[i].Value;
				}
				else if (this._typeSystem != SqlConnectionString.TypeSystem.SQLServer2000)
				{
					if (this._metaData[i].type != SqlDbType.Udt)
					{
						obj = this._data[i].Value;
					}
					else
					{
						SqlConnection.CheckGetExtendedUDTInfo(this._metaData[i], true);
						obj = this.Connection.GetUdtValue(this._data[i].Value, this._metaData[i], true);
					}
				}
				else
				{
					obj = this._data[i].Value;
				}
				return obj;
			}
			if (this._data[i].IsNull)
			{
				return DBNull.Value;
			}
			return this._data[i].KatmaiDateTimeString;
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x002A03C8 File Offset: 0x0029F7C8
		public override int GetValues(object[] values)
		{
			SqlStatistics sqlStatistics = null;
			int num2;
			try
			{
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				if (this.MetaData == null || !this._dataReady)
				{
					throw SQL.InvalidRead();
				}
				if (values == null)
				{
					throw ADP.ArgumentNull("values");
				}
				int num = ((values.Length < this._metaData.visibleColumns) ? values.Length : this._metaData.visibleColumns);
				this.SetTimeout();
				for (int i = 0; i < num; i++)
				{
					values[this._metaData.indexMap[i]] = this.GetValueInternal(i);
				}
				if (this._rowException != null)
				{
					throw this._rowException;
				}
				num2 = num;
			}
			finally
			{
				SqlStatistics.StopTimer(sqlStatistics);
			}
			return num2;
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x002A0488 File Offset: 0x0029F888
		private MetaType GetVersionedMetaType(MetaType actualMetaType)
		{
			MetaType metaType;
			if (actualMetaType == MetaType.MetaUdt)
			{
				metaType = MetaType.MetaVarBinary;
			}
			else if (actualMetaType == MetaType.MetaXml)
			{
				metaType = MetaType.MetaNText;
			}
			else if (actualMetaType == MetaType.MetaMaxVarBinary)
			{
				metaType = MetaType.MetaImage;
			}
			else if (actualMetaType == MetaType.MetaMaxVarChar)
			{
				metaType = MetaType.MetaText;
			}
			else if (actualMetaType == MetaType.MetaMaxNVarChar)
			{
				metaType = MetaType.MetaNText;
			}
			else
			{
				metaType = actualMetaType;
			}
			return metaType;
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x002A04F8 File Offset: 0x0029F8F8
		private bool HasMoreResults()
		{
			if (this._parser != null)
			{
				if (this.HasMoreRows())
				{
					return true;
				}
				while (this._stateObj._pendingData)
				{
					byte b = this._stateObj.PeekByte();
					byte b2 = b;
					if (b2 == 129)
					{
						return true;
					}
					switch (b2)
					{
					case 209:
						return true;
					case 210:
						break;
					case 211:
						if (this._altRowStatus == SqlDataReader.ALTROWSTATUS.Null)
						{
							this._altMetaDataSetCollection.metaDataSet = this._metaData;
							this._metaData = null;
						}
						this._altRowStatus = SqlDataReader.ALTROWSTATUS.AltRow;
						this._hasRows = true;
						return true;
					default:
						if (b2 == 253)
						{
							this._altRowStatus = SqlDataReader.ALTROWSTATUS.Null;
							this._metaData = null;
							this._altMetaDataSetCollection = null;
							return true;
						}
						break;
					}
					this._parser.Run(RunBehavior.ReturnImmediately, this._command, this, null, this._stateObj);
				}
			}
			return false;
		}

		// Token: 0x06002619 RID: 9753 RVA: 0x002A05D8 File Offset: 0x0029F9D8
		private bool HasMoreRows()
		{
			if (this._parser != null)
			{
				if (this._dataReady)
				{
					return true;
				}
				switch (this._altRowStatus)
				{
				case SqlDataReader.ALTROWSTATUS.AltRow:
					return true;
				case SqlDataReader.ALTROWSTATUS.Done:
					return false;
				default:
					if (this._stateObj._pendingData)
					{
						byte b = this._stateObj.PeekByte();
						bool flag = false;
						while (b == 253 || b == 254 || b == 255 || (!flag && b == 169) || (!flag && b == 170) || (!flag && b == 171))
						{
							if (b == 253 || b == 254 || b == 255)
							{
								flag = true;
							}
							this._parser.Run(RunBehavior.ReturnImmediately, this._command, this, null, this._stateObj);
							if (!this._stateObj._pendingData)
							{
								break;
							}
							b = this._stateObj.PeekByte();
						}
						if (209 == b)
						{
							return true;
						}
					}
					break;
				}
			}
			return false;
		}

		// Token: 0x0600261A RID: 9754 RVA: 0x002A06D8 File Offset: 0x0029FAD8
		public override bool IsDBNull(int i)
		{
			this.SetTimeout();
			this.ReadColumnHeader(i);
			return this._data[i].IsNull;
		}

		// Token: 0x0600261B RID: 9755 RVA: 0x002A0708 File Offset: 0x0029FB08
		protected bool IsCommandBehavior(CommandBehavior condition)
		{
			return condition == (condition & this._commandBehavior);
		}

		// Token: 0x0600261C RID: 9756 RVA: 0x002A0728 File Offset: 0x0029FB28
		public override bool NextResult()
		{
			SqlStatistics sqlStatistics = null;
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlDataReader.NextResult|API> %d#", this.ObjectID);
			RuntimeHelpers.PrepareConstrainedRegions();
			bool flag2;
			try
			{
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				this.SetTimeout();
				if (this.IsClosed)
				{
					throw ADP.DataReaderClosed("NextResult");
				}
				this._fieldNameLookup = null;
				bool flag = false;
				this._hasRows = false;
				if (this.IsCommandBehavior(CommandBehavior.SingleResult))
				{
					this.CloseInternal(false);
					this.ClearMetaData();
					flag2 = flag;
				}
				else
				{
					if (this._parser != null)
					{
						while (this.ReadInternal(false))
						{
						}
					}
					if (this._parser != null)
					{
						if (this.HasMoreResults())
						{
							this._metaDataConsumed = false;
							this._browseModeInfoConsumed = false;
							switch (this._altRowStatus)
							{
							case SqlDataReader.ALTROWSTATUS.AltRow:
							{
								int altRowId = this._parser.GetAltRowId(this._stateObj);
								_SqlMetaDataSet sqlMetaDataSet = this._altMetaDataSetCollection[altRowId];
								if (sqlMetaDataSet != null)
								{
									this._metaData = sqlMetaDataSet;
									this._metaData.indexMap = sqlMetaDataSet.indexMap;
								}
								break;
							}
							case SqlDataReader.ALTROWSTATUS.Done:
								this._metaData = this._altMetaDataSetCollection.metaDataSet;
								this._altRowStatus = SqlDataReader.ALTROWSTATUS.Null;
								break;
							default:
								this.ConsumeMetaData();
								if (this._metaData == null)
								{
									return false;
								}
								break;
							}
							flag = true;
						}
						else
						{
							this.CloseInternal(false);
							this.SetMetaData(null, false);
						}
					}
					else
					{
						this.ClearMetaData();
					}
					flag2 = flag;
				}
			}
			catch (OutOfMemoryException ex)
			{
				this._isClosed = true;
				if (this._connection != null)
				{
					this._connection.Abort(ex);
				}
				throw;
			}
			catch (StackOverflowException ex2)
			{
				this._isClosed = true;
				if (this._connection != null)
				{
					this._connection.Abort(ex2);
				}
				throw;
			}
			catch (ThreadAbortException ex3)
			{
				this._isClosed = true;
				if (this._connection != null)
				{
					this._connection.Abort(ex3);
				}
				throw;
			}
			finally
			{
				SqlStatistics.StopTimer(sqlStatistics);
				Bid.ScopeLeave(ref intPtr);
			}
			return flag2;
		}

		// Token: 0x0600261D RID: 9757 RVA: 0x002A0968 File Offset: 0x0029FD68
		public override bool Read()
		{
			return this.ReadInternal(true);
		}

		// Token: 0x0600261E RID: 9758 RVA: 0x002A0988 File Offset: 0x0029FD88
		private bool ReadInternal(bool setTimeout)
		{
			SqlStatistics sqlStatistics = null;
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlDataReader.Read|API> %d#", this.ObjectID);
			RuntimeHelpers.PrepareConstrainedRegions();
			bool flag;
			try
			{
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				if (this._parser != null)
				{
					if (setTimeout)
					{
						this.SetTimeout();
					}
					if (this._dataReady)
					{
						this.CleanPartialRead();
					}
					this._dataReady = false;
					SqlBuffer.Clear(this._data);
					this._nextColumnHeaderToRead = 0;
					this._nextColumnDataToRead = 0;
					this._columnDataBytesRemaining = -1L;
					if (!this._haltRead)
					{
						if (this.HasMoreRows())
						{
							while (this._stateObj._pendingData)
							{
								if (this._altRowStatus == SqlDataReader.ALTROWSTATUS.AltRow)
								{
									this._altRowStatus = SqlDataReader.ALTROWSTATUS.Done;
									this._dataReady = true;
									break;
								}
								this._dataReady = this._parser.Run(RunBehavior.ReturnImmediately, this._command, this, null, this._stateObj);
								if (this._dataReady)
								{
									break;
								}
							}
							if (this._dataReady)
							{
								this._haltRead = this.IsCommandBehavior(CommandBehavior.SingleRow);
								return true;
							}
						}
						if (!this._stateObj._pendingData)
						{
							this.CloseInternal(false);
						}
					}
					else
					{
						while (this.HasMoreRows())
						{
							while (this._stateObj._pendingData && !this._dataReady)
							{
								this._dataReady = this._parser.Run(RunBehavior.ReturnImmediately, this._command, this, null, this._stateObj);
							}
							if (this._dataReady)
							{
								this.CleanPartialRead();
							}
							this._dataReady = false;
							SqlBuffer.Clear(this._data);
							this._nextColumnHeaderToRead = 0;
						}
						this._haltRead = false;
					}
				}
				else if (this.IsClosed)
				{
					throw ADP.DataReaderClosed("Read");
				}
				flag = false;
			}
			catch (OutOfMemoryException ex)
			{
				this._isClosed = true;
				SqlConnection connection = this._connection;
				if (connection != null)
				{
					connection.Abort(ex);
				}
				throw;
			}
			catch (StackOverflowException ex2)
			{
				this._isClosed = true;
				SqlConnection connection2 = this._connection;
				if (connection2 != null)
				{
					connection2.Abort(ex2);
				}
				throw;
			}
			catch (ThreadAbortException ex3)
			{
				this._isClosed = true;
				SqlConnection connection3 = this._connection;
				if (connection3 != null)
				{
					connection3.Abort(ex3);
				}
				throw;
			}
			finally
			{
				SqlStatistics.StopTimer(sqlStatistics);
				Bid.ScopeLeave(ref intPtr);
			}
			return flag;
		}

		// Token: 0x0600261F RID: 9759 RVA: 0x002A0C08 File Offset: 0x002A0008
		private void ReadColumn(int i)
		{
			this.ReadColumn(i, true);
		}

		// Token: 0x06002620 RID: 9760 RVA: 0x002A0C28 File Offset: 0x002A0028
		private void ReadColumn(int i, bool setTimeout)
		{
			if (this.MetaData == null || !this._dataReady)
			{
				throw SQL.InvalidRead();
			}
			if (0 > i || i >= this._metaData.Length)
			{
				throw new IndexOutOfRangeException();
			}
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				if (setTimeout)
				{
					this.SetTimeout();
				}
				if (this._nextColumnHeaderToRead <= i)
				{
					this.ReadColumnHeader(i);
				}
				if (this._nextColumnDataToRead == i)
				{
					this.ReadColumnData();
				}
				else if (this._nextColumnDataToRead > i && this.IsCommandBehavior(CommandBehavior.SequentialAccess))
				{
					throw ADP.NonSequentialColumnAccess(i, this._nextColumnDataToRead);
				}
			}
			catch (OutOfMemoryException ex)
			{
				this._isClosed = true;
				if (this._connection != null)
				{
					this._connection.Abort(ex);
				}
				throw;
			}
			catch (StackOverflowException ex2)
			{
				this._isClosed = true;
				if (this._connection != null)
				{
					this._connection.Abort(ex2);
				}
				throw;
			}
			catch (ThreadAbortException ex3)
			{
				this._isClosed = true;
				if (this._connection != null)
				{
					this._connection.Abort(ex3);
				}
				throw;
			}
		}

		// Token: 0x06002621 RID: 9761 RVA: 0x002A0D68 File Offset: 0x002A0168
		private void ReadColumnData()
		{
			if (!this._data[this._nextColumnDataToRead].IsNull)
			{
				_SqlMetaData sqlMetaData = this._metaData[this._nextColumnDataToRead];
				this._parser.ReadSqlValue(this._data[this._nextColumnDataToRead], sqlMetaData, (int)this._columnDataBytesRemaining, this._stateObj);
				this._columnDataBytesRemaining = 0L;
			}
			this._nextColumnDataToRead++;
		}

		// Token: 0x06002622 RID: 9762 RVA: 0x002A0DD8 File Offset: 0x002A01D8
		private void ReadColumnHeader(int i)
		{
			if (!this._dataReady)
			{
				throw SQL.InvalidRead();
			}
			if (i < this._nextColumnDataToRead)
			{
				return;
			}
			bool flag = this.IsCommandBehavior(CommandBehavior.SequentialAccess);
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				if (flag)
				{
					if (0 < this._nextColumnDataToRead)
					{
						this._data[this._nextColumnDataToRead - 1].Clear();
					}
				}
				else if (this._nextColumnDataToRead < this._nextColumnHeaderToRead)
				{
					this.ReadColumnData();
				}
				while (this._nextColumnHeaderToRead <= i)
				{
					this.ResetBlobState();
					if (flag)
					{
						flag = this._nextColumnHeaderToRead < i;
					}
					_SqlMetaData sqlMetaData = this._metaData[this._nextColumnHeaderToRead];
					if (flag && sqlMetaData.metaType.IsPlp)
					{
						this._parser.SkipPlpValue(ulong.MaxValue, this._stateObj);
						this._nextColumnDataToRead = this._nextColumnHeaderToRead;
						this._nextColumnHeaderToRead++;
						this._columnDataBytesRemaining = 0L;
					}
					else
					{
						bool flag2 = false;
						ulong num = this._parser.ProcessColumnHeader(sqlMetaData, this._stateObj, out flag2);
						this._nextColumnDataToRead = this._nextColumnHeaderToRead;
						this._nextColumnHeaderToRead++;
						if (flag)
						{
							this._parser.SkipLongBytes(num, this._stateObj);
							this._columnDataBytesRemaining = 0L;
						}
						else if (flag2)
						{
							this._parser.GetNullSqlValue(this._data[this._nextColumnDataToRead], sqlMetaData);
							this._columnDataBytesRemaining = 0L;
						}
						else
						{
							this._columnDataBytesRemaining = (long)num;
							if (i > this._nextColumnDataToRead)
							{
								this.ReadColumnData();
							}
						}
					}
				}
			}
			catch (OutOfMemoryException ex)
			{
				this._isClosed = true;
				if (this._connection != null)
				{
					this._connection.Abort(ex);
				}
				throw;
			}
			catch (StackOverflowException ex2)
			{
				this._isClosed = true;
				if (this._connection != null)
				{
					this._connection.Abort(ex2);
				}
				throw;
			}
			catch (ThreadAbortException ex3)
			{
				this._isClosed = true;
				if (this._connection != null)
				{
					this._connection.Abort(ex3);
				}
				throw;
			}
		}

		// Token: 0x06002623 RID: 9763 RVA: 0x002A1018 File Offset: 0x002A0418
		private void ResetBlobState()
		{
			int num = this._nextColumnHeaderToRead - 1;
			if (num >= 0 && this._metaData[num].metaType.IsPlp)
			{
				if (this._stateObj._longlen != 0UL)
				{
					this._stateObj.Parser.SkipPlpValue(ulong.MaxValue, this._stateObj);
				}
				if (this._streamingXml != null)
				{
					SqlStreamingXml streamingXml = this._streamingXml;
					this._streamingXml = null;
					streamingXml.Close();
				}
			}
			else if (0L < this._columnDataBytesRemaining)
			{
				this._stateObj.Parser.SkipLongBytes((ulong)this._columnDataBytesRemaining, this._stateObj);
			}
			this._columnDataBytesRemaining = -1L;
			this._columnDataBytesRead = 0L;
			this._columnDataCharsRead = 0L;
			this._columnDataChars = null;
		}

		// Token: 0x06002624 RID: 9764 RVA: 0x002A10D8 File Offset: 0x002A04D8
		private void RestoreServerSettings(TdsParser parser, TdsParserStateObject stateObj)
		{
			if (parser != null && this._resetOptionsString != null)
			{
				if (parser.State == TdsParserState.OpenLoggedIn)
				{
					parser.TdsExecuteSQLBatch(this._resetOptionsString, (this._command != null) ? this._command.CommandTimeout : 0, null, stateObj);
					parser.Run(RunBehavior.UntilDone, this._command, this, null, stateObj);
				}
				this._resetOptionsString = null;
			}
		}

		// Token: 0x06002625 RID: 9765 RVA: 0x002A1138 File Offset: 0x002A0538
		internal void SetAltMetaDataSet(_SqlMetaDataSet metaDataSet, bool metaDataConsumed)
		{
			if (this._altMetaDataSetCollection == null)
			{
				this._altMetaDataSetCollection = new _SqlMetaDataSetCollection();
			}
			this._altMetaDataSetCollection.Add(metaDataSet);
			this._metaDataConsumed = metaDataConsumed;
			if (this._metaDataConsumed)
			{
				byte b = this._stateObj.PeekByte();
				if (169 == b)
				{
					this._parser.Run(RunBehavior.ReturnImmediately, this._command, this, null, this._stateObj);
					b = this._stateObj.PeekByte();
				}
				this._hasRows = 209 == b;
			}
			if (metaDataSet != null && (this._data == null || this._data.Length < metaDataSet.Length))
			{
				this._data = SqlBuffer.CreateBufferArray(metaDataSet.Length);
			}
		}

		// Token: 0x06002626 RID: 9766 RVA: 0x002A11E8 File Offset: 0x002A05E8
		private void ClearMetaData()
		{
			this._metaData = null;
			this._tableNames = null;
			this._fieldNameLookup = null;
			this._metaDataConsumed = false;
			this._browseModeInfoConsumed = false;
		}

		// Token: 0x06002627 RID: 9767 RVA: 0x002A1218 File Offset: 0x002A0618
		internal void SetMetaData(_SqlMetaDataSet metaData, bool moreInfo)
		{
			this._metaData = metaData;
			this._tableNames = null;
			if (this._metaData != null)
			{
				this._metaData.schemaTable = null;
				this._data = SqlBuffer.CreateBufferArray(metaData.Length);
			}
			this._fieldNameLookup = null;
			if (metaData != null)
			{
				if (!moreInfo)
				{
					this._metaDataConsumed = true;
					if (this._parser != null)
					{
						byte b = this._stateObj.PeekByte();
						if (b == 169)
						{
							this._parser.Run(RunBehavior.ReturnImmediately, null, null, null, this._stateObj);
							b = this._stateObj.PeekByte();
						}
						this._hasRows = 209 == b;
						if (136 == b)
						{
							this._metaDataConsumed = false;
						}
					}
				}
			}
			else
			{
				this._metaDataConsumed = false;
			}
			this._browseModeInfoConsumed = false;
		}

		// Token: 0x06002628 RID: 9768 RVA: 0x002A12D8 File Offset: 0x002A06D8
		private void SetTimeout()
		{
			TdsParserStateObject stateObj = this._stateObj;
			if (stateObj != null)
			{
				stateObj.SetTimeoutSeconds(this._timeoutSeconds);
			}
		}

		// Token: 0x06002629 RID: 9769 RVA: 0x002A1308 File Offset: 0x002A0708
		internal object GetSqlValueWithNoConvert(int i)
		{
			if (this.MetaData == null || !this._dataReady)
			{
				throw SQL.InvalidRead();
			}
			this.ReadColumn(i, false);
			object obj;
			if (this._metaData[i].type == SqlDbType.Xml)
			{
				obj = this._data[i].SqlCachedBuffer;
			}
			else
			{
				obj = this._data[i].SqlValue;
			}
			return obj;
		}

		// Token: 0x04001814 RID: 6164
		private TdsParser _parser;

		// Token: 0x04001815 RID: 6165
		private TdsParserStateObject _stateObj;

		// Token: 0x04001816 RID: 6166
		private SqlCommand _command;

		// Token: 0x04001817 RID: 6167
		private SqlConnection _connection;

		// Token: 0x04001818 RID: 6168
		private int _defaultLCID;

		// Token: 0x04001819 RID: 6169
		private bool _dataReady;

		// Token: 0x0400181A RID: 6170
		private bool _haltRead;

		// Token: 0x0400181B RID: 6171
		private bool _metaDataConsumed;

		// Token: 0x0400181C RID: 6172
		private bool _browseModeInfoConsumed;

		// Token: 0x0400181D RID: 6173
		private bool _isClosed;

		// Token: 0x0400181E RID: 6174
		private bool _isInitialized;

		// Token: 0x0400181F RID: 6175
		private bool _hasRows;

		// Token: 0x04001820 RID: 6176
		private SqlDataReader.ALTROWSTATUS _altRowStatus;

		// Token: 0x04001821 RID: 6177
		private int _recordsAffected = -1;

		// Token: 0x04001822 RID: 6178
		private int _timeoutSeconds;

		// Token: 0x04001823 RID: 6179
		private SqlConnectionString.TypeSystem _typeSystem;

		// Token: 0x04001824 RID: 6180
		private SqlStatistics _statistics;

		// Token: 0x04001825 RID: 6181
		private SqlBuffer[] _data;

		// Token: 0x04001826 RID: 6182
		private SqlStreamingXml _streamingXml;

		// Token: 0x04001827 RID: 6183
		private _SqlMetaDataSet _metaData;

		// Token: 0x04001828 RID: 6184
		private _SqlMetaDataSetCollection _altMetaDataSetCollection;

		// Token: 0x04001829 RID: 6185
		private FieldNameLookup _fieldNameLookup;

		// Token: 0x0400182A RID: 6186
		private CommandBehavior _commandBehavior;

		// Token: 0x0400182B RID: 6187
		private static int _objectTypeCount;

		// Token: 0x0400182C RID: 6188
		internal readonly int ObjectID = Interlocked.Increment(ref SqlDataReader._objectTypeCount);

		// Token: 0x0400182D RID: 6189
		private MultiPartTableName[] _tableNames;

		// Token: 0x0400182E RID: 6190
		private string _resetOptionsString;

		// Token: 0x0400182F RID: 6191
		private int _nextColumnDataToRead;

		// Token: 0x04001830 RID: 6192
		private int _nextColumnHeaderToRead;

		// Token: 0x04001831 RID: 6193
		private long _columnDataBytesRead;

		// Token: 0x04001832 RID: 6194
		private long _columnDataBytesRemaining;

		// Token: 0x04001833 RID: 6195
		private long _columnDataCharsRead;

		// Token: 0x04001834 RID: 6196
		private char[] _columnDataChars;

		// Token: 0x04001835 RID: 6197
		private Exception _rowException;

		// Token: 0x020002DF RID: 735
		private enum ALTROWSTATUS
		{
			// Token: 0x04001837 RID: 6199
			Null,
			// Token: 0x04001838 RID: 6200
			AltRow,
			// Token: 0x04001839 RID: 6201
			Done
		}
	}
}
