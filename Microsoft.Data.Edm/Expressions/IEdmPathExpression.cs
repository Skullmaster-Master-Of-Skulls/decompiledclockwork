using System;
using System.Collections.Generic;

namespace Microsoft.Data.Edm.Expressions
{
	/// <summary>
	/// Represents an EDM path expression.
	/// </summary>
	// Token: 0x02000084 RID: 132
	public interface IEdmPathExpression : IEdmExpression, IEdmElement
	{
		/// <summary>
		/// Gets the path as a decomposed qualified name. "A.B/C/D.E" is { "A.B", "C", "D.E" }.
		/// </summary>
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600021E RID: 542
		IEnumerable<string> Path { get; }
	}
}
