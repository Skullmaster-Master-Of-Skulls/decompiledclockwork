using System;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>
	/// Represents a 'scan' of all elements of a given entity set.
	/// </summary>
	// Token: 0x02000138 RID: 312
	public class DbScanExpression : DbExpression
	{
		// Token: 0x06000A84 RID: 2692 RVA: 0x00035EB2 File Offset: 0x000340B2
		internal DbScanExpression()
		{
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x00035EBA File Offset: 0x000340BA
		internal DbScanExpression(TypeUsage collectionOfEntityType, EntitySetBase entitySet)
			: base(DbExpressionKind.Scan, collectionOfEntityType, true)
		{
			this._targetSet = entitySet;
		}

		/// <summary>Gets the metadata for the referenced entity or relationship set.</summary>
		/// <returns>The metadata for the referenced entity or relationship set.</returns>
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000A86 RID: 2694 RVA: 0x00035ECD File Offset: 0x000340CD
		public virtual EntitySetBase Target
		{
			get
			{
				return this._targetSet;
			}
		}

		/// <summary>Implements the visitor pattern for expressions that do not produce a result value.</summary>
		/// <param name="visitor">
		/// An instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x06000A87 RID: 2695 RVA: 0x00035ED5 File Offset: 0x000340D5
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
		// Token: 0x06000A88 RID: 2696 RVA: 0x00035EEA File Offset: 0x000340EA
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		// Token: 0x040002D2 RID: 722
		private readonly EntitySetBase _targetSet;
	}
}
