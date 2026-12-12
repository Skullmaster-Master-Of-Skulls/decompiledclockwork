using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace System.Data.Services.Client
{
	/// <summary>
	/// performs funcletization on an expression tree
	/// </summary>
	// Token: 0x020000C2 RID: 194
	internal static class Evaluator
	{
		/// <summary>
		/// Performs evaluation and replacement of independent sub-trees
		/// </summary>
		/// <param name="expression">The root of the expression tree.</param>
		/// <param name="canBeEvaluated">A function that decides whether a given expression node can be part of the local function.</param>
		/// <returns>A new tree with sub-trees evaluated and replaced.</returns>
		// Token: 0x06000645 RID: 1605 RVA: 0x00018A4C File Offset: 0x00016C4C
		internal static Expression PartialEval(Expression expression, Func<Expression, bool> canBeEvaluated)
		{
			Evaluator.Nominator nominator = new Evaluator.Nominator(canBeEvaluated);
			HashSet<Expression> hashSet = nominator.Nominate(expression);
			return new Evaluator.SubtreeEvaluator(hashSet).Eval(expression);
		}

		/// <summary>
		/// Performs evaluation and replacement of independent sub-trees
		/// </summary>
		/// <param name="expression">The root of the expression tree.</param>
		/// <returns>A new tree with sub-trees evaluated and replaced.</returns>
		// Token: 0x06000646 RID: 1606 RVA: 0x00018A74 File Offset: 0x00016C74
		internal static Expression PartialEval(Expression expression)
		{
			return Evaluator.PartialEval(expression, new Func<Expression, bool>(Evaluator.CanBeEvaluatedLocally));
		}

		/// <summary>
		/// Evaluates if an expression can be evaluated locally.
		/// </summary>
		/// <param name="expression">the expression.</param>
		/// <returns>true/ false if can be evaluated locally</returns>
		// Token: 0x06000647 RID: 1607 RVA: 0x00018A88 File Offset: 0x00016C88
		private static bool CanBeEvaluatedLocally(Expression expression)
		{
			return expression.NodeType != ExpressionType.Parameter && expression.NodeType != ExpressionType.Lambda && expression.NodeType != (ExpressionType)10000;
		}

		/// <summary>
		/// Evaluates and replaces sub-trees when first candidate is reached (top-down)
		/// </summary>
		// Token: 0x020000C3 RID: 195
		internal class SubtreeEvaluator : DataServiceALinqExpressionVisitor
		{
			/// <summary>
			/// constructs an expression evaluator with a list of candidates
			/// </summary>
			/// <param name="candidates">List of expressions to evaluate</param>
			// Token: 0x06000648 RID: 1608 RVA: 0x00018AB0 File Offset: 0x00016CB0
			internal SubtreeEvaluator(HashSet<Expression> candidates)
			{
				this.candidates = candidates;
			}

			/// <summary>
			/// Evaluates an expression sub-tree
			/// </summary>
			/// <param name="exp">The expression to evaluate.</param>
			/// <returns>The evaluated expression.</returns>
			// Token: 0x06000649 RID: 1609 RVA: 0x00018ABF File Offset: 0x00016CBF
			internal Expression Eval(Expression exp)
			{
				return this.Visit(exp);
			}

			/// <summary>
			/// Visit method for visitor
			/// </summary>
			/// <param name="exp">the expression to visit</param>
			/// <returns>visited expression</returns>
			// Token: 0x0600064A RID: 1610 RVA: 0x00018AC8 File Offset: 0x00016CC8
			internal override Expression Visit(Expression exp)
			{
				if (exp == null)
				{
					return null;
				}
				if (this.candidates.Contains(exp))
				{
					return Evaluator.SubtreeEvaluator.Evaluate(exp);
				}
				return base.Visit(exp);
			}

			/// <summary>
			/// Evaluates expression
			/// </summary>
			/// <param name="e">the expression to evaluate</param>
			/// <returns>constant expression with return value of evaluation</returns>
			// Token: 0x0600064B RID: 1611 RVA: 0x00018AEC File Offset: 0x00016CEC
			private static Expression Evaluate(Expression e)
			{
				if (e.NodeType == ExpressionType.Constant)
				{
					return e;
				}
				LambdaExpression lambdaExpression = Expression.Lambda(e, new ParameterExpression[0]);
				Delegate @delegate = lambdaExpression.Compile();
				object obj = @delegate.DynamicInvoke(null);
				Type type = e.Type;
				if (obj != null && type.IsArray && type.GetElementType() == obj.GetType().GetElementType())
				{
					type = obj.GetType();
				}
				return Expression.Constant(obj, type);
			}

			/// <summary>list of candidates</summary>
			// Token: 0x040003FE RID: 1022
			private HashSet<Expression> candidates;
		}

		/// <summary>
		/// Performs bottom-up analysis to determine which nodes can possibly
		/// be part of an evaluated sub-tree.
		/// </summary>
		// Token: 0x020000C4 RID: 196
		internal class Nominator : DataServiceALinqExpressionVisitor
		{
			/// <summary>
			/// Creates the Nominator based on the function passed.
			/// </summary>
			/// <param name="functionCanBeEvaluated">
			/// A Func speficying whether an expression can be evaluated or not.
			/// </param>
			/// <returns>visited expression</returns>
			// Token: 0x0600064C RID: 1612 RVA: 0x00018B59 File Offset: 0x00016D59
			internal Nominator(Func<Expression, bool> functionCanBeEvaluated)
			{
				this.functionCanBeEvaluated = functionCanBeEvaluated;
			}

			/// <summary>
			/// Nominates an expression to see if it can be evaluated
			/// </summary>
			/// <param name="expression">
			/// Expression to check
			/// </param>
			/// <returns>a list of expression sub trees that can be evaluated</returns>
			// Token: 0x0600064D RID: 1613 RVA: 0x00018B68 File Offset: 0x00016D68
			internal HashSet<Expression> Nominate(Expression expression)
			{
				this.candidates = new HashSet<Expression>(EqualityComparer<Expression>.Default);
				this.Visit(expression);
				return this.candidates;
			}

			/// <summary>
			/// Visit method for walking expression tree bottom up.
			/// </summary>
			/// <param name="expression">
			/// root expression to visit
			/// </param>
			/// <returns>visited expression</returns>
			// Token: 0x0600064E RID: 1614 RVA: 0x00018B88 File Offset: 0x00016D88
			internal override Expression Visit(Expression expression)
			{
				if (expression != null)
				{
					bool flag = this.cannotBeEvaluated;
					this.cannotBeEvaluated = false;
					base.Visit(expression);
					if (!this.cannotBeEvaluated)
					{
						if (this.functionCanBeEvaluated(expression))
						{
							this.candidates.Add(expression);
						}
						else
						{
							this.cannotBeEvaluated = true;
						}
					}
					this.cannotBeEvaluated = this.cannotBeEvaluated || flag;
				}
				return expression;
			}

			/// <summary>func to determine whether expression can be evaluated</summary>
			// Token: 0x040003FF RID: 1023
			private Func<Expression, bool> functionCanBeEvaluated;

			/// <summary>candidate expressions for evaluation</summary>
			// Token: 0x04000400 RID: 1024
			private HashSet<Expression> candidates;

			/// <summary>flag for when sub tree cannot be evaluated</summary>
			// Token: 0x04000401 RID: 1025
			private bool cannotBeEvaluated;
		}
	}
}
