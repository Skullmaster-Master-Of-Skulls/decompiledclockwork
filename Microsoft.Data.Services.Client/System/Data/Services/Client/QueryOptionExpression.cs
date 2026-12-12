using System;
using System.Linq.Expressions;

namespace System.Data.Services.Client
{
	/// <summary>
	/// An resource specific expression representing a query option.
	/// </summary>
	// Token: 0x020000BA RID: 186
	internal abstract class QueryOptionExpression : Expression
	{
		/// <summary>
		/// Creates a QueryOptionExpression expression
		/// </summary>
		/// <param name="type">the return type of the expression</param>
		// Token: 0x0600060B RID: 1547 RVA: 0x0001742C File Offset: 0x0001562C
		internal QueryOptionExpression(Type type)
		{
			this.type = type;
		}

		/// <summary>
		/// The <see cref="P:System.Data.Services.Client.QueryOptionExpression.Type" /> of the value represented by this <see cref="T:System.Linq.Expressions.Expression" />.
		/// </summary>
		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x0001743B File Offset: 0x0001563B
		public override Type Type
		{
			get
			{
				return this.type;
			}
		}

		/// <summary>
		/// Composes the <paramref name="previous" /> expression with this one when it's specified multiple times.
		/// </summary>
		/// <param name="previous"><see cref="T:System.Data.Services.Client.QueryOptionExpression" /> to compose.</param>
		/// <returns>
		/// The expression that results from composing the <paramref name="previous" /> expression with this one.
		/// </returns>
		// Token: 0x0600060D RID: 1549 RVA: 0x00017443 File Offset: 0x00015643
		internal virtual QueryOptionExpression ComposeMultipleSpecification(QueryOptionExpression previous)
		{
			return this;
		}

		/// <summary>The CLR type this node will evaluate into.</summary>
		// Token: 0x04000334 RID: 820
		private Type type;
	}
}
