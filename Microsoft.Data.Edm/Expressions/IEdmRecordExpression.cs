using System;
using System.Collections.Generic;

namespace Microsoft.Data.Edm.Expressions
{
	/// <summary>
	/// Represents an EDM record construction expression.
	/// </summary>
	// Token: 0x02000090 RID: 144
	public interface IEdmRecordExpression : IEdmExpression, IEdmElement
	{
		/// <summary>
		/// Gets the declared type of the record, or null if there is no declared type.
		/// </summary>
		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000259 RID: 601
		IEdmStructuredTypeReference DeclaredType { get; }

		/// <summary>
		/// Gets the constructed property values.
		/// </summary>
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600025A RID: 602
		IEnumerable<IEdmPropertyConstructor> Properties { get; }
	}
}
