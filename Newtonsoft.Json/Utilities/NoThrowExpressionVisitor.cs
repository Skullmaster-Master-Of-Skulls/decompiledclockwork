using System;
using System.Linq.Expressions;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000049 RID: 73
	internal class NoThrowExpressionVisitor : ExpressionVisitor
	{
		// Token: 0x060004D6 RID: 1238 RVA: 0x00014EB3 File Offset: 0x000130B3
		protected override Expression VisitConditional(ConditionalExpression node)
		{
			if (node.IfFalse.NodeType == ExpressionType.Throw)
			{
				return Expression.Condition(node.Test, node.IfTrue, Expression.Constant(NoThrowExpressionVisitor.ErrorResult));
			}
			return base.VisitConditional(node);
		}

		// Token: 0x040001B2 RID: 434
		internal static readonly object ErrorResult = new object();
	}
}
