using System;
using Hangfire.Annotations;
using Hangfire.SqlServer;

namespace Hangfire
{
	// Token: 0x0200001A RID: 26
	public static class SqlServerStorageExtensions
	{
		// Token: 0x06000091 RID: 145 RVA: 0x000041A0 File Offset: 0x000023A0
		public static IGlobalConfiguration<SqlServerStorage> UseSqlServerStorage([NotNull] this IGlobalConfiguration configuration, [NotNull] string nameOrConnectionString)
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			if (nameOrConnectionString == null)
			{
				throw new ArgumentNullException("nameOrConnectionString");
			}
			SqlServerStorage sqlServerStorage = new SqlServerStorage(nameOrConnectionString);
			return configuration.UseStorage(sqlServerStorage);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000041E4 File Offset: 0x000023E4
		public static IGlobalConfiguration<SqlServerStorage> UseSqlServerStorage([NotNull] this IGlobalConfiguration configuration, [NotNull] string nameOrConnectionString, [NotNull] SqlServerStorageOptions options)
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			if (nameOrConnectionString == null)
			{
				throw new ArgumentNullException("nameOrConnectionString");
			}
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			SqlServerStorage sqlServerStorage = new SqlServerStorage(nameOrConnectionString, options);
			return configuration.UseStorage(sqlServerStorage);
		}
	}
}
