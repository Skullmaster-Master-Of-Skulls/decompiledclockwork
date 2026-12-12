using System;

namespace System.Data.Entity
{
	/// <summary>
	/// This attribute can be applied to a class derived from <see cref="T:System.Data.Entity.DbContext" /> to set which
	/// version of the DbContext and <see cref="T:System.Data.Entity.DbModelBuilder" /> conventions should be used when building
	/// a model from code--also known as "Code First". See the <see cref="T:System.Data.Entity.DbModelBuilderVersion" />
	/// enumeration for details about DbModelBuilder versions.
	/// </summary>
	/// <remarks>
	/// If the attribute is missing from DbContextthen DbContext will always use the latest
	/// version of the conventions.  This is equivalent to using DbModelBuilderVersion.Latest.
	/// </remarks>
	// Token: 0x02000736 RID: 1846
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public sealed class DbModelBuilderVersionAttribute : Attribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.DbModelBuilderVersionAttribute" /> class.
		/// </summary>
		/// <param name="version">
		/// The <see cref="T:System.Data.Entity.DbModelBuilder" /> conventions version to use.
		/// </param>
		// Token: 0x06005395 RID: 21397 RVA: 0x0016FEBE File Offset: 0x0016E0BE
		public DbModelBuilderVersionAttribute(DbModelBuilderVersion version)
		{
			if (!Enum.IsDefined(typeof(DbModelBuilderVersion), version))
			{
				throw new ArgumentOutOfRangeException("version");
			}
			this.Version = version;
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.DbModelBuilder" /> conventions version.
		/// </summary>
		/// <value>
		/// The <see cref="T:System.Data.Entity.DbModelBuilder" /> conventions version.
		/// </value>
		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x06005396 RID: 21398 RVA: 0x0016FEEF File Offset: 0x0016E0EF
		// (set) Token: 0x06005397 RID: 21399 RVA: 0x0016FEF7 File Offset: 0x0016E0F7
		public DbModelBuilderVersion Version { get; private set; }
	}
}
