using System;
using System.ComponentModel;
using System.Data.Common;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Entity.Infrastructure.Interception
{
	/// <summary>
	/// Used for dispatching operations to a <see cref="T:System.Data.Common.DbConnection" /> such that any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor" />
	/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> will be notified before and after the
	/// operation executes.
	/// Instances of this class are obtained through the the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbInterception.Dispatch" /> fluent API.
	/// </summary>
	/// <remarks>
	/// This class is used internally by Entity Framework when interacting with <see cref="T:System.Data.Common.DbConnection" />.
	/// It is provided publicly so that code that runs outside of the core EF assemblies can opt-in to command
	/// interception/tracing. This is typically done by EF providers that are executing commands on behalf of EF.
	/// </remarks>
	// Token: 0x0200017D RID: 381
	public class DbConnectionDispatcher
	{
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x0003B175 File Offset: 0x00039375
		internal InternalDispatcher<IDbConnectionInterceptor> InternalDispatcher
		{
			get
			{
				return this._internalDispatcher;
			}
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x0003B17D File Offset: 0x0003937D
		internal DbConnectionDispatcher()
		{
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.BeginningTransaction(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.BeginTransactionInterceptionContext)" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.BeganTransaction(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.BeginTransactionInterceptionContext)" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after making a
		/// call to <see cref="M:System.Data.Common.DbConnection.BeginTransaction(System.Data.IsolationLevel)" />.
		/// </summary>
		/// <remarks>
		/// Note that the result of executing the command is returned by this method. The result is not available
		/// in the interception context passed into this method since the interception context is cloned before
		/// being passed to interceptors.
		/// </remarks>
		/// <param name="connection">The connection on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		/// <returns>The result of the operation, which may have been modified by interceptors.</returns>
		// Token: 0x06000CD1 RID: 3281 RVA: 0x0003B1B4 File Offset: 0x000393B4
		public virtual DbTransaction BeginTransaction(DbConnection connection, BeginTransactionInterceptionContext interceptionContext)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<BeginTransactionInterceptionContext>(interceptionContext, "interceptionContext");
			return this.InternalDispatcher.Dispatch<DbConnection, BeginTransactionInterceptionContext, DbTransaction>(connection, (DbConnection t, BeginTransactionInterceptionContext c) => t.BeginTransaction(c.IsolationLevel), new BeginTransactionInterceptionContext(interceptionContext), delegate(IDbConnectionInterceptor i, DbConnection t, BeginTransactionInterceptionContext c)
			{
				i.BeginningTransaction(t, c);
			}, delegate(IDbConnectionInterceptor i, DbConnection t, BeginTransactionInterceptionContext c)
			{
				i.BeganTransaction(t, c);
			});
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.Closing(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext)" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.Closed(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext)" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after making a
		/// call to <see cref="M:System.Data.Common.DbConnection.Close" />.
		/// </summary>
		/// <param name="connection">The connection on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		// Token: 0x06000CD2 RID: 3282 RVA: 0x0003B260 File Offset: 0x00039460
		public virtual void Close(DbConnection connection, DbInterceptionContext interceptionContext)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<DbInterceptionContext>(interceptionContext, "interceptionContext");
			this.InternalDispatcher.Dispatch<DbConnection, DbConnectionInterceptionContext>(connection, delegate(DbConnection t, DbConnectionInterceptionContext c)
			{
				t.Close();
			}, new DbConnectionInterceptionContext(interceptionContext), delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext c)
			{
				i.Closing(t, c);
			}, delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext c)
			{
				i.Closed(t, c);
			});
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.Disposing(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext)" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.Disposed(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext)" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after making a
		/// call to <see cref="M:System.ComponentModel.Component.Dispose" />.
		/// </summary>
		/// <param name="connection">The connection on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		// Token: 0x06000CD3 RID: 3283 RVA: 0x0003B330 File Offset: 0x00039530
		public virtual void Dispose(DbConnection connection, DbInterceptionContext interceptionContext)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<DbInterceptionContext>(interceptionContext, "interceptionContext");
			this.InternalDispatcher.Dispatch<DbConnection, DbConnectionInterceptionContext>(connection, delegate(DbConnection t, DbConnectionInterceptionContext c)
			{
				try
				{
				}
				finally
				{
					if (t != null)
					{
						((IDisposable)t).Dispose();
					}
				}
			}, new DbConnectionInterceptionContext(interceptionContext), delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext c)
			{
				i.Disposing(t, c);
			}, delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext c)
			{
				i.Disposed(t, c);
			});
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.ConnectionStringGetting(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext{System.String})" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.ConnectionStringGot(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext{System.String})" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after
		/// getting <see cref="P:System.Data.Common.DbConnection.ConnectionString" />.
		/// </summary>
		/// <remarks>
		/// Note that the value of the property is returned by this method. The result is not available
		/// in the interception context passed into this method since the interception context is cloned before
		/// being passed to interceptors.
		/// </remarks>
		/// <param name="connection">The connection on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		/// <returns>The result of the operation, which may have been modified by interceptors.</returns>
		// Token: 0x06000CD4 RID: 3284 RVA: 0x0003B3DC File Offset: 0x000395DC
		public virtual string GetConnectionString(DbConnection connection, DbInterceptionContext interceptionContext)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<DbInterceptionContext>(interceptionContext, "interceptionContext");
			return this.InternalDispatcher.Dispatch<DbConnection, DbConnectionInterceptionContext<string>, string>(connection, (DbConnection t, DbConnectionInterceptionContext<string> c) => t.ConnectionString, new DbConnectionInterceptionContext<string>(interceptionContext), delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext<string> c)
			{
				i.ConnectionStringGetting(t, c);
			}, delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext<string> c)
			{
				i.ConnectionStringGot(t, c);
			});
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.ConnectionStringSetting(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionPropertyInterceptionContext{System.String})" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.ConnectionStringSet(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionPropertyInterceptionContext{System.String})" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after
		/// setting <see cref="P:System.Data.Common.DbConnection.ConnectionString" />.
		/// </summary>
		/// <param name="connection">The connection on which the operation will be executed.</param>
		/// <param name="interceptionContext">Information about the context of the call being made, including the value to be set.</param>
		// Token: 0x06000CD5 RID: 3285 RVA: 0x0003B48C File Offset: 0x0003968C
		public virtual void SetConnectionString(DbConnection connection, DbConnectionPropertyInterceptionContext<string> interceptionContext)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<DbConnectionPropertyInterceptionContext<string>>(interceptionContext, "interceptionContext");
			this.InternalDispatcher.Dispatch<DbConnection, DbConnectionPropertyInterceptionContext<string>>(connection, delegate(DbConnection t, DbConnectionPropertyInterceptionContext<string> c)
			{
				t.ConnectionString = c.Value;
			}, new DbConnectionPropertyInterceptionContext<string>(interceptionContext), delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionPropertyInterceptionContext<string> c)
			{
				i.ConnectionStringSetting(t, c);
			}, delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionPropertyInterceptionContext<string> c)
			{
				i.ConnectionStringSet(t, c);
			});
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.ConnectionTimeoutGetting(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext{System.Int32})" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.ConnectionTimeoutGot(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext{System.Int32})" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after
		/// getting <see cref="P:System.Data.Common.DbConnection.ConnectionTimeout" />.
		/// </summary>
		/// <remarks>
		/// Note that the value of the property is returned by this method. The result is not available
		/// in the interception context passed into this method since the interception context is cloned before
		/// being passed to interceptors.
		/// </remarks>
		/// <param name="connection">The connection on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		/// <returns>The result of the operation, which may have been modified by interceptors.</returns>
		// Token: 0x06000CD6 RID: 3286 RVA: 0x0003B538 File Offset: 0x00039738
		public virtual int GetConnectionTimeout(DbConnection connection, DbInterceptionContext interceptionContext)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<DbInterceptionContext>(interceptionContext, "interceptionContext");
			return this.InternalDispatcher.Dispatch<DbConnection, DbConnectionInterceptionContext<int>, int>(connection, (DbConnection t, DbConnectionInterceptionContext<int> c) => t.ConnectionTimeout, new DbConnectionInterceptionContext<int>(interceptionContext), delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext<int> c)
			{
				i.ConnectionTimeoutGetting(t, c);
			}, delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext<int> c)
			{
				i.ConnectionTimeoutGot(t, c);
			});
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.DatabaseGetting(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext{System.String})" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.DatabaseGot(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext{System.String})" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after
		/// getting <see cref="P:System.Data.Common.DbConnection.Database" />.
		/// </summary>
		/// <remarks>
		/// Note that the value of the property is returned by this method. The result is not available
		/// in the interception context passed into this method since the interception context is cloned before
		/// being passed to interceptors.
		/// </remarks>
		/// <param name="connection">The connection on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		/// <returns>The result of the operation, which may have been modified by interceptors.</returns>
		// Token: 0x06000CD7 RID: 3287 RVA: 0x0003B5E4 File Offset: 0x000397E4
		public virtual string GetDatabase(DbConnection connection, DbInterceptionContext interceptionContext)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<DbInterceptionContext>(interceptionContext, "interceptionContext");
			return this.InternalDispatcher.Dispatch<DbConnection, DbConnectionInterceptionContext<string>, string>(connection, (DbConnection t, DbConnectionInterceptionContext<string> c) => t.Database, new DbConnectionInterceptionContext<string>(interceptionContext), delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext<string> c)
			{
				i.DatabaseGetting(t, c);
			}, delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext<string> c)
			{
				i.DatabaseGot(t, c);
			});
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.DataSourceGetting(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext{System.String})" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.DataSourceGot(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext{System.String})" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after
		/// getting <see cref="P:System.Data.Common.DbConnection.DataSource" />.
		/// </summary>
		/// <remarks>
		/// Note that the value of the property is returned by this method. The result is not available
		/// in the interception context passed into this method since the interception context is cloned before
		/// being passed to interceptors.
		/// </remarks>
		/// <param name="connection">The connection on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		/// <returns>The result of the operation, which may have been modified by interceptors.</returns>
		// Token: 0x06000CD8 RID: 3288 RVA: 0x0003B690 File Offset: 0x00039890
		public virtual string GetDataSource(DbConnection connection, DbInterceptionContext interceptionContext)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<DbInterceptionContext>(interceptionContext, "interceptionContext");
			return this.InternalDispatcher.Dispatch<DbConnection, DbConnectionInterceptionContext<string>, string>(connection, (DbConnection t, DbConnectionInterceptionContext<string> c) => t.DataSource, new DbConnectionInterceptionContext<string>(interceptionContext), delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext<string> c)
			{
				i.DataSourceGetting(t, c);
			}, delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext<string> c)
			{
				i.DataSourceGot(t, c);
			});
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.EnlistingTransaction(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.EnlistTransactionInterceptionContext)" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.EnlistedTransaction(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.EnlistTransactionInterceptionContext)" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after making a
		/// call to <see cref="M:System.Data.Common.DbConnection.EnlistTransaction(System.Transactions.Transaction)" />.
		/// </summary>
		/// <param name="connection">The connection on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		// Token: 0x06000CD9 RID: 3289 RVA: 0x0003B740 File Offset: 0x00039940
		public virtual void EnlistTransaction(DbConnection connection, EnlistTransactionInterceptionContext interceptionContext)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<EnlistTransactionInterceptionContext>(interceptionContext, "interceptionContext");
			this.InternalDispatcher.Dispatch<DbConnection, EnlistTransactionInterceptionContext>(connection, delegate(DbConnection t, EnlistTransactionInterceptionContext c)
			{
				t.EnlistTransaction(c.Transaction);
			}, new EnlistTransactionInterceptionContext(interceptionContext), delegate(IDbConnectionInterceptor i, DbConnection t, EnlistTransactionInterceptionContext c)
			{
				i.EnlistingTransaction(t, c);
			}, delegate(IDbConnectionInterceptor i, DbConnection t, EnlistTransactionInterceptionContext c)
			{
				i.EnlistedTransaction(t, c);
			});
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.Opening(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext)" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.Opened(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext)" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after making a
		/// call to <see cref="M:System.Data.Common.DbConnection.Open" />.
		/// </summary>
		/// <param name="connection">The connection on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		// Token: 0x06000CDA RID: 3290 RVA: 0x0003B7EC File Offset: 0x000399EC
		public virtual void Open(DbConnection connection, DbInterceptionContext interceptionContext)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<DbInterceptionContext>(interceptionContext, "interceptionContext");
			this.InternalDispatcher.Dispatch<DbConnection, DbConnectionInterceptionContext>(connection, delegate(DbConnection t, DbConnectionInterceptionContext c)
			{
				t.Open();
			}, new DbConnectionInterceptionContext(interceptionContext), delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext c)
			{
				i.Opening(t, c);
			}, delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext c)
			{
				i.Opened(t, c);
			});
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.Opening(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext)" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.Opened(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext)" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after making a
		/// call to <see cref="M:System.Data.Common.DbConnection.Open" />.
		/// </summary>
		/// <param name="connection">The connection on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>A task that represents the asynchronous operation.</returns>
		// Token: 0x06000CDB RID: 3291 RVA: 0x0003B898 File Offset: 0x00039A98
		public virtual Task OpenAsync(DbConnection connection, DbInterceptionContext interceptionContext, CancellationToken cancellationToken)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<DbInterceptionContext>(interceptionContext, "interceptionContext");
			return this.InternalDispatcher.DispatchAsync<DbConnection, DbConnectionInterceptionContext>(connection, (DbConnection t, DbConnectionInterceptionContext c, CancellationToken ct) => t.OpenAsync(ct), new DbConnectionInterceptionContext(interceptionContext).AsAsync(), delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext c)
			{
				i.Opening(t, c);
			}, delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext c)
			{
				i.Opened(t, c);
			}, cancellationToken);
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.ServerVersionGetting(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext{System.String})" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.ServerVersionGot(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext{System.String})" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after
		/// getting <see cref="P:System.Data.Common.DbConnection.ServerVersion" />.
		/// </summary>
		/// <remarks>
		/// Note that the value of the property is returned by this method. The result is not available
		/// in the interception context passed into this method since the interception context is cloned before
		/// being passed to interceptors.
		/// </remarks>
		/// <param name="connection">The connection on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		/// <returns>The result of the operation, which may have been modified by interceptors.</returns>
		// Token: 0x06000CDC RID: 3292 RVA: 0x0003B948 File Offset: 0x00039B48
		public virtual string GetServerVersion(DbConnection connection, DbInterceptionContext interceptionContext)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<DbInterceptionContext>(interceptionContext, "interceptionContext");
			return this.InternalDispatcher.Dispatch<DbConnection, DbConnectionInterceptionContext<string>, string>(connection, (DbConnection t, DbConnectionInterceptionContext<string> c) => t.ServerVersion, new DbConnectionInterceptionContext<string>(interceptionContext), delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext<string> c)
			{
				i.ServerVersionGetting(t, c);
			}, delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext<string> c)
			{
				i.ServerVersionGot(t, c);
			});
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.StateGetting(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext{System.Data.ConnectionState})" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor.StateGot(System.Data.Common.DbConnection,System.Data.Entity.Infrastructure.Interception.DbConnectionInterceptionContext{System.Data.ConnectionState})" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbConnectionInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after
		/// getting <see cref="P:System.Data.Common.DbConnection.State" />.
		/// </summary>
		/// <remarks>
		/// Note that the value of the property is returned by this method. The result is not available
		/// in the interception context passed into this method since the interception context is cloned before
		/// being passed to interceptors.
		/// </remarks>
		/// <param name="connection">The connection on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		/// <returns>The result of the operation, which may have been modified by interceptors.</returns>
		// Token: 0x06000CDD RID: 3293 RVA: 0x0003B9F4 File Offset: 0x00039BF4
		public virtual ConnectionState GetState(DbConnection connection, DbInterceptionContext interceptionContext)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<DbInterceptionContext>(interceptionContext, "interceptionContext");
			return this.InternalDispatcher.Dispatch<DbConnection, DbConnectionInterceptionContext<ConnectionState>, ConnectionState>(connection, (DbConnection t, DbConnectionInterceptionContext<ConnectionState> c) => t.State, new DbConnectionInterceptionContext<ConnectionState>(interceptionContext), delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext<ConnectionState> c)
			{
				i.StateGetting(t, c);
			}, delegate(IDbConnectionInterceptor i, DbConnection t, DbConnectionInterceptionContext<ConnectionState> c)
			{
				i.StateGot(t, c);
			});
		}

		/// <inheritdoc />
		// Token: 0x06000CDE RID: 3294 RVA: 0x0003BA82 File Offset: 0x00039C82
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06000CDF RID: 3295 RVA: 0x0003BA8A File Offset: 0x00039C8A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06000CE0 RID: 3296 RVA: 0x0003BA93 File Offset: 0x00039C93
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>
		/// Gets the <see cref="T:System.Type" /> of the current instance.
		/// </summary>
		/// <returns>The exact runtime type of the current instance.</returns>
		// Token: 0x06000CE1 RID: 3297 RVA: 0x0003BA9B File Offset: 0x00039C9B
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x0400035E RID: 862
		private readonly InternalDispatcher<IDbConnectionInterceptor> _internalDispatcher = new InternalDispatcher<IDbConnectionInterceptor>();
	}
}
