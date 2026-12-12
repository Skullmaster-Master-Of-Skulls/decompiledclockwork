using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Common base interface for all named children of EDM schemata.
	/// </summary>
	// Token: 0x0200002E RID: 46
	public interface IEdmSchemaElement : IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
	{
		/// <summary>
		/// Gets the kind of this schema element.
		/// </summary>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000096 RID: 150
		EdmSchemaElementKind SchemaElementKind { get; }

		/// <summary>
		/// Gets the namespace this schema element belongs to.
		/// </summary>
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000097 RID: 151
		string Namespace { get; }
	}
}
