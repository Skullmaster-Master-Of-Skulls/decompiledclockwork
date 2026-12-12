using System;

namespace Microsoft.Data.Edm.Expressions
{
	/// <summary>
	/// Represents an EDM entity set reference expression.
	/// </summary>
	// Token: 0x0200004B RID: 75
	public interface IEdmEntitySetReferenceExpression : IEdmExpression, IEdmElement
	{
		/// <summary>
		/// Gets the referenced entity set.
		/// </summary>
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600011B RID: 283
		IEdmEntitySet ReferencedEntitySet { get; }
	}
}
