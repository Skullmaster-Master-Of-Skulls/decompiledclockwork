using System;
using System.Collections.Generic;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>
	/// An abstract base type for types that implement the IExpressionVisitor interface to derive from.
	/// </summary>
	// Token: 0x0200010C RID: 268
	public abstract class BasicExpressionVisitor : DbExpressionVisitor
	{
		/// <summary>
		/// Convenience method to visit the specified <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbUnaryExpression" />.
		/// </summary>
		/// <param name="expression"> The DbUnaryExpression to visit. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006C6 RID: 1734 RVA: 0x000261C9 File Offset: 0x000243C9
		protected virtual void VisitUnaryExpression(DbUnaryExpression expression)
		{
			Check.NotNull<DbUnaryExpression>(expression, "expression");
			this.VisitExpression(expression.Argument);
		}

		/// <summary>
		/// Convenience method to visit the specified <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbBinaryExpression" />.
		/// </summary>
		/// <param name="expression"> The DbBinaryExpression to visit. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006C7 RID: 1735 RVA: 0x000261E3 File Offset: 0x000243E3
		protected virtual void VisitBinaryExpression(DbBinaryExpression expression)
		{
			Check.NotNull<DbBinaryExpression>(expression, "expression");
			this.VisitExpression(expression.Left);
			this.VisitExpression(expression.Right);
		}

		/// <summary>
		/// Convenience method to visit the specified <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" />.
		/// </summary>
		/// <param name="binding"> The DbExpressionBinding to visit. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="binding" />
		/// is null
		/// </exception>
		// Token: 0x060006C8 RID: 1736 RVA: 0x00026209 File Offset: 0x00024409
		protected virtual void VisitExpressionBindingPre(DbExpressionBinding binding)
		{
			Check.NotNull<DbExpressionBinding>(binding, "binding");
			this.VisitExpression(binding.Expression);
		}

		/// <summary>
		/// Convenience method for post-processing after a DbExpressionBinding has been visited.
		/// </summary>
		/// <param name="binding"> The previously visited DbExpressionBinding. </param>
		// Token: 0x060006C9 RID: 1737 RVA: 0x00026223 File Offset: 0x00024423
		protected virtual void VisitExpressionBindingPost(DbExpressionBinding binding)
		{
		}

		/// <summary>
		/// Convenience method to visit the specified <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbGroupExpressionBinding" />.
		/// </summary>
		/// <param name="binding"> The DbGroupExpressionBinding to visit. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="binding" />
		/// is null
		/// </exception>
		// Token: 0x060006CA RID: 1738 RVA: 0x00026225 File Offset: 0x00024425
		protected virtual void VisitGroupExpressionBindingPre(DbGroupExpressionBinding binding)
		{
			Check.NotNull<DbGroupExpressionBinding>(binding, "binding");
			this.VisitExpression(binding.Expression);
		}

		/// <summary>
		/// Convenience method indicating that the grouping keys of a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbGroupByExpression" /> have been visited and the aggregates are now about to be visited.
		/// </summary>
		/// <param name="binding"> The DbGroupExpressionBinding of the DbGroupByExpression </param>
		// Token: 0x060006CB RID: 1739 RVA: 0x0002623F File Offset: 0x0002443F
		protected virtual void VisitGroupExpressionBindingMid(DbGroupExpressionBinding binding)
		{
		}

		/// <summary>
		/// Convenience method for post-processing after a DbGroupExpressionBinding has been visited.
		/// </summary>
		/// <param name="binding"> The previously visited DbGroupExpressionBinding. </param>
		// Token: 0x060006CC RID: 1740 RVA: 0x00026241 File Offset: 0x00024441
		protected virtual void VisitGroupExpressionBindingPost(DbGroupExpressionBinding binding)
		{
		}

		/// <summary>
		/// Convenience method indicating that the body of a Lambda <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> is now about to be visited.
		/// </summary>
		/// <param name="lambda"> The DbLambda that is about to be visited </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="lambda" />
		/// is null
		/// </exception>
		// Token: 0x060006CD RID: 1741 RVA: 0x00026243 File Offset: 0x00024443
		protected virtual void VisitLambdaPre(DbLambda lambda)
		{
			Check.NotNull<DbLambda>(lambda, "lambda");
		}

		/// <summary>
		/// Convenience method for post-processing after a DbLambda has been visited.
		/// </summary>
		/// <param name="lambda"> The previously visited DbLambda. </param>
		// Token: 0x060006CE RID: 1742 RVA: 0x00026251 File Offset: 0x00024451
		protected virtual void VisitLambdaPost(DbLambda lambda)
		{
		}

		/// <summary>
		/// Convenience method to visit the specified <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" />, if non-null.
		/// </summary>
		/// <param name="expression"> The expression to visit. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006CF RID: 1743 RVA: 0x00026253 File Offset: 0x00024453
		public virtual void VisitExpression(DbExpression expression)
		{
			Check.NotNull<DbExpression>(expression, "expression");
			expression.Accept(this);
		}

		/// <summary>
		/// Convenience method to visit each <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> in the given list, if the list is non-null.
		/// </summary>
		/// <param name="expressionList"> The list of expressions to visit. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expressionList" />
		/// is null
		/// </exception>
		// Token: 0x060006D0 RID: 1744 RVA: 0x00026268 File Offset: 0x00024468
		public virtual void VisitExpressionList(IList<DbExpression> expressionList)
		{
			Check.NotNull<IList<DbExpression>>(expressionList, "expressionList");
			for (int i = 0; i < expressionList.Count; i++)
			{
				this.VisitExpression(expressionList[i]);
			}
		}

		/// <summary>
		/// Convenience method to visit each <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbAggregate" /> in the list, if the list is non-null.
		/// </summary>
		/// <param name="aggregates"> The list of aggregates to visit. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="aggregates" />
		/// is null
		/// </exception>
		// Token: 0x060006D1 RID: 1745 RVA: 0x000262A0 File Offset: 0x000244A0
		public virtual void VisitAggregateList(IList<DbAggregate> aggregates)
		{
			Check.NotNull<IList<DbAggregate>>(aggregates, "aggregates");
			for (int i = 0; i < aggregates.Count; i++)
			{
				this.VisitAggregate(aggregates[i]);
			}
		}

		/// <summary>
		/// Convenience method to visit the specified <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbAggregate" />.
		/// </summary>
		/// <param name="aggregate"> The aggregate to visit. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="aggregate" />
		/// is null
		/// </exception>
		// Token: 0x060006D2 RID: 1746 RVA: 0x000262D7 File Offset: 0x000244D7
		public virtual void VisitAggregate(DbAggregate aggregate)
		{
			Check.NotNull<DbAggregate>(aggregate, "aggregate");
			this.VisitExpressionList(aggregate.Arguments);
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x000262F4 File Offset: 0x000244F4
		internal virtual void VisitRelatedEntityReferenceList(IList<DbRelatedEntityRef> relatedEntityReferences)
		{
			for (int i = 0; i < relatedEntityReferences.Count; i++)
			{
				this.VisitRelatedEntityReference(relatedEntityReferences[i]);
			}
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x0002631F File Offset: 0x0002451F
		internal virtual void VisitRelatedEntityReference(DbRelatedEntityRef relatedEntityRef)
		{
			this.VisitExpression(relatedEntityRef.TargetEntityReference);
		}

		/// <summary>
		/// Called when an <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> of an otherwise unrecognized type is encountered.
		/// </summary>
		/// <param name="expression"> The expression </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		/// <exception cref="T:System.NotSupportedException">
		/// Always thrown if this method is called, since it indicates that
		/// <paramref name="expression" />
		/// is of an unsupported type
		/// </exception>
		// Token: 0x060006D5 RID: 1749 RVA: 0x0002632D File Offset: 0x0002452D
		public override void Visit(DbExpression expression)
		{
			Check.NotNull<DbExpression>(expression, "expression");
			throw new NotSupportedException(Strings.Cqt_General_UnsupportedExpression(expression.GetType().FullName));
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbConstantExpression" />.
		/// </summary>
		/// <param name="expression"> The DbConstantExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006D6 RID: 1750 RVA: 0x00026350 File Offset: 0x00024550
		public override void Visit(DbConstantExpression expression)
		{
			Check.NotNull<DbConstantExpression>(expression, "expression");
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNullExpression" />.
		/// </summary>
		/// <param name="expression"> The DbNullExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006D7 RID: 1751 RVA: 0x0002635E File Offset: 0x0002455E
		public override void Visit(DbNullExpression expression)
		{
			Check.NotNull<DbNullExpression>(expression, "expression");
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbVariableReferenceExpression" />.
		/// </summary>
		/// <param name="expression"> The DbVariableReferenceExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006D8 RID: 1752 RVA: 0x0002636C File Offset: 0x0002456C
		public override void Visit(DbVariableReferenceExpression expression)
		{
			Check.NotNull<DbVariableReferenceExpression>(expression, "expression");
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbParameterReferenceExpression" />.
		/// </summary>
		/// <param name="expression"> The DbParameterReferenceExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006D9 RID: 1753 RVA: 0x0002637A File Offset: 0x0002457A
		public override void Visit(DbParameterReferenceExpression expression)
		{
			Check.NotNull<DbParameterReferenceExpression>(expression, "expression");
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" />.
		/// </summary>
		/// <param name="expression"> The DbFunctionExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006DA RID: 1754 RVA: 0x00026388 File Offset: 0x00024588
		public override void Visit(DbFunctionExpression expression)
		{
			Check.NotNull<DbFunctionExpression>(expression, "expression");
			this.VisitExpressionList(expression.Arguments);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLambdaExpression" />.
		/// </summary>
		/// <param name="expression"> The DbLambdaExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006DB RID: 1755 RVA: 0x000263A4 File Offset: 0x000245A4
		public override void Visit(DbLambdaExpression expression)
		{
			Check.NotNull<DbLambdaExpression>(expression, "expression");
			this.VisitExpressionList(expression.Arguments);
			this.VisitLambdaPre(expression.Lambda);
			this.VisitExpression(expression.Lambda.Body);
			this.VisitLambdaPost(expression.Lambda);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbPropertyExpression" />.
		/// </summary>
		/// <param name="expression"> The DbPropertyExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006DC RID: 1756 RVA: 0x000263F2 File Offset: 0x000245F2
		public override void Visit(DbPropertyExpression expression)
		{
			Check.NotNull<DbPropertyExpression>(expression, "expression");
			if (expression.Instance != null)
			{
				this.VisitExpression(expression.Instance);
			}
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbComparisonExpression" />.
		/// </summary>
		/// <param name="expression"> The DbComparisonExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006DD RID: 1757 RVA: 0x00026414 File Offset: 0x00024614
		public override void Visit(DbComparisonExpression expression)
		{
			Check.NotNull<DbComparisonExpression>(expression, "expression");
			this.VisitBinaryExpression(expression);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLikeExpression" />.
		/// </summary>
		/// <param name="expression"> The DbLikeExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006DE RID: 1758 RVA: 0x00026429 File Offset: 0x00024629
		public override void Visit(DbLikeExpression expression)
		{
			Check.NotNull<DbLikeExpression>(expression, "expression");
			this.VisitExpression(expression.Argument);
			this.VisitExpression(expression.Pattern);
			this.VisitExpression(expression.Escape);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLimitExpression" />.
		/// </summary>
		/// <param name="expression"> The DbLimitExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006DF RID: 1759 RVA: 0x0002645B File Offset: 0x0002465B
		public override void Visit(DbLimitExpression expression)
		{
			Check.NotNull<DbLimitExpression>(expression, "expression");
			this.VisitExpression(expression.Argument);
			this.VisitExpression(expression.Limit);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsNullExpression" />.
		/// </summary>
		/// <param name="expression"> The DbIsNullExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006E0 RID: 1760 RVA: 0x00026481 File Offset: 0x00024681
		public override void Visit(DbIsNullExpression expression)
		{
			Check.NotNull<DbIsNullExpression>(expression, "expression");
			this.VisitUnaryExpression(expression);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbArithmeticExpression" />.
		/// </summary>
		/// <param name="expression"> The DbArithmeticExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006E1 RID: 1761 RVA: 0x00026496 File Offset: 0x00024696
		public override void Visit(DbArithmeticExpression expression)
		{
			Check.NotNull<DbArithmeticExpression>(expression, "expression");
			this.VisitExpressionList(expression.Arguments);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbAndExpression" />.
		/// </summary>
		/// <param name="expression"> The DbAndExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006E2 RID: 1762 RVA: 0x000264B0 File Offset: 0x000246B0
		public override void Visit(DbAndExpression expression)
		{
			Check.NotNull<DbAndExpression>(expression, "expression");
			this.VisitBinaryExpression(expression);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbOrExpression" />.
		/// </summary>
		/// <param name="expression"> The DbOrExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006E3 RID: 1763 RVA: 0x000264C5 File Offset: 0x000246C5
		public override void Visit(DbOrExpression expression)
		{
			Check.NotNull<DbOrExpression>(expression, "expression");
			this.VisitBinaryExpression(expression);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbInExpression" />.
		/// </summary>
		/// <param name="expression"> The DbInExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006E4 RID: 1764 RVA: 0x000264DA File Offset: 0x000246DA
		public override void Visit(DbInExpression expression)
		{
			Check.NotNull<DbInExpression>(expression, "expression");
			this.VisitExpression(expression.Item);
			this.VisitExpressionList(expression.List);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNotExpression" />.
		/// </summary>
		/// <param name="expression"> The DbNotExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006E5 RID: 1765 RVA: 0x00026500 File Offset: 0x00024700
		public override void Visit(DbNotExpression expression)
		{
			Check.NotNull<DbNotExpression>(expression, "expression");
			this.VisitUnaryExpression(expression);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbDistinctExpression" />.
		/// </summary>
		/// <param name="expression"> The DbDistinctExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006E6 RID: 1766 RVA: 0x00026515 File Offset: 0x00024715
		public override void Visit(DbDistinctExpression expression)
		{
			Check.NotNull<DbDistinctExpression>(expression, "expression");
			this.VisitUnaryExpression(expression);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbElementExpression" />.
		/// </summary>
		/// <param name="expression"> The DbElementExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006E7 RID: 1767 RVA: 0x0002652A File Offset: 0x0002472A
		public override void Visit(DbElementExpression expression)
		{
			Check.NotNull<DbElementExpression>(expression, "expression");
			this.VisitUnaryExpression(expression);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsEmptyExpression" />.
		/// </summary>
		/// <param name="expression"> The DbIsEmptyExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006E8 RID: 1768 RVA: 0x0002653F File Offset: 0x0002473F
		public override void Visit(DbIsEmptyExpression expression)
		{
			Check.NotNull<DbIsEmptyExpression>(expression, "expression");
			this.VisitUnaryExpression(expression);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbUnionAllExpression" />.
		/// </summary>
		/// <param name="expression"> The DbUnionAllExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006E9 RID: 1769 RVA: 0x00026554 File Offset: 0x00024754
		public override void Visit(DbUnionAllExpression expression)
		{
			Check.NotNull<DbUnionAllExpression>(expression, "expression");
			this.VisitBinaryExpression(expression);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIntersectExpression" />.
		/// </summary>
		/// <param name="expression"> The DbIntersectExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006EA RID: 1770 RVA: 0x00026569 File Offset: 0x00024769
		public override void Visit(DbIntersectExpression expression)
		{
			Check.NotNull<DbIntersectExpression>(expression, "expression");
			this.VisitBinaryExpression(expression);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExceptExpression" />.
		/// </summary>
		/// <param name="expression"> The DbExceptExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006EB RID: 1771 RVA: 0x0002657E File Offset: 0x0002477E
		public override void Visit(DbExceptExpression expression)
		{
			Check.NotNull<DbExceptExpression>(expression, "expression");
			this.VisitBinaryExpression(expression);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbOfTypeExpression" />.
		/// </summary>
		/// <param name="expression"> The DbOfTypeExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006EC RID: 1772 RVA: 0x00026593 File Offset: 0x00024793
		public override void Visit(DbOfTypeExpression expression)
		{
			Check.NotNull<DbOfTypeExpression>(expression, "expression");
			this.VisitUnaryExpression(expression);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbTreatExpression" />.
		/// </summary>
		/// <param name="expression"> The DbTreatExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006ED RID: 1773 RVA: 0x000265A8 File Offset: 0x000247A8
		public override void Visit(DbTreatExpression expression)
		{
			Check.NotNull<DbTreatExpression>(expression, "expression");
			this.VisitUnaryExpression(expression);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCastExpression" />.
		/// </summary>
		/// <param name="expression"> The DbCastExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006EE RID: 1774 RVA: 0x000265BD File Offset: 0x000247BD
		public override void Visit(DbCastExpression expression)
		{
			Check.NotNull<DbCastExpression>(expression, "expression");
			this.VisitUnaryExpression(expression);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsOfExpression" />.
		/// </summary>
		/// <param name="expression"> The DbIsOfExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006EF RID: 1775 RVA: 0x000265D2 File Offset: 0x000247D2
		public override void Visit(DbIsOfExpression expression)
		{
			Check.NotNull<DbIsOfExpression>(expression, "expression");
			this.VisitUnaryExpression(expression);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCaseExpression" />.
		/// </summary>
		/// <param name="expression"> The DbCaseExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006F0 RID: 1776 RVA: 0x000265E7 File Offset: 0x000247E7
		public override void Visit(DbCaseExpression expression)
		{
			Check.NotNull<DbCaseExpression>(expression, "expression");
			this.VisitExpressionList(expression.When);
			this.VisitExpressionList(expression.Then);
			this.VisitExpression(expression.Else);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNewInstanceExpression" />.
		/// </summary>
		/// <param name="expression"> The DbNewInstanceExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006F1 RID: 1777 RVA: 0x00026619 File Offset: 0x00024819
		public override void Visit(DbNewInstanceExpression expression)
		{
			Check.NotNull<DbNewInstanceExpression>(expression, "expression");
			this.VisitExpressionList(expression.Arguments);
			if (expression.HasRelatedEntityReferences)
			{
				this.VisitRelatedEntityReferenceList(expression.RelatedEntityReferences);
			}
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRefExpression" />.
		/// </summary>
		/// <param name="expression"> The DbRefExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006F2 RID: 1778 RVA: 0x00026647 File Offset: 0x00024847
		public override void Visit(DbRefExpression expression)
		{
			Check.NotNull<DbRefExpression>(expression, "expression");
			this.VisitUnaryExpression(expression);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRelationshipNavigationExpression" />.
		/// </summary>
		/// <param name="expression"> The DbRelationshipNavigationExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006F3 RID: 1779 RVA: 0x0002665C File Offset: 0x0002485C
		public override void Visit(DbRelationshipNavigationExpression expression)
		{
			Check.NotNull<DbRelationshipNavigationExpression>(expression, "expression");
			this.VisitExpression(expression.NavigationSource);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbDerefExpression" />.
		/// </summary>
		/// <param name="expression"> The DeRefExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006F4 RID: 1780 RVA: 0x00026676 File Offset: 0x00024876
		public override void Visit(DbDerefExpression expression)
		{
			Check.NotNull<DbDerefExpression>(expression, "expression");
			this.VisitUnaryExpression(expression);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRefKeyExpression" />.
		/// </summary>
		/// <param name="expression"> The DbRefKeyExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006F5 RID: 1781 RVA: 0x0002668B File Offset: 0x0002488B
		public override void Visit(DbRefKeyExpression expression)
		{
			Check.NotNull<DbRefKeyExpression>(expression, "expression");
			this.VisitUnaryExpression(expression);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbEntityRefExpression" />.
		/// </summary>
		/// <param name="expression"> The DbEntityRefExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006F6 RID: 1782 RVA: 0x000266A0 File Offset: 0x000248A0
		public override void Visit(DbEntityRefExpression expression)
		{
			Check.NotNull<DbEntityRefExpression>(expression, "expression");
			this.VisitUnaryExpression(expression);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbScanExpression" />.
		/// </summary>
		/// <param name="expression"> The DbScanExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006F7 RID: 1783 RVA: 0x000266B5 File Offset: 0x000248B5
		public override void Visit(DbScanExpression expression)
		{
			Check.NotNull<DbScanExpression>(expression, "expression");
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFilterExpression" />.
		/// </summary>
		/// <param name="expression"> The DbFilterExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006F8 RID: 1784 RVA: 0x000266C3 File Offset: 0x000248C3
		public override void Visit(DbFilterExpression expression)
		{
			Check.NotNull<DbFilterExpression>(expression, "expression");
			this.VisitExpressionBindingPre(expression.Input);
			this.VisitExpression(expression.Predicate);
			this.VisitExpressionBindingPost(expression.Input);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbProjectExpression" />.
		/// </summary>
		/// <param name="expression"> The DbProjectExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006F9 RID: 1785 RVA: 0x000266F5 File Offset: 0x000248F5
		public override void Visit(DbProjectExpression expression)
		{
			Check.NotNull<DbProjectExpression>(expression, "expression");
			this.VisitExpressionBindingPre(expression.Input);
			this.VisitExpression(expression.Projection);
			this.VisitExpressionBindingPost(expression.Input);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCrossJoinExpression" />.
		/// </summary>
		/// <param name="expression"> The DbCrossJoinExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006FA RID: 1786 RVA: 0x00026728 File Offset: 0x00024928
		public override void Visit(DbCrossJoinExpression expression)
		{
			Check.NotNull<DbCrossJoinExpression>(expression, "expression");
			foreach (DbExpressionBinding dbExpressionBinding in expression.Inputs)
			{
				this.VisitExpressionBindingPre(dbExpressionBinding);
			}
			foreach (DbExpressionBinding dbExpressionBinding2 in expression.Inputs)
			{
				this.VisitExpressionBindingPost(dbExpressionBinding2);
			}
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbJoinExpression" />.
		/// </summary>
		/// <param name="expression"> The DbJoinExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006FB RID: 1787 RVA: 0x000267C0 File Offset: 0x000249C0
		public override void Visit(DbJoinExpression expression)
		{
			Check.NotNull<DbJoinExpression>(expression, "expression");
			this.VisitExpressionBindingPre(expression.Left);
			this.VisitExpressionBindingPre(expression.Right);
			this.VisitExpression(expression.JoinCondition);
			this.VisitExpressionBindingPost(expression.Left);
			this.VisitExpressionBindingPost(expression.Right);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbApplyExpression" />.
		/// </summary>
		/// <param name="expression"> The DbApplyExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006FC RID: 1788 RVA: 0x00026815 File Offset: 0x00024A15
		public override void Visit(DbApplyExpression expression)
		{
			Check.NotNull<DbApplyExpression>(expression, "expression");
			this.VisitExpressionBindingPre(expression.Input);
			if (expression.Apply != null)
			{
				this.VisitExpression(expression.Apply.Expression);
			}
			this.VisitExpressionBindingPost(expression.Input);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbGroupByExpression" />.
		/// </summary>
		/// <param name="expression"> The DbExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006FD RID: 1789 RVA: 0x00026854 File Offset: 0x00024A54
		public override void Visit(DbGroupByExpression expression)
		{
			Check.NotNull<DbGroupByExpression>(expression, "expression");
			this.VisitGroupExpressionBindingPre(expression.Input);
			this.VisitExpressionList(expression.Keys);
			this.VisitGroupExpressionBindingMid(expression.Input);
			this.VisitAggregateList(expression.Aggregates);
			this.VisitGroupExpressionBindingPost(expression.Input);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSkipExpression" />.
		/// </summary>
		/// <param name="expression"> The DbSkipExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006FE RID: 1790 RVA: 0x000268AC File Offset: 0x00024AAC
		public override void Visit(DbSkipExpression expression)
		{
			Check.NotNull<DbSkipExpression>(expression, "expression");
			this.VisitExpressionBindingPre(expression.Input);
			foreach (DbSortClause dbSortClause in expression.SortOrder)
			{
				this.VisitExpression(dbSortClause.Expression);
			}
			this.VisitExpressionBindingPost(expression.Input);
			this.VisitExpression(expression.Count);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortExpression" />.
		/// </summary>
		/// <param name="expression"> The DbSortExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x060006FF RID: 1791 RVA: 0x00026930 File Offset: 0x00024B30
		public override void Visit(DbSortExpression expression)
		{
			Check.NotNull<DbSortExpression>(expression, "expression");
			this.VisitExpressionBindingPre(expression.Input);
			for (int i = 0; i < expression.SortOrder.Count; i++)
			{
				this.VisitExpression(expression.SortOrder[i].Expression);
			}
			this.VisitExpressionBindingPost(expression.Input);
		}

		/// <summary>
		/// Visitor pattern method for <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbQuantifierExpression" />.
		/// </summary>
		/// <param name="expression"> The DbQuantifierExpression that is being visited. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// is null
		/// </exception>
		// Token: 0x06000700 RID: 1792 RVA: 0x0002698E File Offset: 0x00024B8E
		public override void Visit(DbQuantifierExpression expression)
		{
			Check.NotNull<DbQuantifierExpression>(expression, "expression");
			this.VisitExpressionBindingPre(expression.Input);
			this.VisitExpression(expression.Predicate);
			this.VisitExpressionBindingPost(expression.Input);
		}
	}
}
