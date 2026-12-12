using System;
using System.Data.Common;
using System.Data.Entity.Infrastructure.DependencyResolution;
using System.Data.Entity.Infrastructure.Interception;
using System.Data.Entity.Internal;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Globalization;
using System.IO;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Instances of this class are used to create DbConnection objects for
	/// SQL Server Compact Edition based on a given database name or connection string.
	/// </summary>
	/// <remarks>
	/// It is necessary to provide the provider invariant name of the SQL Server Compact
	/// Edition to use when creating an instance of this class.  This is because different
	/// versions of SQL Server Compact Editions use different invariant names.
	/// An instance of this class can be set on the <see cref="T:System.Data.Entity.Database" /> class to
	/// cause all DbContexts created with no connection information or just a database
	/// name or connection string to use SQL Server Compact Edition by default.
	/// This class is immutable since multiple threads may access instances simultaneously
	/// when creating connections.
	/// </remarks>
	// Token: 0x0200075E RID: 1886
	public sealed class SqlCeConnectionFactory : IDbConnectionFactory
	{
		/// <summary>
		/// Creates a new connection factory with empty (default) DatabaseDirectory and BaseConnectionString
		/// properties.
		/// </summary>
		/// <param name="providerInvariantName"> The provider invariant name that specifies the version of SQL Server Compact Edition that should be used. </param>
		// Token: 0x06005535 RID: 21813 RVA: 0x00172B10 File Offset: 0x00170D10
		public SqlCeConnectionFactory(string providerInvariantName)
		{
			Check.NotEmpty(providerInvariantName, "providerInvariantName");
			this._providerInvariantName = providerInvariantName;
			this._databaseDirectory = "|DataDirectory|";
			this._baseConnectionString = "";
		}

		/// <summary>
		/// Creates a new connection factory with the given DatabaseDirectory and BaseConnectionString properties.
		/// </summary>
		/// <param name="providerInvariantName"> The provider invariant name that specifies the version of SQL Server Compact Edition that should be used. </param>
		/// <param name="databaseDirectory"> The path to prepend to the database name that will form the file name used by SQL Server Compact Edition when it creates or reads the database file. An empty string means that SQL Server Compact Edition will use its default for the database file location. </param>
		/// <param name="baseConnectionString"> The connection string to use for options to the database other than the 'Data Source'. The Data Source will be prepended to this string based on the database name when CreateConnection is called. </param>
		// Token: 0x06005536 RID: 21814 RVA: 0x00172B44 File Offset: 0x00170D44
		public SqlCeConnectionFactory(string providerInvariantName, string databaseDirectory, string baseConnectionString)
		{
			Check.NotEmpty(providerInvariantName, "providerInvariantName");
			Check.NotNull<string>(databaseDirectory, "databaseDirectory");
			Check.NotNull<string>(baseConnectionString, "baseConnectionString");
			this._providerInvariantName = providerInvariantName;
			this._databaseDirectory = databaseDirectory;
			this._baseConnectionString = baseConnectionString;
		}

		/// <summary>
		/// The path to prepend to the database name that will form the file name used by
		/// SQL Server Compact Edition when it creates or reads the database file.
		/// The default value is "|DataDirectory|", which means the file will be placed
		/// in the designated data directory.
		/// </summary>
		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06005537 RID: 21815 RVA: 0x00172B90 File Offset: 0x00170D90
		public string DatabaseDirectory
		{
			get
			{
				return this._databaseDirectory;
			}
		}

		/// <summary>
		/// The connection string to use for options to the database other than the 'Data Source'.
		/// The Data Source will be prepended to this string based on the database name when
		/// CreateConnection is called.
		/// The default is the empty string, which means no other options will be used.
		/// </summary>
		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06005538 RID: 21816 RVA: 0x00172B98 File Offset: 0x00170D98
		public string BaseConnectionString
		{
			get
			{
				return this._baseConnectionString;
			}
		}

		/// <summary>
		/// The provider invariant name that specifies the version of SQL Server Compact Edition
		/// that should be used.
		/// </summary>
		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06005539 RID: 21817 RVA: 0x00172BA0 File Offset: 0x00170DA0
		public string ProviderInvariantName
		{
			get
			{
				return this._providerInvariantName;
			}
		}

		/// <summary>
		/// Creates a connection for SQL Server Compact Edition based on the given database name or connection string.
		/// If the given string contains an '=' character then it is treated as a full connection string,
		/// otherwise it is treated as a database name only.
		/// </summary>
		/// <param name="nameOrConnectionString"> The database name or connection string. </param>
		/// <returns> An initialized DbConnection. </returns>
		// Token: 0x0600553A RID: 21818 RVA: 0x00172BA8 File Offset: 0x00170DA8
		public DbConnection CreateConnection(string nameOrConnectionString)
		{
			Check.NotEmpty(nameOrConnectionString, "nameOrConnectionString");
			DbProviderFactory service = DbConfiguration.DependencyResolver.GetService<DbProviderFactory>(this.ProviderInvariantName);
			DbConnection dbConnection = service.CreateConnection();
			if (dbConnection == null)
			{
				throw Error.DbContext_ProviderReturnedNullConnection();
			}
			string text;
			if (DbHelpers.TreatAsConnectionString(nameOrConnectionString))
			{
				text = nameOrConnectionString;
			}
			else
			{
				if (!nameOrConnectionString.EndsWith(".sdf", true, null))
				{
					nameOrConnectionString += ".sdf";
				}
				string text2 = ((this.DatabaseDirectory.StartsWith("|", StringComparison.Ordinal) && this.DatabaseDirectory.EndsWith("|", StringComparison.Ordinal)) ? (this.DatabaseDirectory + nameOrConnectionString) : Path.Combine(this.DatabaseDirectory, nameOrConnectionString));
				text = string.Format(CultureInfo.InvariantCulture, "Data Source={0}; {1}", new object[] { text2, this.BaseConnectionString });
			}
			DbInterception.Dispatch.Connection.SetConnectionString(dbConnection, new DbConnectionPropertyInterceptionContext<string>().WithValue(text));
			return dbConnection;
		}

		// Token: 0x040022A6 RID: 8870
		private readonly string _databaseDirectory;

		// Token: 0x040022A7 RID: 8871
		private readonly string _baseConnectionString;

		// Token: 0x040022A8 RID: 8872
		private readonly string _providerInvariantName;
	}
}
