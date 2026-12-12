using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary>
	/// Contract for providing implementations of more specific lookups needed for parsing OData URIs that are not efficiently answered
	/// by existing APIs in <see cref="T:Microsoft.Data.Edm.IEdmModel" /> and its related interfaces.
	/// </summary>
	// Token: 0x02000131 RID: 305
	public interface IODataUriParserModelExtensions
	{
		/// <summary>
		/// Finds all function imports with the given name which are bindable to an instance of the giving binding type or a more derived type.
		/// </summary>
		/// <param name="bindingType">The binding entity type.</param>
		/// <param name="functionImportName">The name of the function imports to find. May be qualified with an entity container name.</param>
		/// <returns>The function imports that match the search criteria.</returns>
		// Token: 0x060007FD RID: 2045
		IEnumerable<IEdmFunctionImport> FindFunctionImportsByBindingParameterTypeHierarchy(IEdmType bindingType, string functionImportName);

		/// <summary>
		/// Finds an entity set given a name that may be container qualified. If no container name is provided, the default container should be used.
		/// </summary>
		/// <param name="containerQualifiedEntitySetName">The name which might be container qualified. If no container name is provided, the default container should be used.</param>
		/// <returns>The entity set if one was found or null.</returns>
		// Token: 0x060007FE RID: 2046
		IEdmEntitySet FindEntitySetFromContainerQualifiedName(string containerQualifiedEntitySetName);

		/// <summary>
		/// Finds a service operation for the given name.
		/// </summary>
		/// <param name="serviceOperationName">The name of the service operation to find. May be qualified with an entity container name.</param>
		/// <returns>The function import representing a service operation or null if one could not be found with the given name.</returns>
		// Token: 0x060007FF RID: 2047
		IEdmFunctionImport FindServiceOperation(string serviceOperationName);

		/// <summary>
		/// Finds a function or action bound to the specific type with the given name.
		/// </summary>
		/// <param name="bindingType">The binding type.</param>
		/// <param name="functionImportName">The name of the function imports to find. May be qualified with an entity container name.</param>
		/// <param name="nonBindingParameterNamesFromUri">The parameter names of the non-binding parameters, if provided in the request URI.</param>
		/// <returns>The function import that matches the search criteria or null if there was no match.</returns>
		// Token: 0x06000800 RID: 2048
		IEdmFunctionImport FindFunctionImportByBindingParameterType(IEdmType bindingType, string functionImportName, IEnumerable<string> nonBindingParameterNamesFromUri);
	}
}
