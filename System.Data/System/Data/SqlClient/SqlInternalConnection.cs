using System;
using System.Data.Common;
using System.Data.ProviderBase;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Threading;
using System.Transactions;

namespace System.Data.SqlClient
{
	// Token: 0x020002F7 RID: 759
	internal abstract class SqlInternalConnection : DbConnectionInternal
	{
		// Token: 0x06002742 RID: 10050 RVA: 0x002AA5F8 File Offset: 0x002A99F8
		internal SqlInternalConnection(SqlConnectionString connectionOptions)
		{
			this._connectionOptions = connectionOptions;
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06002743 RID: 10051 RVA: 0x002AA618 File Offset: 0x002A9A18
		internal SqlConnection Connection
		{
			get
			{
				return (SqlConnection)base.Owner;
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06002744 RID: 10052 RVA: 0x002AA638 File Offset: 0x002A9A38
		internal SqlConnectionString ConnectionOptions
		{
			get
			{
				return this._connectionOptions;
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06002745 RID: 10053 RVA: 0x002AA658 File Offset: 0x002A9A58
		// (set) Token: 0x06002746 RID: 10054 RVA: 0x002AA678 File Offset: 0x002A9A78
		internal string CurrentDatabase
		{
			get
			{
				return this._currentDatabase;
			}
			set
			{
				this._currentDatabase = value;
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06002747 RID: 10055 RVA: 0x002AA698 File Offset: 0x002A9A98
		// (set) Token: 0x06002748 RID: 10056 RVA: 0x002AA6B8 File Offset: 0x002A9AB8
		internal string CurrentDataSource
		{
			get
			{
				return this._currentDataSource;
			}
			set
			{
				this._currentDataSource = value;
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06002749 RID: 10057 RVA: 0x002AA6D8 File Offset: 0x002A9AD8
		// (set) Token: 0x0600274A RID: 10058 RVA: 0x002AA6F8 File Offset: 0x002A9AF8
		internal SqlDelegatedTransaction DelegatedTransaction
		{
			get
			{
				return this._delegatedTransaction;
			}
			set
			{
				this._delegatedTransaction = value;
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x0600274B RID: 10059
		internal abstract SqlInternalTransaction CurrentTransaction { get; }

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x0600274C RID: 10060 RVA: 0x002AA718 File Offset: 0x002A9B18
		internal virtual SqlInternalTransaction AvailableInternalTransaction
		{
			get
			{
				return this.CurrentTransaction;
			}
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x0600274D RID: 10061
		internal abstract SqlInternalTransaction PendingTransaction { get; }

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x0600274E RID: 10062 RVA: 0x002AA738 File Offset: 0x002A9B38
		internal override bool RequireExplicitTransactionUnbind
		{
			get
			{
				return this._connectionOptions.TransactionBinding == SqlConnectionString.TransactionBindingEnum.ExplicitUnbind;
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x0600274F RID: 10063 RVA: 0x002AA758 File Offset: 0x002A9B58
		protected internal override bool IsNonPoolableTransactionRoot
		{
			get
			{
				return this.IsTransactionRoot;
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06002750 RID: 10064 RVA: 0x002AA778 File Offset: 0x002A9B78
		internal override bool IsTransactionRoot
		{
			get
			{
				if (this._delegatedTransaction == null)
				{
					return false;
				}
				bool flag;
				lock (this)
				{
					flag = this._delegatedTransaction != null && this._delegatedTransaction.IsActive;
				}
				return flag;
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06002751 RID: 10065 RVA: 0x002AA7D8 File Offset: 0x002A9BD8
		internal bool HasLocalTransaction
		{
			get
			{
				SqlInternalTransaction currentTransaction = this.CurrentTransaction;
				return currentTransaction != null && currentTransaction.IsLocal;
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06002752 RID: 10066 RVA: 0x002AA808 File Offset: 0x002A9C08
		internal bool HasLocalTransactionFromAPI
		{
			get
			{
				SqlInternalTransaction currentTransaction = this.CurrentTransaction;
				return currentTransaction != null && currentTransaction.HasParentTransaction;
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06002753 RID: 10067 RVA: 0x002AA838 File Offset: 0x002A9C38
		internal bool IsEnlistedInTransaction
		{
			get
			{
				return this._isEnlistedInTransaction;
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06002754 RID: 10068 RVA: 0x002AA858 File Offset: 0x002A9C58
		// (set) Token: 0x06002755 RID: 10069 RVA: 0x002AA878 File Offset: 0x002A9C78
		protected internal Transaction ContextTransaction
		{
			get
			{
				return this._contextTransaction;
			}
			set
			{
				this._contextTransaction = value;
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06002756 RID: 10070 RVA: 0x002AA898 File Offset: 0x002A9C98
		internal Transaction InternalEnlistedTransaction
		{
			get
			{
				Transaction transaction = base.EnlistedTransaction;
				if (null == transaction)
				{
					transaction = this.ContextTransaction;
				}
				return transaction;
			}
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06002757 RID: 10071
		internal abstract bool IsLockedForBulkCopy { get; }

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06002758 RID: 10072
		internal abstract bool IsShiloh { get; }

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06002759 RID: 10073
		internal abstract bool IsYukonOrNewer { get; }

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x0600275A RID: 10074
		internal abstract bool IsKatmaiOrNewer { get; }

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x0600275B RID: 10075 RVA: 0x002AA8C8 File Offset: 0x002A9CC8
		// (set) Token: 0x0600275C RID: 10076 RVA: 0x002AA8E8 File Offset: 0x002A9CE8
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

		// Token: 0x0600275D RID: 10077
		internal abstract void AddPreparedCommand(SqlCommand cmd);

		// Token: 0x0600275E RID: 10078 RVA: 0x002AA908 File Offset: 0x002A9D08
		public override DbTransaction BeginTransaction(IsolationLevel iso)
		{
			return this.BeginSqlTransaction(iso, null);
		}

		// Token: 0x0600275F RID: 10079 RVA: 0x002AA928 File Offset: 0x002A9D28
		internal virtual SqlTransaction BeginSqlTransaction(IsolationLevel iso, string transactionName)
		{
			SqlStatistics sqlStatistics = null;
			SNIHandle snihandle = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			SqlTransaction sqlTransaction2;
			try
			{
				snihandle = SqlInternalConnection.GetBestEffortCleanupTarget(this.Connection);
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
				this.ExecuteTransaction(SqlInternalConnection.TransactionRequest.Begin, transactionName, iso, sqlTransaction.InternalTransaction, false);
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
				SqlInternalConnection.BestEffortCleanup(snihandle);
				throw;
			}
			finally
			{
				SqlStatistics.StopTimer(sqlStatistics);
			}
			return sqlTransaction2;
		}

		// Token: 0x06002760 RID: 10080 RVA: 0x002AAA68 File Offset: 0x002A9E68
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

		// Token: 0x06002761 RID: 10081
		protected abstract void ChangeDatabaseInternal(string database);

		// Token: 0x06002762 RID: 10082
		internal abstract void ClearPreparedCommands();

		// Token: 0x06002763 RID: 10083 RVA: 0x002AAAA8 File Offset: 0x002A9EA8
		internal override void CloseConnection(DbConnection owningObject, DbConnectionFactory connectionFactory)
		{
			if (!base.IsConnectionDoomed)
			{
				this.ClearPreparedCommands();
			}
			base.CloseConnection(owningObject, connectionFactory);
		}

		// Token: 0x06002764 RID: 10084 RVA: 0x002AAAD8 File Offset: 0x002A9ED8
		protected override void CleanupTransactionOnCompletion(Transaction transaction)
		{
			SqlDelegatedTransaction delegatedTransaction = this.DelegatedTransaction;
			if (delegatedTransaction != null)
			{
				delegatedTransaction.TransactionEnded(transaction);
			}
		}

		// Token: 0x06002765 RID: 10085 RVA: 0x002AAAF8 File Offset: 0x002A9EF8
		protected override DbReferenceCollection CreateReferenceCollection()
		{
			return new SqlReferenceCollection();
		}

		// Token: 0x06002766 RID: 10086 RVA: 0x002AAB18 File Offset: 0x002A9F18
		protected override void Deactivate()
		{
			if (Bid.AdvancedOn)
			{
				Bid.Trace("<sc.SqlInternalConnection.Deactivate|ADV> %d# deactivating\n", base.ObjectID);
			}
			SNIHandle snihandle = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				snihandle = SqlInternalConnection.GetBestEffortCleanupTarget(this.Connection);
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
				SqlInternalConnection.BestEffortCleanup(snihandle);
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

		// Token: 0x06002767 RID: 10087
		internal abstract void DisconnectTransaction(SqlInternalTransaction internalTransaction);

		// Token: 0x06002768 RID: 10088 RVA: 0x002AAC18 File Offset: 0x002AA018
		public override void Dispose()
		{
			this._whereAbouts = null;
			base.Dispose();
		}

		// Token: 0x06002769 RID: 10089 RVA: 0x002AAC38 File Offset: 0x002AA038
		protected void Enlist(Transaction tx)
		{
			if (null == tx)
			{
				if (this.IsEnlistedInTransaction)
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

		// Token: 0x0600276A RID: 10090 RVA: 0x002AAC78 File Offset: 0x002AA078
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
					if (tx.EnlistPromotableSinglePhase(sqlDelegatedTransaction))
					{
						flag = true;
						this._delegatedTransaction = sqlDelegatedTransaction;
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
					if (sqlInternalConnectionTds != null && sqlInternalConnectionTds.Parser.State != TdsParserState.OpenLoggedIn)
					{
						throw;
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
				if (this._whereAbouts == null)
				{
					byte[] dtcaddress = this.GetDTCAddress();
					if (dtcaddress == null)
					{
						throw SQL.CannotGetDTCAddress();
					}
					this._whereAbouts = dtcaddress;
				}
				byte[] transactionCookie = SqlInternalConnection.GetTransactionCookie(tx, this._whereAbouts);
				this.PropagateTransactionCookie(transactionCookie);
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

		// Token: 0x0600276B RID: 10091 RVA: 0x002AAE28 File Offset: 0x002AA228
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

		// Token: 0x0600276C RID: 10092 RVA: 0x002AAE78 File Offset: 0x002AA278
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
			SNIHandle snihandle = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				snihandle = SqlInternalConnection.GetBestEffortCleanupTarget(this.Connection);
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
				SqlInternalConnection.BestEffortCleanup(snihandle);
				throw;
			}
		}

		// Token: 0x0600276D RID: 10093
		internal abstract void ExecuteTransaction(SqlInternalConnection.TransactionRequest transactionRequest, string name, IsolationLevel iso, SqlInternalTransaction internalTransaction, bool isDelegateControlRequest);

		// Token: 0x0600276E RID: 10094 RVA: 0x002AAF58 File Offset: 0x002AA358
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

		// Token: 0x0600276F RID: 10095 RVA: 0x002AAF88 File Offset: 0x002AA388
		internal static SNIHandle GetBestEffortCleanupTarget(SqlConnection connection)
		{
			if (connection != null)
			{
				SqlInternalConnectionTds sqlInternalConnectionTds = connection.InnerConnection as SqlInternalConnectionTds;
				if (sqlInternalConnectionTds != null)
				{
					TdsParser parser = sqlInternalConnectionTds.Parser;
					if (parser != null)
					{
						return parser.GetBestEffortCleanupTarget();
					}
				}
			}
			return null;
		}

		// Token: 0x06002770 RID: 10096 RVA: 0x002AAFC8 File Offset: 0x002AA3C8
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		internal static void BestEffortCleanup(SNIHandle target)
		{
			if (target != null)
			{
				target.Dispose();
			}
		}

		// Token: 0x06002771 RID: 10097
		protected abstract byte[] GetDTCAddress();

		// Token: 0x06002772 RID: 10098 RVA: 0x002AAFE8 File Offset: 0x002AA3E8
		private static byte[] GetTransactionCookie(Transaction transaction, byte[] whereAbouts)
		{
			byte[] array = null;
			if (null != transaction)
			{
				array = TransactionInterop.GetExportCookie(transaction, whereAbouts);
			}
			return array;
		}

		// Token: 0x06002773 RID: 10099 RVA: 0x002AB018 File Offset: 0x002AA418
		protected virtual void InternalDeactivate()
		{
		}

		// Token: 0x06002774 RID: 10100 RVA: 0x002AB028 File Offset: 0x002AA428
		internal void OnError(SqlException exception, bool breakConnection)
		{
			if (breakConnection)
			{
				base.DoomThisConnection();
			}
			if (this.Connection != null)
			{
				this.Connection.OnError(exception, breakConnection);
				return;
			}
			if (exception.Class >= 11)
			{
				throw exception;
			}
		}

		// Token: 0x06002775 RID: 10101
		protected abstract void PropagateTransactionCookie(byte[] transactionCookie);

		// Token: 0x06002776 RID: 10102
		internal abstract void RemovePreparedCommand(SqlCommand cmd);

		// Token: 0x06002777 RID: 10103
		internal abstract void ValidateConnectionForExecute(SqlCommand command);

		// Token: 0x06002778 RID: 10104 RVA: 0x002AB068 File Offset: 0x002AA468
		internal void ValidateTransaction()
		{
			if (this.RequireExplicitTransactionUnbind && null != this.InternalEnlistedTransaction)
			{
				Transaction transaction = Transaction.Current;
				if (this.InternalEnlistedTransaction.TransactionInformation.Status != TransactionStatus.Active || null == transaction || !this.InternalEnlistedTransaction.Equals(transaction))
				{
					throw ADP.TransactionConnectionMismatch();
				}
			}
		}

		// Token: 0x040018F5 RID: 6389
		private readonly SqlConnectionString _connectionOptions;

		// Token: 0x040018F6 RID: 6390
		private string _currentDatabase;

		// Token: 0x040018F7 RID: 6391
		private string _currentDataSource;

		// Token: 0x040018F8 RID: 6392
		private bool _isEnlistedInTransaction;

		// Token: 0x040018F9 RID: 6393
		private byte[] _promotedDTCToken;

		// Token: 0x040018FA RID: 6394
		private SqlDelegatedTransaction _delegatedTransaction;

		// Token: 0x040018FB RID: 6395
		private byte[] _whereAbouts;

		// Token: 0x040018FC RID: 6396
		private Transaction _contextTransaction;

		// Token: 0x020002F8 RID: 760
		internal enum TransactionRequest
		{
			// Token: 0x040018FE RID: 6398
			Begin,
			// Token: 0x040018FF RID: 6399
			Promote,
			// Token: 0x04001900 RID: 6400
			Commit,
			// Token: 0x04001901 RID: 6401
			Rollback,
			// Token: 0x04001902 RID: 6402
			IfRollback,
			// Token: 0x04001903 RID: 6403
			Save
		}
	}
}
