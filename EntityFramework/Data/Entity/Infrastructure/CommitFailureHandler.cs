using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.Entity.Core;
using System.Data.Entity.Core.EntityClient;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure.Interception;
using System.Data.Entity.Migrations.Infrastructure;
using System.Data.Entity.Migrations.Sql;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// A transaction handler that allows to gracefully recover from connection failures
	/// during transaction commit by storing transaction tracing information in the database.
	/// It needs to be registered by using <see cref="M:System.Data.Entity.DbConfiguration.SetDefaultTransactionHandler(System.Func{System.Data.Entity.Infrastructure.TransactionHandler})" />.
	/// </summary>
	/// <remarks>
	/// This transaction handler uses <see cref="P:System.Data.Entity.Infrastructure.CommitFailureHandler.TransactionContext" /> to store the transaction information
	/// the schema used can be configured by creating a class derived from <see cref="P:System.Data.Entity.Infrastructure.CommitFailureHandler.TransactionContext" />
	/// that overrides DbContext.OnModelCreating(DbModelBuilder) and passing it to the constructor of this class.
	/// </remarks>
	// Token: 0x0200019A RID: 410
	public class CommitFailureHandler : TransactionHandler
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Infrastructure.CommitFailureHandler" /> class using the default <see cref="P:System.Data.Entity.Infrastructure.CommitFailureHandler.TransactionContext" />.
		/// </summary>
		/// <remarks>
		/// One of the Initialize methods needs to be called before this instance can be used.
		/// </remarks>
		// Token: 0x06000DF0 RID: 3568 RVA: 0x0003D931 File Offset: 0x0003BB31
		public CommitFailureHandler()
			: this((DbConnection c) => new TransactionContext(c))
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Infrastructure.CommitFailureHandler" /> class.
		/// </summary>
		/// <param name="transactionContextFactory">The transaction context factory.</param>
		/// <remarks>
		/// One of the Initialize methods needs to be called before this instance can be used.
		/// </remarks>
		// Token: 0x06000DF1 RID: 3569 RVA: 0x0003D956 File Offset: 0x0003BB56
		public CommitFailureHandler(Func<DbConnection, TransactionContext> transactionContextFactory)
		{
			Check.NotNull<Func<DbConnection, TransactionContext>>(transactionContextFactory, "transactionContextFactory");
			this._transactionContextFactory = transactionContextFactory;
		}

		/// <summary>
		/// Gets the transaction context.
		/// </summary>
		/// <value>
		/// The transaction context.
		/// </value>
		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x0003D987 File Offset: 0x0003BB87
		// (set) Token: 0x06000DF3 RID: 3571 RVA: 0x0003D98F File Offset: 0x0003BB8F
		protected internal TransactionContext TransactionContext { get; private set; }

		/// <inheritdoc />
		// Token: 0x06000DF4 RID: 3572 RVA: 0x0003D998 File Offset: 0x0003BB98
		public override void Initialize(ObjectContext context)
		{
			base.Initialize(context);
			DbConnection storeConnection = ((EntityConnection)base.ObjectContext.Connection).StoreConnection;
			this.Initialize(storeConnection);
		}

		/// <inheritdoc />
		// Token: 0x06000DF5 RID: 3573 RVA: 0x0003D9C9 File Offset: 0x0003BBC9
		public override void Initialize(DbContext context, DbConnection connection)
		{
			base.Initialize(context, connection);
			this.Initialize(connection);
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x0003D9DA File Offset: 0x0003BBDA
		private void Initialize(DbConnection connection)
		{
			this.TransactionContext = this._transactionContextFactory(connection);
			if (this.TransactionContext != null)
			{
				this.TransactionContext.Configuration.LazyLoadingEnabled = false;
				this.TransactionContext.Configuration.AutoDetectChangesEnabled = false;
			}
		}

		/// <summary>
		/// Gets the number of transactions to be executed on the context before the transaction log will be cleaned.
		/// The default value is 20.
		/// </summary>
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x0003DA18 File Offset: 0x0003BC18
		protected virtual int PruningLimit
		{
			get
			{
				return 20;
			}
		}

		/// <inheritdoc />
		// Token: 0x06000DF8 RID: 3576 RVA: 0x0003DA1C File Offset: 0x0003BC1C
		[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
		protected override void Dispose(bool disposing)
		{
			if (!base.IsDisposed && disposing && this.TransactionContext != null)
			{
				if (this._rowsToDelete.Any<TransactionRow>())
				{
					try
					{
						this.PruneTransactionHistory(true, false);
					}
					catch (Exception)
					{
					}
				}
				this.TransactionContext.Dispose();
			}
			base.Dispose(disposing);
		}

		/// <inheritdoc />
		// Token: 0x06000DF9 RID: 3577 RVA: 0x0003DA78 File Offset: 0x0003BC78
		public override string BuildDatabaseInitializationScript()
		{
			if (this.TransactionContext != null)
			{
				IEnumerable<MigrationStatement> enumerable = TransactionContextInitializer<TransactionContext>.GenerateMigrationStatements(this.TransactionContext);
				StringBuilder stringBuilder = new StringBuilder();
				MigratorScriptingDecorator.BuildSqlScript(enumerable, stringBuilder);
				return stringBuilder.ToString();
			}
			return null;
		}

		/// <summary>
		/// Stores the tracking information for the new transaction to the database in the same transaction.
		/// </summary>
		/// <param name="connection">The connection that began the transaction.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		/// <seealso cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.BeganTransaction(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.BeginTransactionInterceptionContext)" />
		// Token: 0x06000DFA RID: 3578 RVA: 0x0003DAB8 File Offset: 0x0003BCB8
		public override void BeganTransaction(DbConnection connection, BeginTransactionInterceptionContext interceptionContext)
		{
			if (this.TransactionContext == null || !this.MatchesParentContext(connection, interceptionContext) || interceptionContext.Result == null)
			{
				return;
			}
			Guid transactionId = Guid.NewGuid();
			bool flag = false;
			bool flag2 = false;
			ObjectContext objectContext = ((IObjectContextAdapter)this.TransactionContext).ObjectContext;
			((EntityConnection)objectContext.Connection).UseStoreTransaction(interceptionContext.Result);
			while (!flag)
			{
				TransactionRow transactionRow = new TransactionRow
				{
					Id = transactionId,
					CreationTime = DateTime.Now
				};
				this._transactions.Add(interceptionContext.Result, transactionRow);
				this.TransactionContext.Transactions.Add(transactionRow);
				try
				{
					objectContext.SaveChangesInternal(SaveOptions.AcceptAllChangesAfterSave, true);
					flag = true;
				}
				catch (UpdateException)
				{
					this._transactions.Remove(interceptionContext.Result);
					this.TransactionContext.Entry<TransactionRow>(transactionRow).State = EntityState.Detached;
					if (flag2)
					{
						throw;
					}
					try
					{
						TransactionRow transactionRow2 = this.TransactionContext.Transactions.AsNoTracking<TransactionRow>().WithExecutionStrategy<TransactionRow>(new DefaultExecutionStrategy()).FirstOrDefault<TransactionRow>((TransactionRow t) => t.Id == transactionId);
						if (transactionRow2 == null)
						{
							throw;
						}
						transactionId = Guid.NewGuid();
					}
					catch (EntityCommandExecutionException)
					{
						this.TransactionContext.Database.Initialize(true);
						flag2 = true;
					}
				}
			}
		}

		/// <summary>
		/// If there was an exception thrown checks the database for this transaction and rethrows it if not found.
		/// Otherwise marks the commit as succeeded and queues the transaction information to be deleted.
		/// </summary>
		/// <param name="transaction">The transaction that was commited.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		/// <seealso cref="M:System.Data.Entity.Infrastructure.Interception.IDbTransactionInterceptor.Committed(System.Data.Common.DbTransaction,System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext)" />
		// Token: 0x06000DFB RID: 3579 RVA: 0x0003DC88 File Offset: 0x0003BE88
		public override void Committed(DbTransaction transaction, DbTransactionInterceptionContext interceptionContext)
		{
			TransactionRow transactionRow;
			if (this.TransactionContext == null || (interceptionContext.Connection != null && !this.MatchesParentContext(interceptionContext.Connection, interceptionContext)) || !this._transactions.TryGetValue(transaction, out transactionRow))
			{
				return;
			}
			this._transactions.Remove(transaction);
			if (interceptionContext.Exception == null)
			{
				this.PruneTransactionHistory(transactionRow);
				return;
			}
			TransactionRow transactionRow2 = null;
			try
			{
				transactionRow2 = this.TransactionContext.Transactions.AsNoTracking<TransactionRow>().WithExecutionStrategy<TransactionRow>(new DefaultExecutionStrategy()).SingleOrDefault<TransactionRow>((TransactionRow t) => t.Id == transactionRow.Id);
			}
			catch (EntityCommandExecutionException)
			{
			}
			if (transactionRow2 != null)
			{
				interceptionContext.Exception = null;
				this.PruneTransactionHistory(transactionRow);
				return;
			}
			this.TransactionContext.Entry<TransactionRow>(transactionRow).State = EntityState.Detached;
		}

		/// <summary>
		/// Stops tracking the transaction that was rolled back.
		/// </summary>
		/// <param name="transaction">The transaction that was rolled back.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		/// <seealso cref="M:System.Data.Entity.Infrastructure.Interception.IDbTransactionInterceptor.RolledBack(System.Data.Common.DbTransaction,System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext)" />
		// Token: 0x06000DFC RID: 3580 RVA: 0x0003DDD4 File Offset: 0x0003BFD4
		public override void RolledBack(DbTransaction transaction, DbTransactionInterceptionContext interceptionContext)
		{
			TransactionRow transactionRow;
			if (this.TransactionContext == null || (interceptionContext.Connection != null && !this.MatchesParentContext(interceptionContext.Connection, interceptionContext)) || !this._transactions.TryGetValue(transaction, out transactionRow))
			{
				return;
			}
			this._transactions.Remove(transaction);
			this.TransactionContext.Entry<TransactionRow>(transactionRow).State = EntityState.Detached;
		}

		/// <summary>
		/// Stops tracking the transaction that was disposed.
		/// </summary>
		/// <param name="transaction">The transaction that was disposed.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		/// <seealso cref="M:System.Data.Entity.Infrastructure.Interception.IDbTransactionInterceptor.Disposed(System.Data.Common.DbTransaction,System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext)" />
		// Token: 0x06000DFD RID: 3581 RVA: 0x0003DE30 File Offset: 0x0003C030
		public override void Disposed(DbTransaction transaction, DbTransactionInterceptionContext interceptionContext)
		{
			this.RolledBack(transaction, interceptionContext);
		}

		/// <summary>
		/// Removes all the transaction history.
		/// </summary>
		/// <remarks>
		/// This method should only be invoked when there are no active transactions to remove any leftover history
		/// that was not deleted due to catastrophic failures
		/// </remarks>
		// Token: 0x06000DFE RID: 3582 RVA: 0x0003DE3C File Offset: 0x0003C03C
		public virtual void ClearTransactionHistory()
		{
			foreach (TransactionRow transactionRow in this.TransactionContext.Transactions)
			{
				this.MarkTransactionForPruning(transactionRow);
			}
			this.PruneTransactionHistory(true, true);
		}

		/// <summary>
		/// Asynchronously removes all the transaction history.
		/// </summary>
		/// <remarks>
		/// This method should only be invoked when there are no active transactions to remove any leftover history
		/// that was not deleted due to catastrophic failures
		/// </remarks>
		/// <returns>A task that represents the asynchronous operation.</returns>
		// Token: 0x06000DFF RID: 3583 RVA: 0x0003DE98 File Offset: 0x0003C098
		public Task ClearTransactionHistoryAsync()
		{
			return this.ClearTransactionHistoryAsync(CancellationToken.None);
		}

		/// <summary>
		/// Asynchronously removes all the transaction history.
		/// </summary>
		/// <remarks>
		/// This method should only be invoked when there are no active transactions to remove any leftover history
		/// that was not deleted due to catastrophic failures
		/// </remarks>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>A task that represents the asynchronous operation.</returns>
		// Token: 0x06000E00 RID: 3584 RVA: 0x0003E038 File Offset: 0x0003C238
		public virtual async Task ClearTransactionHistoryAsync(CancellationToken cancellationToken)
		{
			await this.TransactionContext.Transactions.ForEachAsync<TransactionRow>(new Action<TransactionRow>(this.MarkTransactionForPruning), cancellationToken).WithCurrentCulture();
			await this.PruneTransactionHistoryAsync(true, true, cancellationToken).WithCurrentCulture();
		}

		/// <summary>
		/// Adds the specified transaction to the list of transactions that can be removed from the database
		/// </summary>
		/// <param name="transaction">The transaction to be removed from the database.</param>
		// Token: 0x06000E01 RID: 3585 RVA: 0x0003E086 File Offset: 0x0003C286
		protected virtual void MarkTransactionForPruning(TransactionRow transaction)
		{
			Check.NotNull<TransactionRow>(transaction, "transaction");
			if (!this._rowsToDelete.Contains(transaction))
			{
				this._rowsToDelete.Add(transaction);
			}
		}

		/// <summary>
		/// Removes the transactions marked for deletion.
		/// </summary>
		// Token: 0x06000E02 RID: 3586 RVA: 0x0003E0AF File Offset: 0x0003C2AF
		public void PruneTransactionHistory()
		{
			this.PruneTransactionHistory(true, true);
		}

		/// <summary>
		/// Asynchronously removes the transactions marked for deletion.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.</returns>
		// Token: 0x06000E03 RID: 3587 RVA: 0x0003E0B9 File Offset: 0x0003C2B9
		public Task PruneTransactionHistoryAsync()
		{
			return this.PruneTransactionHistoryAsync(CancellationToken.None);
		}

		/// <summary>
		/// Asynchronously removes the transactions marked for deletion.
		/// </summary>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>A task that represents the asynchronous operation.</returns>
		// Token: 0x06000E04 RID: 3588 RVA: 0x0003E0C6 File Offset: 0x0003C2C6
		public Task PruneTransactionHistoryAsync(CancellationToken cancellationToken)
		{
			return this.PruneTransactionHistoryAsync(true, true, cancellationToken);
		}

		/// <summary>
		/// Removes the transactions marked for deletion if their number exceeds <see cref="P:System.Data.Entity.Infrastructure.CommitFailureHandler.PruningLimit" />.
		/// </summary>
		/// <param name="force">
		/// if set to <c>true</c> will remove all the old transactions even if their number does not exceed <see cref="P:System.Data.Entity.Infrastructure.CommitFailureHandler.PruningLimit" />.
		/// </param>
		/// <param name="useExecutionStrategy">
		/// if set to <c>true</c> the operation will be executed using the associated execution strategy
		/// </param>
		// Token: 0x06000E05 RID: 3589 RVA: 0x0003E0D4 File Offset: 0x0003C2D4
		protected virtual void PruneTransactionHistory(bool force, bool useExecutionStrategy)
		{
			if (this._rowsToDelete.Count > 0 && (force || this._rowsToDelete.Count > this.PruningLimit))
			{
				foreach (TransactionRow transactionRow in this.TransactionContext.Transactions.ToList<TransactionRow>())
				{
					if (this._rowsToDelete.Contains(transactionRow))
					{
						this.TransactionContext.Transactions.Remove(transactionRow);
					}
				}
				ObjectContext objectContext = ((IObjectContextAdapter)this.TransactionContext).ObjectContext;
				try
				{
					objectContext.SaveChangesInternal(SaveOptions.None, !useExecutionStrategy);
					this._rowsToDelete.Clear();
				}
				finally
				{
					objectContext.AcceptAllChanges();
				}
			}
		}

		/// <summary>
		/// Removes the transactions marked for deletion if their number exceeds <see cref="P:System.Data.Entity.Infrastructure.CommitFailureHandler.PruningLimit" />.
		/// </summary>
		/// <param name="force">
		/// if set to <c>true</c> will remove all the old transactions even if their number does not exceed <see cref="P:System.Data.Entity.Infrastructure.CommitFailureHandler.PruningLimit" />.
		/// </param>
		/// <param name="useExecutionStrategy">
		/// if set to <c>true</c> the operation will be executed using the associated execution strategy
		/// </param>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>A task that represents the asynchronous operation.</returns>
		// Token: 0x06000E06 RID: 3590 RVA: 0x0003E3D0 File Offset: 0x0003C5D0
		protected virtual async Task PruneTransactionHistoryAsync(bool force, bool useExecutionStrategy, CancellationToken cancellationToken)
		{
			if (this._rowsToDelete.Count > 0 && (force || this._rowsToDelete.Count > this.PruningLimit))
			{
				foreach (TransactionRow transactionRow in this.TransactionContext.Transactions.ToList<TransactionRow>())
				{
					if (this._rowsToDelete.Contains(transactionRow))
					{
						this.TransactionContext.Transactions.Remove(transactionRow);
					}
				}
				ObjectContext objectContext = ((IObjectContextAdapter)this.TransactionContext).ObjectContext;
				try
				{
					await ((IObjectContextAdapter)this.TransactionContext).ObjectContext.SaveChangesInternalAsync(SaveOptions.None, !useExecutionStrategy, cancellationToken).WithCurrentCulture<int>();
					this._rowsToDelete.Clear();
				}
				finally
				{
					objectContext.AcceptAllChanges();
				}
			}
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x0003E430 File Offset: 0x0003C630
		private void PruneTransactionHistory(TransactionRow transaction)
		{
			this.MarkTransactionForPruning(transaction);
			try
			{
				this.PruneTransactionHistory(false, false);
			}
			catch (DataException)
			{
			}
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.Infrastructure.CommitFailureHandler" /> associated with the <paramref name="context" /> if there is one;
		/// otherwise returns <c>null</c>.
		/// </summary>
		/// <param name="context">The context</param>
		/// <returns>The associated <see cref="T:System.Data.Entity.Infrastructure.CommitFailureHandler" />.</returns>
		// Token: 0x06000E08 RID: 3592 RVA: 0x0003E464 File Offset: 0x0003C664
		public static CommitFailureHandler FromContext(DbContext context)
		{
			Check.NotNull<DbContext>(context, "context");
			return CommitFailureHandler.FromContext(((IObjectContextAdapter)context).ObjectContext);
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.Infrastructure.CommitFailureHandler" /> associated with the <paramref name="context" /> if there is one;
		/// otherwise returns <c>null</c>.
		/// </summary>
		/// <param name="context">The context</param>
		/// <returns>The associated <see cref="T:System.Data.Entity.Infrastructure.CommitFailureHandler" />.</returns>
		// Token: 0x06000E09 RID: 3593 RVA: 0x0003E47D File Offset: 0x0003C67D
		public static CommitFailureHandler FromContext(ObjectContext context)
		{
			Check.NotNull<ObjectContext>(context, "context");
			return context.TransactionHandler as CommitFailureHandler;
		}

		// Token: 0x040003BA RID: 954
		private readonly Dictionary<DbTransaction, TransactionRow> _transactions = new Dictionary<DbTransaction, TransactionRow>();

		// Token: 0x040003BB RID: 955
		private readonly HashSet<TransactionRow> _rowsToDelete = new HashSet<TransactionRow>();

		// Token: 0x040003BC RID: 956
		private readonly Func<DbConnection, TransactionContext> _transactionContextFactory;
	}
}
