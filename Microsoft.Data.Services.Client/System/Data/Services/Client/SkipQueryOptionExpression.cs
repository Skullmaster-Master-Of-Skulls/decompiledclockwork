using System;
using System.Diagnostics;
using System.Linq.Expressions;

namespace System.Data.Services.Client
{
	/// <summary>
	/// An resource specific expression representing a skip query option.
	/// </summary>
	// Token: 0x020000D9 RID: 217
	[DebuggerDisplay("SkipQueryOptionExpression {SkipAmount}")]
	internal class SkipQueryOptionExpression : QueryOptionExpression
	{
		/// <summary>
		/// Creates a SkipQueryOption expression
		/// </summary>
		/// <param name="type">the return type of the expression</param>
		/// <param name="skipAmount">the query option value</param>
		// Token: 0x06000709 RID: 1801 RVA: 0x0001CEAD File Offset: 0x0001B0AD
		internal SkipQueryOptionExpression(Type type, ConstantExpression skipAmount)
			: base(type)
		{
			this.skipAmount = skipAmount;
		}

		/// <summary>
		/// The <see cref="T:System.Linq.Expressions.ExpressionType" /> of the <see cref="T:System.Linq.Expressions.Expression" />.
		/// </summary>
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x0001CEBD File Offset: 0x0001B0BD
		public override ExpressionType NodeType
		{
			get
			{
				return (ExpressionType)10004;
			}
		}

		/// <summary>
		/// query option value
		/// </summary>
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x0001CEC4 File Offset: 0x0001B0C4
		internal ConstantExpression SkipAmount
		{
			get
			{
				return this.skipAmount;
			}
		}

		/// <summary>
		/// Composes the <paramref name="previous" /> expression with this one when it's specified multiple times.
		/// </summary>
		/// <param name="previous"><see cref="T:System.Data.Services.Client.QueryOptionExpression" /> to compose.</param>
		/// <returns>
		/// The expression that results from composing the <paramref name="previous" /> expression with this one.
		/// </returns>
		// Token: 0x0600070C RID: 1804 RVA: 0x0001CECC File Offset: 0x0001B0CC
		internal override QueryOptionExpression ComposeMultipleSpecification(QueryOptionExpression previous)
		{
			int num = (int)this.skipAmount.Value;
			int num2 = (int)((SkipQueryOptionExpression)previous).skipAmount.Value;
			return new SkipQueryOptionExpression(this.Type, Expression.Constant(num + num2, typeof(int)));
		}

		/// <summary>amount to skip</summary>
		// Token: 0x04000443 RID: 1091
		private ConstantExpression skipAmount;
	}
}
