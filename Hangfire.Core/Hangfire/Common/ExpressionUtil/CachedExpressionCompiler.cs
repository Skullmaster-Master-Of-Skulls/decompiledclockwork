using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;

namespace Hangfire.Common.ExpressionUtil
{
	// Token: 0x020000FB RID: 251
	[ExcludeFromCodeCoverage]
	internal static class CachedExpressionCompiler
	{
		// Token: 0x0600069A RID: 1690 RVA: 0x00016770 File Offset: 0x00014970
		public static Func<TModel, TValue> Process<TModel, TValue>(Expression<Func<TModel, TValue>> lambdaExpression)
		{
			return CachedExpressionCompiler.Compiler<TModel, TValue>.Compile(lambdaExpression);
		}

		// Token: 0x020001D7 RID: 471
		private static class Compiler<TIn, TOut>
		{
			// Token: 0x06000C48 RID: 3144 RVA: 0x00025768 File Offset: 0x00023968
			public static Func<TIn, TOut> Compile(Expression<Func<TIn, TOut>> expr)
			{
				Func<TIn, TOut> func;
				if ((func = CachedExpressionCompiler.Compiler<TIn, TOut>.CompileFromIdentityFunc(expr)) == null && (func = CachedExpressionCompiler.Compiler<TIn, TOut>.CompileFromConstLookup(expr)) == null && (func = CachedExpressionCompiler.Compiler<TIn, TOut>.CompileFromMemberAccess(expr)) == null)
				{
					func = CachedExpressionCompiler.Compiler<TIn, TOut>.CompileFromFingerprint(expr) ?? CachedExpressionCompiler.Compiler<TIn, TOut>.CompileSlow(expr);
				}
				return func;
			}

			// Token: 0x06000C49 RID: 3145 RVA: 0x000257A4 File Offset: 0x000239A4
			private static Func<TIn, TOut> CompileFromConstLookup(Expression<Func<TIn, TOut>> expr)
			{
				ConstantExpression constantExpression = expr.Body as ConstantExpression;
				if (constantExpression != null)
				{
					TOut constantValue = (TOut)((object)constantExpression.Value);
					return (TIn _) => constantValue;
				}
				return null;
			}

			// Token: 0x06000C4A RID: 3146 RVA: 0x000257EC File Offset: 0x000239EC
			private static Func<TIn, TOut> CompileFromIdentityFunc(Expression<Func<TIn, TOut>> expr)
			{
				if (expr.Body == expr.Parameters[0])
				{
					Func<TIn, TOut> func;
					if ((func = CachedExpressionCompiler.Compiler<TIn, TOut>._identityFunc) == null)
					{
						func = (CachedExpressionCompiler.Compiler<TIn, TOut>._identityFunc = expr.Compile());
					}
					return func;
				}
				return null;
			}

			// Token: 0x06000C4B RID: 3147 RVA: 0x00025830 File Offset: 0x00023A30
			private static Func<TIn, TOut> CompileFromFingerprint(Expression<Func<TIn, TOut>> expr)
			{
				List<object> capturedConstants;
				ExpressionFingerprintChain fingerprintChain = FingerprintingExpressionVisitor.GetFingerprintChain(expr, out capturedConstants);
				if (fingerprintChain != null)
				{
					Hoisted<TIn, TOut> del = CachedExpressionCompiler.Compiler<TIn, TOut>._fingerprintedCache.GetOrAdd(fingerprintChain, (ExpressionFingerprintChain _) => HoistingExpressionVisitor<TIn, TOut>.Hoist(expr).Compile());
					return (TIn model) => del(model, capturedConstants);
				}
				return null;
			}

			// Token: 0x06000C4C RID: 3148 RVA: 0x000258A4 File Offset: 0x00023AA4
			private static Func<TIn, TOut> CompileFromMemberAccess(Expression<Func<TIn, TOut>> expr)
			{
				MemberExpression memberExpr = expr.Body as MemberExpression;
				if (memberExpr != null)
				{
					if (memberExpr.Expression == expr.Parameters[0] || memberExpr.Expression == null)
					{
						return CachedExpressionCompiler.Compiler<TIn, TOut>._simpleMemberAccessDict.GetOrAdd(memberExpr.Member, (MemberInfo _) => expr.Compile());
					}
					ConstantExpression constantExpression = memberExpr.Expression as ConstantExpression;
					if (constantExpression != null)
					{
						Func<object, TOut> del = CachedExpressionCompiler.Compiler<TIn, TOut>._constMemberAccessDict.GetOrAdd(memberExpr.Member, delegate(MemberInfo _)
						{
							ParameterExpression parameterExpression = Expression.Parameter(typeof(object), "capturedLocal");
							UnaryExpression unaryExpression = Expression.Convert(parameterExpression, memberExpr.Member.DeclaringType);
							return Expression.Lambda<Func<object, TOut>>(memberExpr.Update(unaryExpression), new ParameterExpression[] { parameterExpression }).Compile();
						});
						object capturedLocal = constantExpression.Value;
						return (TIn _) => del(capturedLocal);
					}
				}
				return null;
			}

			// Token: 0x06000C4D RID: 3149 RVA: 0x00025994 File Offset: 0x00023B94
			private static Func<TIn, TOut> CompileSlow(Expression<Func<TIn, TOut>> expr)
			{
				return expr.Compile();
			}

			// Token: 0x04000405 RID: 1029
			private static Func<TIn, TOut> _identityFunc;

			// Token: 0x04000406 RID: 1030
			private static readonly ConcurrentDictionary<MemberInfo, Func<TIn, TOut>> _simpleMemberAccessDict = new ConcurrentDictionary<MemberInfo, Func<TIn, TOut>>();

			// Token: 0x04000407 RID: 1031
			private static readonly ConcurrentDictionary<MemberInfo, Func<object, TOut>> _constMemberAccessDict = new ConcurrentDictionary<MemberInfo, Func<object, TOut>>();

			// Token: 0x04000408 RID: 1032
			private static readonly ConcurrentDictionary<ExpressionFingerprintChain, Hoisted<TIn, TOut>> _fingerprintedCache = new ConcurrentDictionary<ExpressionFingerprintChain, Hoisted<TIn, TOut>>();
		}
	}
}
