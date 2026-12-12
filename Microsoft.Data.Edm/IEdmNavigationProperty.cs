using System;
using System.Collections.Generic;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Represents an EDM navigation property.
	/// </summary>
	// Token: 0x02000176 RID: 374
	public interface IEdmNavigationProperty : IEdmProperty, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
	{
		/// <summary>
		/// Gets the partner of this navigation property.
		/// </summary>
		// Token: 0x17000353 RID: 851
		// (get) Token: 0x0600082F RID: 2095
		IEdmNavigationProperty Partner { get; }

		/// <summary>
		/// Gets the action to execute on the deletion of this end of a bidirectional association.
		/// </summary>
		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000830 RID: 2096
		EdmOnDeleteAction OnDelete { get; }

		/// <summary>
		/// Gets whether this navigation property originates at the principal end of an association.
		/// </summary>
		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000831 RID: 2097
		bool IsPrincipal { get; }

		/// <summary>
		/// Gets the dependent properties of this navigation property, returning null if this is the principal end or if there is no referential constraint.
		/// </summary>
		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000832 RID: 2098
		IEnumerable<IEdmStructuralProperty> DependentProperties { get; }

		/// <summary>
		/// Gets a value indicating whether the navigation target is contained inside the navigation source.
		/// </summary>
		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000833 RID: 2099
		bool ContainsTarget { get; }
	}
}
