using System;
using Microsoft.Data.Edm.Expressions;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Represents an EDM function import.
	/// </summary>
	// Token: 0x020000B6 RID: 182
	public interface IEdmFunctionImport : IEdmFunctionBase, IEdmEntityContainerElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
	{
		/// <summary>
		/// Gets a value indicating whether this function import has side-effects.
		/// <see cref="P:Microsoft.Data.Edm.IEdmFunctionImport.IsSideEffecting" /> cannot be set to true if <see cref="P:Microsoft.Data.Edm.IEdmFunctionImport.IsComposable" /> is set to true.
		/// </summary>
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000342 RID: 834
		bool IsSideEffecting { get; }

		/// <summary>
		/// Gets a value indicating whether this functon import can be composed inside expressions.
		/// <see cref="P:Microsoft.Data.Edm.IEdmFunctionImport.IsComposable" /> cannot be set to true if <see cref="P:Microsoft.Data.Edm.IEdmFunctionImport.IsSideEffecting" /> is set to true.
		/// </summary>
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000343 RID: 835
		bool IsComposable { get; }

		/// <summary>
		/// Gets a value indicating whether this function import can be used as an extension method for the type of the first parameter of this function import.
		/// </summary>
		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000344 RID: 836
		bool IsBindable { get; }

		/// <summary>
		/// Gets the entity set containing entities returned by this function import.
		/// </summary>
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000345 RID: 837
		IEdmExpression EntitySet { get; }
	}
}
