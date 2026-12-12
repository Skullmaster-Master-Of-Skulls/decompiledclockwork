using System;
using System.Data.Entity.Core.Mapping;

namespace System.Data.Entity.Infrastructure.MappingViews
{
	/// <summary>
	/// Specifies the means to create concrete <see cref="T:System.Data.Entity.Infrastructure.MappingViews.DbMappingViewCache" /> instances.
	/// </summary>
	// Token: 0x02000192 RID: 402
	public abstract class DbMappingViewCacheFactory
	{
		/// <summary>
		/// Creates a generated view cache instance for the container mapping specified by
		/// the names of the mapped containers.
		/// </summary>
		/// <param name="conceptualModelContainerName">The name of a container in the conceptual model.</param>
		/// <param name="storeModelContainerName">The name of a container in the store model.</param>
		/// <returns>
		/// A <see cref="T:System.Data.Entity.Infrastructure.MappingViews.DbMappingViewCache" /> that specifies the generated view cache.
		/// </returns>
		// Token: 0x06000D8B RID: 3467
		public abstract DbMappingViewCache Create(string conceptualModelContainerName, string storeModelContainerName);

		// Token: 0x06000D8C RID: 3468 RVA: 0x0003D0A3 File Offset: 0x0003B2A3
		internal DbMappingViewCache Create(EntityContainerMapping mapping)
		{
			return this.Create(mapping.EdmEntityContainer.Name, mapping.StorageEntityContainer.Name);
		}
	}
}
