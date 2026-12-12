using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Visitor interface for walking the Path Tree.
	/// </summary>
	// Token: 0x02000030 RID: 48
	internal interface IPathSegmentTokenVisitor
	{
		/// <summary>
		/// Visit an SystemToken
		/// </summary>
		/// <param name="tokenIn">The SystemToken to visit</param>
		// Token: 0x06000139 RID: 313
		void Visit(SystemToken tokenIn);

		/// <summary>
		/// Visit an NonSystemToken
		/// </summary>
		/// <param name="tokenIn">The NonSystemToken to visit</param>
		// Token: 0x0600013A RID: 314
		void Visit(NonSystemToken tokenIn);
	}
}
