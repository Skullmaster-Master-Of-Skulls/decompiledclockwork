using System;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>
	/// Specifies a sort key that can be used as part of the sort order in a
	/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortExpression" />
	/// . This class cannot be inherited.
	/// </summary>
	// Token: 0x02000107 RID: 263
	public sealed class DbSortClause
	{
		// Token: 0x0600068A RID: 1674 RVA: 0x000260C6 File Offset: 0x000242C6
		internal DbSortClause(DbExpression key, bool asc, string collation)
		{
			this._expr = key;
			this._asc = asc;
			this._coll = collation;
		}

		/// <summary>Gets a Boolean value indicating whether or not this sort key uses an ascending sort order.</summary>
		/// <returns>true if this sort key uses an ascending sort order; otherwise, false.</returns>
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x000260E3 File Offset: 0x000242E3
		public bool Ascending
		{
			get
			{
				return this._asc;
			}
		}

		/// <summary>Gets a string value that specifies the collation for this sort key.</summary>
		/// <returns>A string value that specifies the collation for this sort key.</returns>
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x000260EB File Offset: 0x000242EB
		public string Collation
		{
			get
			{
				return this._coll;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that provides the value for this sort key.
		/// </summary>
		/// <returns>
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that provides the value for this sort key.
		/// </returns>
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600068D RID: 1677 RVA: 0x000260F3 File Offset: 0x000242F3
		public DbExpression Expression
		{
			get
			{
				return this._expr;
			}
		}

		// Token: 0x040001FB RID: 507
		private readonly DbExpression _expr;

		// Token: 0x040001FC RID: 508
		private readonly bool _asc;

		// Token: 0x040001FD RID: 509
		private readonly string _coll;
	}
}
