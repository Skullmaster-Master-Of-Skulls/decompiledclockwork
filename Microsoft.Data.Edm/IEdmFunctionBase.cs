using System;
using System.Collections.Generic;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Represents the common base type of EDM functions and function imports.
	/// </summary>
	// Token: 0x020000B3 RID: 179
	public interface IEdmFunctionBase : IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
	{
		/// <summary>
		/// Gets the return type of this function.
		/// </summary>
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600032E RID: 814
		IEdmTypeReference ReturnType { get; }

		/// <summary>
		/// Gets the collection of parameters for this function.
		/// </summary>
		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600032F RID: 815
		IEnumerable<IEdmFunctionParameter> Parameters { get; }

		/// <summary>
		/// Searches for a parameter with the given name, and returns null if no such parameter exists.
		/// </summary>
		/// <param name="name">The name of the parameter being found.</param>
		/// <returns>The requested parameter or null if no such parameter exists.</returns>
		// Token: 0x06000330 RID: 816
		IEdmFunctionParameter FindParameter(string name);
	}
}
