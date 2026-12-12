using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Lexical token representing a type segment.
	/// </summary>
	// Token: 0x020000C2 RID: 194
	internal sealed class DottedIdentifierToken : PathToken
	{
		/// <summary>
		/// Create a TypeSegmentQueryToken given the Identifier and the parent (if any)
		/// </summary>
		/// <param name="identifier">The Identifier of the type segment, including the namespace.</param>
		/// <param name="nextToken">The parent segment.</param>
		// Token: 0x060004B1 RID: 1201 RVA: 0x0000FEB7 File Offset: 0x0000E0B7
		public DottedIdentifierToken(string identifier, QueryToken nextToken)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(identifier, "Identifier");
			this.identifier = identifier;
			this.nextToken = nextToken;
		}

		/// <summary>
		/// The kind of the query token.
		/// </summary>
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0000FED8 File Offset: 0x0000E0D8
		public override QueryTokenKind Kind
		{
			get
			{
				return QueryTokenKind.DottedIdentifier;
			}
		}

		/// <summary>
		/// The full name of the type.
		/// </summary>
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x0000FEDC File Offset: 0x0000E0DC
		public override string Identifier
		{
			get
			{
				return this.identifier;
			}
		}

		/// <summary>
		/// The parent.
		/// </summary>
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x0000FEE4 File Offset: 0x0000E0E4
		// (set) Token: 0x060004B5 RID: 1205 RVA: 0x0000FEEC File Offset: 0x0000E0EC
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
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.ISyntacticTreeVisitor`1" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.QueryToken" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		// Token: 0x060004B6 RID: 1206 RVA: 0x0000FEF5 File Offset: 0x0000E0F5
		public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
		{
			return visitor.Visit(this);
		}

		/// <summary>
		/// The Identifier of the type segment.
		/// </summary>
		// Token: 0x04000199 RID: 409
		private readonly string identifier;

		/// <summary>
		/// The parent segment.
		/// </summary>
		// Token: 0x0400019A RID: 410
		private QueryToken nextToken;
	}
}
