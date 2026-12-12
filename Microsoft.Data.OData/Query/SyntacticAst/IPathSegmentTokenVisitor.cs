using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Visitor interface for walking the Path Tree.
	/// </summary>
	/// <typeparam name="T">Return type for the visitor methods on this visitor.</typeparam>
	// Token: 0x0200002F RID: 47
	internal interface IPathSegmentTokenVisitor<T>
	{
		/// <summary>
		/// Visit an SystemToken
		/// </summary>
		/// <param name="tokenIn">The SystemToken to visit</param>
		/// <returns>A user defined class</returns>
		// Token: 0x06000137 RID: 311
		T Visit(SystemToken tokenIn);

		/// <summary>
		/// Visit an NonSystemToken
		/// </summary>
		/// <param name="tokenIn">The NonSystemToken to visit</param>
		/// <returns>A user defined class</returns>
		// Token: 0x06000138 RID: 312
		T Visit(NonSystemToken tokenIn);
	}
}
