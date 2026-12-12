using System;
using System.Data.Common;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// This class is used by <see cref="T:System.Data.Entity.Infrastructure.CommitFailureHandler" /> to write and read transaction tracing information
	/// from the database.
	/// To customize the definition of the transaction table you can derive from
	/// this class and override <see cref="M:System.Data.Entity.Infrastructure.TransactionContext.OnModelCreating(System.Data.Entity.DbModelBuilder)" />. Derived classes can be registered
	/// using <see cref="T:System.Data.Entity.DbConfiguration" />.
	/// </summary>
	/// <remarks>
	/// By default EF will poll the resolved <see cref="T:System.Data.Entity.Infrastructure.TransactionContext" /> to check wether the database schema is compatible and
	/// will try to modify it accordingly if it's not. To disable this check call
	/// <code>Database.SetInitializer&lt;TTransactionContext&gt;(null)</code> where TTransactionContext is the type of the resolved context.
	/// </remarks>
	// Token: 0x02000199 RID: 409
	public class TransactionContext : DbContext
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Infrastructure.TransactionContext" /> class.
		/// </summary>
		/// <param name="existingConnection">The connection used by the context for which the transactions will be recorded.</param>
		// Token: 0x06000DEC RID: 3564 RVA: 0x0003D8EF File Offset: 0x0003BAEF
		public TransactionContext(DbConnection existingConnection)
			: base(existingConnection, false)
		{
			base.Configuration.ValidateOnSaveEnabled = false;
		}

		/// <summary>
		/// Gets or sets a <see cref="T:System.Data.Entity.DbSet`1" /> that can be used to read and write <see cref="T:System.Data.Entity.Infrastructure.TransactionRow" /> instances.
		/// </summary>
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000DED RID: 3565 RVA: 0x0003D905 File Offset: 0x0003BB05
		// (set) Token: 0x06000DEE RID: 3566 RVA: 0x0003D90D File Offset: 0x0003BB0D
		public virtual IDbSet<TransactionRow> Transactions { get; set; }

		/// <inheritdoc />
		// Token: 0x06000DEF RID: 3567 RVA: 0x0003D916 File Offset: 0x0003BB16
		protected override void OnModelCreating(DbModelBuilder modelBuilder)
		{
			modelBuilder.Entity<TransactionRow>().ToTable("__TransactionHistory");
		}

		// Token: 0x040003B8 RID: 952
		private const string _defaultTableName = "__TransactionHistory";
	}
}
