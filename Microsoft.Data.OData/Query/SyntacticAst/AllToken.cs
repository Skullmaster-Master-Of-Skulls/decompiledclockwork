using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Lexical token representing the All Query
	/// </summary>
	// Token: 0x0200009D RID: 157
	internal sealed class AllToken : LambdaToken
	{
		/// <summary>
		/// Create a AllToken given the expression, parameter, and parent
		/// </summary>
		/// <param name="expression">The associated expression.</param>
		/// <param name="parameter">The parameter denoting source type.</param>
		/// <param name="parent">The parent token.  Pass null if this property has no parent.</param>
		// Token: 0x060003B3 RID: 947 RVA: 0x0000BD79 File Offset: 0x00009F79
		public AllToken(QueryToken expression, string parameter, QueryToken parent)
			: base(expression, parameter, parent)
		{
		}

		/// <summary>
		/// The kind of the query token.
		/// </summary>
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x0000BD84 File Offset: 0x00009F84
		public override QueryTokenKind Kind
		{
			get
			{
				return QueryTokenKind.All;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.ISyntacticTreeVisitor`1" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.QueryToken" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		// Token: 0x060003B5 RID: 949 RVA: 0x0000BD88 File Offset: 0x00009F88
		public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
		{
			return visitor.Visit(this);
		}
	}
}
