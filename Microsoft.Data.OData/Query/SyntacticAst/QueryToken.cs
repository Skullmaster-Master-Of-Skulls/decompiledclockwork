using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Base class for all lexical tokens of OData query.
	/// </summary>
	// Token: 0x02000013 RID: 19
	internal abstract class QueryToken : ODataAnnotatable
	{
		/// <summary>
		/// The kind of the query token.
		/// </summary>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000072 RID: 114
		public abstract QueryTokenKind Kind { get; }

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.ISyntacticTreeVisitor`1" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.QueryToken" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		// Token: 0x06000073 RID: 115
		public abstract T Accept<T>(ISyntacticTreeVisitor<T> visitor);

		/// <summary>
		/// Empty list of arguments.
		/// </summary>
		// Token: 0x04000030 RID: 48
		public static readonly QueryToken[] EmptyTokens = new QueryToken[0];
	}
}
