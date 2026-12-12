using System;
using System.Data.Entity.Migrations.Model;

namespace System.Data.Entity.Migrations.Infrastructure
{
	/// <summary>
	/// Explicitly implemented by <see cref="T:System.Data.Entity.Migrations.DbMigration" /> to prevent certain members from showing up
	/// in the IntelliSense of scaffolded migrations.
	/// </summary>
	// Token: 0x02000282 RID: 642
	public interface IDbMigration
	{
		/// <summary>
		/// Adds a custom <see cref="T:System.Data.Entity.Migrations.Model.MigrationOperation" /> to the migration.
		/// Custom operation implementors are encouraged to create extension methods on
		/// <see cref="T:System.Data.Entity.Migrations.Infrastructure.IDbMigration" /> that provide a fluent-style API for adding new operations.
		/// </summary>
		/// <param name="migrationOperation"> The operation to add. </param>
		// Token: 0x060016A6 RID: 5798
		void AddOperation(MigrationOperation migrationOperation);
	}
}
