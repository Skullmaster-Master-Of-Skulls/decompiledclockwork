using System;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Implement this interface on your context to use custom logic to calculate the key used to lookup an already created model in the cache.
	/// This interface allows you to have a single context type that can be used with different models in the same AppDomain, 
	/// or multiple context types that use the same model.
	/// </summary>
	// Token: 0x02000289 RID: 649
	public interface IDbModelCacheKeyProvider
	{
		/// <summary>Gets the cached key associated with the provider.</summary>
		/// <returns>The cached key associated with the provider.</returns>
		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060016C5 RID: 5829
		string CacheKey { get; }
	}
}
