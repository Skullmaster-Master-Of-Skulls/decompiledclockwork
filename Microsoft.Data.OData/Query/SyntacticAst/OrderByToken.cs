using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Lexical token representing an order by operation.
	/// </summary>
	// Token: 0x020000D1 RID: 209
	internal sealed class OrderByToken : QueryToken
	{
		/// <summary>
		/// Create a new OrderByToken given the expression and direction
		/// </summary>
		/// <param name="expression">The expression according to which to order the results.</param>
		/// <param name="direction">The direction of the ordering.</param>
		// Token: 0x0600051A RID: 1306 RVA: 0x000119F0 File Offset: 0x0000FBF0
		public OrderByToken(QueryToken expression, OrderByDirection direction)
		{
			ExceptionUtils.CheckArgumentNotNull<QueryToken>(expression, "expression");
			this.expression = expression;
			this.direction = direction;
		}

		/// <summary>
		/// The kind of the query token.
		/// </summary>
		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x00011A11 File Offset: 0x0000FC11
		public override QueryTokenKind Kind
		{
			get
			{
				return QueryTokenKind.OrderBy;
			}
		}

		/// <summary>
		/// The direction of the ordering.
		/// </summary>
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x00011A14 File Offset: 0x0000FC14
		public OrderByDirection Direction
		{
			get
			{
				return this.direction;
			}
		}

		/// <summary>
		/// The expression according to which to order the results.
		/// </summary>
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x00011A1C File Offset: 0x0000FC1C
		public QueryToken Expression
		{
			get
			{
				return this.expression;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.ISyntacticTreeVisitor`1" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.QueryToken" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		// Token: 0x0600051E RID: 1310 RVA: 0x00011A24 File Offset: 0x0000FC24
		public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// The direction of the ordering.
		/// </summary>
		// Token: 0x040001E0 RID: 480
		private readonly OrderByDirection direction;

		/// <summary>
		/// The expression according to which to order the results.
		/// </summary>
		// Token: 0x040001E1 RID: 481
		private readonly QueryToken expression;
	}
}
