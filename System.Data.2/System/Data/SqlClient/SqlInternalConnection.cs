using System;
using System.Data.Common;
using System.Data.ProviderBase;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Threading;
using System.Transactions;

namespace System.Data.SqlClient
{
	// Token: 0x020001D2 RID: 466
	internal abstract class SqlInternalConnection : DbConnectionInternal
	{
		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06001D40 RID: 7488 RVA: 0x000CEE40 File Offset: 0x000CE240
		// (set) Token: 0x06001D41 RID: 7489 RVA: 0x000CEE54 File Offset: 0x000CE254
		internal string CurrentDatabase { get; set; }

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06001D42 RID: 7490 RVA: 0x000CEE68 File Offset: 0x000CE268
		// (set) Token: 0x06001D43 RID: 7491 RVA: 0x000CEE7C File Offset: 0x000CE27C
		internal string CurrentDataSource { get; set; }

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06001D44 RID: 7492 RVA: 0x000CEE90 File Offset: 0x000CE290
		// (set) Token: 0x06001D45 RID: 7493 RVA: 0x000CEEA4 File Offset: 0x000CE2A4
		internal SqlDelegatedTransaction DelegatedTransaction { get; set; }

		// Token: 0x06001D46 RID: 7494 RVA: 0x000CEEB8 File Offset: 0x000CE2B8
		internal SqlInternalConnection(SqlConnectionString connectionOptions)
		{
			this._connectionOptions = connectionOptions;
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06001D47 RID: 7495 RVA: 0x000CEED4 File Offset: 0x000CE2D4
		internal SqlConnection Connection
		{
			get
			{
				return (SqlConnection)base.Owner;
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06001D48 RID: 7496 RVA: 0x000CEEEC File Offset: 0x000CE2EC
		internal SqlConnectionString ConnectionOptions
		{
			get
			{
				return this._connectionOptions;
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06001D49 RID: 7497
		internal abstract SqlInternalTransaction CurrentTransaction { get; }

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06001D4A RID: 7498 RVA: 0x000CEF00 File Offset: 0x000CE300
		internal virtual SqlInternalTransaction AvailableInternalTransaction
		{
			get
			{
				return this.CurrentTransaction;
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06001D4B RID: 7499
		internal abstract SqlInternalTransaction PendingTransaction { get; }

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06001D4C RID: 7500 RVA: 0x000CEF14 File Offset: 0x000CE314
		protected internal override bool IsNonPoolableTransactionRoot
		{
			get
			{
				return this.IsTransactionRoot;
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06001D4D RID: 7501 RVA: 0x000CEF28 File Offset: 0x000CE328
		internal override bool IsTransactionRoot
		{
			get
			{
				SqlDelegatedTransaction delegatedTransaction = this.DelegatedTransaction;
				return delegatedTransaction != null && delegatedTransaction.IsActive;
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06001D4E RID: 7502 RVA: 0x000CEF48 File Offset: 0x000CE348
		internal bool HasLocalTransaction
		{
			get
			{
				SqlInternalTransaction currentTransaction = this.CurrentTransaction;
				return currentTransaction != null && currentTransaction.IsLocal;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06001D4F RID: 7503 RVA: 0x000CEF6C File Offset: 0x000CE36C
		internal bool HasLocalTransactionFromAPI
		{
			get
			{
				SqlInternalTransaction currentTransaction = this.CurrentTransaction;
				return currentTransaction != null && currentTransaction.HasParentTransaction;
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06001D50 RID: 7504 RVA: 0x000CEF90 File Offset: 0x000CE390
		internal bool IsEnlistedInTransaction
		{
			get
			{
				return this._isEnlistedInTransaction;
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06001D51 RID: 7505
		internal abstract bool IsLockedForBulkCopy { get; }

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06001D52 RID: 7506
		internal abstract bool IsShiloh { get; }

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06001D53 RID: 7507
		internal abstract bool IsYukonOrNewer { get; }

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06001D54 RID: 7508
		internal abstract bool IsKatmaiOrNewer { get; }

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06001D55 RID: 7509 RVA: 0x000CEFA4 File Offset: 0x000CE3A4
		// (set) Token: 0x06001D56 RID: 7510 RVA: 0x000CEFB8 File Offset: 0x000CE3B8
		internal byte[] PromotedDTCToken
		{
			get
			{
				return this._promotedDTCToken;
			}
			set
			{
				this._promotedDTCToken = value;
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06001D57 RID: 7511 RVA: 0x000CEFCC File Offset: 0x000CE3CC
		// (set) Token: 0x06001D58 RID: 7512 RVA: 0x000CEFE0 File Offset: 0x000CE3E0
		internal bool IsGlobalTransaction
		{
			get
			{
				return this._isGlobalTransaction;
			}
			set
			{
				this._isGlobalTransaction = value;
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06001D59 RID: 7513 RVA: 0x000CEFF4 File Offset: 0x000CE3F4
		// (set) Token: 0x06001D5A RID: 7514 RVA: 0x000CF008 File Offset: 0x000CE408
		internal bool IsGlobalTransactionsEnabledForServer
		{
			get
			{
				return this._isGlobalTransactionEnabledForServer;
			}
			set
			{
				this._isGlobalTransactionEnabledForServer = value;
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06001D5B RID: 7515 RVA: 0x000CF01C File Offset: 0x000CE41C
		// (set) Token: 0x06001D5C RID: 7516 RVA: 0x000CF030 File Offset: 0x000CE430
		internal bool IsAzureSQLConnection
		{
			get
			{
				return this._isAzureSQLConnection;
			}
			set
			{
				this._isAzureSQLConnection = value;
			}
		}

		// Token: 0x06001D5D RID: 7517 RVA: 0x000CF044 File Offset: 0x000CE444
		public override DbTransaction BeginTransaction(IsolationLevel iso)
		{
			return this.BeginSqlTransaction(iso, null, false);
		}

		// Token: 0x06001D5E RID: 7518 RVA: 0x000CF05C File Offset: 0x000CE45C
		internal virtual SqlTransaction BeginSqlTransaction(IsolationLevel iso, string transactionName, bool shouldReconnect)
		{
			SqlStatistics sqlStatistics = null;
			TdsParser tdsParser = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			SqlTransaction sqlTransaction2;
			try
			{
				tdsParser = SqlInternalConnection.GetBestEffortCleanupTarget(this.Connection);
				sqlStatistics = SqlStatistics.StartTimer(this.Connection.Statistics);
				SqlConnection.ExecutePermission.Demand();
				this.ValidateConnectionForExecute(null);
				if (this.HasLocalTransactionFromAPI)
				{
					throw ADP.ParallelTransactionsNotSupported(this.Connection);
				}
				if (iso == IsolationLevel.Unspecified)
				{
					iso = IsolationLevel.ReadCommitted;
				}
				SqlTransaction sqlTransaction = new SqlTransaction(this, this.Connection, iso, this.AvailableInternalTransaction);
				sqlTransaction.InternalTransaction.RestoreBrokenConnection = shouldReconnect;
				this.ExecuteTransaction(SqlInternalConnection.TransactionRequest.Begin, transactionName, iso, sqlTransaction.InternalTransaction, false);
				sqlTransaction.InternalTransaction.RestoreBrokenConnection = false;
				sqlTransaction2 = sqlTransaction;
			}
			catch (OutOfMemoryException ex)
			{
				this.Connection.Abort(ex);
				throw;
			}
			catch (StackOverflowException ex2)
			{
				this.Connection.Abort(ex2);
				throw;
			}
			catch (ThreadAbortException ex3)
			{
				this.Connection.Abort(ex3);
				SqlInternalConnection.BestEffortCleanup(tdsParser);
				throw;
			}
			finally
			{
				SqlStatistics.StopTimer(sqlStatistics);
			}
			return sqlTransaction2;
		}

		// Token: 0x06001D5F RID: 7519 RVA: 0x000CF1AC File Offset: 0x000CE5AC
		public override void ChangeDatabase(string database)
		{
			SqlConnection.ExecutePermission.Demand();
			if (ADP.IsEmpty(database))
			{
				throw ADP.EmptyDatabaseName();
			}
			this.ValidateConnectionForExecute(null);
			this.ChangeDatabaseInternal(database);
		}

		// Token: 0x06001D60 RID: 7520
		protected abstract void ChangeDatabaseInternal(string database);

		// Token: 0x06001D61 RID: 7521 RVA: 0x000CF1E0 File Offset: 0x000CE5E0
		protected override void CleanupTransactionOnCompletion(Transaction transaction)
		{
			SqlDelegatedTransaction delegatedTransaction = this.DelegatedTransaction;
			if (delegatedTransaction != null)
			{
				delegatedTransaction.TransactionEnded(transaction);
			}
		}

		// Token: 0x06001D62 RID: 7522 RVA: 0x000CF200 File Offset: 0x000CE600
		protected override DbReferenceCollection CreateReferenceCollection()
		{
			return new SqlReferenceCollection();
		}

		// Token: 0x06001D63 RID: 7523 RVA: 0x000CF214 File Offset: 0x000CE614
		protected override void Deactivate()
		{
			if (Bid.AdvancedOn)
			{
				Bid.Trace("<sc.SqlInternalConnection.Deactivate|ADV> %d# deactivating\n", base.ObjectID);
			}
			TdsParser tdsParser = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				tdsParser = SqlInternalConnection.GetBestEffortCleanupTarget(this.Connection);
				SqlReferenceCollection sqlReferenceCollection = (SqlReferenceCollection)base.ReferenceCollection;
				if (sqlReferenceCollection != null)
				{
					sqlReferenceCollection.Deactivate();
				}
				this.InternalDeactivate();
			}
			catch (OutOfMemoryException)
			{
				base.DoomThisConnection();
				throw;
			}
			catch (StackOverflowException)
			{
				base.DoomThisConnection();
				throw;
			}
			catch (ThreadAbortException)
			{
				base.DoomThisConnection();
				SqlInternalConnection.BestEffortCleanup(tdsParser);
				throw;
			}
			catch (Exception ex)
			{
				if (!ADP.IsCatchableExceptionType(ex))
				{
					throw;
				}
				base.DoomThisConnection();
				ADP.TraceExceptionWithoutRethrow(ex);
			}
		}

		// Token: 0x06001D64 RID: 7524
		internal abstract void DisconnectTransaction(SqlInternalTransaction internalTransaction);

		// Token: 0x06001D65 RID: 7525 RVA: 0x000CF30C File Offset: 0x000CE70C
		public override void Dispose()
		{
			this._whereAbouts = null;
			base.Dispose();
		}

		// Token: 0x06001D66 RID: 7526 RVA: 0x000CF328 File Offset: 0x000CE728
		protected void Enlist(Transaction tx)
		{
			if (null == tx)
			{
				if (this.IsEnlistedInTransaction)
				{
					this.EnlistNull();
					return;
				}
				Transaction enlistedTransaction = base.EnlistedTransaction;
				if (enlistedTransaction != null && enlistedTransaction.TransactionInformation.Status != TransactionStatus.Active)
				{
					this.EnlistNull();
					return;
				}
			}
			else if (!tx.Equals(base.EnlistedTransaction))
			{
				this.EnlistNonNull(tx);
			}
		}

		// Token: 0x06001D67 RID: 7527 RVA: 0x000CF388 File Offset: 0x000CE788
		private void EnlistNonNull(Transaction tx)
		{
			if (Bid.AdvancedOn)
			{
				Bid.Trace("<sc.SqlInternalConnection.EnlistNonNull|ADV> %d#, transaction %d#.\n", base.ObjectID, tx.GetHashCode());
			}
			bool flag = false;
			if (this.IsYukonOrNewer)
			{
				if (Bid.AdvancedOn)
				{
					Bid.Trace("<sc.SqlInternalConnection.EnlistNonNull|ADV> %d#, attempting to delegate\n", base.ObjectID);
				}
				SqlDelegatedTransaction sqlDelegatedTransaction = new SqlDelegatedTransaction(this, tx);
				try
				{
					if (this._isGlobalTransaction)
					{
						if (SysTxForGlobalTransactions.EnlistPromotableSinglePhase == null)
						{
							flag = tx.EnlistPromotableSinglePhase(sqlDelegatedTransaction);
						}
						else
						{
							flag = (bool)SysTxForGlobalTransactions.EnlistPromotableSinglePhase.Invoke(tx, new object[]
							{
								sqlDelegatedTransaction,
								SqlInternalConnection._globalTransactionTMID
							});
						}
					}
					else
					{
						flag = tx.EnlistPromotableSinglePhase(sqlDelegatedTransaction);
					}
					if (flag)
					{
						this.DelegatedTransaction = sqlDelegatedTransaction;
						if (Bid.AdvancedOn)
						{
							long num = 0L;
							int num2 = 0;
							if (this.CurrentTransaction != null)
							{
								num = this.CurrentTransaction.TransactionId;
								num2 = this.CurrentTransaction.ObjectID;
							}
							Bid.Trace("<sc.SqlInternalConnection.EnlistNonNull|ADV> %d#, delegated to transaction %d# with transactionId=0x%I64x\n", base.ObjectID, num2, num);
						}
					}
				}
				catch (SqlException ex)
				{
					if (ex.Class >= 20)
					{
						throw;
					}
					SqlInternalConnectionTds sqlInternalConnectionTds = this as SqlInternalConnectionTds;
					if (sqlInternalConnectionTds != null)
					{
						TdsParser parser = sqlInternalConnectionTds.Parser;
						if (parser == null || parser.State != TdsParserState.OpenLoggedIn)
						{
							throw;
						}
					}
					ADP.TraceExceptionWithoutRethrow(ex);
				}
			}
			if (!flag)
			{
				if (Bid.AdvancedOn)
				{
					Bid.Trace("<sc.SqlInternalConnection.EnlistNonNull|ADV> %d#, delegation not possible, enlisting.\n", base.ObjectID);
				}
				byte[] array;
				if (this._isGlobalTransaction)
				{
					if (SysTxForGlobalTransactions.GetPromotedToken == null)
					{
						throw SQL.UnsupportedSysTxForGlobalTransactions();
					}
					array = (byte[])SysTxForGlobalTransactions.GetPromotedToken.Invoke(tx, null);
				}
				else
				{
					if (this._whereAbouts == null)
					{
						byte[] dtcaddress = this.GetDTCAddress();
						if (dtcaddress == null)
						{
							throw SQL.CannotGetDTCAddress();
						}
						this._whereAbouts = dtcaddress;
					}
					array = SqlInternalConnection.GetTransactionCookie(tx, this._whereAbouts);
				}
				this.PropagateTransactionCookie(array);
				this._isEnlistedInTransaction = true;
				if (Bid.AdvancedOn)
				{
					long num3 = 0L;
					int num4 = 0;
					if (this.CurrentTransaction != null)
					{
						num3 = this.CurrentTransaction.TransactionId;
						num4 = this.CurrentTransaction.ObjectID;
					}
					Bid.Trace("<sc.SqlInternalConnection.EnlistNonNull|ADV> %d#, enlisted with transaction %d# with transactionId=0x%I64x\n", base.ObjectID, num4, num3);
				}
			}
			base.EnlistedTransaction = tx;
		}

		// Token: 0x06001D68 RID: 7528 RVA: 0x000CF5AC File Offset: 0x000CE9AC
		internal void EnlistNull()
		{
			if (Bid.AdvancedOn)
			{
				Bid.Trace("<sc.SqlInternalConnection.EnlistNull|ADV> %d#, unenlisting.\n", base.ObjectID);
			}
			this.PropagateTransactionCookie(null);
			this._isEnlistedInTransaction = false;
			base.EnlistedTransaction = null;
			if (Bid.AdvancedOn)
			{
				Bid.Trace("<sc.SqlInternalConnection.EnlistNull|ADV> %d#, unenlisted.\n", base.ObjectID);
			}
		}

		// Token: 0x06001D69 RID: 7529 RVA: 0x000CF5FC File Offset: 0x000CE9FC
		public override void EnlistTransaction(Transaction transaction)
		{
			this.ValidateConnectionForExecute(null);
			if (this.HasLocalTransaction)
			{
				throw ADP.LocalTransactionPresent();
			}
			if (null != transaction && transaction.Equals(base.EnlistedTransaction))
			{
				return;
			}
			TdsParser tdsParser = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				tdsParser = SqlInternalConnection.GetBestEffortCleanupTarget(this.Connection);
				this.Enlist(transaction);
			}
			catch (OutOfMemoryException ex)
			{
				this.Connection.Abort(ex);
				throw;
			}
			catch (StackOverflowException ex2)
			{
				this.Connection.Abort(ex2);
				throw;
			}
			catch (ThreadAbortException ex3)
			{
				this.Connection.Abort(ex3);
				SqlInternalConnection.BestEffortCleanup(tdsParser);
				throw;
			}
		}

		// Token: 0x06001D6A RID: 7530
		internal abstract void ExecuteTransaction(SqlInternalConnection.TransactionRequest transactionRequest, string name, IsolationLevel iso, SqlInternalTransaction internalTransaction, bool isDelegateControlRequest);

		// Token: 0x06001D6B RID: 7531 RVA: 0x000CF6D8 File Offset: 0x000CEAD8
		internal SqlDataReader FindLiveReader(SqlCommand command)
		{
			SqlDataReader sqlDataReader = null;
			SqlReferenceCollection sqlReferenceCollection = (SqlReferenceCollection)base.ReferenceCollection;
			if (sqlReferenceCollection != null)
			{
				sqlDataReader = sqlReferenceCollection.FindLiveReader(command);
			}
			return sqlDataReader;
		}

		// Token: 0x06001D6C RID: 7532 RVA: 0x000CF700 File Offset: 0x000CEB00
		internal SqlCommand FindLiveCommand(TdsParserStateObject stateObj)
		{
			SqlCommand sqlCommand = null;
			SqlReferenceCollection sqlReferenceCollection = (SqlReferenceCollection)base.ReferenceCollection;
			if (sqlReferenceCollection != null)
			{
				sqlCommand = sqlReferenceCollection.FindLiveCommand(stateObj);
			}
			return sqlCommand;
		}

		// Token: 0x06001D6D RID: 7533 RVA: 0x000CF728 File Offset: 0x000CEB28
		internal static TdsParser GetBestEffortCleanupTarget(SqlConnection connection)
		{
			if (connection != null)
			{
				SqlInternalConnectionTds sqlInternalConnectionTds = connection.InnerConnection as SqlInternalConnectionTds;
				if (sqlInternalConnectionTds != null)
				{
					return sqlInternalConnectionTds.Parser;
				}
			}
			return null;
		}

		// Token: 0x06001D6E RID: 7534 RVA: 0x000CF750 File Offset: 0x000CEB50
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		internal static void BestEffortCleanup(TdsParser target)
		{
			if (target != null)
			{
				target.BestEffortCleanup();
			}
		}

		// Token: 0x06001D6F RID: 7535
		protected abstract byte[] GetDTCAddress();

		// Token: 0x06001D70 RID: 7536 RVA: 0x000CF768 File Offset: 0x000CEB68
		private static byte[] GetTransactionCookie(Transaction transaction, byte[] whereAbouts)
		{
			byte[] array = null;
			if (null != transaction)
			{
				array = TransactionInterop.GetExportCookie(transaction, whereAbouts);
			}
			return array;
		}

		// Token: 0x06001D71 RID: 7537 RVA: 0x000CF78C File Offset: 0x000CEB8C
		protected virtual void InternalDeactivate()
		{
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x000CF79C File Offset: 0x000CEB9C
		internal void OnError(SqlException exception, bool breakConnection, Action<Action> wrapCloseInAction = null)
		{
			if (breakConnection)
			{
				base.DoomThisConnection();
			}
			SqlConnection connection = this.Connection;
			if (connection != null)
			{
				connection.OnError(exception, breakConnection, wrapCloseInAction);
				return;
			}
			if (exception.Class >= 11)
			{
				throw exception;
			}
		}

		// Token: 0x06001D73 RID: 7539
		protected abstract void PropagateTransactionCookie(byte[] transactionCookie);

		// Token: 0x06001D74 RID: 7540
		internal abstract void ValidateConnectionForExecute(SqlCommand command);

		// Token: 0x040010BC RID: 4284
		private readonly SqlConnectionString _connectionOptions;

		// Token: 0x040010BD RID: 4285
		private bool _isEnlistedInTransaction;

		// Token: 0x040010BE RID: 4286
		private byte[] _promotedDTCToken;

		// Token: 0x040010BF RID: 4287
		private byte[] _whereAbouts;

		// Token: 0x040010C0 RID: 4288
		private bool _isGlobalTransaction;

		// Token: 0x040010C1 RID: 4289
		private bool _isGlobalTransactionEnabledForServer;

		// Token: 0x040010C2 RID: 4290
		private static readonly Guid _globalTransactionTMID = new Guid("1c742caf-6680-40ea-9c26-6b6846079764");

		// Token: 0x040010C3 RID: 4291
		private bool _isAzureSQLConnection;

		// Token: 0x020003C2 RID: 962
		internal enum TransactionRequest
		{
			// Token: 0x040020CD RID: 8397
			Begin,
			// Token: 0x040020CE RID: 8398
			Promote,
			// Token: 0x040020CF RID: 8399
			Commit,
			// Token: 0x040020D0 RID: 8400
			Rollback,
			// Token: 0x040020D1 RID: 8401
			IfRollback,
			// Token: 0x040020D2 RID: 8402
			Save
		}
	}
}
