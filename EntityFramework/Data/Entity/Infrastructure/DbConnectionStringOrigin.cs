using System;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Describes the origin of the database connection string associated with a <see cref="T:System.Data.Entity.DbContext" />.
	/// </summary>
	// Token: 0x0200074A RID: 1866
	public enum DbConnectionStringOrigin
	{
		/// <summary>
		/// The connection string was created by convention.
		/// </summary>
		// Token: 0x0400227E RID: 8830
		Convention,
		/// <summary>
		/// The connection string was read from external configuration.
		/// </summary>
		// Token: 0x0400227F RID: 8831
		Configuration,
		/// <summary>
		/// The connection string was explicitly specified at runtime.
		/// </summary>
		// Token: 0x04002280 RID: 8832
		UserCode,
		/// <summary>
		/// The connection string was overriden by connection information supplied to DbContextInfo.
		/// </summary>
		// Token: 0x04002281 RID: 8833
		DbContextInfo
	}
}
