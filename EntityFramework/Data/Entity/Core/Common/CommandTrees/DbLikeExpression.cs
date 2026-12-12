using System;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>Represents a string comparison against the specified pattern with an optional escape string. This class cannot be inherited.  </summary>
	// Token: 0x020000F8 RID: 248
	public sealed class DbLikeExpression : DbExpression
	{
		// Token: 0x0600063D RID: 1597 RVA: 0x00025B00 File Offset: 0x00023D00
		internal DbLikeExpression(TypeUsage booleanResultType, DbExpression input, DbExpression pattern, DbExpression escape)
			: base(DbExpressionKind.Like, booleanResultType, true)
		{
			this._argument = input;
			this._pattern = pattern;
			this._escape = escape;
		}

		/// <summary>Gets an expression that specifies the string to compare against the given pattern.</summary>
		/// <returns>An expression that specifies the string to compare against the given pattern.</returns>
		/// <exception cref="T:System.ArgumentNullException">The expression is null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// The expression is not associated with the command tree of
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLikeExpression" />
		/// , or its result type is not a string type.
		/// </exception>
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x00025B22 File Offset: 0x00023D22
		public DbExpression Argument
		{
			get
			{
				return this._argument;
			}
		}

		/// <summary>Gets an expression that specifies the pattern against which the given string should be compared.</summary>
		/// <returns>An expression that specifies the pattern against which the given string should be compared.</returns>
		/// <exception cref="T:System.ArgumentNullException">The expression is null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// The expression is not associated with the command tree of
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLikeExpression" />
		/// , or its result type is not a string type.
		/// </exception>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x00025B2A File Offset: 0x00023D2A
		public DbExpression Pattern
		{
			get
			{
				return this._pattern;
			}
		}

		/// <summary>Gets an expression that provides an optional escape string to use for the comparison.</summary>
		/// <returns>An expression that provides an optional escape string to use for the comparison.</returns>
		/// <exception cref="T:System.ArgumentNullException">The expression is null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// The expression is not associated with the command tree of
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLikeExpression" />
		/// , or its result type is not a string type.
		/// </exception>
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x00025B32 File Offset: 0x00023D32
		public DbExpression Escape
		{
			get
			{
				return this._escape;
			}
		}

		/// <summary>Implements the visitor pattern for expressions that do not produce a result value.</summary>
		/// <param name="visitor">
		/// An instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x06000641 RID: 1601 RVA: 0x00025B3A File Offset: 0x00023D3A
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
		// Token: 0x06000642 RID: 1602 RVA: 0x00025B4F File Offset: 0x00023D4F
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		// Token: 0x040001E0 RID: 480
		private readonly DbExpression _argument;

		// Token: 0x040001E1 RID: 481
		private readonly DbExpression _pattern;

		// Token: 0x040001E2 RID: 482
		private readonly DbExpression _escape;
	}
}
