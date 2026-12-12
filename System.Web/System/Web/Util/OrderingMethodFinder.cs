using System;
using System.Linq.Expressions;

namespace System.Web.Util
{
	// Token: 0x020001D7 RID: 471
	internal sealed class OrderingMethodFinder : ExpressionVisitor
	{
		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x0600178D RID: 6029 RVA: 0x00049D4B File Offset: 0x00047F4B
		// (set) Token: 0x0600178E RID: 6030 RVA: 0x00049D53 File Offset: 0x00047F53
		private bool OrderingMethodFound { get; set; }

		// Token: 0x0600178F RID: 6031 RVA: 0x00049D5C File Offset: 0x00047F5C
		protected override Expression VisitMethodCall(MethodCallExpression node)
		{
			if (this.isTopLevelMethodCall && QueryableUtility.IsOrderingMethod(node))
			{
				this.OrderingMethodFound = true;
			}
			this.isTopLevelMethodCall = false;
			Expression expression = base.VisitMethodCall(node);
			this.isTopLevelMethodCall = true;
			return expression;
		}

		// Token: 0x06001790 RID: 6032 RVA: 0x00049D98 File Offset: 0x00047F98
		internal static bool OrderMethodExists(Expression expression)
		{
			OrderingMethodFinder orderingMethodFinder = new OrderingMethodFinder();
			orderingMethodFinder.OrderingMethodFound = false;
			orderingMethodFinder.Visit(expression);
			return orderingMethodFinder.OrderingMethodFound;
		}

		// Token: 0x0400171A RID: 5914
		private bool isTopLevelMethodCall = true;
	}
}
