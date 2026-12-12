using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace System.Web.Util
{
	// Token: 0x020001DB RID: 475
	internal static class QueryableUtility
	{
		// Token: 0x0600179D RID: 6045 RVA: 0x00049FF8 File Offset: 0x000481F8
		private static MethodInfo GetQueryableMethod(Expression expression)
		{
			if (expression.NodeType == ExpressionType.Call)
			{
				MethodCallExpression methodCallExpression = (MethodCallExpression)expression;
				if (methodCallExpression.Method.IsStatic && methodCallExpression.Method.DeclaringType == typeof(Queryable))
				{
					return methodCallExpression.Method.GetGenericMethodDefinition();
				}
			}
			return null;
		}

		// Token: 0x0600179E RID: 6046 RVA: 0x0004A04C File Offset: 0x0004824C
		public static bool IsQueryableMethod(Expression expression, string method)
		{
			return QueryableUtility._methods.Where<MethodInfo>((MethodInfo m) => m.Name == method).Contains(QueryableUtility.GetQueryableMethod(expression));
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x0004A088 File Offset: 0x00048288
		public static bool IsOrderingMethod(Expression expression)
		{
			return QueryableUtility._orderMethods.Any<string>((string method) => QueryableUtility.IsQueryableMethod(expression, method));
		}

		// Token: 0x0400171F RID: 5919
		private static readonly string[] _orderMethods = new string[] { "OrderBy", "ThenBy", "OrderByDescending", "ThenByDescending" };

		// Token: 0x04001720 RID: 5920
		private static readonly MethodInfo[] _methods = typeof(Queryable).GetMethods(BindingFlags.Static | BindingFlags.Public);
	}
}
