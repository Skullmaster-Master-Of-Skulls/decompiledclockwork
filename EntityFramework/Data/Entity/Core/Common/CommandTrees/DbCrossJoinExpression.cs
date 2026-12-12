using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>Represents an unconditional join operation between the given collection arguments. This class cannot be inherited. </summary>
	// Token: 0x020000E7 RID: 231
	public sealed class DbCrossJoinExpression : DbExpression
	{
		// Token: 0x060005F8 RID: 1528 RVA: 0x00025686 File Offset: 0x00023886
		internal DbCrossJoinExpression(TypeUsage collectionOfRowResultType, ReadOnlyCollection<DbExpressionBinding> inputs)
			: base(DbExpressionKind.CrossJoin, collectionOfRowResultType, true)
		{
			this._inputs = inputs;
		}

		/// <summary>
		/// Gets a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> list that provides the input sets to the join.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> list that provides the input sets to the join.
		/// </returns>
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x00025698 File Offset: 0x00023898
		public IList<DbExpressionBinding> Inputs
		{
			get
			{
				return this._inputs;
			}
		}

		/// <summary>Implements the visitor pattern for expressions that do not produce a result value.</summary>
		/// <param name="visitor">
		/// An instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x060005FA RID: 1530 RVA: 0x000256A0 File Offset: 0x000238A0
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
		/// <typeparam name="TResultType">The type of the result produced by  visitor. </typeparam>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x060005FB RID: 1531 RVA: 0x000256B5 File Offset: 0x000238B5
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		// Token: 0x040001CF RID: 463
		private readonly ReadOnlyCollection<DbExpressionBinding> _inputs;
	}
}
