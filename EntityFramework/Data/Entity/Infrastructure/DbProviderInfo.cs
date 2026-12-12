using System;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Groups a pair of strings that identify a provider and server version together into a single object.
	/// </summary>
	/// <remarks>
	/// Instances of this class act as the key for resolving a <see cref="T:System.Data.Entity.Spatial.DbSpatialServices" /> for a specific
	/// provider from a <see cref="T:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver" />. This is typically used when registering spatial services
	/// in <see cref="T:System.Data.Entity.DbConfiguration" /> or when the spatial services specific to a provider is
	/// resolved by an implementation of <see cref="T:System.Data.Entity.Core.Common.DbProviderServices" />.
	/// </remarks>
	// Token: 0x02000751 RID: 1873
	public sealed class DbProviderInfo
	{
		/// <summary>
		/// Creates a new object for a given provider invariant name and manifest token.
		/// </summary>
		/// <param name="providerInvariantName">
		/// A string that identifies that provider. For example, the SQL Server
		/// provider uses the string "System.Data.SqlCient".
		/// </param>
		/// <param name="providerManifestToken">
		/// A string that identifies that version of the database server being used. For example, the SQL Server
		/// provider uses the string "2008" for SQL Server 2008. This cannot be null but may be empty.
		/// The manifest token is sometimes referred to as a version hint.
		/// </param>
		// Token: 0x060054F2 RID: 21746 RVA: 0x00172556 File Offset: 0x00170756
		public DbProviderInfo(string providerInvariantName, string providerManifestToken)
		{
			Check.NotEmpty(providerInvariantName, "providerInvariantName");
			Check.NotNull<string>(providerManifestToken, "providerManifestToken");
			this._providerInvariantName = providerInvariantName;
			this._providerManifestToken = providerManifestToken;
		}

		/// <summary>
		/// A string that identifies that provider. For example, the SQL Server
		/// provider uses the string "System.Data.SqlCient".
		/// </summary>
		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x060054F3 RID: 21747 RVA: 0x00172584 File Offset: 0x00170784
		public string ProviderInvariantName
		{
			get
			{
				return this._providerInvariantName;
			}
		}

		/// <summary>
		/// A string that identifies that version of the database server being used. For example, the SQL Server
		/// provider uses the string "2008" for SQL Server 2008. This cannot be null but may be empty.
		/// </summary>
		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x060054F4 RID: 21748 RVA: 0x0017258C File Offset: 0x0017078C
		public string ProviderManifestToken
		{
			get
			{
				return this._providerManifestToken;
			}
		}

		// Token: 0x060054F5 RID: 21749 RVA: 0x00172594 File Offset: 0x00170794
		private bool Equals(DbProviderInfo other)
		{
			return string.Equals(this._providerInvariantName, other._providerInvariantName) && string.Equals(this._providerManifestToken, other._providerManifestToken);
		}

		/// <inheritdoc />
		// Token: 0x060054F6 RID: 21750 RVA: 0x001725BC File Offset: 0x001707BC
		public override bool Equals(object obj)
		{
			DbProviderInfo dbProviderInfo = obj as DbProviderInfo;
			return dbProviderInfo != null && this.Equals(dbProviderInfo);
		}

		/// <inheritdoc />
		// Token: 0x060054F7 RID: 21751 RVA: 0x001725DC File Offset: 0x001707DC
		public override int GetHashCode()
		{
			return (this._providerInvariantName.GetHashCode() * 397) ^ this._providerManifestToken.GetHashCode();
		}

		// Token: 0x0400229A RID: 8858
		private readonly string _providerInvariantName;

		// Token: 0x0400229B RID: 8859
		private readonly string _providerManifestToken;
	}
}
