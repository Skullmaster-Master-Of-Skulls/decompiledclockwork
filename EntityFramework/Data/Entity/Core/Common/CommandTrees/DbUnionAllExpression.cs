using System;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>
	/// Represents the set union (without duplicate removal) operation between the left and right operands.
	/// </summary>
	/// <remarks>
	/// DbUnionAllExpression requires that its arguments have a common collection result type
	/// </remarks>
	// Token: 0x02000137 RID: 311
	public sealed class DbUnionAllExpression : DbBinaryExpression
	{
		// Token: 0x06000A81 RID: 2689 RVA: 0x00035E7B File Offset: 0x0003407B
		internal DbUnionAllExpression(TypeUsage resultType, DbExpression left, DbExpression right)
			: base(DbExpressionKind.UnionAll, resultType, left, right)
		{
		}

		/// <summary>Implements the visitor pattern for expressions that do not produce a result value.</summary>
		/// <param name="visitor">
		/// An instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x06000A82 RID: 2690 RVA: 0x00035E88 File Offset: 0x00034088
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
		// Token: 0x06000A83 RID: 2691 RVA: 0x00035E9D File Offset: 0x0003409D
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}
	}
}
