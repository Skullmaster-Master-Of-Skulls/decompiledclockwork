using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.ProviderBase;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using System.Transactions;

namespace System.Data.OleDb
{
	// Token: 0x02000245 RID: 581
	internal sealed class OleDbConnectionInternal : DbConnectionInternal, IDisposable
	{
		// Token: 0x060024A4 RID: 9380 RVA: 0x000FA034 File Offset: 0x000F9434
		internal OleDbConnectionInternal(OleDbConnectionString constr, OleDbConnection connection)
		{
			this.ConnectionString = constr;
			if (constr.PossiblePrompt && !Environment.UserInteractive)
			{
				throw ODB.PossiblePromptNotUserInteractive();
			}
			try
			{
				OleDbServicesWrapper objectPool = OleDbConnectionInternal.GetObjectPool();
				this._datasrcwrp = new DataSourceWrapper();
				objectPool.GetDataSource(constr, ref this._datasrcwrp);
				if (connection != null)
				{
					this._sessionwrp = new SessionWrapper();
					OleDbHResult oleDbHResult = this._datasrcwrp.InitializeAndCreateSession(constr, ref this._sessionwrp);
					if (OleDbHResult.S_OK > oleDbHResult || this._sessionwrp.IsInvalid)
					{
						Exception ex = OleDbConnection.ProcessResults(oleDbHResult, null, null);
						throw ex;
					}
					OleDbConnection.ProcessResults(oleDbHResult, connection, connection);
				}
			}
			catch
			{
				if (this._sessionwrp != null)
				{
					this._sessionwrp.Dispose();
					this._sessionwrp = null;
				}
				if (this._datasrcwrp != null)
				{
					this._datasrcwrp.Dispose();
					this._datasrcwrp = null;
				}
				throw;
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x060024A5 RID: 9381 RVA: 0x000FA124 File Offset: 0x000F9524
		internal OleDbConnection Connection
		{
			get
			{
				return (OleDbConnection)base.Owner;
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x060024A6 RID: 9382 RVA: 0x000FA13C File Offset: 0x000F953C
		internal bool HasSession
		{
			get
			{
				return this._sessionwrp != null;
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x060024A7 RID: 9383 RVA: 0x000FA154 File Offset: 0x000F9554
		// (set) Token: 0x060024A8 RID: 9384 RVA: 0x000FA180 File Offset: 0x000F9580
		internal OleDbTransaction LocalTransaction
		{
			get
			{
				OleDbTransaction oleDbTransaction = null;
				if (this.weakTransaction != null)
				{
					oleDbTransaction = (OleDbTransaction)this.weakTransaction.Target;
				}
				return oleDbTransaction;
			}
			set
			{
				this.weakTransaction = null;
				if (value != null)
				{
					this.weakTransaction = new WeakReference(value);
				}
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x060024A9 RID: 9385 RVA: 0x000FA1A4 File Offset: 0x000F95A4
		private string Provider
		{
			get
			{
				return this.ConnectionString.Provider;
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x060024AA RID: 9386 RVA: 0x000FA1BC File Offset: 0x000F95BC
		public override string ServerVersion
		{
			get
			{
				object dataSourceValue = this.GetDataSourceValue(OleDbPropertySetGuid.DataSourceInfo, 41);
				return Convert.ToString(dataSourceValue, CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x000FA1E4 File Offset: 0x000F95E4
		internal IDBPropertiesWrapper IDBProperties()
		{
			return this._datasrcwrp.IDBProperties(this);
		}

		// Token: 0x060024AC RID: 9388 RVA: 0x000FA200 File Offset: 0x000F9600
		internal IOpenRowsetWrapper IOpenRowset()
		{
			return this._sessionwrp.IOpenRowset(this);
		}

		// Token: 0x060024AD RID: 9389 RVA: 0x000FA21C File Offset: 0x000F961C
		private IDBInfoWrapper IDBInfo()
		{
			return this._datasrcwrp.IDBInfo(this);
		}

		// Token: 0x060024AE RID: 9390 RVA: 0x000FA238 File Offset: 0x000F9638
		internal IDBSchemaRowsetWrapper IDBSchemaRowset()
		{
			return this._sessionwrp.IDBSchemaRowset(this);
		}

		// Token: 0x060024AF RID: 9391 RVA: 0x000FA254 File Offset: 0x000F9654
		internal ITransactionJoinWrapper ITransactionJoin()
		{
			return this._sessionwrp.ITransactionJoin(this);
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x000FA270 File Offset: 0x000F9670
		internal UnsafeNativeMethods.ICommandText ICommandText()
		{
			object obj = null;
			OleDbHResult oleDbHResult = this._sessionwrp.CreateCommand(ref obj);
			if (oleDbHResult < OleDbHResult.S_OK)
			{
				if (OleDbHResult.E_NOINTERFACE != oleDbHResult)
				{
					this.ProcessResults(oleDbHResult);
				}
				else
				{
					SafeNativeMethods.Wrapper.ClearErrorInfo();
				}
			}
			return (UnsafeNativeMethods.ICommandText)obj;
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x000FA2B0 File Offset: 0x000F96B0
		protected override void Activate(Transaction transaction)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x000FA2C4 File Offset: 0x000F96C4
		public override DbTransaction BeginTransaction(IsolationLevel isolationLevel)
		{
			OleDbConnection.ExecutePermission.Demand();
			OleDbConnection connection = this.Connection;
			if (this.LocalTransaction != null)
			{
				throw ADP.ParallelTransactionsNotSupported(connection);
			}
			object obj = null;
			OleDbTransaction oleDbTransaction;
			try
			{
				oleDbTransaction = new OleDbTransaction(connection, null, isolationLevel);
				Bid.Trace("<oledb.IUnknown.QueryInterface|API|OLEDB|session> %d#, ITransactionLocal\n", base.ObjectID);
				obj = this._sessionwrp.ComWrapper();
				UnsafeNativeMethods.ITransactionLocal transactionLocal = obj as UnsafeNativeMethods.ITransactionLocal;
				if (transactionLocal == null)
				{
					throw ODB.TransactionsNotSupported(this.Provider, null);
				}
				oleDbTransaction.BeginInternal(transactionLocal);
			}
			finally
			{
				if (obj != null)
				{
					Marshal.ReleaseComObject(obj);
				}
			}
			this.LocalTransaction = oleDbTransaction;
			return oleDbTransaction;
		}

		// Token: 0x060024B3 RID: 9395 RVA: 0x000FA368 File Offset: 0x000F9768
		protected override DbReferenceCollection CreateReferenceCollection()
		{
			return new OleDbReferenceCollection();
		}

		// Token: 0x060024B4 RID: 9396 RVA: 0x000FA37C File Offset: 0x000F977C
		protected override void Deactivate()
		{
			base.NotifyWeakReference(0);
			if (this._unEnlistDuringDeactivate)
			{
				this.EnlistTransactionInternal(null);
			}
			OleDbTransaction localTransaction = this.LocalTransaction;
			if (localTransaction != null)
			{
				this.LocalTransaction = null;
				localTransaction.Dispose();
			}
		}

		// Token: 0x060024B5 RID: 9397 RVA: 0x000FA3B8 File Offset: 0x000F97B8
		public override void Dispose()
		{
			if (this._sessionwrp != null)
			{
				this._sessionwrp.Dispose();
			}
			if (this._datasrcwrp != null)
			{
				this._datasrcwrp.Dispose();
			}
			base.Dispose();
		}

		// Token: 0x060024B6 RID: 9398 RVA: 0x000FA3F4 File Offset: 0x000F97F4
		public override void EnlistTransaction(Transaction transaction)
		{
			OleDbConnection connection = this.Connection;
			if (this.LocalTransaction != null)
			{
				throw ADP.LocalTransactionPresent();
			}
			this.EnlistTransactionInternal(transaction);
		}

		// Token: 0x060024B7 RID: 9399 RVA: 0x000FA420 File Offset: 0x000F9820
		internal void EnlistTransactionInternal(Transaction transaction)
		{
			IDtcTransaction oletxTransaction = ADP.GetOletxTransaction(transaction);
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<oledb.ITransactionJoin.JoinTransaction|API|OLEDB> %d#\n", base.ObjectID);
			try
			{
				using (ITransactionJoinWrapper transactionJoinWrapper = this.ITransactionJoin())
				{
					if (transactionJoinWrapper.Value == null)
					{
						throw ODB.TransactionsNotSupported(this.Provider, null);
					}
					transactionJoinWrapper.Value.JoinTransaction(oletxTransaction, -1, 0, IntPtr.Zero);
					this._unEnlistDuringDeactivate = null != transaction;
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
			base.EnlistedTransaction = transaction;
		}

		// Token: 0x060024B8 RID: 9400 RVA: 0x000FA4DC File Offset: 0x000F98DC
		internal object GetDataSourceValue(Guid propertySet, int propertyID)
		{
			object obj = this.GetDataSourcePropertyValue(propertySet, propertyID);
			if (obj is OleDbPropertyStatus || Convert.IsDBNull(obj))
			{
				obj = null;
			}
			return obj;
		}

		// Token: 0x060024B9 RID: 9401 RVA: 0x000FA508 File Offset: 0x000F9908
		internal object GetDataSourcePropertyValue(Guid propertySet, int propertyID)
		{
			tagDBPROP[] propertySet2;
			using (IDBPropertiesWrapper idbpropertiesWrapper = this.IDBProperties())
			{
				using (PropertyIDSet propertyIDSet = new PropertyIDSet(propertySet, propertyID))
				{
					OleDbHResult oleDbHResult;
					using (DBPropSet dbpropSet = new DBPropSet(idbpropertiesWrapper.Value, propertyIDSet, out oleDbHResult))
					{
						if (oleDbHResult < OleDbHResult.S_OK)
						{
							SafeNativeMethods.Wrapper.ClearErrorInfo();
						}
						propertySet2 = dbpropSet.GetPropertySet(0, out propertySet);
					}
				}
			}
			if (propertySet2[0].dwStatus == OleDbPropertyStatus.Ok)
			{
				return propertySet2[0].vValue;
			}
			return propertySet2[0].dwStatus;
		}

		// Token: 0x060024BA RID: 9402 RVA: 0x000FA5DC File Offset: 0x000F99DC
		internal DataTable BuildInfoLiterals()
		{
			DataTable dataTable;
			using (IDBInfoWrapper idbinfoWrapper = this.IDBInfo())
			{
				UnsafeNativeMethods.IDBInfo value = idbinfoWrapper.Value;
				if (value == null)
				{
					dataTable = null;
				}
				else
				{
					DataTable dataTable2 = new DataTable("DbInfoLiterals");
					dataTable2.Locale = CultureInfo.InvariantCulture;
					DataColumn dataColumn = new DataColumn("LiteralName", typeof(string));
					DataColumn dataColumn2 = new DataColumn("LiteralValue", typeof(string));
					DataColumn dataColumn3 = new DataColumn("InvalidChars", typeof(string));
					DataColumn dataColumn4 = new DataColumn("InvalidStartingChars", typeof(string));
					DataColumn dataColumn5 = new DataColumn("Literal", typeof(int));
					DataColumn dataColumn6 = new DataColumn("Maxlen", typeof(int));
					dataTable2.Columns.Add(dataColumn);
					dataTable2.Columns.Add(dataColumn2);
					dataTable2.Columns.Add(dataColumn3);
					dataTable2.Columns.Add(dataColumn4);
					dataTable2.Columns.Add(dataColumn5);
					dataTable2.Columns.Add(dataColumn6);
					int num = 0;
					IntPtr ptrZero = ADP.PtrZero;
					OleDbHResult oleDbHResult;
					using (new DualCoTaskMem(value, null, out num, out ptrZero, out oleDbHResult))
					{
						if (OleDbHResult.DB_E_ERRORSOCCURRED != oleDbHResult)
						{
							long num2 = ptrZero.ToInt64();
							tagDBLITERALINFO tagDBLITERALINFO = new tagDBLITERALINFO();
							int i = 0;
							while (i < num)
							{
								Marshal.PtrToStructure((IntPtr)num2, tagDBLITERALINFO);
								DataRow dataRow = dataTable2.NewRow();
								DataRow dataRow2 = dataRow;
								DataColumn dataColumn7 = dataColumn;
								OleDbLiteral it = (OleDbLiteral)tagDBLITERALINFO.it;
								dataRow2[dataColumn7] = it.ToString();
								dataRow[dataColumn2] = tagDBLITERALINFO.pwszLiteralValue;
								dataRow[dataColumn3] = tagDBLITERALINFO.pwszInvalidChars;
								dataRow[dataColumn4] = tagDBLITERALINFO.pwszInvalidStartingChars;
								dataRow[dataColumn5] = tagDBLITERALINFO.it;
								dataRow[dataColumn6] = tagDBLITERALINFO.cchMaxLen;
								dataTable2.Rows.Add(dataRow);
								dataRow.AcceptChanges();
								i++;
								num2 += (long)ODB.SizeOf_tagDBLITERALINFO;
							}
							if (oleDbHResult < OleDbHResult.S_OK)
							{
								this.ProcessResults(oleDbHResult);
							}
						}
						else
						{
							SafeNativeMethods.Wrapper.ClearErrorInfo();
						}
					}
					dataTable = dataTable2;
				}
			}
			return dataTable;
		}

		// Token: 0x060024BB RID: 9403 RVA: 0x000FA840 File Offset: 0x000F9C40
		internal DataTable BuildInfoKeywords()
		{
			DataTable dataTable = new DataTable("DbInfoKeywords");
			dataTable.Locale = CultureInfo.InvariantCulture;
			DataColumn dataColumn = new DataColumn("Keyword", typeof(string));
			dataTable.Columns.Add(dataColumn);
			if (!this.AddInfoKeywordsToTable(dataTable, dataColumn))
			{
				dataTable = null;
			}
			return dataTable;
		}

		// Token: 0x060024BC RID: 9404 RVA: 0x000FA894 File Offset: 0x000F9C94
		internal bool AddInfoKeywordsToTable(DataTable table, DataColumn keyword)
		{
			bool flag;
			using (IDBInfoWrapper idbinfoWrapper = this.IDBInfo())
			{
				UnsafeNativeMethods.IDBInfo value = idbinfoWrapper.Value;
				if (value == null)
				{
					flag = false;
				}
				else
				{
					Bid.Trace("<oledb.IDBInfo.GetKeywords|API|OLEDB> %d#\n", base.ObjectID);
					string text;
					OleDbHResult keywords = value.GetKeywords(out text);
					Bid.Trace("<oledb.IDBInfo.GetKeywords|API|OLEDB|RET> %08X{HRESULT}\n", keywords);
					if (keywords < OleDbHResult.S_OK)
					{
						this.ProcessResults(keywords);
					}
					if (text != null)
					{
						string[] array = text.Split(new char[] { ',' });
						for (int i = 0; i < array.Length; i++)
						{
							DataRow dataRow = table.NewRow();
							dataRow[keyword] = array[i];
							table.Rows.Add(dataRow);
							dataRow.AcceptChanges();
						}
					}
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060024BD RID: 9405 RVA: 0x000FA968 File Offset: 0x000F9D68
		internal DataTable BuildSchemaGuids()
		{
			DataTable dataTable = new DataTable("SchemaGuids");
			dataTable.Locale = CultureInfo.InvariantCulture;
			DataColumn dataColumn = new DataColumn("Schema", typeof(Guid));
			DataColumn dataColumn2 = new DataColumn("RestrictionSupport", typeof(int));
			dataTable.Columns.Add(dataColumn);
			dataTable.Columns.Add(dataColumn2);
			SchemaSupport[] schemaRowsetInformation = this.GetSchemaRowsetInformation();
			if (schemaRowsetInformation != null)
			{
				object[] array = new object[2];
				dataTable.BeginLoadData();
				for (int i = 0; i < schemaRowsetInformation.Length; i++)
				{
					array[0] = schemaRowsetInformation[i]._schemaRowset;
					array[1] = schemaRowsetInformation[i]._restrictions;
					dataTable.LoadDataRow(array, LoadOption.OverwriteChanges);
				}
				dataTable.EndLoadData();
			}
			return dataTable;
		}

		// Token: 0x060024BE RID: 9406 RVA: 0x000FAA30 File Offset: 0x000F9E30
		internal string GetLiteralInfo(int literal)
		{
			string text;
			using (IDBInfoWrapper idbinfoWrapper = this.IDBInfo())
			{
				UnsafeNativeMethods.IDBInfo value = idbinfoWrapper.Value;
				if (value == null)
				{
					text = null;
				}
				else
				{
					string text2 = null;
					IntPtr ptrZero = ADP.PtrZero;
					int num = 0;
					OleDbHResult oleDbHResult;
					using (new DualCoTaskMem(value, new int[] { literal }, out num, out ptrZero, out oleDbHResult))
					{
						if (OleDbHResult.DB_E_ERRORSOCCURRED != oleDbHResult)
						{
							if (1 == num && Marshal.ReadInt32(ptrZero, ODB.OffsetOf_tagDBLITERALINFO_it) == literal)
							{
								text2 = Marshal.PtrToStringUni(Marshal.ReadIntPtr(ptrZero, 0));
							}
							if (oleDbHResult < OleDbHResult.S_OK)
							{
								this.ProcessResults(oleDbHResult);
							}
						}
						else
						{
							SafeNativeMethods.Wrapper.ClearErrorInfo();
						}
					}
					text = text2;
				}
			}
			return text;
		}

		// Token: 0x060024BF RID: 9407 RVA: 0x000FAB0C File Offset: 0x000F9F0C
		internal SchemaSupport[] GetSchemaRowsetInformation()
		{
			OleDbConnectionString connectionString = this.ConnectionString;
			SchemaSupport[] array = connectionString.SchemaSupport;
			if (array != null)
			{
				return array;
			}
			SchemaSupport[] array2;
			using (IDBSchemaRowsetWrapper idbschemaRowsetWrapper = this.IDBSchemaRowset())
			{
				UnsafeNativeMethods.IDBSchemaRowset value = idbschemaRowsetWrapper.Value;
				if (value == null)
				{
					array2 = null;
				}
				else
				{
					int num = 0;
					IntPtr ptrZero = ADP.PtrZero;
					IntPtr ptrZero2 = ADP.PtrZero;
					OleDbHResult oleDbHResult;
					using (new DualCoTaskMem(value, out num, out ptrZero, out ptrZero2, out oleDbHResult))
					{
						if (oleDbHResult < OleDbHResult.S_OK)
						{
							this.ProcessResults(oleDbHResult);
						}
						array = new SchemaSupport[num];
						if (ADP.PtrZero != ptrZero)
						{
							int i = 0;
							int num2 = 0;
							while (i < array.Length)
							{
								IntPtr intPtr = ADP.IntPtrOffset(ptrZero, i * ODB.SizeOf_Guid);
								array[i]._schemaRowset = (Guid)Marshal.PtrToStructure(intPtr, typeof(Guid));
								i++;
								num2 += ODB.SizeOf_Guid;
							}
						}
						if (ADP.PtrZero != ptrZero2)
						{
							for (int j = 0; j < array.Length; j++)
							{
								array[j]._restrictions = Marshal.ReadInt32(ptrZero2, j * 4);
							}
						}
					}
					connectionString.SchemaSupport = array;
					array2 = array;
				}
			}
			return array2;
		}

		// Token: 0x060024C0 RID: 9408 RVA: 0x000FAC70 File Offset: 0x000FA070
		internal DataTable GetSchemaRowset(Guid schema, object[] restrictions)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<oledb.OleDbConnectionInternal.GetSchemaRowset|INFO> %d#, schema=%ls, restrictions\n", base.ObjectID, schema);
			DataTable dataTable2;
			try
			{
				if (restrictions == null)
				{
					restrictions = new object[0];
				}
				DataTable dataTable = null;
				using (IDBSchemaRowsetWrapper idbschemaRowsetWrapper = this.IDBSchemaRowset())
				{
					UnsafeNativeMethods.IDBSchemaRowset value = idbschemaRowsetWrapper.Value;
					if (value == null)
					{
						throw ODB.SchemaRowsetsNotSupported(this.Provider);
					}
					UnsafeNativeMethods.IRowset rowset = null;
					Bid.Trace("<oledb.IDBSchemaRowset.GetRowset|API|OLEDB> %d#\n", base.ObjectID);
					OleDbHResult rowset2 = value.GetRowset(ADP.PtrZero, ref schema, restrictions.Length, restrictions, ref ODB.IID_IRowset, 0, ADP.PtrZero, out rowset);
					Bid.Trace("<oledb.IDBSchemaRowset.GetRowset|API|OLEDB|RET> %08X{HRESULT}\n", rowset2);
					if (rowset2 < OleDbHResult.S_OK)
					{
						this.ProcessResults(rowset2);
					}
					if (rowset != null)
					{
						using (OleDbDataReader oleDbDataReader = new OleDbDataReader(this.Connection, null, 0, CommandBehavior.Default))
						{
							oleDbDataReader.InitializeIRowset(rowset, ChapterHandle.DB_NULL_HCHAPTER, IntPtr.Zero);
							oleDbDataReader.BuildMetaInfo();
							oleDbDataReader.HasRowsRead();
							dataTable = new DataTable();
							dataTable.Locale = CultureInfo.InvariantCulture;
							dataTable.TableName = OleDbSchemaGuid.GetTextFromValue(schema);
							OleDbDataAdapter.FillDataTable(oleDbDataReader, new DataTable[] { dataTable });
						}
					}
					dataTable2 = dataTable;
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
			return dataTable2;
		}

		// Token: 0x060024C1 RID: 9409 RVA: 0x000FADDC File Offset: 0x000FA1DC
		internal bool HasLiveReader(OleDbCommand cmd)
		{
			OleDbDataReader oleDbDataReader = null;
			if (base.ReferenceCollection != null)
			{
				oleDbDataReader = base.ReferenceCollection.FindItem<OleDbDataReader>(2, (OleDbDataReader dataReader) => cmd == dataReader.Command);
			}
			return oleDbDataReader != null;
		}

		// Token: 0x060024C2 RID: 9410 RVA: 0x000FAE20 File Offset: 0x000FA220
		private void ProcessResults(OleDbHResult hr)
		{
			OleDbConnection connection = this.Connection;
			Exception ex = OleDbConnection.ProcessResults(hr, connection, connection);
			if (ex != null)
			{
				throw ex;
			}
		}

		// Token: 0x060024C3 RID: 9411 RVA: 0x000FAE44 File Offset: 0x000FA244
		internal bool SupportSchemaRowset(Guid schema)
		{
			SchemaSupport[] schemaRowsetInformation = this.GetSchemaRowsetInformation();
			if (schemaRowsetInformation != null)
			{
				for (int i = 0; i < schemaRowsetInformation.Length; i++)
				{
					if (schema == schemaRowsetInformation[i]._schemaRowset)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060024C4 RID: 9412 RVA: 0x000FAE80 File Offset: 0x000FA280
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.UnmanagedCode)]
		private static object CreateInstanceDataLinks()
		{
			Type typeFromCLSID = Type.GetTypeFromCLSID(ODB.CLSID_DataLinks, true);
			return Activator.CreateInstance(typeFromCLSID, BindingFlags.Instance | BindingFlags.Public, null, null, CultureInfo.InvariantCulture, null);
		}

		// Token: 0x060024C5 RID: 9413 RVA: 0x000FAEAC File Offset: 0x000FA2AC
		private static OleDbServicesWrapper GetObjectPool()
		{
			OleDbServicesWrapper oleDbServicesWrapper = OleDbConnectionInternal.idataInitialize;
			if (oleDbServicesWrapper == null)
			{
				object obj = OleDbConnectionInternal.dataInitializeLock;
				lock (obj)
				{
					oleDbServicesWrapper = OleDbConnectionInternal.idataInitialize;
					if (oleDbServicesWrapper == null)
					{
						OleDbConnectionInternal.VersionCheck();
						object obj2;
						try
						{
							obj2 = OleDbConnectionInternal.CreateInstanceDataLinks();
						}
						catch (Exception ex)
						{
							if (!ADP.IsCatchableExceptionType(ex))
							{
								throw;
							}
							throw ODB.MDACNotAvailable(ex);
						}
						if (obj2 == null)
						{
							throw ODB.MDACNotAvailable(null);
						}
						oleDbServicesWrapper = new OleDbServicesWrapper(obj2);
						OleDbConnectionInternal.idataInitialize = oleDbServicesWrapper;
					}
				}
			}
			return oleDbServicesWrapper;
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x000FAF5C File Offset: 0x000FA35C
		private static void VersionCheck()
		{
			if (ApartmentState.Unknown == Thread.CurrentThread.GetApartmentState())
			{
				OleDbConnectionInternal.SetMTAApartmentState();
			}
			ADP.CheckVersionMDAC(false);
		}

		// Token: 0x060024C7 RID: 9415 RVA: 0x000FAF84 File Offset: 0x000FA384
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static void SetMTAApartmentState()
		{
			Thread.CurrentThread.SetApartmentState(ApartmentState.MTA);
		}

		// Token: 0x060024C8 RID: 9416 RVA: 0x000FAF9C File Offset: 0x000FA39C
		public static void ReleaseObjectPool()
		{
			OleDbConnectionInternal.idataInitialize = null;
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x000FAFB4 File Offset: 0x000FA3B4
		internal OleDbTransaction ValidateTransaction(OleDbTransaction transaction, string method)
		{
			if (this.weakTransaction != null)
			{
				OleDbTransaction oleDbTransaction = (OleDbTransaction)this.weakTransaction.Target;
				if (oleDbTransaction != null && this.weakTransaction.IsAlive)
				{
					oleDbTransaction = OleDbTransaction.TransactionUpdate(oleDbTransaction);
				}
				if (oleDbTransaction != null)
				{
					if (transaction == null)
					{
						throw ADP.TransactionRequired(method);
					}
					OleDbTransaction oleDbTransaction2 = OleDbTransaction.TransactionLast(oleDbTransaction);
					if (oleDbTransaction2 == transaction)
					{
						return transaction;
					}
					if (oleDbTransaction2.Connection != transaction.Connection)
					{
						throw ADP.TransactionConnectionMismatch();
					}
					throw ADP.TransactionCompleted();
				}
				else
				{
					this.weakTransaction = null;
				}
			}
			else if (transaction != null && transaction.Connection != null)
			{
				throw ADP.TransactionConnectionMismatch();
			}
			return null;
		}

		// Token: 0x060024CA RID: 9418 RVA: 0x000FB040 File Offset: 0x000FA440
		internal Dictionary<string, OleDbPropertyInfo> GetPropertyInfo(Guid[] propertySets)
		{
			bool hasSession = this.HasSession;
			OleDbConnectionString connectionString = this.ConnectionString;
			Dictionary<string, OleDbPropertyInfo> dictionary = null;
			if (propertySets == null)
			{
				propertySets = new Guid[0];
			}
			using (PropertyIDSet propertyIDSet = new PropertyIDSet(propertySets))
			{
				using (IDBPropertiesWrapper idbpropertiesWrapper = this.IDBProperties())
				{
					using (PropertyInfoSet propertyInfoSet = new PropertyInfoSet(idbpropertiesWrapper.Value, propertyIDSet))
					{
						dictionary = propertyInfoSet.GetValues();
					}
				}
			}
			return dictionary;
		}

		// Token: 0x040015A4 RID: 5540
		private static volatile OleDbServicesWrapper idataInitialize;

		// Token: 0x040015A5 RID: 5541
		private static object dataInitializeLock = new object();

		// Token: 0x040015A6 RID: 5542
		internal readonly OleDbConnectionString ConnectionString;

		// Token: 0x040015A7 RID: 5543
		private readonly DataSourceWrapper _datasrcwrp;

		// Token: 0x040015A8 RID: 5544
		private readonly SessionWrapper _sessionwrp;

		// Token: 0x040015A9 RID: 5545
		private WeakReference weakTransaction;

		// Token: 0x040015AA RID: 5546
		private bool _unEnlistDuringDeactivate;
	}
}
