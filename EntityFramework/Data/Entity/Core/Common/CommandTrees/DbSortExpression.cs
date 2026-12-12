using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>Represents a sort operation applied to the elements of the specified input set based on the given sort keys. This class cannot be inherited.</summary>
	// Token: 0x02000108 RID: 264
	public sealed class DbSortExpression : DbExpression
	{
		// Token: 0x0600068E RID: 1678 RVA: 0x000260FB File Offset: 0x000242FB
		internal DbSortExpression(TypeUsage resultType, DbExpressionBinding input, ReadOnlyCollection<DbSortClause> sortOrder)
			: base(DbExpressionKind.Sort, resultType, true)
		{
			this._input = input;
			this._keys = sortOrder;
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> that specifies the input set.
		/// </summary>
		/// <returns>
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> that specifies the input set.
		/// </returns>
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x00026115 File Offset: 0x00024315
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
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x0002611D File Offset: 0x0002431D
		public IList<DbSortClause> SortOrder
		{
			get
			{
				return this._keys;
			}
		}

		/// <summary>Implements the visitor pattern for expressions that do not produce a result value.</summary>
		/// <param name="visitor">
		/// An instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x06000691 RID: 1681 RVA: 0x00026125 File Offset: 0x00024325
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
		/// <typeparam name="TResultType">The type of the result produced by 
		/// visitor
		/// </typeparam>
		/// <exception cref="T:System.ArgumentNullException">
		/// visitor  
		/// is null.</exception>
		// Token: 0x06000692 RID: 1682 RVA: 0x0002613A File Offset: 0x0002433A
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		// Token: 0x040001FE RID: 510
		private readonly DbExpressionBinding _input;

		// Token: 0x040001FF RID: 511
		private readonly ReadOnlyCollection<DbSortClause> _keys;
	}
}
