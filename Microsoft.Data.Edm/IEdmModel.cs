using System;
using System.Collections.Generic;
using Microsoft.Data.Edm.Annotations;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Semantic representation of an EDM model.
	/// </summary>
	/// <remarks>
	/// This interface, and all interfaces reachable from it, preserve certain invariants:
	///    -- The backing implementation of an element can be loaded or created on demand.
	///    -- No direct element mutation occurs through the interfaces.
	/// </remarks>
	// Token: 0x02000173 RID: 371
	public interface IEdmModel : IEdmElement
	{
		/// <summary>
		/// Gets the collection of schema elements that are contained in this model.
		/// </summary>
		// Token: 0x17000348 RID: 840
		// (get) Token: 0x0600080B RID: 2059
		IEnumerable<IEdmSchemaElement> SchemaElements { get; }

		/// <summary>
		/// Gets the collection of vocabulary annotations that are contained in this model.
		/// </summary>
		// Token: 0x17000349 RID: 841
		// (get) Token: 0x0600080C RID: 2060
		IEnumerable<IEdmVocabularyAnnotation> VocabularyAnnotations { get; }

		/// <summary>
		/// Gets the collection of models referred to by this model.
		/// </summary>
		// Token: 0x1700034A RID: 842
		// (get) Token: 0x0600080D RID: 2061
		IEnumerable<IEdmModel> ReferencedModels { get; }

		/// <summary>
		/// Gets the model's annotations manager.
		/// </summary>
		// Token: 0x1700034B RID: 843
		// (get) Token: 0x0600080E RID: 2062
		IEdmDirectValueAnnotationsManager DirectValueAnnotationsManager { get; }

		/// <summary>
		/// Searches for an entity container with the given name in this model and returns null if no such entity container exists.
		/// </summary>
		/// <param name="name">The name of the entity container being found.</param>
		/// <returns>The requested entity container, or null if no such entity container exists.</returns>
		// Token: 0x0600080F RID: 2063
		IEdmEntityContainer FindDeclaredEntityContainer(string name);

		/// <summary>
		/// Searches for a type with the given name in this model and returns null if no such type exists.
		/// </summary>
		/// <param name="qualifiedName">The qualified name of the type being found.</param>
		/// <returns>The requested type, or null if no such type exists.</returns>
		// Token: 0x06000810 RID: 2064
		IEdmSchemaType FindDeclaredType(string qualifiedName);

		/// <summary>
		/// Searches for functions with the given name in this model and returns an empty enumerable if no such function exists.
		/// </summary>
		/// <param name="qualifiedName">The qualified name of the function being found.</param>
		/// <returns>A set of functions sharing the specified qualified name, or an empty enumerable if no such function exists.</returns>
		// Token: 0x06000811 RID: 2065
		IEnumerable<IEdmFunction> FindDeclaredFunctions(string qualifiedName);

		/// <summary>
		/// Searches for a value term with the given name in this model and returns null if no such value term exists.
		/// </summary>
		/// <param name="qualifiedName">The qualified name of the value term being found.</param>
		/// <returns>The requested value term, or null if no such value term exists.</returns>
		// Token: 0x06000812 RID: 2066
		IEdmValueTerm FindDeclaredValueTerm(string qualifiedName);

		/// <summary>
		/// Searches for vocabulary annotations specified by this model.
		/// </summary>
		/// <param name="element">The annotated element.</param>
		/// <returns>The vocabulary annotations for the element.</returns>
		// Token: 0x06000813 RID: 2067
		IEnumerable<IEdmVocabularyAnnotation> FindDeclaredVocabularyAnnotations(IEdmVocabularyAnnotatable element);

		/// <summary>
		/// Finds a list of types that derive directly from the supplied type.
		/// </summary>
		/// <param name="baseType">The base type that derived types are being searched for.</param>
		/// <returns>A list of types from this model that derive directly from the given type.</returns>
		// Token: 0x06000814 RID: 2068
		IEnumerable<IEdmStructuredType> FindDirectlyDerivedTypes(IEdmStructuredType baseType);
	}
}
