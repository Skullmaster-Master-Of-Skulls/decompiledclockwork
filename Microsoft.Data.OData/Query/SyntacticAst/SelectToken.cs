using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Lexical token representing a select operation.
	/// </summary>
	// Token: 0x020000B7 RID: 183
	internal sealed class SelectToken : QueryToken
	{
		/// <summary>
		/// Create a SelectToken given the property-accesses of the select query.
		/// </summary>
		/// <param name="properties">The properties according to which to select the results.</param>
		// Token: 0x06000475 RID: 1141 RVA: 0x0000EAA6 File Offset: 0x0000CCA6
		public SelectToken(IEnumerable<PathSegmentToken> properties)
		{
			this.properties = ((properties != null) ? new ReadOnlyEnumerableForUriParser<PathSegmentToken>(properties) : new ReadOnlyEnumerableForUriParser<PathSegmentToken>(new List<PathSegmentToken>()));
		}

		/// <summary>
		/// The kind of the query token.
		/// </summary>
		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x0000EAC9 File Offset: 0x0000CCC9
		public override QueryTokenKind Kind
		{
			get
			{
				return QueryTokenKind.Select;
			}
		}

		/// <summary>
		/// The properties according to which to select the results.
		/// </summary>
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0000EACD File Offset: 0x0000CCCD
		public IEnumerable<PathSegmentToken> Properties
		{
			get
			{
				return this.properties;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.ISyntacticTreeVisitor`1" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.QueryToken" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		// Token: 0x06000478 RID: 1144 RVA: 0x0000EAD5 File Offset: 0x0000CCD5
		public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
		{
			return visitor.Visit(this);
		}

		/// <summary>
		/// The properties according to which to select the results.
		/// </summary>
		// Token: 0x04000180 RID: 384
		private readonly IEnumerable<PathSegmentToken> properties;
	}
}
