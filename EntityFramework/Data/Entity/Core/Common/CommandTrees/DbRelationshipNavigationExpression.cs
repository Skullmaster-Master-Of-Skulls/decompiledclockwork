using System;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>Represents the navigation of a relationship. This class cannot be inherited.</summary>
	// Token: 0x02000105 RID: 261
	public sealed class DbRelationshipNavigationExpression : DbExpression
	{
		// Token: 0x0600067D RID: 1661 RVA: 0x00025FEE File Offset: 0x000241EE
		internal DbRelationshipNavigationExpression(TypeUsage resultType, RelationshipType relType, RelationshipEndMember fromEnd, RelationshipEndMember toEnd, DbExpression navigateFrom)
			: base(DbExpressionKind.RelationshipNavigation, resultType, true)
		{
			this._relation = relType;
			this._fromRole = fromEnd;
			this._toRole = toEnd;
			this._from = navigateFrom;
		}

		/// <summary>Gets the metadata for the relationship over which navigation occurs.</summary>
		/// <returns>The metadata for the relationship over which navigation occurs.</returns>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x00026018 File Offset: 0x00024218
		public RelationshipType Relationship
		{
			get
			{
				return this._relation;
			}
		}

		/// <summary>Gets the metadata for the relationship end to navigate from.</summary>
		/// <returns>The metadata for the relationship end to navigate from.</returns>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x00026020 File Offset: 0x00024220
		public RelationshipEndMember NavigateFrom
		{
			get
			{
				return this._fromRole;
			}
		}

		/// <summary>Gets the metadata for the relationship end to navigate to.</summary>
		/// <returns>The metadata for the relationship end to navigate to.</returns>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x00026028 File Offset: 0x00024228
		public RelationshipEndMember NavigateTo
		{
			get
			{
				return this._toRole;
			}
		}

		/// <summary>
		/// Gets an <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the starting point of the navigation and must be a reference to an entity instance.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the instance of the source relationship end from which navigation should occur.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException">The expression is null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// The expression is not associated with the command tree of the
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRelationshipNavigationExpression" />
		/// , or its result type is not equal or promotable to the reference type of the
		/// <see cref="P:System.Data.Entity.Core.Common.CommandTrees.DbRelationshipNavigationExpression.NavigateFrom" />
		/// property.
		/// </exception>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x00026030 File Offset: 0x00024230
		public DbExpression NavigationSource
		{
			get
			{
				return this._from;
			}
		}

		/// <summary>Implements the visitor pattern for expressions that do not produce a result value. </summary>
		/// <param name="visitor">
		/// An instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x06000682 RID: 1666 RVA: 0x00026038 File Offset: 0x00024238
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
		// Token: 0x06000683 RID: 1667 RVA: 0x0002604D File Offset: 0x0002424D
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		// Token: 0x040001F4 RID: 500
		private readonly RelationshipType _relation;

		// Token: 0x040001F5 RID: 501
		private readonly RelationshipEndMember _fromRole;

		// Token: 0x040001F6 RID: 502
		private readonly RelationshipEndMember _toRole;

		// Token: 0x040001F7 RID: 503
		private readonly DbExpression _from;
	}
}
