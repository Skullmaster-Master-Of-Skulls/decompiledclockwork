using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Visitor interface for walking the Syntactic Tree.
	/// </summary>
	/// <typeparam name="T">Generic type produced by the visitor.</typeparam>
	// Token: 0x02000054 RID: 84
	internal abstract class PathSegmentTokenVisitor<T> : IPathSegmentTokenVisitor<T>
	{
		/// <summary>
		/// Visit an SystemToken
		/// </summary>
		/// <param name="tokenIn">The System token to visit</param>
		/// <returns>A user defined class</returns>
		// Token: 0x0600022C RID: 556 RVA: 0x000084CA File Offset: 0x000066CA
		public virtual T Visit(SystemToken tokenIn)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Visit an NonSystemToken
		/// </summary>
		/// <param name="tokenIn">The System token to visit</param>
		/// <returns>A user defined class</returns>
		// Token: 0x0600022D RID: 557 RVA: 0x000084D1 File Offset: 0x000066D1
		public virtual T Visit(NonSystemToken tokenIn)
		{
			throw new NotImplementedException();
		}
	}
}
