using System;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>Represents the type comparison of a single argument against the specified type. This class cannot be inherited. </summary>
	// Token: 0x020000F5 RID: 245
	public sealed class DbIsOfExpression : DbUnaryExpression
	{
		// Token: 0x0600062E RID: 1582 RVA: 0x00025A03 File Offset: 0x00023C03
		internal DbIsOfExpression(DbExpressionKind isOfKind, TypeUsage booleanResultType, DbExpression argument, TypeUsage isOfType)
			: base(isOfKind, booleanResultType, argument)
		{
			this._ofType = isOfType;
		}

		/// <summary>Gets the type metadata that the type metadata of the argument should be compared to.</summary>
		/// <returns>The type metadata that the type metadata of the argument should be compared to.</returns>
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x00025A16 File Offset: 0x00023C16
		public TypeUsage OfType
		{
			get
			{
				return this._ofType;
			}
		}

		/// <summary>Implements the visitor pattern for expressions that do not produce a result value.</summary>
		/// <param name="visitor">
		/// An instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x06000630 RID: 1584 RVA: 0x00025A1E File Offset: 0x00023C1E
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
		// Token: 0x06000631 RID: 1585 RVA: 0x00025A33 File Offset: 0x00023C33
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		// Token: 0x040001DA RID: 474
		private readonly TypeUsage _ofType;
	}
}
