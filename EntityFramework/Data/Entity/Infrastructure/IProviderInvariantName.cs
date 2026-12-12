using System;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Used by <see cref="T:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver" /> and <see cref="T:System.Data.Entity.DbConfiguration" /> when resolving
	/// a provider invariant name from a <see cref="T:System.Data.Common.DbProviderFactory" />.
	/// </summary>
	// Token: 0x0200028A RID: 650
	public interface IProviderInvariantName
	{
		/// <summary>Gets the name of the provider.</summary>
		/// <returns>The name of the provider.</returns>
		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060016C6 RID: 5830
		string Name { get; }
	}
}
