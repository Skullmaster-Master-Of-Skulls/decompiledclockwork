using System;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>Represents a predicate applied to filter an input set. This produces the set of elements that satisfy the predicate. This class cannot be inherited. </summary>
	// Token: 0x020000EE RID: 238
	public sealed class DbFilterExpression : DbExpression
	{
		// Token: 0x06000612 RID: 1554 RVA: 0x0002583A File Offset: 0x00023A3A
		internal DbFilterExpression(TypeUsage resultType, DbExpressionBinding input, DbExpression predicate)
			: base(DbExpressionKind.Filter, resultType, true)
		{
			this._input = input;
			this._predicate = predicate;
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> that specifies the input set.
		/// </summary>
		/// <returns>
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> that specifies the input set.
		/// </returns>
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x00025854 File Offset: 0x00023A54
		public DbExpressionBinding Input
		{
			get
			{
				return this._input;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the predicate used to filter the input set.
		/// </summary>
		/// <returns>
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the predicate used to filter the input set.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException">The expression is null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// The expression is not associated with the command tree of the
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFilterExpression" />
		/// , or its result type is not a Boolean type.
		/// </exception>
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x0002585C File Offset: 0x00023A5C
		public DbExpression Predicate
		{
			get
			{
				return this._predicate;
			}
		}

		/// <summary>Implements the visitor pattern for expressions that do not produce a result value.</summary>
		/// <param name="visitor">
		/// An instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x06000615 RID: 1557 RVA: 0x00025864 File Offset: 0x00023A64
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
		// Token: 0x06000616 RID: 1558 RVA: 0x00025879 File Offset: 0x00023A79
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		// Token: 0x040001D3 RID: 467
		private readonly DbExpressionBinding _input;

		// Token: 0x040001D4 RID: 468
		private readonly DbExpression _predicate;
	}
}
