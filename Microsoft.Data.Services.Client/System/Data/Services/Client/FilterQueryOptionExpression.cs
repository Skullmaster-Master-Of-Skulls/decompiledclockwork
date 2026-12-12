using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq.Expressions;

namespace System.Data.Services.Client
{
	/// <summary>
	/// An resource specific expression representing a filter query option.
	/// </summary>
	// Token: 0x020000C9 RID: 201
	internal class FilterQueryOptionExpression : QueryOptionExpression
	{
		/// <summary>
		/// Creates a FilterQueryOptionExpression expression
		/// </summary>
		/// <param name="type">the return type of the expression</param>
		// Token: 0x06000669 RID: 1641 RVA: 0x00019A50 File Offset: 0x00017C50
		internal FilterQueryOptionExpression(Type type)
			: base(type)
		{
			this.individualExpressions = new List<Expression>();
		}

		/// <summary>
		/// The <see cref="T:System.Linq.Expressions.ExpressionType" /> of the <see cref="T:System.Linq.Expressions.Expression" />.
		/// </summary>
		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x00019A64 File Offset: 0x00017C64
		public override ExpressionType NodeType
		{
			get
			{
				return (ExpressionType)10006;
			}
		}

		/// <summary>
		/// Gets the list of individual conjucts which are separated by AND for the predicate
		/// i.e. if the filter statement is id1=1 and id2="foo" and id3=datetime'31'
		/// then this list will have 3 entries, id1=1, id2="foo" and id3=datetime'xxxxxxxxx'
		/// </summary>
		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x00019A6B File Offset: 0x00017C6B
		internal ReadOnlyCollection<Expression> PredicateConjuncts
		{
			get
			{
				return new ReadOnlyCollection<Expression>(this.individualExpressions);
			}
		}

		/// <summary>
		/// Adds the conjuncts to individualExpressions
		/// </summary>
		/// <param name="predicates">The predicates.</param>
		// Token: 0x0600066C RID: 1644 RVA: 0x00019A78 File Offset: 0x00017C78
		public void AddPredicateConjuncts(IEnumerable<Expression> predicates)
		{
			this.individualExpressions.AddRange(predicates);
		}

		/// <summary>
		/// Gets the query option value.
		/// </summary>
		/// <returns>A predicate with all Conjuncts AND'ed</returns>
		// Token: 0x0600066D RID: 1645 RVA: 0x00019A88 File Offset: 0x00017C88
		public Expression GetPredicate()
		{
			Expression expression = null;
			bool flag = true;
			foreach (Expression expression2 in this.individualExpressions)
			{
				if (flag)
				{
					expression = expression2;
					flag = false;
				}
				else
				{
					expression = Expression.And(expression, expression2);
				}
			}
			return expression;
		}

		/// <summary>
		/// The individual expressions that makes the filter predicate
		/// </summary>
		// Token: 0x0400040A RID: 1034
		private readonly List<Expression> individualExpressions;
	}
}
