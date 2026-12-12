using System;
using System.Data.Entity.Resources;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>Defines the basic functionality that should be implemented by visitors that return a result value of a specific type. </summary>
	/// <typeparam name="TResultType">The type of the result produced by the visitor.</typeparam>
	// Token: 0x02000031 RID: 49
	public abstract class DbExpressionVisitor<TResultType>
	{
		/// <summary>When overridden in a derived class, handles any expression of an unrecognized type.</summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that is being visited.
		/// </param>
		// Token: 0x0600025A RID: 602
		public abstract TResultType Visit(DbExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbAndExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbAndExpression" /> that is being visited.
		/// </param>
		// Token: 0x0600025B RID: 603
		public abstract TResultType Visit(DbAndExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbApplyExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbApplyExpression" /> that is being visited.
		/// </param>
		// Token: 0x0600025C RID: 604
		public abstract TResultType Visit(DbApplyExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbArithmeticExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbArithmeticExpression" /> that is being visited.
		/// </param>
		// Token: 0x0600025D RID: 605
		public abstract TResultType Visit(DbArithmeticExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCaseExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCaseExpression" /> that is being visited.
		/// </param>
		// Token: 0x0600025E RID: 606
		public abstract TResultType Visit(DbCaseExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCastExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCastExpression" /> that is being visited.
		/// </param>
		// Token: 0x0600025F RID: 607
		public abstract TResultType Visit(DbCastExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbComparisonExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbComparisonExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000260 RID: 608
		public abstract TResultType Visit(DbComparisonExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbConstantExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbConstantExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000261 RID: 609
		public abstract TResultType Visit(DbConstantExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCrossJoinExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCrossJoinExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000262 RID: 610
		public abstract TResultType Visit(DbCrossJoinExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbDerefExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbDerefExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000263 RID: 611
		public abstract TResultType Visit(DbDerefExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbDistinctExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbDistinctExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000264 RID: 612
		public abstract TResultType Visit(DbDistinctExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbElementExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbElementExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000265 RID: 613
		public abstract TResultType Visit(DbElementExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExceptExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExceptExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000266 RID: 614
		public abstract TResultType Visit(DbExceptExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFilterExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFilterExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000267 RID: 615
		public abstract TResultType Visit(DbFilterExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000268 RID: 616
		public abstract TResultType Visit(DbFunctionExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbEntityRefExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbEntityRefExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000269 RID: 617
		public abstract TResultType Visit(DbEntityRefExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRefKeyExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRefKeyExpression" /> that is being visited.
		/// </param>
		// Token: 0x0600026A RID: 618
		public abstract TResultType Visit(DbRefKeyExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbGroupByExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbGroupByExpression" /> that is being visited.
		/// </param>
		// Token: 0x0600026B RID: 619
		public abstract TResultType Visit(DbGroupByExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIntersectExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIntersectExpression" /> that is being visited.
		/// </param>
		// Token: 0x0600026C RID: 620
		public abstract TResultType Visit(DbIntersectExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsEmptyExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsEmptyExpression" /> that is being visited.
		/// </param>
		// Token: 0x0600026D RID: 621
		public abstract TResultType Visit(DbIsEmptyExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsNullExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsNullExpression" /> that is being visited.
		/// </param>
		// Token: 0x0600026E RID: 622
		public abstract TResultType Visit(DbIsNullExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsOfExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsOfExpression" /> that is being visited.
		/// </param>
		// Token: 0x0600026F RID: 623
		public abstract TResultType Visit(DbIsOfExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbJoinExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbJoinExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000270 RID: 624
		public abstract TResultType Visit(DbJoinExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern method for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLambdaExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLambdaExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000271 RID: 625 RVA: 0x0000E565 File Offset: 0x0000C765
		public virtual TResultType Visit(DbLambdaExpression expression)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLikeExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLikeExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000272 RID: 626
		public abstract TResultType Visit(DbLikeExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLimitExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLimitExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000273 RID: 627
		public abstract TResultType Visit(DbLimitExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNewInstanceExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNewInstanceExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000274 RID: 628
		public abstract TResultType Visit(DbNewInstanceExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNotExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNotExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000275 RID: 629
		public abstract TResultType Visit(DbNotExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNullExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNullExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000276 RID: 630
		public abstract TResultType Visit(DbNullExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbOfTypeExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbOfTypeExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000277 RID: 631
		public abstract TResultType Visit(DbOfTypeExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbOrExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbOrExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000278 RID: 632
		public abstract TResultType Visit(DbOrExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbParameterReferenceExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbParameterReferenceExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000279 RID: 633
		public abstract TResultType Visit(DbParameterReferenceExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbProjectExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbProjectExpression" /> that is being visited.
		/// </param>
		// Token: 0x0600027A RID: 634
		public abstract TResultType Visit(DbProjectExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbPropertyExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbPropertyExpression" /> that is being visited.
		/// </param>
		// Token: 0x0600027B RID: 635
		public abstract TResultType Visit(DbPropertyExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbQuantifierExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbQuantifierExpression" /> that is being visited.
		/// </param>
		// Token: 0x0600027C RID: 636
		public abstract TResultType Visit(DbQuantifierExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRefExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRefExpression" /> that is being visited.
		/// </param>
		// Token: 0x0600027D RID: 637
		public abstract TResultType Visit(DbRefExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRelationshipNavigationExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRelationshipNavigationExpression" /> that is being visited.
		/// </param>
		// Token: 0x0600027E RID: 638
		public abstract TResultType Visit(DbRelationshipNavigationExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbScanExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbScanExpression" /> that is being visited.
		/// </param>
		// Token: 0x0600027F RID: 639
		public abstract TResultType Visit(DbScanExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000280 RID: 640
		public abstract TResultType Visit(DbSortExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSkipExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSkipExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000281 RID: 641
		public abstract TResultType Visit(DbSkipExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbTreatExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbTreatExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000282 RID: 642
		public abstract TResultType Visit(DbTreatExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbUnionAllExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbUnionAllExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000283 RID: 643
		public abstract TResultType Visit(DbUnionAllExpression expression);

		/// <summary>
		/// When overridden in a derived class, implements the visitor pattern for
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbVariableReferenceExpression" />
		/// .
		/// </summary>
		/// <returns>A result value of a specific type.</returns>
		/// <param name="expression">
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbVariableReferenceExpression" /> that is being visited.
		/// </param>
		// Token: 0x06000284 RID: 644
		public abstract TResultType Visit(DbVariableReferenceExpression expression);

		/// <summary>
		/// Typed visitor pattern method for DbInExpression.
		/// </summary>
		/// <param name="expression"> The DbInExpression that is being visited. </param>
		/// <returns> An instance of TResultType. </returns>
		// Token: 0x06000285 RID: 645 RVA: 0x0000E56C File Offset: 0x0000C76C
		public virtual TResultType Visit(DbInExpression expression)
		{
			throw new NotImplementedException(Strings.VisitDbInExpressionNotImplemented);
		}
	}
}
