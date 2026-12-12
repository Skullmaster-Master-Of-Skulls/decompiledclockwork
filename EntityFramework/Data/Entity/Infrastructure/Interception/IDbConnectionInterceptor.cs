using System;
using System.Data.Common;

namespace System.Data.Entity.Infrastructure.Interception
{
	/// <summary>
	/// An object that implements this interface can be registered with <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> to
	/// receive notifications when Entity Framework performs operations on a <see cref="T:System.Data.Common.DbTransaction" />.
	/// </summary>
	/// <remarks>
	/// Interceptors can also be registered in the config file of the application.
	/// See http://go.microsoft.com/fwlink/?LinkId=260883 for more information about Entity Framework configuration.
	/// </remarks>
	// Token: 0x02000170 RID: 368
	public interface IDbConnectionInterceptor : IDbInterceptor
	{
		/// <summary>
		/// Called before <see cref="M:System.Data.Common.DbConnection.BeginTransaction(System.Data.IsolationLevel)" /> is invoked.
		/// </summary>
		/// <param name="connection">The connection beginning the transaction.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BD7 RID: 3031
		void BeginningTransaction(DbConnection connection, BeginTransactionInterceptionContext interceptionContext);

		/// <summary>
		/// Called after <see cref="M:System.Data.Common.DbConnection.BeginTransaction(System.Data.IsolationLevel)" /> is invoked.
		/// The transaction used by Entity Framework can be changed by setting
		/// <see cref="P:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext`1.Result" />.
		/// </summary>
		/// <param name="connection">The connection that began the transaction.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BD8 RID: 3032
		void BeganTransaction(DbConnection connection, BeginTransactionInterceptionContext interceptionContext);

		/// <summary>
		/// Called before <see cref="M:System.Data.Common.DbConnection.Close" /> is invoked.
		/// </summary>
		/// <param name="connection">The connection being closed.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BD9 RID: 3033
		void Closing(DbConnection connection, DbConnectionInterceptionContext interceptionContext);

		/// <summary>
		/// Called after <see cref="M:System.Data.Common.DbConnection.Close" /> is invoked.
		/// </summary>
		/// <param name="connection">The connection that was closed.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BDA RID: 3034
		void Closed(DbConnection connection, DbConnectionInterceptionContext interceptionContext);

		/// <summary>
		/// Called before <see cref="P:System.Data.Common.DbConnection.ConnectionString" /> is retrieved.
		/// </summary>
		/// <param name="connection">The connection.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BDB RID: 3035
		void ConnectionStringGetting(DbConnection connection, DbConnectionInterceptionContext<string> interceptionContext);

		/// <summary>
		/// Called after <see cref="P:System.Data.Common.DbConnection.ConnectionString" /> is retrieved.
		/// </summary>
		/// <param name="connection">The connection.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BDC RID: 3036
		void ConnectionStringGot(DbConnection connection, DbConnectionInterceptionContext<string> interceptionContext);

		/// <summary>
		/// Called before <see cref="P:System.Data.Common.DbConnection.ConnectionString" /> is set.
		/// </summary>
		/// <param name="connection">The connection.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BDD RID: 3037
		void ConnectionStringSetting(DbConnection connection, DbConnectionPropertyInterceptionContext<string> interceptionContext);

		/// <summary>
		/// Called after <see cref="P:System.Data.Common.DbConnection.ConnectionString" /> is set.
		/// </summary>
		/// <param name="connection">The connection.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BDE RID: 3038
		void ConnectionStringSet(DbConnection connection, DbConnectionPropertyInterceptionContext<string> interceptionContext);

		/// <summary>
		/// Called before <see cref="P:System.Data.Common.DbConnection.ConnectionTimeout" /> is retrieved.
		/// </summary>
		/// <param name="connection">The connection.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BDF RID: 3039
		void ConnectionTimeoutGetting(DbConnection connection, DbConnectionInterceptionContext<int> interceptionContext);

		/// <summary>
		/// Called after <see cref="P:System.Data.Common.DbConnection.ConnectionTimeout" /> is retrieved.
		/// </summary>
		/// <param name="connection">The connection.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BE0 RID: 3040
		void ConnectionTimeoutGot(DbConnection connection, DbConnectionInterceptionContext<int> interceptionContext);

