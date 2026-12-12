using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Lexical token representing an all-properties access.
	/// </summary>
	// Token: 0x020000BB RID: 187
	internal sealed class StarToken : PathToken
	{
		/// <summary>
		/// Create a new StarToken given the NextToken (if any).
		/// </summary>
		/// <param name="nextToken">The NextToken token to access the property on. Pass no if this property has no NextToken.</param>
		// Token: 0x06000486 RID: 1158 RVA: 0x0000EBB1 File Offset: 0x0000CDB1
		public StarToken(QueryToken nextToken)
		{
			this.nextToken = nextToken;
		}

		/// <summary>
		/// The kind of the query token.
		/// </summary>
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x0000EBC0 File Offset: 0x0000CDC0
		public override QueryTokenKind Kind
		{
			get
			{
				return QueryTokenKind.Star;
			}
		}

		/// <summary>
		/// The NextToken token to access the property on.
		/// If this is null, then the property access has no NextToken. That usually means to access the property
		/// on the implicit parameter for the expression, the result on which the expression is being applied.
		/// </summary>
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x0000EBC4 File Offset: 0x0000CDC4
		// (set) Token: 0x06000489 RID: 1161 RVA: 0x0000EBCC File Offset: 0x0000CDCC
		public override QueryToken NextToken
		{
			get
			{
				return this.nextToken;
			}
			set
			{
				this.nextToken = value;
			}
		}

		/// <summary>
		/// the name of this token(inherited from PathToken), which in this case is always "*"
		/// </summary>
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x0000EBD5 File Offset: 0x0000CDD5
		public override string Identifier
		{
			get
			{
				return "*";
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.ISyntacticTreeVisitor`1" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.QueryToken" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		// Token: 0x0600048B RID: 1163 RVA: 0x0000EBDC File Offset: 0x0000CDDC
		public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
		{
			return visitor.Visit(this);
		}

		/// <summary>
		/// The NextToken token to access the property on.
		/// If this is null, then the property access has no NextToken. That usually means to access the property
		/// on the implicit parameter for the expression, the result on which the expression is being applied.
		/// </summary>
		// Token: 0x04000188 RID: 392
		private QueryToken nextToken;
	}
}
