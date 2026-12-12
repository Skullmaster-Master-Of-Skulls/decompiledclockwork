using System;
using System.Data.Common;

namespace System.Data.Entity.Infrastructure.Interception
{
	/// <summary>
	/// An object that implements this interface can be registered with <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> to
	/// receive notifications when Entity Framework commits or rollbacks a transaction.
	/// </summary>
	/// <remarks>
	/// Interceptors can also be registered in the config file of the application.
	/// See http://go.microsoft.com/fwlink/?LinkId=260883 for more information about Entity Framework configuration.
	/// </remarks>
	// Token: 0x02000171 RID: 369
	public interface IDbTransactionInterceptor : IDbInterceptor
	{
		/// <summary>
		/// Called before <see cref="P:System.Data.Common.DbTransaction.Connection" /> is retrieved.
		/// </summary>
		/// <param name="transaction">The transaction.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BEF RID: 3055
		void ConnectionGetting(DbTransaction transaction, DbTransactionInterceptionContext<DbConnection> interceptionContext);

		/// <summary>
		/// Called after <see cref="P:System.Data.Common.DbTransaction.Connection" /> is retrieved.
		/// </summary>
		/// <param name="transaction">The transaction.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BF0 RID: 3056
		void ConnectionGot(DbTransaction transaction, DbTransactionInterceptionContext<DbConnection> interceptionContext);

		/// <summary>
		/// Called before <see cref="P:System.Data.Common.DbTransaction.IsolationLevel" /> is retrieved.
		/// </summary>
		/// <param name="transaction">The transaction.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BF1 RID: 3057
		void IsolationLevelGetting(DbTransaction transaction, DbTransactionInterceptionContext<IsolationLevel> interceptionContext);

		/// <summary>
		/// Called after <see cref="P:System.Data.Common.DbTransaction.IsolationLevel" /> is retrieved.
		/// </summary>
		/// <param name="transaction">The transaction.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BF2 RID: 3058
		void IsolationLevelGot(DbTransaction transaction, DbTransactionInterceptionContext<IsolationLevel> interceptionContext);

		/// <summary>
		/// This method is called before <see cref="M:System.Data.Common.DbTransaction.Commit" /> is invoked.
		/// </summary>
		/// <param name="transaction">The transaction being commited.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BF3 RID: 3059
		void Committing(DbTransaction transaction, DbTransactionInterceptionContext interceptionContext);

		/// <summary>
		/// This method is called after <see cref="M:System.Data.Common.DbTransaction.Commit" /> is invoked.
		/// </summary>
		/// <param name="transaction">The transaction that was commited.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BF4 RID: 3060
		void Committed(DbTransaction transaction, DbTransactionInterceptionContext interceptionContext);

		/// <summary>
		/// This method is called before <see cref="M:System.Data.Common.DbTransaction.Dispose" /> is invoked.
		/// </summary>
		/// <param name="transaction">The transaction being disposed.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BF5 RID: 3061
		void Disposing(DbTransaction transaction, DbTransactionInterceptionContext interceptionContext);

		/// <summary>
		/// This method is called after <see cref="M:System.Data.Common.DbTransaction.Dispose" /> is invoked.
		/// </summary>
		/// <param name="transaction">The transaction that was disposed.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BF6 RID: 3062
		void Disposed(DbTransaction transaction, DbTransactionInterceptionContext interceptionContext);

		/// <summary>
		/// This method is called before <see cref="M:System.Data.Common.DbTransaction.Rollback" /> is invoked.
		/// </summary>
		/// <param name="transaction">The transaction being rolled back.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BF7 RID: 3063
		void RollingBack(DbTransaction transaction, DbTransactionInterceptionContext interceptionContext);

		/// <summary>
		/// This method is called after <see cref="M:System.Data.Common.DbTransaction.Rollback" /> is invoked.
		/// </summary>
		/// <param name="transaction">The transaction that was rolled back.</param>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000BF8 RID: 3064
		void RolledBack(DbTransaction transaction, DbTransactionInterceptionContext interceptionContext);
	}
}
