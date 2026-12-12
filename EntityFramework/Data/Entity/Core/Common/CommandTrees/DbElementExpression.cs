using System;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>Represents the conversion of the specified set argument to a singleton. This class cannot be inherited. </summary>
	// Token: 0x020000EA RID: 234
	public sealed class DbElementExpression : DbUnaryExpression
	{
		// Token: 0x06000602 RID: 1538 RVA: 0x00025735 File Offset: 0x00023935
		internal DbElementExpression(TypeUsage resultType, DbExpression argument)
			: base(DbExpressionKind.Element, resultType, argument)
		{
			this._singlePropertyUnwrapped = false;
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x00025748 File Offset: 0x00023948
		internal DbElementExpression(TypeUsage resultType, DbExpression argument, bool unwrapSingleProperty)
			: base(DbExpressionKind.Element, resultType, argument)
		{
			this._singlePropertyUnwrapped = unwrapSingleProperty;
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x0002575B File Offset: 0x0002395B
		internal bool IsSinglePropertyUnwrapped
		{
			get
			{
				return this._singlePropertyUnwrapped;
			}
		}

		/// <summary>Implements the visitor pattern for expressions that do not produce a result value.</summary>
		/// <param name="visitor">
		/// An instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x06000605 RID: 1541 RVA: 0x00025763 File Offset: 0x00023963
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
		// Token: 0x06000606 RID: 1542 RVA: 0x00025778 File Offset: 0x00023978
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		// Token: 0x040001D0 RID: 464
		private readonly bool _singlePropertyUnwrapped;
	}
}
