using System;

namespace Microsoft.Data.Edm.Expressions
{
	/// <summary>
	/// Represents an EDM function reference expression.
	/// </summary>
	// Token: 0x0200004F RID: 79
	public interface IEdmFunctionReferenceExpression : IEdmExpression, IEdmElement
	{
		/// <summary>
		/// Gets the referenced function.
		/// </summary>
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600012D RID: 301
		IEdmFunction ReferencedFunction { get; }
	}
}
