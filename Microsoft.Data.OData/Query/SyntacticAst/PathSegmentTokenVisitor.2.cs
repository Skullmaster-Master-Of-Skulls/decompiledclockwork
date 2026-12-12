using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Visitor interface for walking the Syntactic Tree.
	/// </summary>
	// Token: 0x02000057 RID: 87
	internal abstract class PathSegmentTokenVisitor : IPathSegmentTokenVisitor
	{
		/// <summary>
		/// Visit an SystemToken
		/// </summary>
		/// <param name="tokenIn">The System token to visit</param>
		// Token: 0x06000238 RID: 568 RVA: 0x00008634 File Offset: 0x00006834
		public virtual void Visit(SystemToken tokenIn)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Visit an NonSystemToken
		/// </summary>
		/// <param name="tokenIn">The System token to visit</param>
		// Token: 0x06000239 RID: 569 RVA: 0x0000863B File Offset: 0x0000683B
		public virtual void Visit(NonSystemToken tokenIn)
		{
			throw new NotImplementedException();
		}
	}
}
