using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.Internal;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>
	/// Allows the application of a lambda function to arguments represented by
	/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" />
	/// objects.
	/// </summary>
	// Token: 0x020000F7 RID: 247
	public sealed class DbLambdaExpression : DbExpression
	{
		// Token: 0x06000638 RID: 1592 RVA: 0x00025AAC File Offset: 0x00023CAC
		internal DbLambdaExpression(TypeUsage resultType, DbLambda lambda, DbExpressionList args)
			: base(DbExpressionKind.Lambda, resultType, true)
		{
			this._lambda = lambda;
			this._arguments = args;
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLambda" /> representing the Lambda function applied by this expression.
		/// </summary>
		/// <returns>
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLambda" /> representing the Lambda function applied by this expression.
		/// </returns>
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x00025AC6 File Offset: 0x00023CC6
		public DbLambda Lambda
		{
			get
			{
				return this._lambda;
			}
		}

		/// <summary>
		/// Gets a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> list that provides the arguments to which the Lambda function should be applied.
		/// </summary>
		/// <returns>
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> list.
		/// </returns>
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x00025ACE File Offset: 0x00023CCE
		public IList<DbExpression> Arguments
		{
			get
			{
				return this._arguments;
			}
		}

		/// <summary>The visitor pattern method for expression visitors that do not produce a result value.</summary>
		/// <param name="visitor">
		/// An instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null</exception>
		// Token: 0x0600063B RID: 1595 RVA: 0x00025AD6 File Offset: 0x00023CD6
		public override void Accept(DbExpressionVisitor visitor)
		{
			Check.NotNull<DbExpressionVisitor>(visitor, "visitor");
			visitor.Visit(this);
		}

		/// <summary>The visitor pattern method for expression visitors that produce a result value of a specific type.</summary>
		/// <returns>The type of the result produced by the expression visitor.</returns>
		/// <param name="visitor">
		/// An instance of a typed <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" /> that produces a result value of type TResultType.
		/// </param>
		/// <typeparam name="TResultType">The type of the result produced by  visitor </typeparam>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null</exception>
		// Token: 0x0600063C RID: 1596 RVA: 0x00025AEB File Offset: 0x00023CEB
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		// Token: 0x040001DE RID: 478
		private readonly DbLambda _lambda;

		// Token: 0x040001DF RID: 479
		private readonly DbExpressionList _arguments;
	}
}
