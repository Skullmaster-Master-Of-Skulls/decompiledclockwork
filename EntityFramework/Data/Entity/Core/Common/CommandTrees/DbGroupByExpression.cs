using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity.Core.Common.CommandTrees.Internal;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>Represents a group by operation. A group by operation is a grouping of the elements in the input set based on the specified key expressions followed by the application of the specified aggregates. This class cannot be inherited. </summary>
	// Token: 0x020000F1 RID: 241
	public sealed class DbGroupByExpression : DbExpression
	{
		// Token: 0x0600061E RID: 1566 RVA: 0x000258F4 File Offset: 0x00023AF4
		internal DbGroupByExpression(TypeUsage collectionOfRowResultType, DbGroupExpressionBinding input, DbExpressionList groupKeys, ReadOnlyCollection<DbAggregate> aggregates)
			: base(DbExpressionKind.GroupBy, collectionOfRowResultType, true)
		{
			this._input = input;
			this._keys = groupKeys;
			this._aggregates = aggregates;
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbGroupExpressionBinding" /> that specifies the input set and provides access to the set element and group element variables.
		/// </summary>
		/// <returns>
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbGroupExpressionBinding" /> that specifies the input set and provides access to the set element and group element variables.
		/// </returns>
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x00025916 File Offset: 0x00023B16
		public DbGroupExpressionBinding Input
		{
			get
			{
				return this._input;
			}
		}

		/// <summary>
		/// Gets a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> list that provides grouping keys.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> list that provides grouping keys.
		/// </returns>
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x0002591E File Offset: 0x00023B1E
		public IList<DbExpression> Keys
		{
			get
			{
				return this._keys;
			}
		}

		/// <summary>
		/// Gets a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbAggregate" /> list that provides the aggregates to apply.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbAggregate" /> list that provides the aggregates to apply.
		/// </returns>
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x00025926 File Offset: 0x00023B26
		public IList<DbAggregate> Aggregates
		{
			get
			{
				return this._aggregates;
			}
		}

		/// <summary>Implements the visitor pattern for expressions that do not produce a result value.</summary>
		/// <param name="visitor">
		/// An instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x06000622 RID: 1570 RVA: 0x0002592E File Offset: 0x00023B2E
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
		// Token: 0x06000623 RID: 1571 RVA: 0x00025943 File Offset: 0x00023B43
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		// Token: 0x040001D7 RID: 471
		private readonly DbGroupExpressionBinding _input;

		// Token: 0x040001D8 RID: 472
		private readonly DbExpressionList _keys;

		// Token: 0x040001D9 RID: 473
		private readonly ReadOnlyCollection<DbAggregate> _aggregates;
	}
}
