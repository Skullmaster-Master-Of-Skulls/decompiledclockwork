using System;
using System.Data.Entity.Resources;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>Defines the basic functionality that should be implemented by visitors that do not return a result value.</summary>
	// Token: 0x0200010B RID: 267
	public abstract class DbExpressionVisitor
	{
		/// <summary>When overridden in a derived class, handles any expression of an unrecognized type.</summary>
		/// <param name="expression">The expression to be handled.</param>
		// Token: 0x06000699 RID: 1689
		public abstract void Visit(DbExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbAndExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbAndExpression" /> that is visited.
		/// </param>
		// Token: 0x0600069A RID: 1690
		public abstract void Visit(DbAndExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbApplyExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbApplyExpression" /> that is visited.
		/// </param>
		// Token: 0x0600069B RID: 1691
		public abstract void Visit(DbApplyExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbArithmeticExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbArithmeticExpression" /> that is visited.
		/// </param>
		// Token: 0x0600069C RID: 1692
		public abstract void Visit(DbArithmeticExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCaseExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCaseExpression" /> that is visited.
		/// </param>
		// Token: 0x0600069D RID: 1693
		public abstract void Visit(DbCaseExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCastExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCastExpression" /> that is visited.
		/// </param>
		// Token: 0x0600069E RID: 1694
		public abstract void Visit(DbCastExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbComparisonExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbComparisonExpression" /> that is visited.
		/// </param>
		// Token: 0x0600069F RID: 1695
		public abstract void Visit(DbComparisonExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbConstantExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbConstantExpression" /> that is visited.
		/// </param>
		// Token: 0x060006A0 RID: 1696
		public abstract void Visit(DbConstantExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCrossJoinExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCrossJoinExpression" /> that is visited.
		/// </param>
		// Token: 0x060006A1 RID: 1697
		public abstract void Visit(DbCrossJoinExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbDerefExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbDerefExpression" /> that is visited.
		/// </param>
		// Token: 0x060006A2 RID: 1698
		public abstract void Visit(DbDerefExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbDistinctExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbDistinctExpression" /> that is visited.
		/// </param>
		// Token: 0x060006A3 RID: 1699
		public abstract void Visit(DbDistinctExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbElementExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbElementExpression" /> that is visited.
		/// </param>
		// Token: 0x060006A4 RID: 1700
		public abstract void Visit(DbElementExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExceptExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExceptExpression" /> that is visited.
		/// </param>
		// Token: 0x060006A5 RID: 1701
		public abstract void Visit(DbExceptExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFilterExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFilterExpression" /> that is visited.
		/// </param>
		// Token: 0x060006A6 RID: 1702
		public abstract void Visit(DbFilterExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that is visited.
		/// </param>
		// Token: 0x060006A7 RID: 1703
		public abstract void Visit(DbFunctionExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbEntityRefExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbEntityRefExpression" /> that is visited.
		/// </param>
		// Token: 0x060006A8 RID: 1704
		public abstract void Visit(DbEntityRefExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRefKeyExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRefKeyExpression" /> that is visited.
		/// </param>
		// Token: 0x060006A9 RID: 1705
		public abstract void Visit(DbRefKeyExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbGroupByExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbGroupByExpression" /> that is visited.
		/// </param>
		// Token: 0x060006AA RID: 1706
		public abstract void Visit(DbGroupByExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIntersectExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIntersectExpression" /> that is visited.
		/// </param>
		// Token: 0x060006AB RID: 1707
		public abstract void Visit(DbIntersectExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsEmptyExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsEmptyExpression" /> that is visited.
		/// </param>
		// Token: 0x060006AC RID: 1708
		public abstract void Visit(DbIsEmptyExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsNullExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsNullExpression" /> that is visited.
		/// </param>
		// Token: 0x060006AD RID: 1709
		public abstract void Visit(DbIsNullExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsOfExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsOfExpression" /> that is visited.
		/// </param>
		// Token: 0x060006AE RID: 1710
		public abstract void Visit(DbIsOfExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbJoinExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbJoinExpression" /> that is visited.
		/// </param>
		// Token: 0x060006AF RID: 1711
		public abstract void Visit(DbJoinExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLambdaExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLambdaExpression" /> that is visited.
		/// </param>
		// Token: 0x060006B0 RID: 1712 RVA: 0x000261AE File Offset: 0x000243AE
		public virtual void Visit(DbLambdaExpression expression)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLikeExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLikeExpression" /> that is visited.
		/// </param>
		// Token: 0x060006B1 RID: 1713
		public abstract void Visit(DbLikeExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLimitExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLimitExpression" /> that is visited.
		/// </param>
		// Token: 0x060006B2 RID: 1714
		public abstract void Visit(DbLimitExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNewInstanceExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNewInstanceExpression" /> that is visited.
		/// </param>
		// Token: 0x060006B3 RID: 1715
		public abstract void Visit(DbNewInstanceExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNotExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNotExpression" /> that is visited.
		/// </param>
		// Token: 0x060006B4 RID: 1716
		public abstract void Visit(DbNotExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNullExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNullExpression" /> that is visited.
		/// </param>
		// Token: 0x060006B5 RID: 1717
		public abstract void Visit(DbNullExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbOfTypeExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbOfTypeExpression" /> that is visited.
		/// </param>
		// Token: 0x060006B6 RID: 1718
		public abstract void Visit(DbOfTypeExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbOrExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbOrExpression" /> that is visited.
		/// </param>
		// Token: 0x060006B7 RID: 1719
		public abstract void Visit(DbOrExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbParameterReferenceExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbParameterReferenceExpression" /> that is visited.
		/// </param>
		// Token: 0x060006B8 RID: 1720
		public abstract void Visit(DbParameterReferenceExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbProjectExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbProjectExpression" /> that is visited.
		/// </param>
		// Token: 0x060006B9 RID: 1721
		public abstract void Visit(DbProjectExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbPropertyExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbPropertyExpression" /> that is visited.
		/// </param>
		// Token: 0x060006BA RID: 1722
		public abstract void Visit(DbPropertyExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbQuantifierExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbQuantifierExpression" /> that is visited.
		/// </param>
		// Token: 0x060006BB RID: 1723
		public abstract void Visit(DbQuantifierExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRefExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRefExpression" /> that is visited.
		/// </param>
		// Token: 0x060006BC RID: 1724
		public abstract void Visit(DbRefExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRelationshipNavigationExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRelationshipNavigationExpression" /> that is visited.
		/// </param>
		// Token: 0x060006BD RID: 1725
		public abstract void Visit(DbRelationshipNavigationExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbScanExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbScanExpression" /> that is visited.
		/// </param>
		// Token: 0x060006BE RID: 1726
		public abstract void Visit(DbScanExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSkipExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSkipExpression" /> that is visited.
		/// </param>
		// Token: 0x060006BF RID: 1727
		public abstract void Visit(DbSkipExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortExpression" /> that is visited.
		/// </param>
		// Token: 0x060006C0 RID: 1728
		public abstract void Visit(DbSortExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbTreatExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbTreatExpression" /> that is visited.
		/// </param>
		// Token: 0x060006C1 RID: 1729
		public abstract void Visit(DbTreatExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbUnionAllExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbUnionAllExpression" /> that is visited.
		/// </param>
		// Token: 0x060006C2 RID: 1730
		public abstract void Visit(DbUnionAllExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbVariableReferenceExpression" />
		/// .
		/// </summary>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbVariableReferenceExpression" /> that is visited.
		/// </param>
		// Token: 0x060006C3 RID: 1731
		public abstract void Visit(DbVariableReferenceExpression expression);

		/// <summary>
		/// Visitor pattern method for DbInExpression.
		/// </summary>
		/// <param name="expression"> The DbInExpression that is being visited. </param>
		// Token: 0x060006C4 RID: 1732 RVA: 0x000261B5 File Offset: 0x000243B5
		public virtual void Visit(DbInExpression expression)
		{
			throw new NotImplementedException(Strings.VisitDbInExpressionNotImplemented);
		}
	}
}
