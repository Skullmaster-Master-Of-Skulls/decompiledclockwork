using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Represents an EDM structural (i.e. non-navigation) property.
	/// </summary>
	// Token: 0x0200008D RID: 141
	public interface IEdmStructuralProperty : IEdmProperty, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
	{
		/// <summary>
		/// Gets the default value of this property.
		/// </summary>
		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600024C RID: 588
		string DefaultValueString { get; }

		/// <summary>
		/// Gets the concurrency mode of this property.
		/// </summary>
		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600024D RID: 589
		EdmConcurrencyMode ConcurrencyMode { get; }
	}
}
