using System;

namespace System.Spatial
{
	/// <summary>Provides access to the geography objects that this object constructs.</summary>
	// Token: 0x0200002E RID: 46
	public interface IGeographyProvider
	{
		/// <summary>Fires when the provider constructs a geography object.</summary>
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000147 RID: 327
		// (remove) Token: 0x06000148 RID: 328
		event Action<Geography> ProduceGeography;

		/// <summary>Gets the geography object that was constructed most recently.</summary>
		/// <returns>The geography object that was constructed.</returns>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000149 RID: 329
		Geography ConstructedGeography { get; }
	}
}
