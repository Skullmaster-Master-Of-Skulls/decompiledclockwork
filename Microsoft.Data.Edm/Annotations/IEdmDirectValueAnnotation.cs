using System;

namespace Microsoft.Data.Edm.Annotations
{
	/// <summary>
	/// Represents an EDM annotation with an immediate value.
	/// </summary>
	// Token: 0x0200005F RID: 95
	public interface IEdmDirectValueAnnotation : IEdmNamedElement, IEdmElement
	{
		/// <summary>
		/// Gets the namespace Uri of the annotation.
		/// </summary>
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000181 RID: 385
		string NamespaceUri { get; }

		/// <summary>
		/// Gets the value of this annotation.
		/// </summary>
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000182 RID: 386
		object Value { get; }
	}
}
