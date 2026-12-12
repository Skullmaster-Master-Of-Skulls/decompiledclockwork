using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity
{
	/// <summary>
	/// A value from this enumeration can be provided directly to the <see cref="T:System.Data.Entity.DbModelBuilder" />
	/// class or can be used in the <see cref="T:System.Data.Entity.DbModelBuilderVersionAttribute" /> applied to
	/// a class derived from <see cref="T:System.Data.Entity.DbContext" />. The value used defines which version of
	/// the DbContext and DbModelBuilder conventions should be used when building a model from
	/// code--also known as "Code First".
	/// </summary>
	/// <remarks>
	/// Using DbModelBuilderVersion.Latest ensures that all the latest functionality is available
	/// when upgrading to a new release of the Entity Framework. However, it may result in an
	/// application behaving differently with the new release than it did with a previous release.
	/// This can be avoided by using a specific version of the conventions, but if a version
	/// other than the latest is set then not all the latest functionality will be available.
	/// </remarks>
	// Token: 0x02000735 RID: 1845
	public enum DbModelBuilderVersion
	{
		/// <summary>
		/// Indicates that the latest version of the <see cref="T:System.Data.Entity.DbModelBuilder" /> and
		/// <see cref="T:System.Data.Entity.DbContext" /> conventions should be used.
		/// </summary>
		// Token: 0x04002269 RID: 8809
		Latest,
		/// <summary>
		/// Indicates that the version of the <see cref="T:System.Data.Entity.DbModelBuilder" /> and
		/// <see cref="T:System.Data.Entity.DbContext" /> conventions shipped with Entity Framework v4.1
		/// should be used.
		/// </summary>
		// Token: 0x0400226A RID: 8810
		[SuppressMessage("Microsoft.Naming", "CA1707:IdentifiersShouldNotContainUnderscores")]
		V4_1,
		/// <summary>
		/// Indicates that the version of the <see cref="T:System.Data.Entity.DbModelBuilder" /> and
		/// <see cref="T:System.Data.Entity.DbContext" /> conventions shipped with Entity Framework v5.0
		/// when targeting .Net Framework 4 should be used.
		/// </summary>
		// Token: 0x0400226B RID: 8811
		[SuppressMessage("Microsoft.Naming", "CA1707:IdentifiersShouldNotContainUnderscores")]
		V5_0_Net4,
		/// <summary>
		/// Indicates that the version of the <see cref="T:System.Data.Entity.DbModelBuilder" /> and
		/// <see cref="T:System.Data.Entity.DbContext" /> conventions shipped with Entity Framework v5.0
		/// should be used.
		/// </summary>
		// Token: 0x0400226C RID: 8812
		[SuppressMessage("Microsoft.Naming", "CA1707:IdentifiersShouldNotContainUnderscores")]
		V5_0,
		/// <summary>
		/// Indicates that the version of the <see cref="T:System.Data.Entity.DbModelBuilder" /> and
		/// <see cref="T:System.Data.Entity.DbContext" /> conventions shipped with Entity Framework v6.0
		/// should be used.
		/// </summary>
		// Token: 0x0400226D RID: 8813
		[SuppressMessage("Microsoft.Naming", "CA1707:IdentifiersShouldNotContainUnderscores")]
		V6_0
	}
}
