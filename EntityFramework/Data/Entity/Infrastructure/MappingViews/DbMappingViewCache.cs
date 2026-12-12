using System;
using System.Data.Entity.Core.Metadata.Edm;

namespace System.Data.Entity.Infrastructure.MappingViews
{
	/// <summary>
	/// Base abstract class for mapping view cache implementations.
	/// Derived classes must have a parameterless constructor if used with <see cref="T:System.Data.Entity.Infrastructure.MappingViews.DbMappingViewCacheTypeAttribute" />.
	/// </summary>
	// Token: 0x02000191 RID: 401
	public abstract class DbMappingViewCache
	{
		/// <summary>
		/// Gets a hash value computed over the mapping closure.
		/// </summary>
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000D88 RID: 3464
		public abstract string MappingHashValue { get; }

		/// <summary>
		/// Gets a view corresponding to the specified extent.
		/// </summary>
		/// <param name="extent">An <see cref="T:System.Data.Entity.Core.Metadata.Edm.EntitySetBase" /> that specifies the extent.</param>
		/// <returns>A <see cref="T:System.Data.Entity.Infrastructure.MappingViews.DbMappingView" /> that specifies the mapping view, 
		/// or null if the extent is not associated with a mapping view.</returns>
		// Token: 0x06000D89 RID: 3465
		public abstract DbMappingView GetView(EntitySetBase extent);
	}
}
