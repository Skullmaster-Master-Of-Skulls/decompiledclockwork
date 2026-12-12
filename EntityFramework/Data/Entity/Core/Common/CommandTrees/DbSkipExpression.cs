using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>
	/// Skips a specified number of elements in the input set.
	/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSkipExpression" />
	/// can only be used after the input collection has been sorted as specified by the sort keys.
	/// </summary>
	// Token: 0x02000106 RID: 262
	public sealed class DbSkipExpression : DbExpression
	{
		// Token: 0x06000684 RID: 1668 RVA: 0x00026062 File Offset: 0x00024262
		internal DbSkipExpression(TypeUsage resultType, DbExpressionBinding input, ReadOnlyCollection<DbSortClause> sortOrder, DbExpression count)
			: base(DbExpressionKind.Skip, resultType, true)
		{
			this._input = input;
			this._keys = sortOrder;
			this._count = count;
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> that specifies the input set.
		/// </summary>
		/// <returns>
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> that specifies the input set.
		/// </returns>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x00026084 File Offset: 0x00024284
		public DbExpressionBinding Input
		{
			get
			{
				return this._input;
			}
		}

		/// <summary>
		/// Gets a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortClause" /> list that defines the sort order.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortClause" /> list that defines the sort order.
		/// </returns>
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x0002608C File Offset: 0x0002428C
		public IList<DbSortClause> SortOrder
		{
			get
			{
				return this._keys;
			}
		}

		/// <summary>Gets an expression that specifies the number of elements to skip from the input collection.</summary>
		/// <returns>An expression that specifies the number of elements to skip from the input collection.</returns>
		/// <exception cref="T:System.ArgumentNullException">The expression is null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// The expression is not associated with the command tree of the
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSkipExpression" />
		/// ; the expression is not either a
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbConstantExpression" />
		/// or a
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbParameterReferenceExpression" />
		/// ; or the result type of the expression is not equal or promotable to a 64-bit integer type.
		/// </exception>
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x00026094 File Offset: 0x00024294
		public DbExpression Count
		{
			get
			{
				return this._count;
			}
		}

		/// <summary>Implements the visitor pattern for expressions that do not produce a result value.</summary>
		/// <param name="visitor">
		/// An instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x06000688 RID: 1672 RVA: 0x0002609C File Offset: 0x0002429C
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
		// Token: 0x06000689 RID: 1673 RVA: 0x000260B1 File Offset: 0x000242B1
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		// Token: 0x040001F8 RID: 504
		private readonly DbExpressionBinding _input;

		// Token: 0x040001F9 RID: 505
		private readonly ReadOnlyCollection<DbSortClause> _keys;

		// Token: 0x040001FA RID: 506
		private readonly DbExpression _count;
	}
}
