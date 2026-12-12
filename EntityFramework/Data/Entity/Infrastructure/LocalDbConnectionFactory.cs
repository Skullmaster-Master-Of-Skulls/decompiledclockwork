using System;
using System.Data.Common;
using System.Data.Entity.Utilities;
using System.Globalization;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Instances of this class are used to create DbConnection objects for
	/// SQL Server LocalDb based on a given database name or connection string.
	/// </summary>
	/// <remarks>
	/// An instance of this class can be set on the <see cref="T:System.Data.Entity.Database" /> class or in the
	/// app.config/web.config for the application to cause all DbContexts created with no
	/// connection information or just a database name to use SQL Server LocalDb by default.
	/// This class is immutable since multiple threads may access instances simultaneously
	/// when creating connections.
	/// </remarks>
	// Token: 0x020006B6 RID: 1718
	public sealed class LocalDbConnectionFactory : IDbConnectionFactory
	{
		/// <summary>
		/// Creates a new instance of the connection factory for the given version of LocalDb.
		/// For SQL Server 2012 LocalDb use "v11.0".
		/// For SQL Server 2014 and later LocalDb use "mssqllocaldb".
		/// </summary>
		/// <param name="localDbVersion"> The LocalDb version to use. </param>
		// Token: 0x06004473 RID: 17523 RVA: 0x00144020 File Offset: 0x00142220
		public LocalDbConnectionFactory(string localDbVersion)
		{
			Check.NotEmpty(localDbVersion, "localDbVersion");
			this._localDbVersion = localDbVersion;
			this._baseConnectionString = "Integrated Security=True; MultipleActiveResultSets=True;";
		}

		/// <summary>
		/// Creates a new instance of the connection factory for the given version of LocalDb.
		/// For SQL Server 2012 LocalDb use "v11.0".
		/// For SQL Server 2014 and later LocalDb use "mssqllocaldb".
		/// </summary>
		/// <param name="localDbVersion"> The LocalDb version to use. </param>
		/// <param name="baseConnectionString"> The connection string to use for options to the database other than the 'Initial Catalog', 'Data Source', and 'AttachDbFilename'. The 'Initial Catalog' and 'AttachDbFilename' will be prepended to this string based on the database name when CreateConnection is called. The 'Data Source' will be set based on the LocalDbVersion argument. </param>
		// Token: 0x06004474 RID: 17524 RVA: 0x00144046 File Offset: 0x00142246
		public LocalDbConnectionFactory(string localDbVersion, string baseConnectionString)
		{
			Check.NotEmpty(localDbVersion, "localDbVersion");
			Check.NotNull<string>(baseConnectionString, "baseConnectionString");
			this._localDbVersion = localDbVersion;
			this._baseConnectionString = baseConnectionString;
		}

		/// <summary>
		/// The connection string to use for options to the database other than the 'Initial Catalog',
		/// 'Data Source', and 'AttachDbFilename'.
		/// The 'Initial Catalog' and 'AttachDbFilename' will be prepended to this string based on the
		/// database name when CreateConnection is called.
		/// The 'Data Source' will be set based on the LocalDbVersion argument.
		/// The default is 'Integrated Security=True;'.
		/// </summary>
		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06004475 RID: 17525 RVA: 0x00144074 File Offset: 0x00142274
		public string BaseConnectionString
		{
			get
			{
				return this._baseConnectionString;
			}
		}

		/// <summary>
		/// Creates a connection for SQL Server LocalDb based on the given database name or connection string.
		/// If the given string contains an '=' character then it is treated as a full connection string,
		/// otherwise it is treated as a database name only.
		/// </summary>
		/// <param name="nameOrConnectionString"> The database name or connection string. </param>
		/// <returns> An initialized DbConnection. </returns>
		// Token: 0x06004476 RID: 17526 RVA: 0x0014407C File Offset: 0x0014227C
		public DbConnection CreateConnection(string nameOrConnectionString)
		{
			Check.NotEmpty(nameOrConnectionString, "nameOrConnectionString");
			string text = (string.IsNullOrEmpty(AppDomain.CurrentDomain.GetData("DataDirectory") as string) ? " " : string.Format(CultureInfo.InvariantCulture, " AttachDbFilename=|DataDirectory|{0}.mdf; ", new object[] { nameOrConnectionString }));
			return new SqlConnectionFactory(string.Format(CultureInfo.InvariantCulture, "Data Source=(localdb)\\{1};{0};{2}", new object[] { this._baseConnectionString, this._localDbVersion, text })).CreateConnection(nameOrConnectionString);
		}

		// Token: 0x04001934 RID: 6452
		private readonly string _baseConnectionString;

		// Token: 0x04001935 RID: 6453
		private readonly string _localDbVersion;
	}
}
