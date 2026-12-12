using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.Internal;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>
	/// Represents an arithmetic operation applied to numeric arguments.
	/// Addition, subtraction, multiplication, division, modulo, and negation are arithmetic operations.
	/// This class cannot be inherited.
	/// </summary>
	// Token: 0x020000E0 RID: 224
	public sealed class DbArithmeticExpression : DbExpression
	{
		// Token: 0x060005DE RID: 1502 RVA: 0x00025498 File Offset: 0x00023698
		internal DbArithmeticExpression(DbExpressionKind kind, TypeUsage numericResultType, DbExpressionList args)
			: base(kind, numericResultType, true)
		{
			this._args = args;
		}

		/// <summary>
		/// Gets the list of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> elements that define the current arguments.
		/// </summary>
		/// <returns>
		/// A fixed-size list of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> elements.
		/// </returns>
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x000254AA File Offset: 0x000236AA
		public IList<DbExpression> Arguments
		{
			get
			{
				return this._args;
			}
		}

		/// <summary>Implements the visitor pattern for expressions that do not produce a result value.</summary>
		/// <param name="visitor">
		/// An instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x060005E0 RID: 1504 RVA: 0x000254B2 File Offset: 0x000236B2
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
		// Token: 0x060005E1 RID: 1505 RVA: 0x000254C7 File Offset: 0x000236C7
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		// Token: 0x040001C2 RID: 450
		private readonly DbExpressionList _args;
	}
}
