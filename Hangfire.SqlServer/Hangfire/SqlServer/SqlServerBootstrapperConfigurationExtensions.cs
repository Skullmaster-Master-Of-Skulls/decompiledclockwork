using System;

namespace Hangfire.SqlServer
{
	// Token: 0x02000032 RID: 50
	public static class SqlServerBootstrapperConfigurationExtensions
	{
		/// <summary>
		/// Tells the bootstrapper to use SQL Server as a job storage,
		/// that can be accessed using the given connection string or 
		/// its name.
		/// </summary>
		/// <param name="configuration">Configuration</param>
		/// <param name="nameOrConnectionString">Connection string or its name</param>
		// Token: 0x0600019F RID: 415 RVA: 0x000096C4 File Offset: 0x000078C4
		[Obsolete("Please use `GlobalConfiguration.UseSqlServerStorage` instead. Will be removed in version 2.0.0.")]
		public static SqlServerStorage UseSqlServerStorage(this IBootstrapperConfiguration configuration, string nameOrConnectionString)
		{
			SqlServerStorage sqlServerStorage = new SqlServerStorage(nameOrConnectionString);
			configuration.UseStorage(sqlServerStorage);
			return sqlServerStorage;
		}

		/// <summary>
		/// Tells the bootstrapper to use SQL Server as a job storage
		/// with the given options, that can be accessed using the specified
		/// connection string or its name.
		/// </summary>
		/// <param name="configuration">Configuration</param>
		/// <param name="nameOrConnectionString">Connection string or its name</param>
		/// <param name="options">Advanced options</param>
		// Token: 0x060001A0 RID: 416 RVA: 0x000096E4 File Offset: 0x000078E4
		[Obsolete("Please use `GlobalConfiguration.UseSqlServerStorage` instead. Will be removed in version 2.0.0.")]
		public static SqlServerStorage UseSqlServerStorage(this IBootstrapperConfiguration configuration, string nameOrConnectionString, SqlServerStorageOptions options)
		{
			SqlServerStorage sqlServerStorage = new SqlServerStorage(nameOrConnectionString, options);
			configuration.UseStorage(sqlServerStorage);
			return sqlServerStorage;
		}
	}
}
