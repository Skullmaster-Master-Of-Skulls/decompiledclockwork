using System;
using System.Data.Common;
using System.Data.Entity.Infrastructure.Interception;
using System.Data.Entity.Internal;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Data.SqlClient;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Instances of this class are used to create DbConnection objects for
	/// SQL Server based on a given database name or connection string. By default, the connection is
	/// made to '.\SQLEXPRESS'.  This can be changed by changing the base connection
	/// string when constructing a factory instance.
	/// </summary>
	/// <remarks>
	/// An instance of this class can be set on the <see cref="T:System.Data.Entity.Database" /> class to
	/// cause all DbContexts created with no connection information or just a database
	/// name or connection string to use SQL Server by default.
	/// This class is immutable since multiple threads may access instances simultaneously
	/// when creating connections.
	/// </remarks>
	// Token: 0x0200075F RID: 1887
	public sealed class SqlConnectionFactory : IDbConnectionFactory
	{
		/// <summary>
		/// Creates a new connection factory with a default BaseConnectionString property of
		/// 'Data Source=.\SQLEXPRESS; Integrated Security=True; MultipleActiveResultSets=True;'.
		/// </summary>
		// Token: 0x0600553B RID: 21819 RVA: 0x00172C93 File Offset: 0x00170E93
		public SqlConnectionFactory()
		{
			this._baseConnectionString = "Data Source=.\\SQLEXPRESS; Integrated Security=True; MultipleActiveResultSets=True;";
		}

		/// <summary>
		/// Creates a new connection factory with the given BaseConnectionString property.
		/// </summary>
		/// <param name="baseConnectionString"> The connection string to use for options to the database other than the 'Initial Catalog'. The 'Initial Catalog' will be prepended to this string based on the database name when CreateConnection is called. </param>
		// Token: 0x0600553C RID: 21820 RVA: 0x00172CA6 File Offset: 0x00170EA6
		public SqlConnectionFactory(string baseConnectionString)
		{
			Check.NotNull<string>(baseConnectionString, "baseConnectionString");
			this._baseConnectionString = baseConnectionString;
		}

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x0600553D RID: 21821 RVA: 0x00172CC1 File Offset: 0x00170EC1
		// (set) Token: 0x0600553E RID: 21822 RVA: 0x00172CDD File Offset: 0x00170EDD
		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
		internal Func<string, DbProviderFactory> ProviderFactory
		{
			get
			{
				return this._providerFactoryCreator ?? new Func<string, DbProviderFactory>(DbConfiguration.DependencyResolver.GetService<DbProviderFactory>);
			}
			set
			{
				this._providerFactoryCreator = value;
			}
		}

		/// <summary>
		/// The connection string to use for options to the database other than the 'Initial Catalog'.
		/// The 'Initial Catalog' will  be prepended to this string based on the database name when
		/// CreateConnection is called.
		/// The default is 'Data Source=.\SQLEXPRESS; Integrated Security=True;'.
		/// </summary>
		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x0600553F RID: 21823 RVA: 0x00172CE6 File Offset: 0x00170EE6
		public string BaseConnectionString
		{
			get
			{
				return this._baseConnectionString;
			}
		}

		/// <summary>
		/// Creates a connection for SQL Server based on the given database name or connection string.
		/// If the given string contains an '=' character then it is treated as a full connection string,
		/// otherwise it is treated as a database name only.
		/// </summary>
		/// <param name="nameOrConnectionString"> The database name or connection string. </param>
		/// <returns> An initialized DbConnection. </returns>
		// Token: 0x06005540 RID: 21824 RVA: 0x00172CF0 File Offset: 0x00170EF0
		[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
		[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
		public DbConnection CreateConnection(string nameOrConnectionString)
		{
			Check.NotEmpty(nameOrConnectionString, "nameOrConnectionString");
			string text = nameOrConnectionString;
			if (!DbHelpers.TreatAsConnectionString(nameOrConnectionString))
			{
				if (nameOrConnectionString.EndsWith(".mdf", true, null))
				{
					throw Error.SqlConnectionFactory_MdfNotSupported(nameOrConnectionString);
				}
				text = new SqlConnectionStringBuilder(this.BaseConnectionString)
				{
					InitialCatalog = nameOrConnectionString
				}.ConnectionString;
			}
			DbConnection dbConnection = null;
			try
			{
				dbConnection = this.ProviderFactory("System.Data.SqlClient").CreateConnection();
				DbInterception.Dispatch.Connection.SetConnectionString(dbConnection, new DbConnectionPropertyInterceptionContext<string>().WithValue(text));
			}
			catch
			{
				dbConnection = new SqlConnection();
				DbInterception.Dispatch.Connection.SetConnectionString(dbConnection, new DbConnectionPropertyInterceptionContext<string>().WithValue(text));
			}
			return dbConnection;
		}

		// Token: 0x040022A9 RID: 8873
		private readonly string _baseConnectionString;

		// Token: 0x040022AA RID: 8874
		private Func<string, DbProviderFactory> _providerFactoryCreator;
	}
}
