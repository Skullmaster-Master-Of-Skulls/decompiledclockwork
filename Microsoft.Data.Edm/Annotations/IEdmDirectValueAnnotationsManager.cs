using System;
using System.Collections.Generic;

namespace Microsoft.Data.Edm.Annotations
{
	/// <summary>
	/// Manages getting and setting direct value annotations on EDM elements.
	/// </summary>
	// Token: 0x02000048 RID: 72
	public interface IEdmDirectValueAnnotationsManager
	{
		/// <summary>
		/// Gets annotations associated with an element.
		/// </summary>
		/// <param name="element">The annotated element.</param>
		/// <returns>The direct value annotations for the element.</returns>
		// Token: 0x06000104 RID: 260
		IEnumerable<IEdmDirectValueAnnotation> GetDirectValueAnnotations(IEdmElement element);

		/// <summary>
		/// Sets an annotation value for an EDM element. If the value is null, no annotation is added and an existing annotation with the same name is removed.
		/// </summary>
		/// <param name="element">The annotated element.</param>
		/// <param name="namespaceName">Namespace that the annotation belongs to.</param>
		/// <param name="localName">Name of the annotation within the namespace.</param>
		/// <param name="value">The value of the annotation.</param>
		// Token: 0x06000105 RID: 261
		void SetAnnotationValue(IEdmElement element, string namespaceName, string localName, object value);

		/// <summary>
		/// Sets a set of annotation values. If a supplied value is null, no annotation is added and an existing annotation with the same name is removed.
		/// </summary>
		/// <param name="annotations">The annotations to set</param>
		// Token: 0x06000106 RID: 262
		void SetAnnotationValues(IEnumerable<IEdmDirectValueAnnotationBinding> annotations);

		/// <summary>
		/// Retrieves an annotation value for an EDM element. Returns null if no annotation with the given name exists for the given element.
		/// </summary>
		/// <param name="element">The annotated element.</param>
		/// <param name="namespaceName">Namespace that the annotation belongs to.</param>
		/// <param name="localName">Local name of the annotation.</param>
		/// <returns>Returns the annotation value that corresponds to the provided name. Returns null if no annotation with the given name exists for the given element. </returns>
		// Token: 0x06000107 RID: 263
		object GetAnnotationValue(IEdmElement element, string namespaceName, string localName);

		/// <summary>
		/// Retrieves a set of annotation values. For each requested value, returns null if no annotation with the given name exists for the given element.
		/// </summary>
		/// <param name="annotations">The set of requested annotations</param>
		/// <returns>Returns values that correspond to the provided annotations. A value is null if no annotation with the given name exists for the given element.</returns>
		// Token: 0x06000108 RID: 264
		object[] GetAnnotationValues(IEnumerable<IEdmDirectValueAnnotationBinding> annotations);
	}
}
