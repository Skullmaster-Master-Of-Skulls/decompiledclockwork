using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common;
using System.Data.Entity.Core.Common.CommandTrees;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Migrations.Model;
using System.Linq;

namespace System.Data.Entity.Migrations.Sql
{
	/// <summary>
	/// Common base class for providers that convert provider agnostic migration
	/// operations into database provider specific SQL commands.
	/// </summary>
	// Token: 0x02000714 RID: 1812
	public abstract class MigrationSqlGenerator
	{
		/// <summary>
		/// Gets or sets the provider manifest.
		/// </summary>
		/// <value>
		/// The provider manifest.
		/// </value>
		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x06004963 RID: 18787 RVA: 0x0015F4E6 File Offset: 0x0015D6E6
		// (set) Token: 0x06004964 RID: 18788 RVA: 0x0015F4EE File Offset: 0x0015D6EE
		protected DbProviderManifest ProviderManifest { get; set; }

		/// <summary>
		/// Converts a set of migration operations into database provider specific SQL.
		/// </summary>
		/// <param name="migrationOperations"> The operations to be converted. </param>
		/// <param name="providerManifestToken"> Token representing the version of the database being targeted. </param>
		/// <returns> A list of SQL statements to be executed to perform the migration operations. </returns>
		// Token: 0x06004965 RID: 18789
		public abstract IEnumerable<MigrationStatement> Generate(IEnumerable<MigrationOperation> migrationOperations, string providerManifestToken);

		/// <summary>
		/// Generates the SQL body for a stored procedure.
		/// </summary>
		/// <param name="commandTrees">The command trees representing the commands for an insert, update or delete operation.</param>
		/// <param name="rowsAffectedParameter">The rows affected parameter name.</param>
		/// <param name="providerManifestToken">The provider manifest token.</param>
		/// <returns>The SQL body for the stored procedure.</returns>
		// Token: 0x06004966 RID: 18790 RVA: 0x0015F4F7 File Offset: 0x0015D6F7
		public virtual string GenerateProcedureBody(ICollection<DbModificationCommandTree> commandTrees, string rowsAffectedParameter, string providerManifestToken)
		{
			return null;
		}

		/// <summary>
		/// Builds the store type usage for the specified <paramref name="storeTypeName" /> using the facets from the specified <paramref name="propertyModel" />.
		/// </summary>
		/// <param name="storeTypeName">Name of the store type.</param>
		/// <param name="propertyModel">The target property.</param>
		/// <returns>A store-specific TypeUsage</returns>
		// Token: 0x06004967 RID: 18791 RVA: 0x0015F518 File Offset: 0x0015D718
		protected virtual TypeUsage BuildStoreTypeUsage(string storeTypeName, PropertyModel propertyModel)
		{
			PrimitiveType primitiveType = this.ProviderManifest.GetStoreTypes().SingleOrDefault<PrimitiveType>((PrimitiveType p) => string.Equals(p.Name, storeTypeName, StringComparison.OrdinalIgnoreCase));
			if (primitiveType != null)
			{
				return TypeUsage.Create(primitiveType, propertyModel.ToFacetValues());
			}
			return null;
		}
	}
}
