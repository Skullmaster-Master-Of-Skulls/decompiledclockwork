using System;

namespace System.Data.Entity.Infrastructure.Interception
{
	/// <summary>
	/// An object that implements this interface can be registered with <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> to
	/// receive notifications when Entity Framework creates <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCommandTree" /> command trees.
	/// </summary>
	/// <remarks>
	/// Interceptors can also be registered in the config file of the application.
	/// See http://go.microsoft.com/fwlink/?LinkId=260883 for more information about Entity Framework configuration.
	/// </remarks>
	// Token: 0x02000186 RID: 390
	public interface IDbCommandTreeInterceptor : IDbInterceptor
	{
		/// <summary>
		/// This method is called after a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCommandTree" /> has been created.
		/// The tree that is used after interception can be changed by setting
		/// <see cref="P:System.Data.Entity.Infrastructure.Interception.DbCommandTreeInterceptionContext.Result" /> while intercepting.
		/// </summary>
		/// <remarks>
		/// Command trees are created for both queries and insert/update/delete commands. However, query
		/// command trees are cached by model which means that command tree creation only happens the
		/// first time a query is executed and this notification will only happen at that time
		/// </remarks>
		/// <param name="interceptionContext">Contextual information associated with the call.</param>
		// Token: 0x06000D5C RID: 3420
		void TreeCreated(DbCommandTreeInterceptionContext interceptionContext);
	}
}
