using System;
using System.ComponentModel;
using System.Data.Common;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Infrastructure.Interception
{
	/// <summary>
	/// Used for dispatching operations to a <see cref="T:System.Data.Common.DbTransaction" /> such that any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbTransactionInterceptor" />
	/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> will be notified before and after the
	/// operation executes.
	/// Instances of this class are obtained through the the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbInterception.Dispatch" /> fluent API.
	/// </summary>
	/// <remarks>
	/// This class is used internally by Entity Framework when interacting with <see cref="T:System.Data.Common.DbTransaction" />.
	/// It is provided publicly so that code that runs outside of the core EF assemblies can opt-in to command
	/// interception/tracing. This is typically done by EF providers that are executing commands on behalf of EF.
	/// </remarks>
	// Token: 0x02000180 RID: 384
	public class DbTransactionDispatcher
	{
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000D1C RID: 3356 RVA: 0x0003BCDD File Offset: 0x00039EDD
		internal InternalDispatcher<IDbTransactionInterceptor> InternalDispatcher
		{
			get
			{
				return this._internalDispatcher;
			}
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x0003BCE5 File Offset: 0x00039EE5
		internal DbTransactionDispatcher()
		{
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbTransactionInterceptor.ConnectionGetting(System.Data.Common.DbTransaction,System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext{System.Data.Common.DbConnection})" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbTransactionInterceptor.ConnectionGot(System.Data.Common.DbTransaction,System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext{System.Data.Common.DbConnection})" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbTransactionInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after
		/// getting <see cref="P:System.Data.Common.DbTransaction.Connection" />.
		/// </summary>
		/// <remarks>
		/// Note that the value of the property is returned by this method. The result is not available
		/// in the interception context passed into this method since the interception context is cloned before
		/// being passed to interceptors.
		/// </remarks>
		/// <param name="transaction">The transaction on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		/// <returns>The result of the operation, which may have been modified by interceptors.</returns>
		// Token: 0x06000D1E RID: 3358 RVA: 0x0003BD14 File Offset: 0x00039F14
		public virtual DbConnection GetConnection(DbTransaction transaction, DbInterceptionContext interceptionContext)
		{
			Check.NotNull<DbTransaction>(transaction, "transaction");
			Check.NotNull<DbInterceptionContext>(interceptionContext, "interceptionContext");
			return this.InternalDispatcher.Dispatch<DbTransaction, DbTransactionInterceptionContext<DbConnection>, DbConnection>(transaction, (DbTransaction t, DbTransactionInterceptionContext<DbConnection> c) => t.Connection, new DbTransactionInterceptionContext<DbConnection>(interceptionContext), delegate(IDbTransactionInterceptor i, DbTransaction t, DbTransactionInterceptionContext<DbConnection> c)
			{
				i.ConnectionGetting(t, c);
			}, delegate(IDbTransactionInterceptor i, DbTransaction t, DbTransactionInterceptionContext<DbConnection> c)
			{
				i.ConnectionGot(t, c);
			});
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbTransactionInterceptor.IsolationLevelGetting(System.Data.Common.DbTransaction,System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext{System.Data.IsolationLevel})" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbTransactionInterceptor.IsolationLevelGot(System.Data.Common.DbTransaction,System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext{System.Data.IsolationLevel})" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbTransactionInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after
		/// getting <see cref="P:System.Data.Common.DbTransaction.IsolationLevel" />.
		/// </summary>
		/// <remarks>
		/// Note that the value of the property is returned by this method. The result is not available
		/// in the interception context passed into this method since the interception context is cloned before
		/// being passed to interceptors.
		/// </remarks>
		/// <param name="transaction">The transaction on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		/// <returns>The result of the operation, which may have been modified by interceptors.</returns>
		// Token: 0x06000D1F RID: 3359 RVA: 0x0003BDC0 File Offset: 0x00039FC0
		public virtual IsolationLevel GetIsolationLevel(DbTransaction transaction, DbInterceptionContext interceptionContext)
		{
			Check.NotNull<DbTransaction>(transaction, "transaction");
			Check.NotNull<DbInterceptionContext>(interceptionContext, "interceptionContext");
			return this.InternalDispatcher.Dispatch<DbTransaction, DbTransactionInterceptionContext<IsolationLevel>, IsolationLevel>(transaction, (DbTransaction t, DbTransactionInterceptionContext<IsolationLevel> c) => t.IsolationLevel, new DbTransactionInterceptionContext<IsolationLevel>(interceptionContext), delegate(IDbTransactionInterceptor i, DbTransaction t, DbTransactionInterceptionContext<IsolationLevel> c)
			{
				i.IsolationLevelGetting(t, c);
			}, delegate(IDbTransactionInterceptor i, DbTransaction t, DbTransactionInterceptionContext<IsolationLevel> c)
			{
				i.IsolationLevelGot(t, c);
			});
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbTransactionInterceptor.Committing(System.Data.Common.DbTransaction,System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext)" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbTransactionInterceptor.Committed(System.Data.Common.DbTransaction,System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext)" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after making a
		/// call to <see cref="M:System.Data.Common.DbTransaction.Commit" />.
		/// </summary>
		/// <param name="transaction">The transaction on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		// Token: 0x06000D20 RID: 3360 RVA: 0x0003BE6C File Offset: 0x0003A06C
		public virtual void Commit(DbTransaction transaction, DbInterceptionContext interceptionContext)
		{
			Check.NotNull<DbTransaction>(transaction, "transaction");
			Check.NotNull<DbInterceptionContext>(interceptionContext, "interceptionContext");
			this.InternalDispatcher.Dispatch<DbTransaction, DbTransactionInterceptionContext>(transaction, delegate(DbTransaction t, DbTransactionInterceptionContext c)
			{
				t.Commit();
			}, new DbTransactionInterceptionContext(interceptionContext).WithConnection(transaction.Connection), delegate(IDbTransactionInterceptor i, DbTransaction t, DbTransactionInterceptionContext c)
			{
				i.Committing(t, c);
			}, delegate(IDbTransactionInterceptor i, DbTransaction t, DbTransactionInterceptionContext c)
			{
				i.Committed(t, c);
			});
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbTransactionInterceptor.Disposing(System.Data.Common.DbTransaction,System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext)" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbTransactionInterceptor.Disposed(System.Data.Common.DbTransaction,System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext)" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after making a
		/// call to <see cref="M:System.Data.Common.DbTransaction.Dispose" />.
		/// </summary>
		/// <param name="transaction">The transaction on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		// Token: 0x06000D21 RID: 3361 RVA: 0x0003BF24 File Offset: 0x0003A124
		public virtual void Dispose(DbTransaction transaction, DbInterceptionContext interceptionContext)
		{
			Check.NotNull<DbTransaction>(transaction, "transaction");
			Check.NotNull<DbInterceptionContext>(interceptionContext, "interceptionContext");
			DbTransactionInterceptionContext dbTransactionInterceptionContext = new DbTransactionInterceptionContext(interceptionContext);
			if (transaction.Connection != null)
			{
				dbTransactionInterceptionContext = dbTransactionInterceptionContext.WithConnection(transaction.Connection);
			}
			this.InternalDispatcher.Dispatch<DbTransaction, DbTransactionInterceptionContext>(transaction, delegate(DbTransaction t, DbTransactionInterceptionContext c)
			{
				t.Dispose();
			}, dbTransactionInterceptionContext, delegate(IDbTransactionInterceptor i, DbTransaction t, DbTransactionInterceptionContext c)
			{
				i.Disposing(t, c);
			}, delegate(IDbTransactionInterceptor i, DbTransaction t, DbTransactionInterceptionContext c)
			{
				i.Disposed(t, c);
			});
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbTransactionInterceptor.RollingBack(System.Data.Common.DbTransaction,System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext)" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbTransactionInterceptor.RolledBack(System.Data.Common.DbTransaction,System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext)" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after making a
		/// call to <see cref="M:System.Data.Common.DbTransaction.Rollback" />.
		/// </summary>
		/// <param name="transaction">The transaction on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		// Token: 0x06000D22 RID: 3362 RVA: 0x0003BFE8 File Offset: 0x0003A1E8
		public virtual void Rollback(DbTransaction transaction, DbInterceptionContext interceptionContext)
		{
			Check.NotNull<DbTransaction>(transaction, "transaction");
			Check.NotNull<DbInterceptionContext>(interceptionContext, "interceptionContext");
			this.InternalDispatcher.Dispatch<DbTransaction, DbTransactionInterceptionContext>(transaction, delegate(DbTransaction t, DbTransactionInterceptionContext c)
			{
				t.Rollback();
			}, new DbTransactionInterceptionContext(interceptionContext).WithConnection(transaction.Connection), delegate(IDbTransactionInterceptor i, DbTransaction t, DbTransactionInterceptionContext c)
			{
				i.RollingBack(t, c);
			}, delegate(IDbTransactionInterceptor i, DbTransaction t, DbTransactionInterceptionContext c)
			{
				i.RolledBack(t, c);
			});
		}

		/// <inheritdoc />
		// Token: 0x06000D23 RID: 3363 RVA: 0x0003C081 File Offset: 0x0003A281
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06000D24 RID: 3364 RVA: 0x0003C089 File Offset: 0x0003A289
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06000D25 RID: 3365 RVA: 0x0003C092 File Offset: 0x0003A292
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>
		/// Gets the <see cref="T:System.Type" /> of the current instance.
		/// </summary>
		/// <returns>The exact runtime type of the current instance.</returns>
		// Token: 0x06000D26 RID: 3366 RVA: 0x0003C09A File Offset: 0x0003A29A
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x0400038F RID: 911
		private readonly InternalDispatcher<IDbTransactionInterceptor> _internalDispatcher = new InternalDispatcher<IDbTransactionInterceptor>();
	}
}
