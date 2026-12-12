using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Represents a mapping from an EDM navigation property to an entity set.
	/// </summary>
	// Token: 0x020000D1 RID: 209
	public interface IEdmNavigationTargetMapping
	{
		/// <summary>
		/// Gets the navigation property.
		/// </summary>
		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000438 RID: 1080
		IEdmNavigationProperty NavigationProperty { get; }

		/// <summary>
		/// Gets the target entity set.
		/// </summary>
		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000439 RID: 1081
		IEdmEntitySet TargetEntitySet { get; }
	}
}
