using System;

namespace Microsoft.Data.Edm.Annotations
{
	/// <summary>
	/// Represents an EDM vocabulary annotation.
	/// </summary>
	// Token: 0x0200009C RID: 156
	public interface IEdmVocabularyAnnotation : IEdmElement
	{
		/// <summary>
		/// Gets the qualifier used to discriminate between multiple bindings of the same property or type.
		/// </summary>
		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000286 RID: 646
		string Qualifier { get; }

		/// <summary>
		/// Gets the term bound by the annotation.
		/// </summary>
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000287 RID: 647
		IEdmTerm Term { get; }

		/// <summary>
		/// Gets the element the annotation applies to.
		/// </summary>
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000288 RID: 648
		IEdmVocabularyAnnotatable Target { get; }
	}
}
