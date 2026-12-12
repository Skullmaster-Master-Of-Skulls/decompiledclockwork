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
	/// Used for dispatching operations to a <see cref="T:System.Data.Common.DbCommand" /> such that any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor" />
	/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> will be notified before and after the
	/// operation executes.
	/// Instances of this class are obtained through the the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbInterception.Dispatch" /> fluent API.
	/// </summary>
	/// <remarks>
	/// This class is used internally by Entity Framework when executing commands. It is provided publicly so that
	/// code that runs outside of the core EF assemblies can opt-in to command interception/tracing. This is
	/// typically done by EF providers that are executing commands on behalf of EF.
	/// </remarks>
	// Token: 0x02000177 RID: 375
	public class DbCommandDispatcher
	{
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000C6E RID: 3182 RVA: 0x0003A98B File Offset: 0x00038B8B
		internal InternalDispatcher<IDbCommandInterceptor> InternalDispatcher
		{
			get
			{
				return this._internalDispatcher;
			}
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x0003A993 File Offset: 0x00038B93
		internal DbCommandDispatcher()
		{
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor.NonQueryExecuting(System.Data.Common.DbCommand,System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext{System.Int32})" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor.NonQueryExecuted(System.Data.Common.DbCommand,System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext{System.Int32})" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after making a
		/// call to <see cref="M:System.Data.Common.DbCommand.ExecuteNonQuery" />.
		/// </summary>
		/// <remarks>
		/// Note that the result of executing the command is returned by this method. The result is not available
		/// in the interception context passed into this method since the interception context is cloned before
		/// being passed to interceptors.
		/// </remarks>
		/// <param name="command">The command on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		/// <returns>The result of the operation, which may have been modified by interceptors.</returns>
		// Token: 0x06000C70 RID: 3184 RVA: 0x0003A9C4 File Offset: 0x00038BC4
		public virtual int NonQuery(DbCommand command, DbCommandInterceptionContext interceptionContext)
		{
			Check.NotNull<DbCommand>(command, "command");
			Check.NotNull<DbCommandInterceptionContext>(interceptionContext, "interceptionContext");
			return this._internalDispatcher.Dispatch<DbCommand, DbCommandInterceptionContext<int>, int>(command, (DbCommand t, DbCommandInterceptionContext<int> c) => t.ExecuteNonQuery(), new DbCommandInterceptionContext<int>(interceptionContext), delegate(IDbCommandInterceptor i, DbCommand t, DbCommandInterceptionContext<int> c)
			{
				i.NonQueryExecuting(t, c);
			}, delegate(IDbCommandInterceptor i, DbCommand t, DbCommandInterceptionContext<int> c)
			{
				i.NonQueryExecuted(t, c);
			});
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor.ScalarExecuting(System.Data.Common.DbCommand,System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext{System.Object})" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor.ScalarExecuted(System.Data.Common.DbCommand,System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext{System.Object})" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after making a
		/// call to <see cref="M:System.Data.Common.DbCommand.ExecuteScalar" />.
		/// </summary>
		/// <remarks>
		/// Note that the result of executing the command is returned by this method. The result is not available
		/// in the interception context passed into this method since the interception context is cloned before
		/// being passed to interceptors.
		/// </remarks>
		/// <param name="command">The command on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		/// <returns>The result of the operation, which may have been modified by interceptors.</returns>
		// Token: 0x06000C71 RID: 3185 RVA: 0x0003AA70 File Offset: 0x00038C70
		public virtual object Scalar(DbCommand command, DbCommandInterceptionContext interceptionContext)
		{
			Check.NotNull<DbCommand>(command, "command");
			Check.NotNull<DbCommandInterceptionContext>(interceptionContext, "interceptionContext");
			return this._internalDispatcher.Dispatch<DbCommand, DbCommandInterceptionContext<object>, object>(command, (DbCommand t, DbCommandInterceptionContext<object> c) => t.ExecuteScalar(), new DbCommandInterceptionContext<object>(interceptionContext), delegate(IDbCommandInterceptor i, DbCommand t, DbCommandInterceptionContext<object> c)
			{
				i.ScalarExecuting(t, c);
			}, delegate(IDbCommandInterceptor i, DbCommand t, DbCommandInterceptionContext<object> c)
			{
				i.ScalarExecuted(t, c);
			});
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor.ReaderExecuting(System.Data.Common.DbCommand,System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext{System.Data.Common.DbDataReader})" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor.ReaderExecuted(System.Data.Common.DbCommand,System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext{System.Data.Common.DbDataReader})" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after making a
		/// call to <see cref="M:System.Data.Common.DbCommand.ExecuteReader(System.Data.CommandBehavior)" />.
		/// </summary>
		/// <remarks>
		/// Note that the result of executing the command is returned by this method. The result is not available
		/// in the interception context passed into this method since the interception context is cloned before
		/// being passed to interceptors.
		/// </remarks>
		/// <param name="command">The command on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		/// <returns>The result of the operation, which may have been modified by interceptors.</returns>
		// Token: 0x06000C72 RID: 3186 RVA: 0x0003AB20 File Offset: 0x00038D20
		public virtual DbDataReader Reader(DbCommand command, DbCommandInterceptionContext interceptionContext)
		{
			Check.NotNull<DbCommand>(command, "command");
			Check.NotNull<DbCommandInterceptionContext>(interceptionContext, "interceptionContext");
			return this._internalDispatcher.Dispatch<DbCommand, DbCommandInterceptionContext<DbDataReader>, DbDataReader>(command, (DbCommand t, DbCommandInterceptionContext<DbDataReader> c) => t.ExecuteReader(c.CommandBehavior), new DbCommandInterceptionContext<DbDataReader>(interceptionContext), delegate(IDbCommandInterceptor i, DbCommand t, DbCommandInterceptionContext<DbDataReader> c)
			{
				i.ReaderExecuting(t, c);
			}, delegate(IDbCommandInterceptor i, DbCommand t, DbCommandInterceptionContext<DbDataReader> c)
			{
				i.ReaderExecuted(t, c);
			});
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor.NonQueryExecuting(System.Data.Common.DbCommand,System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext{System.Int32})" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor.NonQueryExecuted(System.Data.Common.DbCommand,System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext{System.Int32})" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after making a
		/// call to <see cref="M:System.Data.Common.DbCommand.ExecuteNonQueryAsync(System.Threading.CancellationToken)" />.
		/// </summary>
		/// <remarks>
		/// Note that the result of executing the command is returned by this method. The result is not available
		/// in the interception context passed into this method since the interception context is cloned before
		/// being passed to interceptors.
		/// </remarks>
		/// <param name="command">The command on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		/// <param name="cancellationToken">The cancellation token for the asynchronous operation.</param>
		/// <returns>The result of the operation, which may have been modified by interceptors.</returns>
		// Token: 0x06000C73 RID: 3187 RVA: 0x0003ABCC File Offset: 0x00038DCC
		public virtual Task<int> NonQueryAsync(DbCommand command, DbCommandInterceptionContext interceptionContext, CancellationToken cancellationToken)
		{
			Check.NotNull<DbCommand>(command, "command");
			Check.NotNull<DbCommandInterceptionContext>(interceptionContext, "interceptionContext");
			return this._internalDispatcher.DispatchAsync<DbCommand, DbCommandInterceptionContext<int>, int>(command, (DbCommand t, DbCommandInterceptionContext<int> c, CancellationToken ct) => t.ExecuteNonQueryAsync(ct), new DbCommandInterceptionContext<int>(interceptionContext).AsAsync(), delegate(IDbCommandInterceptor i, DbCommand t, DbCommandInterceptionContext<int> c)
			{
				i.NonQueryExecuting(t, c);
			}, delegate(IDbCommandInterceptor i, DbCommand t, DbCommandInterceptionContext<int> c)
			{
				i.NonQueryExecuted(t, c);
			}, cancellationToken);
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor.ScalarExecuting(System.Data.Common.DbCommand,System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext{System.Object})" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor.ScalarExecuted(System.Data.Common.DbCommand,System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext{System.Object})" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after making a
		/// call to <see cref="M:System.Data.Common.DbCommand.ExecuteScalarAsync(System.Threading.CancellationToken)" />.
		/// </summary>
		/// <remarks>
		/// Note that the result of executing the command is returned by this method. The result is not available
		/// in the interception context passed into this method since the interception context is cloned before
		/// being passed to interceptors.
		/// </remarks>
		/// <param name="command">The command on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		/// <param name="cancellationToken">The cancellation token for the asynchronous operation.</param>
		/// <returns>The result of the operation, which may have been modified by interceptors.</returns>
		// Token: 0x06000C74 RID: 3188 RVA: 0x0003AC80 File Offset: 0x00038E80
		public virtual Task<object> ScalarAsync(DbCommand command, DbCommandInterceptionContext interceptionContext, CancellationToken cancellationToken)
		{
			Check.NotNull<DbCommand>(command, "command");
			Check.NotNull<DbCommandInterceptionContext>(interceptionContext, "interceptionContext");
			return this._internalDispatcher.DispatchAsync<DbCommand, DbCommandInterceptionContext<object>, object>(command, (DbCommand t, DbCommandInterceptionContext<object> c, CancellationToken ct) => t.ExecuteScalarAsync(ct), new DbCommandInterceptionContext<object>(interceptionContext).AsAsync(), delegate(IDbCommandInterceptor i, DbCommand t, DbCommandInterceptionContext<object> c)
			{
				i.ScalarExecuting(t, c);
			}, delegate(IDbCommandInterceptor i, DbCommand t, DbCommandInterceptionContext<object> c)
			{
				i.ScalarExecuted(t, c);
			}, cancellationToken);
		}

		/// <summary>
		/// Sends <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor.ReaderExecuting(System.Data.Common.DbCommand,System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext{System.Data.Common.DbDataReader})" /> and
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor.ReaderExecuted(System.Data.Common.DbCommand,System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext{System.Data.Common.DbDataReader})" /> to any <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor" />
		/// registered on <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> before/after making a
		/// call to <see cref="M:System.Data.Common.DbCommand.ExecuteReaderAsync(System.Data.CommandBehavior,System.Threading.CancellationToken)" />.
		/// </summary>
		/// <remarks>
		/// Note that the result of executing the command is returned by this method. The result is not available
		/// in the interception context passed into this method since the interception context is cloned before
		/// being passed to interceptors.
		/// </remarks>
		/// <param name="command">The command on which the operation will be executed.</param>
		/// <param name="interceptionContext">Optional information about the context of the call being made.</param>
		/// <param name="cancellationToken">The cancellation token for the asynchronous operation.</param>
		/// <returns>The result of the operation, which may have been modified by interceptors.</returns>
		// Token: 0x06000C75 RID: 3189 RVA: 0x0003AD38 File Offset: 0x00038F38
		public virtual Task<DbDataReader> ReaderAsync(DbCommand command, DbCommandInterceptionContext interceptionContext, CancellationToken cancellationToken)
		{
			Check.NotNull<DbCommand>(command, "command");
			Check.NotNull<DbCommandInterceptionContext>(interceptionContext, "interceptionContext");
			return this._internalDispatcher.DispatchAsync<DbCommand, DbCommandInterceptionContext<DbDataReader>, DbDataReader>(command, (DbCommand t, DbCommandInterceptionContext<DbDataReader> c, CancellationToken ct) => t.ExecuteReaderAsync(c.CommandBehavior, ct), new DbCommandInterceptionContext<DbDataReader>(interceptionContext).AsAsync(), delegate(IDbCommandInterceptor i, DbCommand t, DbCommandInterceptionContext<DbDataReader> c)
			{
				i.ReaderExecuting(t, c);
			}, delegate(IDbCommandInterceptor i, DbCommand t, DbCommandInterceptionContext<DbDataReader> c)
			{
				i.ReaderExecuted(t, c);
			}, cancellationToken);
		}

		/// <inheritdoc />
		// Token: 0x06000C76 RID: 3190 RVA: 0x0003ADCC File Offset: 0x00038FCC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06000C77 RID: 3191 RVA: 0x0003ADD4 File Offset: 0x00038FD4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06000C78 RID: 3192 RVA: 0x0003ADDD File Offset: 0x00038FDD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>
		/// Gets the <see cref="T:System.Type" /> of the current instance.
		/// </summary>
		/// <returns>The exact runtime type of the current instance.</returns>
		// Token: 0x06000C79 RID: 3193 RVA: 0x0003ADE5 File Offset: 0x00038FE5
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x04000346 RID: 838
		private readonly InternalDispatcher<IDbCommandInterceptor> _internalDispatcher = new InternalDispatcher<IDbCommandInterceptor>();
	}
}
