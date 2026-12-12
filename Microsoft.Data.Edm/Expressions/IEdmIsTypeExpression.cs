using System;

namespace Microsoft.Data.Edm.Expressions
{
	/// <summary>
	/// Represents an EDM type test expression.
	/// </summary>
	// Token: 0x02000059 RID: 89
	public interface IEdmIsTypeExpression : IEdmExpression, IEdmElement
	{
		/// <summary>
		/// Gets the expression whose type is to be tested.
		/// </summary>
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000161 RID: 353
		IEdmExpression Operand { get; }

		/// <summary>
		/// Gets the type to be tested against.
		/// </summary>
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000162 RID: 354
		IEdmTypeReference Type { get; }
	}
}
