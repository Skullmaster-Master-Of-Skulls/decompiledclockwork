using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace Hangfire.Common.ExpressionUtil
{
	// Token: 0x02000104 RID: 260
	[ExcludeFromCodeCoverage]
	internal sealed class HoistingExpressionVisitor<TIn, TOut> : ExpressionVisitor
	{
		// Token: 0x060006DC RID: 1756 RVA: 0x00016FD8 File Offset: 0x000151D8
		private HoistingExpressionVisitor()
		{
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00016FE0 File Offset: 0x000151E0
		public static Expression<Hoisted<TIn, TOut>> Hoist(Expression<Func<TIn, TOut>> expr)
		{
			return Expression.Lambda<Hoisted<TIn, TOut>>(new HoistingExpressionVisitor<TIn, TOut>().Visit(expr.Body), new ParameterExpression[]
			{
				expr.Parameters[0],
				HoistingExpressionVisitor<TIn, TOut>._hoistedConstantsParamExpr
			});
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00017024 File Offset: 0x00015224
		protected override Expression VisitConstant(ConstantExpression node)
		{
			Expression hoistedConstantsParamExpr = HoistingExpressionVisitor<TIn, TOut>._hoistedConstantsParamExpr;
			string text = "Item";
			Expression[] array = new Expression[1];
			int num = 0;
			int numConstantsProcessed = this._numConstantsProcessed;
			this._numConstantsProcessed = numConstantsProcessed + 1;
			array[num] = Expression.Constant(numConstantsProcessed);
			return Expression.Convert(Expression.Property(hoistedConstantsParamExpr, text, array), node.Type);
		}

		// Token: 0x0400021E RID: 542
		private static readonly ParameterExpression _hoistedConstantsParamExpr = Expression.Parameter(typeof(List<object>), "hoistedConstants");

		// Token: 0x0400021F RID: 543
		private int _numConstantsProcessed;
	}
}
