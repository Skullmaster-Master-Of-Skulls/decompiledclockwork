using System;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Infrastructure.DependencyResolution;
using System.Data.Entity.Migrations;
using System.Data.Entity.Utilities;

namespace System.Data.Entity
{
	/// <summary>
	/// An implementation of <see cref="T:System.Data.Entity.IDatabaseInitializer`1" /> that will use Code First Migrations
	/// to update the database to the latest version.
	/// </summary>
	/// <typeparam name="TContext">The type of the context.</typeparam>
	/// <typeparam name="TMigrationsConfiguration">The type of the migrations configuration to use during initialization.</typeparam>
	// Token: 0x020006C9 RID: 1737
	public class MigrateDatabaseToLatestVersion<TContext, TMigrationsConfiguration> : IDatabaseInitializer<TContext> where TContext : DbContext where TMigrationsConfiguration : DbMigrationsConfiguration<TContext>, new()
	{
		// Token: 0x060044EE RID: 17646 RVA: 0x0014520C File Offset: 0x0014340C
		static MigrateDatabaseToLatestVersion()
		{
			DbConfigurationManager.Instance.EnsureLoadedForContext(typeof(TContext));
		}

		/// <summary>
		/// Initializes a new instance of the MigrateDatabaseToLatestVersion class that will use
		/// the connection information from a context constructed using the default constructor 
		/// or registered factory if applicable
		/// </summary>
		// Token: 0x060044EF RID: 17647 RVA: 0x00145222 File Offset: 0x00143422
		public MigrateDatabaseToLatestVersion()
			: this(false)
		{
		}

		/// <summary>
		/// Initializes a new instance of the MigrateDatabaseToLatestVersion class specifying whether to
		/// use the connection information from the context that triggered initialization to perform the migration.
		/// </summary>
		/// <param name="useSuppliedContext">
		/// If set to <c>true</c> the initializer is run using the connection information from the context that 
		/// triggered initialization. Otherwise, the connection information will be taken from a context constructed 
		/// using the default constructor or registered factory if applicable. 
		/// </param>
		// Token: 0x060044F0 RID: 17648 RVA: 0x0014522B File Offset: 0x0014342B
		public MigrateDatabaseToLatestVersion(bool useSuppliedContext)
			: this(useSuppliedContext, new TMigrationsConfiguration())
		{
		}

		/// <summary>
		/// Initializes a new instance of the MigrateDatabaseToLatestVersion class specifying whether to
		/// use the connection information from the context that triggered initialization to perform the migration.
		/// Also allows specifying migrations configuration to use during initialization.
		/// </summary>
		/// <param name="useSuppliedContext">
		/// If set to <c>true</c> the initializer is run using the connection information from the context that
		/// triggered initialization. Otherwise, the connection information will be taken from a context constructed
		/// using the default constructor or registered factory if applicable.
		/// </param>
		/// <param name="configuration"> Migrations configuration to use during initialization. </param>
		// Token: 0x060044F1 RID: 17649 RVA: 0x00145239 File Offset: 0x00143439
		public MigrateDatabaseToLatestVersion(bool useSuppliedContext, TMigrationsConfiguration configuration)
		{
			Check.NotNull<TMigrationsConfiguration>(configuration, "configuration");
			this._config = configuration;
			this._useSuppliedContext = useSuppliedContext;
		}

		/// <summary>
		/// Initializes a new instance of the MigrateDatabaseToLatestVersion class that will
		/// use a specific connection string from the configuration file to connect to
		/// the database to perform the migration.
		/// </summary>
		/// <param name="connectionStringName"> The name of the connection string to use for migration. </param>
		// Token: 0x060044F2 RID: 17650 RVA: 0x00145260 File Offset: 0x00143460
		public MigrateDatabaseToLatestVersion(string connectionStringName)
		{
			Check.NotEmpty(connectionStringName, "connectionStringName");
			TMigrationsConfiguration tmigrationsConfiguration = new TMigrationsConfiguration();
			tmigrationsConfiguration.TargetDatabase = new DbConnectionInfo(connectionStringName);
			this._config = tmigrationsConfiguration;
		}

		/// <inheritdoc />
		// Token: 0x060044F3 RID: 17651 RVA: 0x001452A4 File Offset: 0x001434A4
		public virtual void InitializeDatabase(TContext context)
		{
			Check.NotNull<TContext>(context, "context");
			DbMigrator dbMigrator = new DbMigrator(this._config, this._useSuppliedContext ? context : default(TContext));
			dbMigrator.Update();
		}

		// Token: 0x04001963 RID: 6499
		private readonly DbMigrationsConfiguration _config;

		// Token: 0x04001964 RID: 6500
		private readonly bool _useSuppliedContext;
	}
}
