using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Represents an EDM function.
	/// </summary>
	// Token: 0x020000DE RID: 222
	public interface IEdmFunction : IEdmFunctionBase, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
	{
		/// <summary>
		/// Gets the defining expression of this function.
		/// </summary>
		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000472 RID: 1138
		string DefiningExpression { get; }
	}
}
