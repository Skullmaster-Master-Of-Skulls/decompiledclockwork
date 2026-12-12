using System;

namespace Microsoft.Data.Edm.Csdl
{
	/// <summary>
	/// Represents whether a vocabulary annotation should be serialized within the element it applies to or in a seperate section of the CSDL.
	/// </summary>
	// Token: 0x020000A9 RID: 169
	public enum EdmVocabularyAnnotationSerializationLocation
	{
		/// <summary>
		/// The annotation should be serialized within the element being annotated.
		/// </summary>
		// Token: 0x0400014A RID: 330
		Inline,
		/// <summary>
		/// The annotation should be serialized in a seperate section.
		/// </summary>
		// Token: 0x0400014B RID: 331
		OutOfLine
	}
}
