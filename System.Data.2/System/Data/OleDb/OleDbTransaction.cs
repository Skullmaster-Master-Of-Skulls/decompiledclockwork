using System;
using System.Data.Common;
using System.Data.ProviderBase;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Data.OleDb
{
	/// <summary>Represents an SQL transaction to be made at a data source. This class cannot be inherited.</summary>
	// Token: 0x02000273 RID: 627
	public sealed class OleDbTransaction : DbTransaction
	{
		// Token: 0x06002673 RID: 9843 RVA: 0x00104924 File Offset: 0x00103D24
		internal OleDbTransaction(OleDbConnection connection, OleDbTransaction transaction, IsolationLevel isolevel)
		{
			this._parentConnection = connection;
			this._parentTransaction = transaction;
			if (isolevel <= IsolationLevel.ReadUncommitted)
			{
				if (isolevel == IsolationLevel.Unspecified)
				{
					isolevel = IsolationLevel.ReadCommitted;
					goto IL_007B;
				}
				if (isolevel == IsolationLevel.Chaos || isolevel == IsolationLevel.ReadUncommitted)
				{
					goto IL_007B;
				}
			}
			else if (isolevel <= IsolationLevel.RepeatableRead)
			{
				if (isolevel == IsolationLevel.ReadCommitted || isolevel == IsolationLevel.RepeatableRead)
				{
					goto IL_007B;
				}
			}
			else if (isolevel == IsolationLevel.Serializable || isolevel == IsolationLevel.Snapshot)
			{
				goto IL_007B;
			}
			throw ADP.InvalidIsolationLevel(isolevel);
			IL_007B:
			this._isolationLevel = isolevel;
		}

		/// <summary>Gets the <see cref="T:System.Data.OleDb.OleDbConnection" /> object associated with the transaction, or <see langword="null" /> if the transaction is no longer valid.</summary>
		/// <returns>The <see cref="T:System.Data.OleDb.OleDbConnection" /> object associated with the transaction.</returns>
		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06002674 RID: 9844 RVA: 0x001049B4 File Offset: 0x00103DB4
		public new OleDbConnection Connection
		{
			get
			{
				return this._parentConnection;
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06002675 RID: 9845 RVA: 0x001049C8 File Offset: 0x00103DC8
		protected override DbConnection DbConnection
		{
			get
			{
				return this.Connection;
			}
		}

		/// <summary>Specifies the <see cref="T:System.Data.IsolationLevel" /> for this transaction.</summary>
		/// <returns>The <see cref="T:System.Data.IsolationLevel" /> for this transaction. The default is <see langword="ReadCommitted" />.</returns>
		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06002676 RID: 9846 RVA: 0x001049DC File Offset: 0x00103DDC
		public override IsolationLevel IsolationLevel
		{
			get
			{
				if (this._transaction == null)
				{
					throw ADP.TransactionZombied(this);
				}
				return this._isolationLevel;
			}
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06002677 RID: 9847 RVA: 0x00104A00 File Offset: 0x00103E00
		internal int ObjectID
		{
			get
			{
				return this._objectID;
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06002678 RID: 9848 RVA: 0x00104A14 File Offset: 0x00103E14
		internal OleDbTransaction Parent
		{
			get
			{
				return this._parentTransaction;
			}
		}

		/// <summary>Initiates a nested database transaction and specifies the isolation level to use for the new transaction.</summary>
		/// <param name="isolevel">The isolation level to use for the transaction.</param>
		/// <returns>A nested database transaction.</returns>
		/// <exception cref="T:System.InvalidOperationException">Nested transactions are not supported.</exception>
		// Token: 0x06002679 RID: 9849 RVA: 0x00104A28 File Offset: 0x00103E28
		public OleDbTransaction Begin(IsolationLevel isolevel)
		{
			OleDbConnection.ExecutePermission.Demand();
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<oledb.OleDbTransaction.Begin|API> %d#, isolevel=%d{IsolationLevel}", this.ObjectID, (int)isolevel);
			OleDbTransaction oleDbTransaction2;
			try
			{
				if (this._transaction == null)
				{
					throw ADP.TransactionZombied(this);
				}
				if (this._nestedTransaction != null && this._nestedTransaction.IsAlive)
				{
					throw ADP.ParallelTransactionsNotSupported(this.Connection);
				}
				OleDbTransaction oleDbTransaction = new OleDbTransaction(this._parentConnection, this, isolevel);
				this._nestedTransaction = new WeakReference(oleDbTransaction, false);
				UnsafeNativeMethods.ITransactionLocal transactionLocal = null;
				try
				{
					transactionLocal = (UnsafeNativeMethods.ITransactionLocal)this._transaction.ComWrapper();
					oleDbTransaction.BeginInternal(transactionLocal);
				}
				finally
				{
					if (transactionLocal != null)
					{
						Marshal.ReleaseComObject(transactionLocal);
					}
				}
				oleDbTransaction2 = oleDbTransaction;
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
			return oleDbTransaction2;
		}

		/// <summary>Initiates a nested database transaction.</summary>
		/// <returns>A nested database transaction.</returns>
		/// <exception cref="T:System.InvalidOperationException">Nested transactions are not supported.</exception>
		// Token: 0x0600267A RID: 9850 RVA: 0x00104B08 File Offset: 0x00103F08
		public OleDbTransaction Begin()
		{
			return this.Begin(IsolationLevel.ReadCommitted);
		}

		// Token: 0x0600267B RID: 9851 RVA: 0x00104B20 File Offset: 0x00103F20
		internal void BeginInternal(UnsafeNativeMethods.ITransactionLocal transaction)
		{
			OleDbHResult oleDbHResult;
			this._transaction = new OleDbTransaction.WrappedTransaction(transaction, (int)this._isolationLevel, out oleDbHResult);
			if (oleDbHResult < OleDbHResult.S_OK)
			{
				this._transaction.Dispose();
				this._transaction = null;
				this.ProcessResults(oleDbHResult);
			}
		}

		/// <summary>Commits the database transaction.</summary>
		/// <exception cref="T:System.Exception">An error occurred while trying to commit the transaction.</exception>
		/// <exception cref="T:System.InvalidOperationException">The transaction has already been committed or rolled back.  
		///  -or-  
		///  The connection is broken.</exception>
		// Token: 0x0600267C RID: 9852 RVA: 0x00104B60 File Offset: 0x00103F60
		public override void Commit()
		{
			OleDbConnection.ExecutePermission.Demand();
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<oledb.OleDbTransaction.Commit|API> %d#", this.ObjectID);
			try
			{
				if (this._transaction == null)
				{
					throw ADP.TransactionZombied(this);
				}
				this.CommitInternal();
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x00104BC4 File Offset: 0x00103FC4
		private void CommitInternal()
		{
			if (this._transaction == null)
			{
				return;
			}
			if (this._nestedTransaction != null)
			{
				OleDbTransaction oleDbTransaction = (OleDbTransaction)this._nestedTransaction.Target;
				if (oleDbTransaction != null && this._nestedTransaction.IsAlive)
				{
					oleDbTransaction.CommitInternal();
				}
				this._nestedTransaction = null;
			}
			OleDbHResult oleDbHResult = this._transaction.Commit();
			if (!this._transaction.MustComplete)
			{
				this._transaction.Dispose();
				this._transaction = null;
				this.DisposeManaged();
			}
			if (oleDbHResult < OleDbHResult.S_OK)
			{
				this.ProcessResults(oleDbHResult);
			}
		}

		// Token: 0x0600267E RID: 9854 RVA: 0x00104C4C File Offset: 0x0010404C
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.DisposeManaged();
				this.RollbackInternal(false);
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x00104C74 File Offset: 0x00104074
		private void DisposeManaged()
		{
			if (this._parentTransaction != null)
			{
				this._parentTransaction._nestedTransaction = null;
			}
			else if (this._parentConnection != null)
			{
				this._parentConnection.LocalTransaction = null;
			}
			this._parentConnection = null;
		}

		// Token: 0x06002680 RID: 9856 RVA: 0x00104CB4 File Offset: 0x001040B4
		private void ProcessResults(OleDbHResult hr)
		{
			Exception ex = OleDbConnection.ProcessResults(hr, this._parentConnection, this);
			if (ex != null)
			{
				throw ex;
			}
		}

		/// <summary>Rolls back a transaction from a pending state.</summary>
		/// <exception cref="T:System.Exception">An error occurred while trying to commit the transaction.</exception>
		/// <exception cref="T:System.InvalidOperationException">The transaction has already been committed or rolled back.  
		///  -or-  
		///  The connection is broken.</exception>
		// Token: 0x06002681 RID: 9857 RVA: 0x00104CD4 File Offset: 0x001040D4
		public override void Rollback()
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<oledb.OleDbTransaction.Rollback|API> %d#", this.ObjectID);
			try
			{
				if (this._transaction == null)
				{
					throw ADP.TransactionZombied(this);
				}
				this.DisposeManaged();
				this.RollbackInternal(true);
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06002682 RID: 9858 RVA: 0x00104D38 File Offset: 0x00104138
		internal OleDbHResult RollbackInternal(bool exceptionHandling)
		{
			OleDbHResult oleDbHResult = OleDbHResult.S_OK;
			if (this._transaction != null)
			{
				if (this._nestedTransaction != null)
				{
					OleDbTransaction oleDbTransaction = (OleDbTransaction)this._nestedTransaction.Target;
					if (oleDbTransaction != null && this._nestedTransaction.IsAlive)
					{
						oleDbHResult = oleDbTransaction.RollbackInternal(exceptionHandling);
						if (exceptionHandling && oleDbHResult < OleDbHResult.S_OK)
						{
							SafeNativeMethods.Wrapper.ClearErrorInfo();
							return oleDbHResult;
						}
					}
					this._nestedTransaction = null;
				}
				oleDbHResult = this._transaction.Abort();
				this._transaction.Dispose();
				this._transaction = null;
				if (oleDbHResult < OleDbHResult.S_OK)
				{
					if (exceptionHandling)
					{
						this.ProcessResults(oleDbHResult);
					}
					else
					{
						SafeNativeMethods.Wrapper.ClearErrorInfo();
					}
				}
			}
			return oleDbHResult;
		}

		// Token: 0x06002683 RID: 9859 RVA: 0x00104DCC File Offset: 0x001041CC
		internal static OleDbTransaction TransactionLast(OleDbTransaction head)
		{
			if (head._nestedTransaction != null)
			{
				OleDbTransaction oleDbTransaction = (OleDbTransaction)head._nestedTransaction.Target;
				if (oleDbTransaction != null && head._nestedTransaction.IsAlive)
				{
					return OleDbTransaction.TransactionLast(oleDbTransaction);
				}
			}
			return head;
		}

		// Token: 0x06002684 RID: 9860 RVA: 0x00104E0C File Offset: 0x0010420C
		internal static OleDbTransaction TransactionUpdate(OleDbTransaction transaction)
		{
			if (transaction != null && transaction._transaction == null)
			{
				return null;
			}
			return transaction;
		}

		// Token: 0x04001809 RID: 6153
		private readonly OleDbTransaction _parentTransaction;

		// Token: 0x0400180A RID: 6154
		private readonly IsolationLevel _isolationLevel;

		// Token: 0x0400180B RID: 6155
		private WeakReference _nestedTransaction;

		// Token: 0x0400180C RID: 6156
		private OleDbTransaction.WrappedTransaction _transaction;

		// Token: 0x0400180D RID: 6157
		internal OleDbConnection _parentConnection;

		// Token: 0x0400180E RID: 6158
		private static int _objectTypeCount;

		// Token: 0x0400180F RID: 6159
		internal readonly int _objectID = Interlocked.Increment(ref OleDbTransaction._objectTypeCount);

		// Token: 0x02000406 RID: 1030
		private sealed class WrappedTransaction : WrappedIUnknown
		{
			// Token: 0x060035DE RID: 13790 RVA: 0x001477D8 File Offset: 0x00146BD8
			internal WrappedTransaction(UnsafeNativeMethods.ITransactionLocal transaction, int isolevel, out OleDbHResult hr)
				: base(transaction)
			{
				int num = 0;
				Bid.Trace("<oledb.ITransactionLocal.StartTransaction|API|OLEDB>\n");
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
				}
				finally
				{
					hr = transaction.StartTransaction(isolevel, 0, IntPtr.Zero, out num);
					if (OleDbHResult.S_OK <= hr)
					{
						this._mustComplete = true;
					}
				}
				Bid.Trace("<oledb.ITransactionLocal.StartTransaction|API|OLEDB|RET> %08X{HRESULT}\n", hr);
			}

			// Token: 0x17000864 RID: 2148
			// (get) Token: 0x060035DF RID: 13791 RVA: 0x00147848 File Offset: 0x00146C48
			internal bool MustComplete
			{
				get
				{
					return this._mustComplete;
				}
			}

			// Token: 0x060035E0 RID: 13792 RVA: 0x0014785C File Offset: 0x00146C5C
			internal OleDbHResult Abort()
			{
				bool flag = false;
				RuntimeHelpers.PrepareConstrainedRegions();
				OleDbHResult oleDbHResult;
				try
				{
					base.DangerousAddRef(ref flag);
					Bid.Trace("<oledb.ITransactionLocal.Abort|API|OLEDB> handle=%p\n", this.handle);
					RuntimeHelpers.PrepareConstrainedRegions();
					try
					{
					}
					finally
					{
						oleDbHResult = NativeOledbWrapper.ITransactionAbort(base.DangerousGetHandle());
						this._mustComplete = false;
					}
					Bid.Trace("<oledb.ITransactionLocal.Abort|API|OLEDB|RET> %08X{HRESULT}\n", oleDbHResult);
				}
				finally
				{
					if (flag)
					{
						base.DangerousRelease();
					}
				}
				return oleDbHResult;
			}

			// Token: 0x060035E1 RID: 13793 RVA: 0x001478F0 File Offset: 0x00146CF0
			internal OleDbHResult Commit()
			{
				bool flag = false;
				RuntimeHelpers.PrepareConstrainedRegions();
				OleDbHResult oleDbHResult;
				try
				{
					base.DangerousAddRef(ref flag);
					Bid.Trace("<oledb.ITransactionLocal.Commit|API|OLEDB> handle=%p\n", this.handle);
					RuntimeHelpers.PrepareConstrainedRegions();
					try
					{
					}
					finally
					{
						oleDbHResult = NativeOledbWrapper.ITransactionCommit(base.DangerousGetHandle());
						if (OleDbHResult.S_OK <= oleDbHResult || OleDbHResult.XACT_E_NOTRANSACTION == oleDbHResult)
						{
							this._mustComplete = false;
						}
					}
					Bid.Trace("<oledb.ITransactionLocal.Commit|API|OLEDB|RET> %08X{HRESULT}\n", oleDbHResult);
				}
				finally
				{
					if (flag)
					{
						base.DangerousRelease();
					}
				}
				return oleDbHResult;
			}

			// Token: 0x060035E2 RID: 13794 RVA: 0x00147990 File Offset: 0x00146D90
			protected override bool ReleaseHandle()
			{
				if (this._mustComplete && IntPtr.Zero != this.handle)
				{
					Bid.Trace("<oledb.ITransactionLocal.Abort|API|OLEDB|INFO> handle=%p\n", this.handle);
					OleDbHResult oleDbHResult = NativeOledbWrapper.ITransactionAbort(this.handle);
					this._mustComplete = false;
					Bid.Trace("<oledb.ITransactionLocal.Abort|API|OLEDB|INFO|RET> %08X{HRESULT}\n", oleDbHResult);
				}
				return base.ReleaseHandle();
			}

			// Token: 0x040021C3 RID: 8643
			private bool _mustComplete;
		}
	}
}