		/// <summary>
		/// Called before <see cref="P:System.Data.Common.DbConnection.Database" /> is retrieved.
		/// </summary>
		/// <param name="connection">The connection.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BE1 RID: 3041
		void DatabaseGetting(DbConnection connection, DbConnectionInterceptionContext<string> interceptionContext);

		/// <summary>
		/// Called after <see cref="P:System.Data.Common.DbConnection.Database" /> is retrieved.
		/// </summary>
		/// <param name="connection">The connection.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BE2 RID: 3042
		void DatabaseGot(DbConnection connection, DbConnectionInterceptionContext<string> interceptionContext);

		/// <summary>
		/// Called before <see cref="P:System.Data.Common.DbConnection.DataSource" /> is retrieved.
		/// </summary>
		/// <param name="connection">The connection.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BE3 RID: 3043
		void DataSourceGetting(DbConnection connection, DbConnectionInterceptionContext<string> interceptionContext);

		/// <summary>
		/// Called after <see cref="P:System.Data.Common.DbConnection.DataSource" /> is retrieved.
		/// </summary>
		/// <param name="connection">The connection.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BE4 RID: 3044
		void DataSourceGot(DbConnection connection, DbConnectionInterceptionContext<string> interceptionContext);

		/// <summary>
		/// Called before <see cref="M:System.ComponentModel.Component.Dispose" /> is invoked.
		/// </summary>
		/// <param name="connection">The connection being disposed.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BE5 RID: 3045
		void Disposing(DbConnection connection, DbConnectionInterceptionContext interceptionContext);

		/// <summary>
		/// Called after <see cref="M:System.ComponentModel.Component.Dispose" /> is invoked.
		/// </summary>
		/// <param name="connection">The connection that was disposed.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BE6 RID: 3046
		void Disposed(DbConnection connection, DbConnectionInterceptionContext interceptionContext);

		/// <summary>
		/// Called before <see cref="M:System.Data.Common.DbConnection.EnlistTransaction(System.Transactions.Transaction)" /> is invoked.
		/// </summary>
		/// <param name="connection">The connection.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BE7 RID: 3047
		void EnlistingTransaction(DbConnection connection, EnlistTransactionInterceptionContext interceptionContext);

		/// <summary>
		/// Called after <see cref="M:System.Data.Common.DbConnection.EnlistTransaction(System.Transactions.Transaction)" /> is invoked.
		/// </summary>
		/// <param name="connection">The connection.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BE8 RID: 3048
		void EnlistedTransaction(DbConnection connection, EnlistTransactionInterceptionContext interceptionContext);

		/// <summary>
		/// Called before <see cref="M:System.Data.Common.DbConnection.Open" /> or its async counterpart is invoked.
		/// </summary>
		/// <param name="connection">The connection being opened.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BE9 RID: 3049
		void Opening(DbConnection connection, DbConnectionInterceptionContext interceptionContext);

		/// <summary>
		/// Called after <see cref="M:System.Data.Common.DbConnection.Open" /> or its async counterpart is invoked.
		/// </summary>
		/// <param name="connection">The connection that was opened.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BEA RID: 3050
		void Opened(DbConnection connection, DbConnectionInterceptionContext interceptionContext);

		/// <summary>
		/// Called before <see cref="P:System.Data.Common.DbConnection.ServerVersion" /> is retrieved.
		/// </summary>
		/// <param name="connection">The connection.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BEB RID: 3051
		void ServerVersionGetting(DbConnection connection, DbConnectionInterceptionContext<string> interceptionContext);

		/// <summary>
		/// Called after <see cref="P:System.Data.Common.DbConnection.ServerVersion" /> is retrieved.
		/// </summary>
		/// <param name="connection">The connection.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BEC RID: 3052
		void ServerVersionGot(DbConnection connection, DbConnectionInterceptionContext<string> interceptionContext);

		/// <summary>
		/// Called before <see cref="P:System.Data.Common.DbConnection.State" /> is retrieved.
		/// </summary>
		/// <param name="connection">The connection.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BED RID: 3053
		void StateGetting(DbConnection connection, DbConnectionInterceptionContext<ConnectionState> interceptionContext);

		/// <summary>
		/// Called after <see cref="P:System.Data.Common.DbConnection.State" /> is retrieved.
		/// </summary>
		/// <param name="connection">The connection.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BEE RID: 3054
		void StateGot(DbConnection connection, DbConnectionInterceptionContext<ConnectionState> interceptionContext);
	}
}
