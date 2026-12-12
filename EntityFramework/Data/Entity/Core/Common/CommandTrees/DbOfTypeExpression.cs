using System;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>Represents the retrieval of elements of the specified type from the given set argument. This class cannot be inherited.  </summary>
	// Token: 0x020000FD RID: 253
	public sealed class DbOfTypeExpression : DbUnaryExpression
	{
		// Token: 0x06000656 RID: 1622 RVA: 0x00025CAC File Offset: 0x00023EAC
		internal DbOfTypeExpression(DbExpressionKind ofTypeKind, TypeUsage collectionResultType, DbExpression argument, TypeUsage type)
			: base(ofTypeKind, collectionResultType, argument)
		{
			this._ofType = type;
		}

		/// <summary>Gets the metadata of the type of elements that should be retrieved from the set argument.</summary>
		/// <returns>The metadata of the type of elements that should be retrieved from the set argument. </returns>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x00025CBF File Offset: 0x00023EBF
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
		// Token: 0x06000658 RID: 1624 RVA: 0x00025CC7 File Offset: 0x00023EC7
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
		// Token: 0x06000659 RID: 1625 RVA: 0x00025CDC File Offset: 0x00023EDC
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		// Token: 0x040001E8 RID: 488
		private readonly TypeUsage _ofType;
	}
}
