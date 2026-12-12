using System;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>Represents the logical AND of two Boolean arguments. This class cannot be inherited. </summary>
	// Token: 0x020000DE RID: 222
	public sealed class DbAndExpression : DbBinaryExpression
	{
		// Token: 0x060005D6 RID: 1494 RVA: 0x0002540E File Offset: 0x0002360E
		internal DbAndExpression(TypeUsage booleanResultType, DbExpression left, DbExpression right)
			: base(DbExpressionKind.And, booleanResultType, left, right)
		{
		}

		/// <summary>Implements the visitor pattern for expressions that do not produce a result value.</summary>
		/// <param name="visitor">
		/// An instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x060005D7 RID: 1495 RVA: 0x0002541A File Offset: 0x0002361A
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
		/// <typeparam name="TResultType">The type of the result produced by the  visitor .</typeparam>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x060005D8 RID: 1496 RVA: 0x0002542F File Offset: 0x0002362F
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}
	}
}
