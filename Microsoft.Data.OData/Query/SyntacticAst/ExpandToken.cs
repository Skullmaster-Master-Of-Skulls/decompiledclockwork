using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Lexical token representing an expand operation.
	/// </summary>
	// Token: 0x02000092 RID: 146
	internal sealed class ExpandToken : QueryToken
	{
		/// <summary>
		/// Create a ExpandToken given the property-accesses of the expand query.
		/// </summary>
		/// <param name="expandTerms">The properties according to which to expand the results.</param>
		// Token: 0x06000373 RID: 883 RVA: 0x0000BA58 File Offset: 0x00009C58
		public ExpandToken(IEnumerable<ExpandTermToken> expandTerms)
		{
			this.expandTerms = new ReadOnlyEnumerableForUriParser<ExpandTermToken>(expandTerms ?? ((IEnumerable<ExpandTermToken>)new ExpandTermToken[0]));
		}

		/// <summary>
		/// The kind of the query token.
		/// </summary>
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000374 RID: 884 RVA: 0x0000BA7B File Offset: 0x00009C7B
		public override QueryTokenKind Kind
		{
			get
			{
				return QueryTokenKind.Expand;
			}
		}

		/// <summary>
		/// The properties according to which to expand in the results.
		/// </summary>
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000375 RID: 885 RVA: 0x0000BA7F File Offset: 0x00009C7F
		public IEnumerable<ExpandTermToken> ExpandTerms
		{
			get
			{
				return this.expandTerms;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.ISyntacticTreeVisitor`1" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.QueryToken" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		// Token: 0x06000376 RID: 886 RVA: 0x0000BA87 File Offset: 0x00009C87
		public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
		{
			return visitor.Visit(this);
		}

		/// <summary>
		/// The properties according to which to expand in the results.
		/// </summary>
		// Token: 0x04000106 RID: 262
		private readonly IEnumerable<ExpandTermToken> expandTerms;
	}
}
