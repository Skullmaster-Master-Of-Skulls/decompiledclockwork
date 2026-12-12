using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.Internal;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>
	/// Represents the When, Then, and Else clauses of the
	/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCaseExpression" />
	/// . This class cannot be inherited.
	/// </summary>
	// Token: 0x020000E1 RID: 225
	public sealed class DbCaseExpression : DbExpression
	{
		// Token: 0x060005E2 RID: 1506 RVA: 0x000254DC File Offset: 0x000236DC
		internal DbCaseExpression(TypeUsage commonResultType, DbExpressionList whens, DbExpressionList thens, DbExpression elseExpr)
			: base(DbExpressionKind.Case, commonResultType, true)
		{
			this._when = whens;
			this._then = thens;
			this._else = elseExpr;
		}

		/// <summary>
		/// Gets the When clauses of this <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCaseExpression" />.
		/// </summary>
		/// <returns>
		/// The When clauses of this <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCaseExpression" />.
		/// </returns>
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x000254FD File Offset: 0x000236FD
		public IList<DbExpression> When
		{
			get
			{
				return this._when;
			}
		}

		/// <summary>
		/// Gets the Then clauses of this <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCaseExpression" />.
		/// </summary>
		/// <returns>
		/// The Then clauses of this <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCaseExpression" />.
		/// </returns>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x00025505 File Offset: 0x00023705
		public IList<DbExpression> Then
		{
			get
			{
				return this._then;
			}
		}

		/// <summary>
		/// Gets the Else clause of this <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCaseExpression" />.
		/// </summary>
		/// <returns>
		/// The Else clause of this <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCaseExpression" />.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException">The expression is null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// The expression is not associated with the command tree of the
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCaseExpression" />
		/// ,or its result type is not equal or promotable to the result type of the
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCaseExpression" />
		/// .
		/// </exception>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x0002550D File Offset: 0x0002370D
		public DbExpression Else
		{
			get
			{
				return this._else;
			}
		}

		/// <summary>Implements the visitor pattern for expressions that do not produce a result value.</summary>
		/// <param name="visitor">
		/// An instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x060005E6 RID: 1510 RVA: 0x00025515 File Offset: 0x00023715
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
		// Token: 0x060005E7 RID: 1511 RVA: 0x0002552A File Offset: 0x0002372A
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		// Token: 0x040001C3 RID: 451
		private readonly DbExpressionList _when;

		// Token: 0x040001C4 RID: 452
		private readonly DbExpressionList _then;

		// Token: 0x040001C5 RID: 453
		private readonly DbExpression _else;
	}
}
