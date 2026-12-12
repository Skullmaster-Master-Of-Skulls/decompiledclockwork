using System;

namespace Microsoft.Data.Edm.Expressions
{
	/// <summary>
	/// Represents an EDM parameter reference expression.
	/// </summary>
	// Token: 0x02000082 RID: 130
	public interface IEdmParameterReferenceExpression : IEdmExpression, IEdmElement
	{
		/// <summary>
		/// Gets the referenced parameter.
		/// </summary>
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000215 RID: 533
		IEdmFunctionParameter ReferencedParameter { get; }
	}
}
