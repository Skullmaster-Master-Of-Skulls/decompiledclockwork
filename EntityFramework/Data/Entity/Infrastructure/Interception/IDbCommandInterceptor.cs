using System;
using System.Data.Common;

namespace System.Data.Entity.Infrastructure.Interception
{
	/// <summary>
	/// An object that implements this interface can be registered with <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> to
	/// receive notifications when Entity Framework executes commands.
	/// </summary>
	/// <remarks>
	/// Interceptors can also be registered in the config file of the application.
	/// See http://go.microsoft.com/fwlink/?LinkId=260883 for more information about Entity Framework configuration.
	/// </remarks>
	// Token: 0x0200016F RID: 367
	public interface IDbCommandInterceptor : IDbInterceptor
	{
		/// <summary>
		/// This method is called before a call to <see cref="M:System.Data.Common.DbCommand.ExecuteNonQuery" /> or
		/// one of its async counterparts is made.
		/// </summary>
		/// <param name="command">The command being executed.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BD1 RID: 3025
		void NonQueryExecuting(DbCommand command, DbCommandInterceptionContext<int> interceptionContext);

		/// <summary>
		/// This method is called after a call to <see cref="M:System.Data.Common.DbCommand.ExecuteNonQuery" />  or
		/// one of its async counterparts is made. The result used by Entity Framework can be changed by setting
		/// <see cref="P:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1.Result" />.
		/// </summary>
		/// <remarks>
		/// For async operations this method is not called until after the async task has completed
		/// or failed.
		/// </remarks>
		/// <param name="command">The command being executed.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BD2 RID: 3026
		void NonQueryExecuted(DbCommand command, DbCommandInterceptionContext<int> interceptionContext);

		/// <summary>
		/// This method is called before a call to <see cref="M:System.Data.Common.DbCommand.ExecuteReader(System.Data.CommandBehavior)" /> or
		/// one of its async counterparts is made.
		/// </summary>
		/// <param name="command">The command being executed.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BD3 RID: 3027
		void ReaderExecuting(DbCommand command, DbCommandInterceptionContext<DbDataReader> interceptionContext);

		/// <summary>
		/// This method is called after a call to <see cref="M:System.Data.Common.DbCommand.ExecuteReader(System.Data.CommandBehavior)" /> or
		/// one of its async counterparts is made. The result used by Entity Framework can be changed by setting
		/// <see cref="P:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1.Result" />.
		/// </summary>
		/// <remarks>
		/// For async operations this method is not called until after the async task has completed
		/// or failed.
		/// </remarks>
		/// <param name="command">The command being executed.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BD4 RID: 3028
		void ReaderExecuted(DbCommand command, DbCommandInterceptionContext<DbDataReader> interceptionContext);

		/// <summary>
		/// This method is called before a call to <see cref="M:System.Data.Common.DbCommand.ExecuteScalar" /> or
		/// one of its async counterparts is made.
		/// </summary>
		/// <param name="command">The command being executed.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BD5 RID: 3029
		void ScalarExecuting(DbCommand command, DbCommandInterceptionContext<object> interceptionContext);

		/// <summary>
		/// This method is called after a call to <see cref="M:System.Data.Common.DbCommand.ExecuteScalar" /> or
		/// one of its async counterparts is made. The result used by Entity Framework can be changed by setting
		/// <see cref="P:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1.Result" />.
		/// </summary>
		/// <remarks>
		/// For async operations this method is not called until after the async task has completed
		/// or failed.
		/// </remarks>
		/// <param name="command">The command being executed.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BD6 RID: 3030
		void ScalarExecuted(DbCommand command, DbCommandInterceptionContext<object> interceptionContext);
	}
}
