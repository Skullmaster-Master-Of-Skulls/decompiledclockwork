using System;
using System.Data.Entity.Core.Metadata.Edm;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>Implements the basic functionality required by expressions that accept a single expression argument. </summary>
	// Token: 0x020000E2 RID: 226
	public abstract class DbUnaryExpression : DbExpression
	{
		// Token: 0x060005E8 RID: 1512 RVA: 0x0002553F File Offset: 0x0002373F
		internal DbUnaryExpression()
		{
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00025547 File Offset: 0x00023747
		internal DbUnaryExpression(DbExpressionKind kind, TypeUsage resultType, DbExpression argument)
			: base(kind, resultType, true)
		{
			this._argument = argument;
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that defines the argument.
		/// </summary>
		/// <returns>
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that defines the argument.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException">The expression is null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// The expression is not associated with the command tree of a
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbUnaryExpression" />
		/// , or its result type is not equal or promotable to the required type for the argument.
		/// </exception>
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x00025559 File Offset: 0x00023759
		public virtual DbExpression Argument
		{
			get
			{
				return this._argument;
			}
		}

		// Token: 0x040001C6 RID: 454
		private readonly DbExpression _argument;
	}
}
