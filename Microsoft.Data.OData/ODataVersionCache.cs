using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Simple ODataVersion specific cache.
	/// </summary>
	/// <typeparam name="T">The type of the item being cached.</typeparam>
	// Token: 0x0200015D RID: 349
	internal sealed class ODataVersionCache<T>
	{
		/// <summary>
		/// Constructs an instance of the ODataVersionCache.
		/// </summary>
		/// <param name="factory">The method to call to create a new instance of <typeparamref name="T" /> for a given ODataVersion.</param>
		// Token: 0x06000991 RID: 2449 RVA: 0x0001DACC File Offset: 0x0001BCCC
		internal ODataVersionCache(Func<ODataVersion, T> factory)
		{
			this.v1 = new SimpleLazy<T>(() => factory(ODataVersion.V1), true);
			this.v2 = new SimpleLazy<T>(() => factory(ODataVersion.V2), true);
			this.v3 = new SimpleLazy<T>(() => factory(ODataVersion.V3), true);
		}

		/// <summary>
		/// Indexer to get the cached item when given the ODataVersion.
		/// </summary>
		/// <param name="version">The ODataVersion to look up.</param>
		/// <returns>The cached item.</returns>
		// Token: 0x1700024E RID: 590
		internal T this[ODataVersion version]
		{
			get
			{
				switch (version)
				{
				case ODataVersion.V1:
					return this.v1.Value;
				case ODataVersion.V2:
					return this.v2.Value;
				case ODataVersion.V3:
					return this.v3.Value;
				default:
					throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataVersionCache_UnknownVersion));
				}
			}
		}

		/// <summary>
		/// Lazy constructing T for ODataVersion.V1.
		/// </summary>
		// Token: 0x0400037E RID: 894
		private readonly SimpleLazy<T> v1;

		/// <summary>
		/// Lazy constructing T for ODataVersion.V2.
		/// </summary>
		// Token: 0x0400037F RID: 895
		private readonly SimpleLazy<T> v2;

		/// <summary>
		/// Lazy constructing T for ODataVersion.V3.
		/// </summary>
		// Token: 0x04000380 RID: 896
		private readonly SimpleLazy<T> v3;
	}
}
