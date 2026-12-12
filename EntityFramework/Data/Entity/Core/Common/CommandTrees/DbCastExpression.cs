using System;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>Represents the type conversion of a single argument to the specified type. This class cannot be inherited. </summary>
	// Token: 0x020000E3 RID: 227
	public class DbCastExpression : DbUnaryExpression
	{
		// Token: 0x060005EB RID: 1515 RVA: 0x00025561 File Offset: 0x00023761
		internal DbCastExpression()
		{
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00025569 File Offset: 0x00023769
		internal DbCastExpression(TypeUsage type, DbExpression argument)
			: base(DbExpressionKind.Cast, type, argument)
		{
		}

		/// <summary>Implements the visitor pattern for expressions that do not produce a result value.</summary>
		/// <param name="visitor">
		/// An instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x060005ED RID: 1517 RVA: 0x00025574 File Offset: 0x00023774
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
		// Token: 0x060005EE RID: 1518 RVA: 0x00025589 File Offset: 0x00023789
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}
	}
}
