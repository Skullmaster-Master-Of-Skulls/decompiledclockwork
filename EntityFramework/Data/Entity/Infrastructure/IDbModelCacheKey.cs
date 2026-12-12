using System;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Represents a key value that uniquely identifies an Entity Framework model that has been loaded into memory.
	/// </summary>
	// Token: 0x020002A3 RID: 675
	public interface IDbModelCacheKey
	{
		/// <summary>Determines whether the current cached model key is equal to the specified cached model key.</summary>
		/// <returns>true if the current cached model key is equal to the specified cached model key; otherwise, false.</returns>
		/// <param name="other">The cached model key to compare to the current cached model key. </param>
		// Token: 0x060017EF RID: 6127
		bool Equals(object other);

		/// <summary>Returns the hash function for this cached model key.</summary>
		/// <returns>The hash function for this cached model key.</returns>
		// Token: 0x060017F0 RID: 6128
		int GetHashCode();
	}
}
