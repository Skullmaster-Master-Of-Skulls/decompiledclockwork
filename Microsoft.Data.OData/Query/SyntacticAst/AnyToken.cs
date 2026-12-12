using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Lexical token representing the Any Query
	/// </summary>
	// Token: 0x0200009F RID: 159
	internal sealed class AnyToken : LambdaToken
	{
		/// <summary>
		/// Create a AnyToken given the expression, parameter, and parent
		/// </summary>
		/// <param name="expression">The associated expression.</param>
		/// <param name="parameter">The parameter denoting source type.</param>
		/// <param name="parent">The parent token.  Pass null if this property has no parent.</param>
		// Token: 0x060003BB RID: 955 RVA: 0x0000BDCA File Offset: 0x00009FCA
		public AnyToken(QueryToken expression, string parameter, QueryToken parent)
			: base(expression, parameter, parent)
		{
		}

		/// <summary>
		/// The kind of the query token.
		/// </summary>
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0000BDD5 File Offset: 0x00009FD5
		public override QueryTokenKind Kind
		{
			get
			{
				return QueryTokenKind.Any;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.ISyntacticTreeVisitor`1" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.QueryToken" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		// Token: 0x060003BD RID: 957 RVA: 0x0000BDD9 File Offset: 0x00009FD9
		public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
		{
			return visitor.Visit(this);
		}
	}
}
