using System;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Infrastructure.Interception
{
	/// <summary>
	/// This is the registration point for <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbInterceptor" /> interceptors. Interceptors
	/// receive notifications when EF performs certain operations such as executing commands against
	/// the database. For example, see <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor" />.
	/// </summary>
	// Token: 0x0200017F RID: 383
	public static class DbInterception
	{
		/// <summary>
		/// Registers a new <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbInterceptor" /> to receive notifications. Note that the interceptor
		/// must implement some interface that extends from <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbInterceptor" /> to be useful.
		/// </summary>
		/// <param name="interceptor">The interceptor to add.</param>
		// Token: 0x06000D17 RID: 3351 RVA: 0x0003BC65 File Offset: 0x00039E65
		public static void Add(IDbInterceptor interceptor)
		{
			Check.NotNull<IDbInterceptor>(interceptor, "interceptor");
			DbInterception._dispatchers.Value.AddInterceptor(interceptor);
		}

		/// <summary>
		/// Removes a registered <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbInterceptor" /> so that it will no longer receive notifications.
		/// If the given interceptor is not registered, then this is a no-op.
		/// </summary>
		/// <param name="interceptor">The interceptor to remove.</param>
		// Token: 0x06000D18 RID: 3352 RVA: 0x0003BC83 File Offset: 0x00039E83
		public static void Remove(IDbInterceptor interceptor)
		{
			Check.NotNull<IDbInterceptor>(interceptor, "interceptor");
			DbInterception._dispatchers.Value.RemoveInterceptor(interceptor);
		}

		/// <summary>
		/// This is the entry point for dispatching to interceptors. This is usually only used internally by
		/// Entity Framework but it is provided publicly so that other code can make sure that registered
		/// interceptors are called when operations are performed on behalf of EF. For example, EF providers
		/// a may make use of this when executing commands.
		/// </summary>
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000D19 RID: 3353 RVA: 0x0003BCA1 File Offset: 0x00039EA1
		public static DbDispatchers Dispatch
		{
			get
			{
				return DbInterception._dispatchers.Value;
			}
		}

		// Token: 0x0400038D RID: 909
		private static readonly Lazy<DbDispatchers> _dispatchers = new Lazy<DbDispatchers>(() => new DbDispatchers());
	}
}
