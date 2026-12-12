using System;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>Represents the restriction of the number of elements in the argument collection to the specified limit value.</summary>
	// Token: 0x020000F9 RID: 249
	public sealed class DbLimitExpression : DbExpression
	{
		// Token: 0x06000643 RID: 1603 RVA: 0x00025B64 File Offset: 0x00023D64
		internal DbLimitExpression(TypeUsage resultType, DbExpression argument, DbExpression limit, bool withTies)
			: base(DbExpressionKind.Limit, resultType, true)
		{
			this._argument = argument;
			this._limit = limit;
			this._withTies = withTies;
		}

		/// <summary>Gets an expression that specifies the input collection.</summary>
		/// <returns>An expression that specifies the input collection.</returns>
		/// <exception cref="T:System.ArgumentNullException">The expression is null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// The expression is not associated with the command tree of the
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLimitExpression" />
		/// , or its result type is not a collection type.
		/// </exception>
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x00025B86 File Offset: 0x00023D86
		public DbExpression Argument
		{
			get
			{
				return this._argument;
			}
		}

		/// <summary>Gets an expression that specifies the limit on the number of elements returned from the input collection.</summary>
		/// <returns>An expression that specifies the limit on the number of elements returned from the input collection.</returns>
		/// <exception cref="T:System.ArgumentNullException">The expression is null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// The expression is not associated with the command tree of the
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLimitExpression" />
		/// , or is not one of
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbConstantExpression" />
		/// or
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbParameterReferenceExpression" />
		/// , or its result type is not equal or promotable to a 64-bit integer type.
		/// </exception>
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x00025B8E File Offset: 0x00023D8E
		public DbExpression Limit
		{
			get
			{
				return this._limit;
			}
		}

		/// <summary>
		/// Gets whether the limit operation will include tied results. Including tied results might produce more results than specified by the
		/// <see cref="P:System.Data.Entity.Core.Common.CommandTrees.DbLimitExpression.Limit" />
		/// value.
		/// </summary>
		/// <returns>true if the limit operation will include tied results; otherwise, false. The default is false.</returns>
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x00025B96 File Offset: 0x00023D96
		public bool WithTies
		{
			get
			{
				return this._withTies;
			}
		}

		/// <summary>Implements the visitor pattern for expressions that do not produce a result value.</summary>
		/// <param name="visitor">
		/// An instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x06000647 RID: 1607 RVA: 0x00025B9E File Offset: 0x00023D9E
		public override void Accept(DbExpressionVisitor visitor)
		{
			Check.NotNull<DbExpressionVisitor>(visitor, "visitor");
			visitor.Visit(this);
		}

		/// <summary>Implements the visitor pattern for expressions that produce a result value of a specific type.</summary>
		/// <returns>
		/// A result value of a specific type produced by
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />
		/// .
		/// </returns>
		/// <param name="visitor">
		/// An instance of a typed <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" /> that produces a result value of a specific type.
		/// </param>
		/// <typeparam name="TResultType">The type of the result produced by  visitor .</typeparam>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x06000648 RID: 1608 RVA: 0x00025BB3 File Offset: 0x00023DB3
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		// Token: 0x040001E3 RID: 483
		private readonly DbExpression _argument;

		// Token: 0x040001E4 RID: 484
		private readonly DbExpression _limit;

		// Token: 0x040001E5 RID: 485
		private readonly bool _withTies;
	}
}
