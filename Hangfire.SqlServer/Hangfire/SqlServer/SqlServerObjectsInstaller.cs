using System;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Reflection;
using Dapper;
using Hangfire.Logging;

namespace Hangfire.SqlServer
{
	// Token: 0x0200002C RID: 44
	public static class SqlServerObjectsInstaller
	{
		// Token: 0x0600011B RID: 283 RVA: 0x00006C9C File Offset: 0x00004E9C
		public static void Install(DbConnection connection)
		{
			SqlServerObjectsInstaller.Install(connection, null);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00006CA8 File Offset: 0x00004EA8
		public static void Install(DbConnection connection, string schema)
		{
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			SqlServerObjectsInstaller.Log.Info("Start installing Hangfire SQL objects...");
			if (!SqlServerObjectsInstaller.IsSqlEditionSupported(connection))
			{
				throw new PlatformNotSupportedException("The SQL Server edition of the target server is unsupported, e.g. SQL Azure.");
			}
			string text = SqlServerObjectsInstaller.GetStringResource(typeof(SqlServerObjectsInstaller).GetTypeInfo().Assembly, "Hangfire.SqlServer.Install.sql");
			text = text.Replace("SET @TARGET_SCHEMA_VERSION = 5;", "SET @TARGET_SCHEMA_VERSION = " + SqlServerObjectsInstaller.RequiredSchemaVersion + ";");
			text = text.Replace("$(HangFireSchema)", (!string.IsNullOrWhiteSpace(schema)) ? schema : Constants.DefaultSchema);
			for (int i = 0; i < 3; i++)
			{
				try
				{
					connection.Execute(text, null, null, new int?(0), null);
					break;
				}
				catch (DbException ex)
				{
					if (ex.ErrorCode != 1205)
					{
						throw;
					}
					SqlServerObjectsInstaller.Log.WarnException("Deadlock occurred during automatic migration execution. Retrying...", ex);
				}
			}
			SqlServerObjectsInstaller.Log.Info("Hangfire SQL objects installed.");
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00006DCC File Offset: 0x00004FCC
		private static bool IsSqlEditionSupported(DbConnection connection)
		{
			int num = connection.Query<int>("SELECT SERVERPROPERTY ( 'EngineEdition' )", null, null, true, null, null).Single<int>();
			return num >= 2 && num <= 5;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00006E14 File Offset: 0x00005014
		private static string GetStringResource(Assembly assembly, string resourceName)
		{
			string text;
			using (Stream manifestResourceStream = assembly.GetManifestResourceStream(resourceName))
			{
				if (manifestResourceStream == null)
				{
					throw new InvalidOperationException(string.Format("Requested resource `{0}` was not found in the assembly `{1}`.", resourceName, assembly));
				}
				using (StreamReader streamReader = new StreamReader(manifestResourceStream))
				{
					text = streamReader.ReadToEnd();
				}
			}
			return text;
		}

		// Token: 0x04000079 RID: 121
		public static readonly int RequiredSchemaVersion = 5;

		// Token: 0x0400007A RID: 122
		private const int RetryAttempts = 3;

		// Token: 0x0400007B RID: 123
		private static readonly ILog Log = LogProvider.GetLogger(typeof(SqlServerStorage));

		// Token: 0x02000066 RID: 102
		private static class SqlEngineEdition
		{
			// Token: 0x04000149 RID: 329
			public const int Personal = 1;

			// Token: 0x0400014A RID: 330
			public const int Standard = 2;

			// Token: 0x0400014B RID: 331
			public const int Enterprise = 3;

			// Token: 0x0400014C RID: 332
			public const int Express = 4;

			// Token: 0x0400014D RID: 333
			public const int SqlAzure = 5;
		}
	}
}
