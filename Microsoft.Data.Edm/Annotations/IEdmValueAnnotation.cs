using System;
using Microsoft.Data.Edm.Expressions;

namespace Microsoft.Data.Edm.Annotations
{
	/// <summary>
	/// Represents an EDM value annotation.
	/// </summary>
	// Token: 0x020000A0 RID: 160
	public interface IEdmValueAnnotation : IEdmVocabularyAnnotation, IEdmElement
	{
		/// <summary>
		/// Gets the expression producing the value of the annotation.
		/// </summary>
		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060002A2 RID: 674
		IEdmExpression Value { get; }
	}
}
