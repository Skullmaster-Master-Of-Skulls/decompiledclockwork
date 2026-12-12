using System;
using System.Data.Common;
using System.Runtime.CompilerServices;
using System.Threading;

namespace System.Data.SqlClient
{
	// Token: 0x02000311 RID: 785
	public sealed class SqlTransaction : DbTransaction
	{
		// Token: 0x060028F4 RID: 10484 RVA: 0x002B2FD8 File Offset: 0x002B23D8
		internal SqlTransaction(SqlInternalConnection internalConnection, SqlConnection con, IsolationLevel iso, SqlInternalTransaction internalTransaction)
		{
			this._isolationLevel = iso;
			this._connection = con;
			if (internalTransaction == null)
			{
				this._internalTransaction = new SqlInternalTransaction(internalConnection, TransactionType.LocalFromAPI, this);
				return;
			}
			this._internalTransaction = internalTransaction;
			this._internalTransaction.InitParent(this);
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x060028F5 RID: 10485 RVA: 0x002B3048 File Offset: 0x002B2448
		public new SqlConnection Connection
		{
			get
			{
				if (this.IsZombied)
				{
					return null;
				}
				return this._connection;
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x060028F6 RID: 10486 RVA: 0x002B3068 File Offset: 0x002B2468
		protected override DbConnection DbConnection
		{
			get
			{
				return this.Connection;
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x060028F7 RID: 10487 RVA: 0x002B3088 File Offset: 0x002B2488
		internal SqlInternalTransaction InternalTransaction
		{
			get
			{
				return this._internalTransaction;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x060028F8 RID: 10488 RVA: 0x002B30A8 File Offset: 0x002B24A8
		public override IsolationLevel IsolationLevel
		{
			get
			{
				this.ZombieCheck();
				return this._isolationLevel;
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x060028F9 RID: 10489 RVA: 0x002B30C8 File Offset: 0x002B24C8
		private bool IsYukonPartialZombie
		{
			get
			{
				return this._internalTransaction != null && this._internalTransaction.IsCompleted;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x060028FA RID: 10490 RVA: 0x002B30F8 File Offset: 0x002B24F8
		internal bool IsZombied
		{
			get
			{
				return this._internalTransaction == null || this._internalTransaction.IsCompleted;
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x060028FB RID: 10491 RVA: 0x002B3128 File Offset: 0x002B2528
		internal int ObjectID
		{
			get
			{
				return this._objectID;
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x060028FC RID: 10492 RVA: 0x002B3148 File Offset: 0x002B2548
		internal SqlStatistics Statistics
		{
			get
			{
				if (this._connection != null && this._connection.StatisticsEnabled)
				{
					return this._connection.Statistics;
				}
				return null;
			}
		}

		// Token: 0x060028FD RID: 10493 RVA: 0x002B3178 File Offset: 0x002B2578
		public override void Commit()
		{
			SqlConnection.ExecutePermission.Demand();
			this.ZombieCheck();
			SqlStatistics sqlStatistics = null;
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlTransaction.Commit|API> %d#", this.ObjectID);
			SNIHandle snihandle = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				snihandle = SqlInternalConnection.GetBestEffortCleanupTarget(this._connection);
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				this._isFromAPI = true;
				this._internalTransaction.Commit();
			}
			catch (OutOfMemoryException ex)
			{
				this._connection.Abort(ex);
				throw;
			}
			catch (StackOverflowException ex2)
			{
				this._connection.Abort(ex2);
				throw;
			}
			catch (ThreadAbortException ex3)
			{
				this._connection.Abort(ex3);
				SqlInternalConnection.BestEffortCleanup(snihandle);
				throw;
			}
			finally
			{
				this._isFromAPI = false;
				SqlStatistics.StopTimer(sqlStatistics);
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x060028FE RID: 10494 RVA: 0x002B3298 File Offset: 0x002B2698
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				SNIHandle snihandle = null;
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
					snihandle = SqlInternalConnection.GetBestEffortCleanupTarget(this._connection);
					if (!this.IsZombied && !this.IsYukonPartialZombie)
					{
						this._internalTransaction.Dispose();
					}
				}
				catch (OutOfMemoryException ex)
				{
					this._connection.Abort(ex);
					throw;
				}
				catch (StackOverflowException ex2)
				{
					this._connection.Abort(ex2);
					throw;
				}
				catch (ThreadAbortException ex3)
				{
					this._connection.Abort(ex3);
					SqlInternalConnection.BestEffortCleanup(snihandle);
					throw;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060028FF RID: 10495 RVA: 0x002B3368 File Offset: 0x002B2768
		public override void Rollback()
		{
			if (this.IsYukonPartialZombie)
			{
				if (Bid.AdvancedOn)
				{
					Bid.Trace("<sc.SqlTransaction.Rollback|ADV> %d# partial zombie no rollback required\n", this.ObjectID);
				}
				this._internalTransaction = null;
				return;
			}
			this.ZombieCheck();
			SqlStatistics sqlStatistics = null;
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlTransaction.Rollback|API> %d#", this.ObjectID);
			SNIHandle snihandle = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				snihandle = SqlInternalConnection.GetBestEffortCleanupTarget(this._connection);
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				this._isFromAPI = true;
				this._internalTransaction.Rollback();
			}
			catch (OutOfMemoryException ex)
			{
				this._connection.Abort(ex);
				throw;
			}
			catch (StackOverflowException ex2)
			{
				this._connection.Abort(ex2);
				throw;
			}
			catch (ThreadAbortException ex3)
			{
				this._connection.Abort(ex3);
				SqlInternalConnection.BestEffortCleanup(snihandle);
				throw;
			}
			finally
			{
				this._isFromAPI = false;
				SqlStatistics.StopTimer(sqlStatistics);
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06002900 RID: 10496 RVA: 0x002B34A8 File Offset: 0x002B28A8
		public void Rollback(string transactionName)
		{
			SqlConnection.ExecutePermission.Demand();
			this.ZombieCheck();
			SqlStatistics sqlStatistics = null;
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlTransaction.Rollback|API> %d# transactionName='%ls'", this.ObjectID, transactionName);
			SNIHandle snihandle = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				snihandle = SqlInternalConnection.GetBestEffortCleanupTarget(this._connection);
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				this._isFromAPI = true;
				this._internalTransaction.Rollback(transactionName);
			}
			catch (OutOfMemoryException ex)
			{
				this._connection.Abort(ex);
				throw;
			}
			catch (StackOverflowException ex2)
			{
				this._connection.Abort(ex2);
				throw;
			}
			catch (ThreadAbortException ex3)
			{
				this._connection.Abort(ex3);
				SqlInternalConnection.BestEffortCleanup(snihandle);
				throw;
			}
			finally
			{
				this._isFromAPI = false;
				SqlStatistics.StopTimer(sqlStatistics);
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06002901 RID: 10497 RVA: 0x002B35C8 File Offset: 0x002B29C8
		public void Save(string savePointName)
		{
			SqlConnection.ExecutePermission.Demand();
			this.ZombieCheck();
			SqlStatistics sqlStatistics = null;
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlTransaction.Save|API> %d# savePointName='%ls'", this.ObjectID, savePointName);
			SNIHandle snihandle = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				snihandle = SqlInternalConnection.GetBestEffortCleanupTarget(this._connection);
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				this._internalTransaction.Save(savePointName);
			}
			catch (OutOfMemoryException ex)
			{
				this._connection.Abort(ex);
				throw;
			}
			catch (StackOverflowException ex2)
			{
				this._connection.Abort(ex2);
				throw;
			}
			catch (ThreadAbortException ex3)
			{
				this._connection.Abort(ex3);
				SqlInternalConnection.BestEffortCleanup(snihandle);
				throw;
			}
			finally
			{
				SqlStatistics.StopTimer(sqlStatistics);
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06002902 RID: 10498 RVA: 0x002B36D8 File Offset: 0x002B2AD8
		internal void Zombie()
		{
			SqlInternalConnection sqlInternalConnection = this._connection.InnerConnection as SqlInternalConnection;
			if (sqlInternalConnection != null && sqlInternalConnection.IsYukonOrNewer && !this._isFromAPI)
			{
				if (Bid.AdvancedOn)
				{
					Bid.Trace("<sc.SqlTransaction.Zombie|ADV> %d# yukon deferred zombie\n", this.ObjectID);
					return;
				}
			}
			else
			{
				this._internalTransaction = null;
			}
		}

		// Token: 0x06002903 RID: 10499 RVA: 0x002B3728 File Offset: 0x002B2B28
		private void ZombieCheck()
		{
			if (this.IsZombied)
			{
				if (this.IsYukonPartialZombie)
				{
					this._internalTransaction = null;
				}
				throw ADP.TransactionZombied(this);
			}
		}

		// Token: 0x040019AB RID: 6571
		private static int _objectTypeCount;

		// Token: 0x040019AC RID: 6572
		internal readonly int _objectID = Interlocked.Increment(ref SqlTransaction._objectTypeCount);

		// Token: 0x040019AD RID: 6573
		internal readonly IsolationLevel _isolationLevel = IsolationLevel.ReadCommitted;

		// Token: 0x040019AE RID: 6574
		private SqlInternalTransaction _internalTransaction;

		// Token: 0x040019AF RID: 6575
		private SqlConnection _connection;

		// Token: 0x040019B0 RID: 6576
		private bool _isFromAPI;
	}
}
