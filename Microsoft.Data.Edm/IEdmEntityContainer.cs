using System;
using System.Collections.Generic;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Represents an EDM entity container.
	/// </summary>
	// Token: 0x020000DA RID: 218
	public interface IEdmEntityContainer : IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
	{
		/// <summary>
		/// Gets a collection of the elements of this entity container.
		/// </summary>
		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000460 RID: 1120
		IEnumerable<IEdmEntityContainerElement> Elements { get; }

		/// <summary>
		/// Searches for an entity set with the given name in this entity container and returns null if no such set exists.
		/// </summary>
		/// <param name="setName">The name of the element being found.</param>
		/// <returns>The requested element, or null if the element does not exist.</returns>
		// Token: 0x06000461 RID: 1121
		IEdmEntitySet FindEntitySet(string setName);

		/// <summary>
		/// Searches for function imports with the given name in this entity container and returns null if no such function import exists.
		/// </summary>
		/// <param name="functionName">The name of the function import being found.</param>
		/// <returns>A group of the requested function imports, or an empty enumerable  if no such function import exists.</returns>
		// Token: 0x06000462 RID: 1122
		IEnumerable<IEdmFunctionImport> FindFunctionImports(string functionName);
	}
}
