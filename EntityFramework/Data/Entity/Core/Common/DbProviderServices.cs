using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.Entity.Core.Common.CommandTrees;
using System.Data.Entity.Core.EntityClient;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Infrastructure.DependencyResolution;
using System.Data.Entity.Infrastructure.Interception;
using System.Data.Entity.Resources;
using System.Data.Entity.Spatial;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Transactions;
using System.Xml;

namespace System.Data.Entity.Core.Common
{
	/// <summary>
	/// The factory for building command definitions; use the type of this object
	/// as the argument to the IServiceProvider.GetService method on the provider
	/// factory;
	/// </summary>
	// Token: 0x02000209 RID: 521
	public abstract class DbProviderServices : IDbDependencyResolver
	{
		/// <summary>
		/// Constructs an EF provider that will use the <see cref="T:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver" /> obtained from
		/// the app domain <see cref="T:System.Data.Entity.DbConfiguration" /> Singleton for resolving EF dependencies such
		/// as the <see cref="T:System.Data.Entity.Spatial.DbSpatialServices" /> instance to use.
		/// </summary>
		// Token: 0x060012D4 RID: 4820 RVA: 0x0004EDBF File Offset: 0x0004CFBF
		protected DbProviderServices()
			: this(() => DbConfiguration.DependencyResolver)
		{
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x0004EDF0 File Offset: 0x0004CFF0
		internal DbProviderServices(Func<IDbDependencyResolver> resolver)
			: this(resolver, new Lazy<DbCommandTreeDispatcher>(() => DbInterception.Dispatch.CommandTree))
		{
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x0004EE1B File Offset: 0x0004D01B
		internal DbProviderServices(Func<IDbDependencyResolver> resolver, Lazy<DbCommandTreeDispatcher> treeDispatcher)
		{
			Check.NotNull<Func<IDbDependencyResolver>>(resolver, "resolver");
			this._resolver = new Lazy<IDbDependencyResolver>(resolver);
			this._treeDispatcher = treeDispatcher;
		}

		/// <summary>
		/// Registers a handler to process non-error messages coming from the database provider.
		/// </summary>
		/// <param name="connection">The connection to receive information for.</param>
		/// <param name="handler">The handler to process messages.</param>
		// Token: 0x060012D7 RID: 4823 RVA: 0x0004EE4D File Offset: 0x0004D04D
		public virtual void RegisterInfoMessageHandler(DbConnection connection, Action<string> handler)
		{
		}

		/// <summary>
		/// Create a Command Definition object given a command tree.
		/// </summary>
		/// <param name="commandTree"> command tree for the statement </param>
		/// <returns> an executable command definition object </returns>
		/// <remarks>
		/// This method simply delegates to the provider's implementation of CreateDbCommandDefinition.
		/// </remarks>
		// Token: 0x060012D8 RID: 4824 RVA: 0x0004EE4F File Offset: 0x0004D04F
		public DbCommandDefinition CreateCommandDefinition(DbCommandTree commandTree)
		{
			Check.NotNull<DbCommandTree>(commandTree, "commandTree");
			return this.CreateCommandDefinition(commandTree, new DbInterceptionContext());
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x0004EE6C File Offset: 0x0004D06C
		internal DbCommandDefinition CreateCommandDefinition(DbCommandTree commandTree, DbInterceptionContext interceptionContext)
		{
			this.ValidateDataSpace(commandTree);
			StoreItemCollection storeItemCollection = (StoreItemCollection)commandTree.MetadataWorkspace.GetItemCollection(DataSpace.SSpace);
			commandTree = this._treeDispatcher.Value.Created(commandTree, interceptionContext);
			return this.CreateDbCommandDefinition(storeItemCollection.ProviderManifest, commandTree, interceptionContext);
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x0004EEB4 File Offset: 0x0004D0B4
		internal virtual DbCommandDefinition CreateDbCommandDefinition(DbProviderManifest providerManifest, DbCommandTree commandTree, DbInterceptionContext interceptionContext)
		{
			return this.CreateDbCommandDefinition(providerManifest, commandTree);
		}

		/// <summary>Creates command definition from specified manifest and command tree.</summary>
		/// <returns>The created command definition.</returns>
		/// <param name="providerManifest">The manifest.</param>
		/// <param name="commandTree">The command tree.</param>
		// Token: 0x060012DB RID: 4827 RVA: 0x0004EEC0 File Offset: 0x0004D0C0
		public DbCommandDefinition CreateCommandDefinition(DbProviderManifest providerManifest, DbCommandTree commandTree)
		{
			Check.NotNull<DbProviderManifest>(providerManifest, "providerManifest");
			Check.NotNull<DbCommandTree>(commandTree, "commandTree");
			DbCommandDefinition dbCommandDefinition;
			try
			{
				dbCommandDefinition = this.CreateDbCommandDefinition(providerManifest, commandTree);
			}
			catch (ProviderIncompatibleException)
			{
				throw;
			}
			catch (Exception ex)
			{
				if (ex.IsCatchableExceptionType())
				{
					throw new ProviderIncompatibleException(Strings.ProviderDidNotCreateACommandDefinition, ex);
				}
				throw;
			}
			return dbCommandDefinition;
		}

		/// <summary>Creates a command definition object for the specified provider manifest and command tree.</summary>
		/// <returns>An executable command definition object.</returns>
		/// <param name="providerManifest">Provider manifest previously retrieved from the store provider.</param>
		/// <param name="commandTree">Command tree for the statement.</param>
		// Token: 0x060012DC RID: 4828
		protected abstract DbCommandDefinition CreateDbCommandDefinition(DbProviderManifest providerManifest, DbCommandTree commandTree);

		// Token: 0x060012DD RID: 4829 RVA: 0x0004EF28 File Offset: 0x0004D128
		internal virtual void ValidateDataSpace(DbCommandTree commandTree)
		{
			if (commandTree.DataSpace != DataSpace.SSpace)
			{
				throw new ProviderIncompatibleException(Strings.ProviderRequiresStoreCommandTree);
			}
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x0004EF40 File Offset: 0x0004D140
		internal virtual DbCommand CreateCommand(DbCommandTree commandTree, DbInterceptionContext interceptionContext)
		{
			DbCommandDefinition dbCommandDefinition = this.CreateCommandDefinition(commandTree, interceptionContext);
			return dbCommandDefinition.CreateCommand();
		}

		/// <summary>
		/// Create the default DbCommandDefinition object based on the prototype command
		/// This method is intended for provider writers to build a default command definition
		/// from a command.
		/// Note: This will clone the prototype
		/// </summary>
		/// <param name="prototype"> the prototype command </param>
		/// <returns> an executable command definition object </returns>
		// Token: 0x060012DF RID: 4831 RVA: 0x0004EF5E File Offset: 0x0004D15E
		public virtual DbCommandDefinition CreateCommandDefinition(DbCommand prototype)
		{
			return new DbCommandDefinition(prototype, new Func<DbCommand, DbCommand>(this.CloneDbCommand));
		}

		/// <summary>
		/// See issue 2390 - cloning the DesignTimeVisible property on the
		/// DbCommand can cause deadlocks. So here allow sub-classes to override.
		/// </summary>
		/// <param name="fromDbCommand"> the <see cref="T:System.Data.Common.DbCommand" /> object to clone </param>
		/// <returns>a clone of the <see cref="T:System.Data.Common.DbCommand" /> </returns>
		// Token: 0x060012E0 RID: 4832 RVA: 0x0004EF74 File Offset: 0x0004D174
		protected virtual DbCommand CloneDbCommand(DbCommand fromDbCommand)
		{
			Check.NotNull<DbCommand>(fromDbCommand, "fromDbCommand");
			ICloneable cloneable = fromDbCommand as ICloneable;
			if (cloneable == null)
			{
				throw new ProviderIncompatibleException(Strings.EntityClient_CannotCloneStoreProvider);
			}
			return (DbCommand)cloneable.Clone();
		}

		/// <summary>Returns provider manifest token given a connection.</summary>
		/// <returns>The provider manifest token.</returns>
		/// <param name="connection">Connection to provider.</param>
		// Token: 0x060012E1 RID: 4833 RVA: 0x0004EFB0 File Offset: 0x0004D1B0
		public string GetProviderManifestToken(DbConnection connection)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			string text;
			try
			{
				string dbProviderManifestToken;
				using (new TransactionScope(TransactionScopeOption.Suppress))
				{
					dbProviderManifestToken = this.GetDbProviderManifestToken(connection);
				}
				if (dbProviderManifestToken == null)
				{
					throw new ProviderIncompatibleException(Strings.ProviderDidNotReturnAProviderManifestToken);
				}
				text = dbProviderManifestToken;
			}
			catch (ProviderIncompatibleException)
			{
				throw;
			}
			catch (Exception ex)
			{
				if (ex.IsCatchableExceptionType())
				{
					throw new ProviderIncompatibleException(Strings.ProviderDidNotReturnAProviderManifestToken, ex);
				}
				throw;
			}
			return text;
		}

		/// <summary>
		/// Returns provider manifest token for a given connection.
		/// </summary>
		/// <param name="connection"> Connection to find manifest token from. </param>
		/// <returns> The provider manifest token for the specified connection. </returns>
		// Token: 0x060012E2 RID: 4834
		protected abstract string GetDbProviderManifestToken(DbConnection connection);

		/// <summary>Returns the provider manifest by using the specified version information.</summary>
		/// <returns>The provider manifest by using the specified version information.</returns>
		/// <param name="manifestToken">The token information associated with the provider manifest.</param>
		// Token: 0x060012E3 RID: 4835 RVA: 0x0004F03C File Offset: 0x0004D23C
		public DbProviderManifest GetProviderManifest(string manifestToken)
		{
			Check.NotNull<string>(manifestToken, "manifestToken");
			DbProviderManifest dbProviderManifest2;
			try
			{
				DbProviderManifest dbProviderManifest = this.GetDbProviderManifest(manifestToken);
				if (dbProviderManifest == null)
				{
					throw new ProviderIncompatibleException(Strings.ProviderDidNotReturnAProviderManifest);
				}
				dbProviderManifest2 = dbProviderManifest;
			}
			catch (ProviderIncompatibleException)
			{
				throw;
			}
			catch (Exception ex)
			{
				if (ex.IsCatchableExceptionType())
				{
					throw new ProviderIncompatibleException(Strings.ProviderDidNotReturnAProviderManifest, ex);
				}
				throw;
			}
			return dbProviderManifest2;
		}

		/// <summary>When overridden in a derived class, returns an instance of a class that derives from the DbProviderManifest.</summary>
		/// <returns>A DbProviderManifest object that represents the provider manifest.</returns>
		/// <param name="manifestToken">The token information associated with the provider manifest.</param>
		// Token: 0x060012E4 RID: 4836
		protected abstract DbProviderManifest GetDbProviderManifest(string manifestToken);

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.Infrastructure.IDbExecutionStrategy" /> that will be used to execute methods that use the specified connection.
		/// </summary>
		/// <param name="connection">The database connection</param>
		/// <returns>
		/// A new instance of <see cref="T:System.Data.Entity.Infrastructure.DbExecutionStrategy" />
		/// </returns>
		// Token: 0x060012E5 RID: 4837 RVA: 0x0004F0A8 File Offset: 0x0004D2A8
		public static IDbExecutionStrategy GetExecutionStrategy(DbConnection connection)
		{
			return DbProviderServices.GetExecutionStrategy(connection, DbProviderServices.GetProviderFactory(connection), null);
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x0004F0B8 File Offset: 0x0004D2B8
		internal static IDbExecutionStrategy GetExecutionStrategy(DbConnection connection, MetadataWorkspace metadataWorkspace)
		{
			StoreItemCollection storeItemCollection = (StoreItemCollection)metadataWorkspace.GetItemCollection(DataSpace.SSpace);
			return DbProviderServices.GetExecutionStrategy(connection, storeItemCollection.ProviderFactory, null);
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.Infrastructure.IDbExecutionStrategy" /> that will be used to execute methods that use the specified connection.
		/// This overload should be used by the derived classes for compatability with wrapping providers.
		/// </summary>
		/// <param name="connection">The database connection</param>
		/// <param name="providerInvariantName">The provider invariant name</param>
		/// <returns>
		/// A new instance of <see cref="T:System.Data.Entity.Infrastructure.DbExecutionStrategy" />
		/// </returns>
		// Token: 0x060012E7 RID: 4839 RVA: 0x0004F0DF File Offset: 0x0004D2DF
		protected static IDbExecutionStrategy GetExecutionStrategy(DbConnection connection, string providerInvariantName)
		{
			return DbProviderServices.GetExecutionStrategy(connection, DbProviderServices.GetProviderFactory(connection), providerInvariantName);
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x0004F12C File Offset: 0x0004D32C
		private static IDbExecutionStrategy GetExecutionStrategy(DbConnection connection, DbProviderFactory providerFactory, string providerInvariantName = null)
		{
			EntityConnection entityConnection = connection as EntityConnection;
			if (entityConnection != null)
			{
				connection = entityConnection.StoreConnection;
			}
			string dataSource = DbInterception.Dispatch.Connection.GetDataSource(connection, new DbInterceptionContext());
			ExecutionStrategyKey executionStrategyKey = new ExecutionStrategyKey(providerFactory.GetType().FullName, dataSource);
			Func<IDbExecutionStrategy> orAdd = DbProviderServices._executionStrategyFactories.GetOrAdd(executionStrategyKey, (ExecutionStrategyKey k) => DbConfiguration.DependencyResolver.GetService<Func<IDbExecutionStrategy>>(new ExecutionStrategyKey(providerInvariantName ?? DbConfiguration.DependencyResolver.GetService<IProviderInvariantName>(providerFactory).Name, dataSource)));
			return orAdd();
		}

		/// <summary>
		/// Gets the spatial data reader for the <see cref="T:System.Data.Entity.Core.Common.DbProviderServices" />.
		/// </summary>
		/// <returns>The spatial data reader.</returns>
		/// <param name="fromReader">The reader where the spatial data came from.</param>
		/// <param name="manifestToken">The manifest token associated with the provider manifest.</param>
		// Token: 0x060012E9 RID: 4841 RVA: 0x0004F1B4 File Offset: 0x0004D3B4
		public DbSpatialDataReader GetSpatialDataReader(DbDataReader fromReader, string manifestToken)
		{
			DbSpatialDataReader dbSpatialDataReader;
			try
			{
				dbSpatialDataReader = this.GetDbSpatialDataReader(fromReader, manifestToken);
			}
			catch (ProviderIncompatibleException)
			{
				throw;
			}
			catch (Exception ex)
			{
				if (ex.IsCatchableExceptionType())
				{
					throw new ProviderIncompatibleException(Strings.ProviderDidNotReturnSpatialServices, ex);
				}
				throw;
			}
			return dbSpatialDataReader;
		}

		/// <summary>
		/// Gets the spatial services for the <see cref="T:System.Data.Entity.Core.Common.DbProviderServices" />.
		/// </summary>
		/// <returns>The spatial services.</returns>
		/// <param name="manifestToken">The token information associated with the provider manifest.</param>
		// Token: 0x060012EA RID: 4842 RVA: 0x0004F204 File Offset: 0x0004D404
		[Obsolete("Use GetSpatialServices(DbProviderInfo) or DbConfiguration to ensure the configured spatial services are used. See http://go.microsoft.com/fwlink/?LinkId=260882 for more information.")]
		public DbSpatialServices GetSpatialServices(string manifestToken)
		{
			DbSpatialServices dbSpatialServices;
			try
			{
				dbSpatialServices = this.DbGetSpatialServices(manifestToken);
			}
			catch (ProviderIncompatibleException)
			{
				throw;
			}
			catch (Exception ex)
			{
				throw new ProviderIncompatibleException(Strings.ProviderDidNotReturnSpatialServices, ex);
			}
			return dbSpatialServices;
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x0004F264 File Offset: 0x0004D464
		internal static DbSpatialServices GetSpatialServices(IDbDependencyResolver resolver, EntityConnection connection)
		{
			StoreItemCollection storeItemCollection = (StoreItemCollection)connection.GetMetadataWorkspace().GetItemCollection(DataSpace.SSpace);
			DbProviderInfo dbProviderInfo = new DbProviderInfo(storeItemCollection.ProviderInvariantName, storeItemCollection.ProviderManifestToken);
			return DbProviderServices.GetSpatialServices(resolver, dbProviderInfo, () => DbProviderServices.GetProviderServices(connection.StoreConnection));
		}

		/// <summary>Gets the spatial services for the <see cref="T:System.Data.Entity.Core.Common.DbProviderServices" />.</summary>
		/// <returns>The spatial services.</returns>
		/// <param name="key">Information about the database that the spatial services will be used for.</param>
		// Token: 0x060012EC RID: 4844 RVA: 0x0004F2BD File Offset: 0x0004D4BD
		public DbSpatialServices GetSpatialServices(DbProviderInfo key)
		{
			return DbProviderServices.GetSpatialServices(this._resolver.Value, key, () => this);
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x0004F31C File Offset: 0x0004D51C
		private static DbSpatialServices GetSpatialServices(IDbDependencyResolver resolver, DbProviderInfo key, Func<DbProviderServices> providerServices)
		{
			DbSpatialServices orAdd = DbProviderServices._spatialServices.GetOrAdd(key, delegate(DbProviderInfo k)
			{
				DbSpatialServices dbSpatialServices;
				if ((dbSpatialServices = resolver.GetService<DbSpatialServices>(k)) == null)
				{
					dbSpatialServices = providerServices().GetSpatialServices(k.ProviderManifestToken) ?? resolver.GetService<DbSpatialServices>();
				}
				return dbSpatialServices;
			});
			if (orAdd == null)
			{
				throw new ProviderIncompatibleException(Strings.ProviderDidNotReturnSpatialServices);
			}
			return orAdd;
		}

		/// <summary>
		/// Gets the spatial data reader for the <see cref="T:System.Data.Entity.Core.Common.DbProviderServices" />.
		/// </summary>
		/// <returns>The spatial data reader.</returns>
		/// <param name="fromReader">The reader where the spatial data came from.</param>
		/// <param name="manifestToken">The token information associated with the provider manifest.</param>
		// Token: 0x060012EE RID: 4846 RVA: 0x0004F364 File Offset: 0x0004D564
		protected virtual DbSpatialDataReader GetDbSpatialDataReader(DbDataReader fromReader, string manifestToken)
		{
			Check.NotNull<DbDataReader>(fromReader, "fromReader");
			return null;
		}

		/// <summary>
		/// Gets the spatial services for the <see cref="T:System.Data.Entity.Core.Common.DbProviderServices" />.
		/// </summary>
		/// <returns>The spatial services.</returns>
		/// <param name="manifestToken">The token information associated with the provider manifest.</param>
		// Token: 0x060012EF RID: 4847 RVA: 0x0004F373 File Offset: 0x0004D573
		[Obsolete("Return DbSpatialServices from the GetService method. See http://go.microsoft.com/fwlink/?LinkId=260882 for more information.")]
		protected virtual DbSpatialServices DbGetSpatialServices(string manifestToken)
		{
			return null;
		}

		/// <summary>
		/// Sets the parameter value and appropriate facets for the given <see cref="T:System.Data.Entity.Core.Metadata.Edm.TypeUsage" />.
		/// </summary>
		/// <param name="parameter">The parameter.</param>
		/// <param name="parameterType">The type of the parameter.</param>
		/// <param name="value">The value of the parameter.</param>
		// Token: 0x060012F0 RID: 4848 RVA: 0x0004F376 File Offset: 0x0004D576
		public void SetParameterValue(DbParameter parameter, TypeUsage parameterType, object value)
		{
			Check.NotNull<DbParameter>(parameter, "parameter");
			Check.NotNull<TypeUsage>(parameterType, "parameterType");
			this.SetDbParameterValue(parameter, parameterType, value);
		}

		/// <summary>
		/// Sets the parameter value and appropriate facets for the given <see cref="T:System.Data.Entity.Core.Metadata.Edm.TypeUsage" />.
		/// </summary>
		/// <param name="parameter">The parameter.</param>
		/// <param name="parameterType">The type of the parameter.</param>
		/// <param name="value">The value of the parameter.</param>
		// Token: 0x060012F1 RID: 4849 RVA: 0x0004F399 File Offset: 0x0004D599
		protected virtual void SetDbParameterValue(DbParameter parameter, TypeUsage parameterType, object value)
		{
			Check.NotNull<DbParameter>(parameter, "parameter");
			Check.NotNull<TypeUsage>(parameterType, "parameterType");
			parameter.Value = value;
		}

		/// <summary>Returns providers given a connection.</summary>
		/// <returns>
		/// The <see cref="T:System.Data.Entity.Core.Common.DbProviderServices" /> instanced based on the specified connection.
		/// </returns>
		/// <param name="connection">Connection to provider.</param>
		// Token: 0x060012F2 RID: 4850 RVA: 0x0004F3BA File Offset: 0x0004D5BA
		public static DbProviderServices GetProviderServices(DbConnection connection)
		{
			return DbProviderServices.GetProviderFactory(connection).GetProviderServices();
		}

		/// <summary>Retrieves the DbProviderFactory based on the specified DbConnection.</summary>
		/// <returns>The retrieved DbProviderFactory.</returns>
		/// <param name="connection">The connection to use.</param>
		// Token: 0x060012F3 RID: 4851 RVA: 0x0004F3C8 File Offset: 0x0004D5C8
		public static DbProviderFactory GetProviderFactory(DbConnection connection)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			DbProviderFactory providerFactory = connection.GetProviderFactory();
			if (providerFactory == null)
			{
				throw new ProviderIncompatibleException(Strings.EntityClient_ReturnedNullOnProviderMethod("get_ProviderFactory", connection.GetType().ToString()));
			}
			return providerFactory;
		}

		/// <summary>
		/// Return an XML reader which represents the CSDL description
		/// </summary>
		/// <param name="csdlName">The name of the CSDL description.</param>
		/// <returns> An XmlReader that represents the CSDL description </returns>
		// Token: 0x060012F4 RID: 4852 RVA: 0x0004F407 File Offset: 0x0004D607
		public static XmlReader GetConceptualSchemaDefinition(string csdlName)
		{
			Check.NotEmpty(csdlName, "csdlName");
			return DbProviderServices.GetXmlResource("System.Data.Resources.DbProviderServices." + csdlName + ".csdl");
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x0004F42C File Offset: 0x0004D62C
		internal static XmlReader GetXmlResource(string resourceName)
		{
			Stream manifestResourceStream = typeof(DbProviderServices).Assembly().GetManifestResourceStream(resourceName);
			if (manifestResourceStream == null)
			{
				throw Error.InvalidResourceName(resourceName);
			}
			return XmlReader.Create(manifestResourceStream);
		}

		/// <summary>Generates a data definition language (DDL script that creates schema objects (tables, primary keys, foreign keys) based on the contents of the StoreItemCollection parameter and targeted for the version of the database corresponding to the provider manifest token.</summary>
		/// <remarks>
		/// Individual statements should be separated using database-specific DDL command separator.
		/// It is expected that the generated script would be executed in the context of existing database with
		/// sufficient permissions, and it should not include commands to create the database, but it may include
		/// commands to create schemas and other auxiliary objects such as sequences, etc.
		/// </remarks>
		/// <returns>A DDL script that creates schema objects based on the contents of the StoreItemCollection parameter and targeted for the version of the database corresponding to the provider manifest token.</returns>
		/// <param name="providerManifestToken">The provider manifest token identifying the target version.</param>
		/// <param name="storeItemCollection">The structure of the database.</param>
		// Token: 0x060012F6 RID: 4854 RVA: 0x0004F45F File Offset: 0x0004D65F
		public string CreateDatabaseScript(string providerManifestToken, StoreItemCollection storeItemCollection)
		{
			Check.NotNull<string>(providerManifestToken, "providerManifestToken");
			Check.NotNull<StoreItemCollection>(storeItemCollection, "storeItemCollection");
			return this.DbCreateDatabaseScript(providerManifestToken, storeItemCollection);
		}

		/// <summary>
		/// Generates a data definition language (DDL) script that creates schema objects 
		/// (tables, primary keys, foreign keys) based on the contents of the StoreItemCollection 
		/// parameter and targeted for the version of the database corresponding to the provider manifest token.
		/// </summary>
		/// <remarks>
		/// Individual statements should be separated using database-specific DDL command separator.
		/// It is expected that the generated script would be executed in the context of existing database with
		/// sufficient permissions, and it should not include commands to create the database, but it may include
		/// commands to create schemas and other auxiliary objects such as sequences, etc.
		/// </remarks>
		/// <param name="providerManifestToken"> The provider manifest token identifying the target version. </param>
		/// <param name="storeItemCollection"> The structure of the database. </param>
		/// <returns>
		/// A DDL script that creates schema objects based on the contents of the StoreItemCollection parameter 
		/// and targeted for the version of the database corresponding to the provider manifest token.
		/// </returns>
		// Token: 0x060012F7 RID: 4855 RVA: 0x0004F481 File Offset: 0x0004D681
		protected virtual string DbCreateDatabaseScript(string providerManifestToken, StoreItemCollection storeItemCollection)
		{
			Check.NotNull<string>(providerManifestToken, "providerManifestToken");
			Check.NotNull<StoreItemCollection>(storeItemCollection, "storeItemCollection");
			throw new ProviderIncompatibleException(Strings.ProviderDoesNotSupportCreateDatabaseScript);
		}

		/// <summary>
		/// Creates a database indicated by connection and creates schema objects
		/// (tables, primary keys, foreign keys) based on the contents of storeItemCollection.
		/// </summary>
		/// <param name="connection">Connection to a non-existent database that needs to be created and populated with the store objects indicated with the storeItemCollection parameter.</param>
		/// <param name="commandTimeout">Execution timeout for any commands needed to create the database.</param>
		/// <param name="storeItemCollection">The collection of all store items based on which the script should be created.</param>
		// Token: 0x060012F8 RID: 4856 RVA: 0x0004F4A5 File Offset: 0x0004D6A5
		public void CreateDatabase(DbConnection connection, int? commandTimeout, StoreItemCollection storeItemCollection)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<StoreItemCollection>(storeItemCollection, "storeItemCollection");
			this.DbCreateDatabase(connection, commandTimeout, storeItemCollection);
		}

		/// <summary>Creates a database indicated by connection and creates schema objects (tables, primary keys, foreign keys) based on the contents of a StoreItemCollection.</summary>
		/// <param name="connection">Connection to a non-existent database that needs to be created and populated with the store objects indicated with the storeItemCollection parameter.</param>
		/// <param name="commandTimeout">Execution timeout for any commands needed to create the database.</param>
		/// <param name="storeItemCollection">The collection of all store items based on which the script should be created.</param>
		// Token: 0x060012F9 RID: 4857 RVA: 0x0004F4C8 File Offset: 0x0004D6C8
		protected virtual void DbCreateDatabase(DbConnection connection, int? commandTimeout, StoreItemCollection storeItemCollection)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<StoreItemCollection>(storeItemCollection, "storeItemCollection");
			throw new ProviderIncompatibleException(Strings.ProviderDoesNotSupportCreateDatabase);
		}

		/// <summary>Returns a value indicating whether a given database exists on the server.</summary>
		/// <returns>True if the provider can deduce the database only based on the connection.</returns>
		/// <param name="connection">Connection to a database whose existence is checked by this method.</param>
		/// <param name="commandTimeout">Execution timeout for any commands needed to determine the existence of the database.</param>
		/// <param name="storeItemCollection">The collection of all store items from the model. This parameter is no longer used for determining database existence.</param>
		// Token: 0x060012FA RID: 4858 RVA: 0x0004F4EC File Offset: 0x0004D6EC
		public bool DatabaseExists(DbConnection connection, int? commandTimeout, StoreItemCollection storeItemCollection)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<StoreItemCollection>(storeItemCollection, "storeItemCollection");
			bool flag;
			using (new TransactionScope(TransactionScopeOption.Suppress))
			{
				flag = this.DbDatabaseExists(connection, commandTimeout, storeItemCollection);
			}
			return flag;
		}

		/// <summary>Returns a value indicating whether a given database exists on the server.</summary>
		/// <returns>True if the provider can deduce the database only based on the connection.</returns>
		/// <param name="connection">Connection to a database whose existence is checked by this method.</param>
		/// <param name="commandTimeout">Execution timeout for any commands needed to determine the existence of the database.</param>
		/// <param name="storeItemCollection">The collection of all store items from the model. This parameter is no longer used for determining database existence.</param>
		// Token: 0x060012FB RID: 4859 RVA: 0x0004F540 File Offset: 0x0004D740
		public bool DatabaseExists(DbConnection connection, int? commandTimeout, Lazy<StoreItemCollection> storeItemCollection)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<Lazy<StoreItemCollection>>(storeItemCollection, "storeItemCollection");
			bool flag;
			using (new TransactionScope(TransactionScopeOption.Suppress))
			{
				flag = this.DbDatabaseExists(connection, commandTimeout, storeItemCollection);
			}
			return flag;
		}

		/// <summary>Returns a value indicating whether a given database exists on the server.</summary>
		/// <returns>True if the provider can deduce the database only based on the connection.</returns>
		/// <param name="connection">Connection to a database whose existence is checked by this method.</param>
		/// <param name="commandTimeout">Execution timeout for any commands needed to determine the existence of the database.</param>
		/// <param name="storeItemCollection">The collection of all store items from the model. This parameter is no longer used for determining database existence.</param>
		// Token: 0x060012FC RID: 4860 RVA: 0x0004F594 File Offset: 0x0004D794
		protected virtual bool DbDatabaseExists(DbConnection connection, int? commandTimeout, StoreItemCollection storeItemCollection)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<StoreItemCollection>(storeItemCollection, "storeItemCollection");
			throw new ProviderIncompatibleException(Strings.ProviderDoesNotSupportDatabaseExists);
		}

		/// <summary>Returns a value indicating whether a given database exists on the server.</summary>
		/// <returns>True if the provider can deduce the database only based on the connection.</returns>
		/// <param name="connection">Connection to a database whose existence is checked by this method.</param>
		/// <param name="commandTimeout">Execution timeout for any commands needed to determine the existence of the database.</param>
		/// <param name="storeItemCollection">The collection of all store items from the model. This parameter is no longer used for determining database existence.</param>
		/// <remarks>Override this method to avoid creating the store item collection if it is not needed. The default implementation evaluates the Lazy and calls the other overload of this method.</remarks>
		// Token: 0x060012FD RID: 4861 RVA: 0x0004F5B8 File Offset: 0x0004D7B8
		protected virtual bool DbDatabaseExists(DbConnection connection, int? commandTimeout, Lazy<StoreItemCollection> storeItemCollection)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<Lazy<StoreItemCollection>>(storeItemCollection, "storeItemCollection");
			return this.DbDatabaseExists(connection, commandTimeout, storeItemCollection.Value);
		}

		/// <summary>Deletes the specified database.</summary>
		/// <param name="connection">Connection to an existing database that needs to be deleted.</param>
		/// <param name="commandTimeout">Execution timeout for any commands needed to delete the database.</param>
		/// <param name="storeItemCollection">The collection of all store items from the model. This parameter is no longer used for database deletion.</param>
		// Token: 0x060012FE RID: 4862 RVA: 0x0004F5E0 File Offset: 0x0004D7E0
		public void DeleteDatabase(DbConnection connection, int? commandTimeout, StoreItemCollection storeItemCollection)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<StoreItemCollection>(storeItemCollection, "storeItemCollection");
			this.DbDeleteDatabase(connection, commandTimeout, storeItemCollection);
		}

		/// <summary>Deletes the specified database.</summary>
		/// <param name="connection">Connection to an existing database that needs to be deleted.</param>
		/// <param name="commandTimeout">Execution timeout for any commands needed to delete the database.</param>
		/// <param name="storeItemCollection">The collection of all store items from the model. This parameter is no longer used for database deletion.</param>
		// Token: 0x060012FF RID: 4863 RVA: 0x0004F603 File Offset: 0x0004D803
		protected virtual void DbDeleteDatabase(DbConnection connection, int? commandTimeout, StoreItemCollection storeItemCollection)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			Check.NotNull<StoreItemCollection>(storeItemCollection, "storeItemCollection");
			throw new ProviderIncompatibleException(Strings.ProviderDoesNotSupportDeleteDatabase);
		}

		/// <summary>
		/// Expands |DataDirectory| in the given path if it begins with |DataDirectory| and returns the expanded path,
		/// or returns the given string if it does not start with |DataDirectory|.
		/// </summary>
		/// <param name="path"> The path to expand. </param>
		/// <returns> The expanded path. </returns>
		// Token: 0x06001300 RID: 4864 RVA: 0x0004F628 File Offset: 0x0004D828
		[SuppressMessage("Microsoft.Performance", "CA1820:TestForEmptyStringsUsingStringLength")]
		public static string ExpandDataDirectory(string path)
		{
			if (string.IsNullOrEmpty(path) || !path.StartsWith("|datadirectory|", StringComparison.OrdinalIgnoreCase))
			{
				return path;
			}
			object data = AppDomain.CurrentDomain.GetData("DataDirectory");
			string text = data as string;
			if (data != null && text == null)
			{
				throw new InvalidOperationException(Strings.ADP_InvalidDataDirectory);
			}
			if (text == string.Empty)
			{
				text = AppDomain.CurrentDomain.BaseDirectory;
			}
			if (text == null)
			{
				text = string.Empty;
			}
			path = path.Substring("|datadirectory|".Length);
			if (path.StartsWith("\\", StringComparison.Ordinal))
			{
				path = path.Substring(1);
			}
			string text2 = (text.EndsWith("\\", StringComparison.Ordinal) ? text : (text + "\\"));
			path = text2 + path;
			if (text.Contains(".."))
			{
				throw new ArgumentException(Strings.ExpandingDataDirectoryFailed);
			}
			return path;
		}

		/// <summary>
		/// Adds an <see cref="T:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver" /> that will be used to resolve additional default provider
		/// services when a derived type is registered as an EF provider either using an entry in the application's
		/// config file or through code-based registration in <see cref="T:System.Data.Entity.DbConfiguration" />.
		/// </summary>
		/// <param name="resolver">The resolver to add.</param>
		// Token: 0x06001301 RID: 4865 RVA: 0x0004F6FE File Offset: 0x0004D8FE
		protected void AddDependencyResolver(IDbDependencyResolver resolver)
		{
			Check.NotNull<IDbDependencyResolver>(resolver, "resolver");
			this._resolvers.Add(resolver);
		}

		/// <summary>
		/// Called to resolve additional default provider services when a derived type is registered as an
		/// EF provider either using an entry in the application's config file or through code-based
		/// registration in <see cref="T:System.Data.Entity.DbConfiguration" />. The implementation of this method in this
		/// class uses the resolvers added with the AddDependencyResolver method to resolve
		/// dependencies.
		/// </summary>
		/// <remarks>
		/// Use this method to set, add, or change other provider-related services. Note that this method
		/// will only be called for such services if they are not already explicitly configured in some
		/// other way by the application. This allows providers to set default services while the
		/// application is still able to override and explicitly configure each service if required.
		/// See <see cref="T:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver" /> and <see cref="T:System.Data.Entity.DbConfiguration" /> for more details.
		/// </remarks>
		/// <param name="type">The type of the service to be resolved.</param>
		/// <param name="key">An optional key providing additional information for resolving the service.</param>
		/// <returns>An instance of the given type, or null if the service could not be resolved.</returns>
		// Token: 0x06001302 RID: 4866 RVA: 0x0004F718 File Offset: 0x0004D918
		public virtual object GetService(Type type, object key)
		{
			return this._resolvers.GetService(type, key);
		}

		/// <summary>
		/// Called to resolve additional default provider services when a derived type is registered as an
		/// EF provider either using an entry in the application's config file or through code-based
		/// registration in <see cref="T:System.Data.Entity.DbConfiguration" />. The implementation of this method in this
		/// class uses the resolvers added with the AddDependencyResolver method to resolve
		/// dependencies.
		/// </summary>
		/// <param name="type">The type of the service to be resolved.</param>
		/// <param name="key">An optional key providing additional information for resolving the service.</param>
		/// <returns>All registered services that satisfy the given type and key, or an empty enumeration if there are none.</returns>
		// Token: 0x06001303 RID: 4867 RVA: 0x0004F727 File Offset: 0x0004D927
		public virtual IEnumerable<object> GetServices(Type type, object key)
		{
			return this._resolvers.GetServices(type, key);
		}

		// Token: 0x04000587 RID: 1415
		private readonly Lazy<IDbDependencyResolver> _resolver;

		// Token: 0x04000588 RID: 1416
		private readonly Lazy<DbCommandTreeDispatcher> _treeDispatcher;

		// Token: 0x04000589 RID: 1417
		private static readonly ConcurrentDictionary<DbProviderInfo, DbSpatialServices> _spatialServices = new ConcurrentDictionary<DbProviderInfo, DbSpatialServices>();

		// Token: 0x0400058A RID: 1418
		private static readonly ConcurrentDictionary<ExecutionStrategyKey, Func<IDbExecutionStrategy>> _executionStrategyFactories = new ConcurrentDictionary<ExecutionStrategyKey, Func<IDbExecutionStrategy>>();

		// Token: 0x0400058B RID: 1419
		private readonly ResolverChain _resolvers = new ResolverChain();
	}
}
