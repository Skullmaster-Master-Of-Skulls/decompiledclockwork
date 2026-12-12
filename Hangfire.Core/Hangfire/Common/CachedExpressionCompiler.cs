using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using Hangfire.Common.ExpressionUtil;

namespace Hangfire.Common
{
	/// <summary>
	/// The caching expression tree compiler was copied from MVC core to MVC Futures so that Futures code could benefit
	/// from it and so that it could be exposed as a public API. This is the only public entry point into the system.
	/// See the comments in the ExpressionUtil namespace for more information.
	///
	/// The unit tests for the ExpressionUtil.* types are in the System.Web.Mvc.Test project.
	/// </summary>
	// Token: 0x020000EC RID: 236
	[ExcludeFromCodeCoverage]
	internal static class CachedExpressionCompiler
	{
		/// <summary>
		/// Evaluates an expression (not a LambdaExpression), e.g. 2 + 2.
		/// </summary>
		/// <param name="arg"></param>
		/// <returns>Expression result.</returns>
		// Token: 0x06000654 RID: 1620 RVA: 0x00015F20 File Offset: 0x00014120
		public static object Evaluate(Expression arg)
		{
			if (arg == null)
			{
				throw new ArgumentNullException("arg");
			}
			return CachedExpressionCompiler.Wrap(arg)(null);
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00015F40 File Offset: 0x00014140
		private static Func<object, object> Wrap(Expression arg)
		{
			return CachedExpressionCompiler.Process<object, object>(Expression.Lambda<Func<object, object>>(Expression.Convert(arg, typeof(object)), new ParameterExpression[] { CachedExpressionCompiler.UnusedParameterExpr }));
		}

		// Token: 0x040001FC RID: 508
		private static readonly ParameterExpression UnusedParameterExpr = Expression.Parameter(typeof(object), "_unused");
	}
}
