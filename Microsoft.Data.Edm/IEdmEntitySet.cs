using System;
using System.Collections.Generic;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Represents an EDM entity set.
	/// </summary>
	// Token: 0x020000DC RID: 220
	public interface IEdmEntitySet : IEdmEntityContainerElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
	{
		/// <summary>
		/// Gets the entity type contained in this entity set.
		/// </summary>
		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000469 RID: 1129
		IEdmEntityType ElementType { get; }

		/// <summary>
		/// Gets the navigation targets of this entity set.
		/// </summary>
		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x0600046A RID: 1130
		IEnumerable<IEdmNavigationTargetMapping> NavigationTargets { get; }

		/// <summary>
		/// Finds the entity set that a navigation property targets.
		/// </summary>
		/// <param name="navigationProperty">The navigation property.</param>
		/// /// <returns>The entity set that the navigation propertion targets, or null if no such entity set exists.</returns>
		// Token: 0x0600046B RID: 1131
		IEdmEntitySet FindNavigationTarget(IEdmNavigationProperty navigationProperty);
	}
}
