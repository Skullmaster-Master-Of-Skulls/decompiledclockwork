using System;
using System.Data.Common;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// A service for obtaining the correct <see cref="T:System.Data.Common.DbProviderFactory" /> from a given
	/// <see cref="T:System.Data.Common.DbConnection" />.
	/// </summary>
	/// <remarks>
	/// On .NET 4.5 the provider is publicly accessible from the connection. On .NET 4 the
	/// default implementation of this service uses some heuristics to find the matching
	/// provider. If these fail then a new implementation of this service can be registered
	/// on <see cref="T:System.Data.Entity.DbConfiguration" /> to provide an appropriate resolution.
	/// </remarks>
	// Token: 0x0200027D RID: 637
	public interface IDbProviderFactoryResolver
	{
		/// <summary>
		/// Returns the <see cref="T:System.Data.Common.DbProviderFactory" /> for the given connection.
		/// </summary>
		/// <param name="connection"> The connection. </param>
		/// <returns> The provider factory for the connection. </returns>
		// Token: 0x06001665 RID: 5733
		DbProviderFactory ResolveProviderFactory(DbConnection connection);
	}
}
