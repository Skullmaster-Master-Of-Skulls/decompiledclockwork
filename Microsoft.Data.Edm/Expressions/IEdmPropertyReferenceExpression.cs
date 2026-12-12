using System;

namespace Microsoft.Data.Edm.Expressions
{
	/// <summary>
	/// Represents an EDM property reference expression.
	/// </summary>
	// Token: 0x02000088 RID: 136
	public interface IEdmPropertyReferenceExpression : IEdmExpression, IEdmElement
	{
		/// <summary>
		/// Gets the expression for the structured value containing the referenced property.
		/// </summary>
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000230 RID: 560
		IEdmExpression Base { get; }

		/// <summary>
		/// Gets the referenced property.
		/// </summary>
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000231 RID: 561
		IEdmProperty ReferencedProperty { get; }
	}
}
