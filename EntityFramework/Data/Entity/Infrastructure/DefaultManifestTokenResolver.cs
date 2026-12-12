using System;
using System.Collections.Concurrent;
using System.Data.Common;
using System.Data.Entity.Core.Common;
using System.Data.Entity.Infrastructure.Interception;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// A default implementation of <see cref="T:System.Data.Entity.Infrastructure.IManifestTokenResolver" /> that uses the
	/// underlying provider to get the manifest token.
	/// Note that to avoid multiple queries, this implementation using caching based on the actual type of
	/// <see cref="T:System.Data.Common.DbConnection" /> instance, the <see cref="P:System.Data.Common.DbConnection.DataSource" /> property,
	/// and the <see cref="P:System.Data.Common.DbConnection.Database" /> property.
	/// </summary>
	// Token: 0x02000285 RID: 645
	public class DefaultManifestTokenResolver : IManifestTokenResolver
	{
		/// <inheritdoc />
		// Token: 0x060016AA RID: 5802 RVA: 0x0006EE04 File Offset: 0x0006D004
		public string ResolveManifestToken(DbConnection connection)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			DbInterceptionContext dbInterceptionContext = new DbInterceptionContext();
			Tuple<Type, string, string> tuple = Tuple.Create<Type, string, string>(connection.GetType(), DbInterception.Dispatch.Connection.GetDataSource(connection, dbInterceptionContext), DbInterception.Dispatch.Connection.GetDatabase(connection, dbInterceptionContext));
			return this._cachedTokens.GetOrAdd(tuple, (Tuple<Type, string, string> k) => DbProviderServices.GetProviderServices(connection).GetProviderManifestTokenChecked(connection));
		}

		// Token: 0x0400080F RID: 2063
		private readonly ConcurrentDictionary<Tuple<Type, string, string>, string> _cachedTokens = new ConcurrentDictionary<Tuple<Type, string, string>, string>();
	}
}
