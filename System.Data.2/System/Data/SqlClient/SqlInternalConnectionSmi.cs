using System;
using System.Data.Common;
using System.Threading;
using System.Transactions;
using Microsoft.SqlServer.Server;

namespace System.Data.SqlClient
{
	// Token: 0x020001D3 RID: 467
	internal sealed class SqlInternalConnectionSmi : SqlInternalConnection
	{
		// Token: 0x06001D76 RID: 7542 RVA: 0x000CF7F0 File Offset: 0x000CEBF0
		internal SqlInternalConnectionSmi(SqlConnectionString connectionOptions, SmiContext smiContext)
			: base(connectionOptions)
		{
			this._smiContext = smiContext;
			this._smiContext.OutOfScope += this.OnOutOfScope;
			this._smiConnection = this._smiContext.ContextConnection;
			this._smiEventSink = new SqlInternalConnectionSmi.EventSink(this);
			if (Bid.AdvancedOn)
			{
				Bid.Trace("<sc.SqlInternalConnectionSmi.ctor|ADV> %d#, constructed new SMI internal connection\n", base.ObjectID);
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06001D77 RID: 7543 RVA: 0x000CF858 File Offset: 0x000CEC58
		internal SmiContext InternalContext
		{
			get
			{
				return this._smiContext;
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06001D78 RID: 7544 RVA: 0x000CF86C File Offset: 0x000CEC6C
		internal SmiConnection SmiConnection
		{
			get
			{
				return this._smiConnection;
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06001D79 RID: 7545 RVA: 0x000CF880 File Offset: 0x000CEC80
		internal SmiEventSink CurrentEventSink
		{
			get
			{
				return this._smiEventSink;
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06001D7A RID: 7546 RVA: 0x000CF894 File Offset: 0x000CEC94
		internal override SqlInternalTransaction CurrentTransaction
		{
			get
			{
				return this._currentTransaction;
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06001D7B RID: 7547 RVA: 0x000CF8A8 File Offset: 0x000CECA8
		internal override bool IsLockedForBulkCopy
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06001D7C RID: 7548 RVA: 0x000CF8B8 File Offset: 0x000CECB8
		internal override bool IsShiloh
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06001D7D RID: 7549 RVA: 0x000CF8C8 File Offset: 0x000CECC8
		internal override bool IsYukonOrNewer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06001D7E RID: 7550 RVA: 0x000CF8D8 File Offset: 0x000CECD8
		internal override bool IsKatmaiOrNewer
		{
			get
			{
				return SmiContextFactory.Instance.NegotiatedSmiVersion >= 210UL;
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06001D7F RID: 7551 RVA: 0x000CF8FC File Offset: 0x000CECFC
		internal override SqlInternalTransaction PendingTransaction
		{
			get
			{
				return this.CurrentTransaction;
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06001D80 RID: 7552 RVA: 0x000CF910 File Offset: 0x000CED10
		public override string ServerVersion
		{
			get
			{
				return SmiContextFactory.Instance.ServerVersion;
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06001D81 RID: 7553 RVA: 0x000CF928 File Offset: 0x000CED28
		protected override bool UnbindOnTransactionCompletion
		{
			get
			{
				return base.ConnectionOptions.TransactionBinding == SqlConnectionString.TransactionBindingEnum.ImplicitUnbind;
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06001D82 RID: 7554 RVA: 0x000CF944 File Offset: 0x000CED44
		// (set) Token: 0x06001D83 RID: 7555 RVA: 0x000CF958 File Offset: 0x000CED58
		private Transaction ContextTransaction { get; set; }

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06001D84 RID: 7556 RVA: 0x000CF96C File Offset: 0x000CED6C
		private Transaction InternalEnlistedTransaction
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

		// Token: 0x06001D85 RID: 7557 RVA: 0x000CF994 File Offset: 0x000CED94
		protected override void Activate(Transaction transaction)
		{
		}

		// Token: 0x06001D86 RID: 7558 RVA: 0x000CF9A4 File Offset: 0x000CEDA4
		internal void Activate()
		{
			int num = Interlocked.Exchange(ref this._isInUse, 1);
			if (num != 0)
			{
				throw SQL.ContextConnectionIsInUse();
			}
			base.CurrentDatabase = this._smiConnection.GetCurrentDatabase(this._smiEventSink);
			this._smiEventSink.ProcessMessagesAndThrow();
		}

		// Token: 0x06001D87 RID: 7559 RVA: 0x000CF9EC File Offset: 0x000CEDEC
		internal void AutomaticEnlistment()
		{
			Transaction currentTransaction = ADP.GetCurrentTransaction();
			Transaction contextTransaction = this._smiContext.ContextTransaction;
			long contextTransactionId = this._smiContext.ContextTransactionId;
			if (Bid.AdvancedOn)
			{
				Bid.Trace("<sc.SqlInternalConnectionSmi.AutomaticEnlistment|ADV> %d#, contextTransactionId=0x%I64x, contextTransaction=%d#, currentSystemTransaction=%d#.\n", base.ObjectID, contextTransactionId, (null != contextTransaction) ? contextTransaction.GetHashCode() : 0, (null != currentTransaction) ? currentTransaction.GetHashCode() : 0);
			}
			if (contextTransactionId == 0L)
			{
				if (null == currentTransaction)
				{
					this._currentTransaction = null;
					if (Bid.AdvancedOn)
					{
						Bid.Trace("<sc.SqlInternalConnectionSmi.AutomaticEnlistment|ADV> %d#, no transaction.\n", base.ObjectID);
						return;
					}
				}
				else
				{
					if (Bid.AdvancedOn)
					{
						Bid.Trace("<sc.SqlInternalConnectionSmi.AutomaticEnlistment|ADV> %d#, using current System.Transaction.\n", base.ObjectID);
					}
					base.Enlist(currentTransaction);
				}
				return;
			}
			if (null != currentTransaction && contextTransaction != currentTransaction)
			{
				throw SQL.NestedTransactionScopesNotSupported();
			}
			if (Bid.AdvancedOn)
			{
				Bid.Trace("<sc.SqlInternalConnectionSmi.AutomaticEnlistment|ADV> %d#, using context transaction with transactionId=0x%I64x\n", base.ObjectID, contextTransactionId);
			}
			this._currentTransaction = new SqlInternalTransaction(this, TransactionType.Context, null, contextTransactionId);
			this.ContextTransaction = contextTransaction;
		}

		// Token: 0x06001D88 RID: 7560 RVA: 0x000CFAE4 File Offset: 0x000CEEE4
		protected override void ChangeDatabaseInternal(string database)
		{
			this._smiConnection.SetCurrentDatabase(database, this._smiEventSink);
			this._smiEventSink.ProcessMessagesAndThrow();
		}

		// Token: 0x06001D89 RID: 7561 RVA: 0x000CFB10 File Offset: 0x000CEF10
		protected override void InternalDeactivate()
		{
			if (Bid.AdvancedOn)
			{
				Bid.Trace("<sc.SqlInternalConnectionSmi.Deactivate|ADV> %d#, Deactivating.\n", base.ObjectID);
			}
			if (!this.IsNonPoolableTransactionRoot)
			{
				base.Enlist(null);
			}
			if (this._currentTransaction != null)
			{
				if (this._currentTransaction.IsContext)
				{
					this._currentTransaction = null;
				}
				else if (this._currentTransaction.IsLocal)
				{
					this._currentTransaction.CloseFromConnection();
				}
			}
			this.ContextTransaction = null;
			this._isInUse = 0;
		}

		// Token: 0x06001D8A RID: 7562 RVA: 0x000CFB88 File Offset: 0x000CEF88
		internal override void DelegatedTransactionEnded()
		{
			base.DelegatedTransactionEnded();
			if (Bid.AdvancedOn)
			{
				Bid.Trace("<sc.SqlInternalConnectionSmi.DelegatedTransactionEnded|ADV> %d#, cleaning up after Delegated Transaction Completion\n", base.ObjectID);
			}
			this._currentTransaction = null;
		}

		// Token: 0x06001D8B RID: 7563 RVA: 0x000CFBBC File Offset: 0x000CEFBC
		internal override void DisconnectTransaction(SqlInternalTransaction internalTransaction)
		{
			if (Bid.AdvancedOn)
			{
				Bid.Trace("<sc.SqlInternalConnectionSmi.DisconnectTransaction|ADV> %d#, Disconnecting Transaction %d#.\n", base.ObjectID, internalTransaction.ObjectID);
			}
			if (this._currentTransaction != null && this._currentTransaction == internalTransaction)
			{
				this._currentTransaction = null;
			}
		}

		// Token: 0x06001D8C RID: 7564 RVA: 0x000CFC00 File Offset: 0x000CF000
		public override void Dispose()
		{
			this._smiContext.OutOfScope -= this.OnOutOfScope;
			base.Dispose();
		}

		// Token: 0x06001D8D RID: 7565 RVA: 0x000CFC2C File Offset: 0x000CF02C
		internal override void ExecuteTransaction(SqlInternalConnection.TransactionRequest transactionRequest, string transactionName, IsolationLevel iso, SqlInternalTransaction internalTransaction, bool isDelegateControlRequest)
		{
			if (Bid.AdvancedOn)
			{
				Bid.Trace("<sc.SqlInternalConnectionSmi.ExecuteTransaction|ADV> %d#, transactionRequest=%ls, transactionName='%ls', isolationLevel=%ls, internalTransaction=#%d transactionId=0x%I64x.\n", base.ObjectID, transactionRequest.ToString(), (transactionName != null) ? transactionName : "null", iso.ToString(), (internalTransaction != null) ? internalTransaction.ObjectID : 0, (internalTransaction != null) ? internalTransaction.TransactionId : 0L);
			}
			switch (transactionRequest)
			{
			case SqlInternalConnection.TransactionRequest.Begin:
				try
				{
					this._pendingTransaction = internalTransaction;
					this._smiConnection.BeginTransaction(transactionName, iso, this._smiEventSink);
					goto IL_0123;
				}
				finally
				{
					this._pendingTransaction = null;
				}
				break;
			case SqlInternalConnection.TransactionRequest.Promote:
				base.PromotedDTCToken = this._smiConnection.PromoteTransaction(this._currentTransaction.TransactionId, this._smiEventSink);
				goto IL_0123;
			case SqlInternalConnection.TransactionRequest.Commit:
				break;
			case SqlInternalConnection.TransactionRequest.Rollback:
			case SqlInternalConnection.TransactionRequest.IfRollback:
				this._smiConnection.RollbackTransaction(this._currentTransaction.TransactionId, transactionName, this._smiEventSink);
				goto IL_0123;
			case SqlInternalConnection.TransactionRequest.Save:
				this._smiConnection.CreateTransactionSavePoint(this._currentTransaction.TransactionId, transactionName, this._smiEventSink);
				goto IL_0123;
			default:
				goto IL_0123;
			}
			this._smiConnection.CommitTransaction(this._currentTransaction.TransactionId, this._smiEventSink);
			IL_0123:
			this._smiEventSink.ProcessMessagesAndThrow();
		}

		// Token: 0x06001D8E RID: 7566 RVA: 0x000CFD84 File Offset: 0x000CF184
		protected override byte[] GetDTCAddress()
		{
			byte[] dtcaddress = this._smiConnection.GetDTCAddress(this._smiEventSink);
			this._smiEventSink.ProcessMessagesAndThrow();
			if (Bid.AdvancedOn)
			{
				if (dtcaddress != null)
				{
					Bid.TraceBin("<sc.SqlInternalConnectionSmi.GetDTCAddress|ADV> whereAbouts", dtcaddress, (ushort)dtcaddress.Length);
				}
				else
				{
					Bid.Trace("<sc.SqlInternalConnectionSmi.GetDTCAddress|ADV> whereAbouts=null\n");
				}
			}
			return dtcaddress;
		}

		// Token: 0x06001D8F RID: 7567 RVA: 0x000CFDD4 File Offset: 0x000CF1D4
		internal void GetCurrentTransactionPair(out long transactionId, out Transaction transaction)
		{
			lock (this)
			{
				transactionId = ((this.CurrentTransaction != null) ? this.CurrentTransaction.TransactionId : 0L);
				transaction = null;
				if (transactionId != 0L)
				{
					transaction = this.InternalEnlistedTransaction;
				}
			}
		}

		// Token: 0x06001D90 RID: 7568 RVA: 0x000CFE40 File Offset: 0x000CF240
		private void OnOutOfScope(object s, EventArgs e)
		{
			if (Bid.AdvancedOn)
			{
				Bid.Trace("<sc.SqlInternalConnectionSmi.OutOfScope|ADV> %d# context is out of scope\n", base.ObjectID);
			}
			base.DelegatedTransaction = null;
			DbConnection dbConnection = (DbConnection)base.Owner;
			try
			{
				if (dbConnection != null && 1 == this._isInUse)
				{
					dbConnection.Close();
				}
			}
			finally
			{
				this.ContextTransaction = null;
				this._isInUse = 0;
			}
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x000CFEB8 File Offset: 0x000CF2B8
		protected override void PropagateTransactionCookie(byte[] transactionCookie)
		{
			if (Bid.AdvancedOn)
			{
				if (transactionCookie != null)
				{
					Bid.TraceBin("<sc.SqlInternalConnectionSmi.PropagateTransactionCookie|ADV> transactionCookie", transactionCookie, (ushort)transactionCookie.Length);
				}
				else
				{
					Bid.Trace("<sc.SqlInternalConnectionSmi.PropagateTransactionCookie|ADV> null\n");
				}
			}
			this._smiConnection.EnlistTransaction(transactionCookie, this._smiEventSink);
			this._smiEventSink.ProcessMessagesAndThrow();
		}

		// Token: 0x06001D92 RID: 7570 RVA: 0x000CFF08 File Offset: 0x000CF308
		private void TransactionEndedByServer(long transactionId, TransactionState transactionState)
		{
			SqlDelegatedTransaction delegatedTransaction = base.DelegatedTransaction;
			if (delegatedTransaction != null)
			{
				delegatedTransaction.Transaction.Rollback();
				base.DelegatedTransaction = null;
			}
			this.TransactionEnded(transactionId, transactionState);
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x000CFF3C File Offset: 0x000CF33C
		private void TransactionEnded(long transactionId, TransactionState transactionState)
		{
			if (this._currentTransaction != null)
			{
				this._currentTransaction.Completed(transactionState);
				this._currentTransaction = null;
			}
		}

		// Token: 0x06001D94 RID: 7572 RVA: 0x000CFF64 File Offset: 0x000CF364
		private void TransactionStarted(long transactionId, bool isDistributed)
		{
			this._currentTransaction = this._pendingTransaction;
			this._pendingTransaction = null;
			if (this._currentTransaction != null)
			{
				this._currentTransaction.TransactionId = transactionId;
			}
			else
			{
				TransactionType transactionType = (isDistributed ? TransactionType.Distributed : TransactionType.LocalFromTSQL);
				this._currentTransaction = new SqlInternalTransaction(this, transactionType, null, transactionId);
			}
			this._currentTransaction.Activate();
		}

		// Token: 0x06001D95 RID: 7573 RVA: 0x000CFFBC File Offset: 0x000CF3BC
		internal override void ValidateConnectionForExecute(SqlCommand command)
		{
			SqlDataReader sqlDataReader = base.FindLiveReader(null);
			if (sqlDataReader != null)
			{
				throw ADP.OpenReaderExists();
			}
		}

		// Token: 0x040010C7 RID: 4295
		private SmiContext _smiContext;

		// Token: 0x040010C8 RID: 4296
		private SmiConnection _smiConnection;

		// Token: 0x040010C9 RID: 4297
		private SmiEventSink_Default _smiEventSink;

		// Token: 0x040010CA RID: 4298
		private int _isInUse;

		// Token: 0x040010CB RID: 4299
		private SqlInternalTransaction _pendingTransaction;

		// Token: 0x040010CC RID: 4300
		private SqlInternalTransaction _currentTransaction;

		// Token: 0x020003C3 RID: 963
		private sealed class EventSink : SmiEventSink_Default
		{
			// Token: 0x17000858 RID: 2136
			// (get) Token: 0x06003520 RID: 13600 RVA: 0x00143E98 File Offset: 0x00143298
			internal override string ServerVersion
			{
				get
				{
					return SmiContextFactory.Instance.ServerVersion;
				}
			}

			// Token: 0x06003521 RID: 13601 RVA: 0x00143EB0 File Offset: 0x001432B0
			protected override void DispatchMessages(bool ignoreNonFatalMessages)
			{
				SqlException ex = base.ProcessMessages(false, ignoreNonFatalMessages);
				if (ex != null)
				{
					SqlConnection connection = this._connection.Connection;
					if (connection != null && connection.FireInfoMessageEventOnUserErrors)
					{
						connection.OnInfoMessage(new SqlInfoMessageEventArgs(ex));
						return;
					}
					this._connection.OnError(ex, false, null);
				}
			}

			// Token: 0x06003522 RID: 13602 RVA: 0x00143EFC File Offset: 0x001432FC
			internal EventSink(SqlInternalConnectionSmi connection)
			{
				this._connection = connection;
			}

			// Token: 0x06003523 RID: 13603 RVA: 0x00143F18 File Offset: 0x00143318
			internal override void DefaultDatabaseChanged(string databaseName)
			{
				if (Bid.AdvancedOn)
				{
					Bid.Trace("<sc.SqlInternalConnectionSmi.EventSink.DefaultDatabaseChanged|ADV> %d#, databaseName='%ls'.\n", this._connection.ObjectID, databaseName);
				}
				this._connection.CurrentDatabase = databaseName;
			}

			// Token: 0x06003524 RID: 13604 RVA: 0x00143F50 File Offset: 0x00143350
			internal override void TransactionCommitted(long transactionId)
			{
				if (Bid.AdvancedOn)
				{
					Bid.Trace("<sc.SqlInternalConnectionSmi.EventSink.TransactionCommitted|ADV> %d#, transactionId=0x%I64x.\n", this._connection.ObjectID, transactionId);
				}
				this._connection.TransactionEnded(transactionId, TransactionState.Committed);
			}

			// Token: 0x06003525 RID: 13605 RVA: 0x00143F88 File Offset: 0x00143388
			internal override void TransactionDefected(long transactionId)
			{
				if (Bid.AdvancedOn)
				{
					Bid.Trace("<sc.SqlInternalConnectionSmi.EventSink.TransactionDefected|ADV> %d#, transactionId=0x%I64x.\n", this._connection.ObjectID, transactionId);
				}
				this._connection.TransactionEnded(transactionId, TransactionState.Unknown);
			}

			// Token: 0x06003526 RID: 13606 RVA: 0x00143FC0 File Offset: 0x001433C0
			internal override void TransactionEnlisted(long transactionId)
			{
				if (Bid.AdvancedOn)
				{
					Bid.Trace("<sc.SqlInternalConnectionSmi.EventSink.TransactionEnlisted|ADV> %d#, transactionId=0x%I64x.\n", this._connection.ObjectID, transactionId);
				}
				this._connection.TransactionStarted(transactionId, true);
			}

			// Token: 0x06003527 RID: 13607 RVA: 0x00143FF8 File Offset: 0x001433F8
			internal override void TransactionEnded(long transactionId)
			{
				if (Bid.AdvancedOn)
				{
					Bid.Trace("<sc.SqlInternalConnectionSmi.EventSink.TransactionEnded|ADV> %d#, transactionId=0x%I64x.\n", this._connection.ObjectID, transactionId);
				}
				this._connection.TransactionEndedByServer(transactionId, TransactionState.Unknown);
			}

			// Token: 0x06003528 RID: 13608 RVA: 0x00144030 File Offset: 0x00143430
			internal override void TransactionRolledBack(long transactionId)
			{
				if (Bid.AdvancedOn)
				{
					Bid.Trace("<sc.SqlInternalConnectionSmi.EventSink.TransactionRolledBack|ADV> %d#, transactionId=0x%I64x.\n", this._connection.ObjectID, transactionId);
				}
				this._connection.TransactionEndedByServer(transactionId, TransactionState.Aborted);
			}

			// Token: 0x06003529 RID: 13609 RVA: 0x00144068 File Offset: 0x00143468
			internal override void TransactionStarted(long transactionId)
			{
				if (Bid.AdvancedOn)
				{
					Bid.Trace("<sc.SqlInternalConnectionSmi.EventSink.TransactionStarted|ADV> %d#, transactionId=0x%I64x.\n", this._connection.ObjectID, transactionId);
				}
				this._connection.TransactionStarted(transactionId, false);
			}

			// Token: 0x040020D3 RID: 8403
			private SqlInternalConnectionSmi _connection;
		}
	}
}
