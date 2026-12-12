using System;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>Represents the set intersection operation between the left and right operands. This class cannot be inherited. </summary>
	/// <remarks>
	/// DbIntersectExpression requires that its arguments have a common collection result type
	/// </remarks>
	// Token: 0x020000F2 RID: 242
	public sealed class DbIntersectExpression : DbBinaryExpression
	{
		// Token: 0x06000624 RID: 1572 RVA: 0x00025958 File Offset: 0x00023B58
		internal DbIntersectExpression(TypeUsage resultType, DbExpression left, DbExpression right)
			: base(DbExpressionKind.Intersect, resultType, left, right)
		{
		}

		/// <summary>Implements the visitor pattern for expressions that do not produce a result value.</summary>
		/// <param name="visitor">
		/// An instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x06000625 RID: 1573 RVA: 0x00025965 File Offset: 0x00023B65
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
		// Token: 0x06000626 RID: 1574 RVA: 0x0002597A File Offset: 0x00023B7A
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}
	}
}
