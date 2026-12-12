using System;
using System.ComponentModel;
using System.Data.Common;
using System.Data.Entity.Core.Common;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Infrastructure.DependencyResolution;
using System.Data.Entity.Infrastructure.Interception;
using System.Data.Entity.Infrastructure.Pluralization;
using System.Data.Entity.Migrations.History;
using System.Data.Entity.Migrations.Sql;
using System.Data.Entity.Resources;
using System.Data.Entity.Spatial;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace System.Data.Entity
{
	/// <summary>
	/// A class derived from this class can be placed in the same assembly as a class derived from
	/// <see cref="T:System.Data.Entity.DbContext" /> to define Entity Framework configuration for an application.
	/// Configuration is set by calling protected methods and setting protected properties of this
	/// class in the constructor of your derived type.
	/// The type to use can also be registered in the config file of the application.
	/// See http://go.microsoft.com/fwlink/?LinkId=260883 for more information about Entity Framework configuration.
	/// </summary>
	// Token: 0x020000D9 RID: 217
	public class DbConfiguration
	{
		/// <summary>
		/// Any class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> must have a public parameterless constructor
		/// and that constructor should call this constructor.
		/// </summary>
		// Token: 0x0600057B RID: 1403 RVA: 0x0002490B File Offset: 0x00022B0B
		protected internal DbConfiguration()
			: this(new InternalConfiguration(null, null, null, null, null))
		{
			this._internalConfiguration.Owner = this;
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00024929 File Offset: 0x00022B29
		internal DbConfiguration(InternalConfiguration internalConfiguration)
		{
			this._internalConfiguration = internalConfiguration;
			this._internalConfiguration.Owner = this;
		}

		/// <summary>
		/// The Singleton instance of <see cref="T:System.Data.Entity.DbConfiguration" /> for this app domain. This can be
		/// set at application start before any Entity Framework features have been used and afterwards
		/// should be treated as read-only.
		/// </summary>
		/// <param name="configuration">The instance of <see cref="T:System.Data.Entity.DbConfiguration" />.</param>
		// Token: 0x0600057D RID: 1405 RVA: 0x00024944 File Offset: 0x00022B44
		public static void SetConfiguration(DbConfiguration configuration)
		{
			Check.NotNull<DbConfiguration>(configuration, "configuration");
			InternalConfiguration.Instance = configuration.InternalConfiguration;
		}

		/// <summary>
		/// Attempts to discover and load the <see cref="T:System.Data.Entity.DbConfiguration" /> associated with the given
		/// <see cref="T:System.Data.Entity.DbContext" /> type. This method is intended to be used by tooling to ensure that
		/// the correct configuration is loaded into the app domain. Tooling should use this method
		/// before accessing the <see cref="P:System.Data.Entity.DbConfiguration.DependencyResolver" /> property.
		/// </summary>
		/// <param name="contextType">A <see cref="T:System.Data.Entity.DbContext" /> type to use for configuration discovery.</param>
		// Token: 0x0600057E RID: 1406 RVA: 0x0002495D File Offset: 0x00022B5D
		public static void LoadConfiguration(Type contextType)
		{
			Check.NotNull<Type>(contextType, "contextType");
			if (!typeof(DbContext).IsAssignableFrom(contextType))
			{
				throw new ArgumentException(Strings.BadContextTypeForDiscovery(contextType.Name));
			}
			DbConfigurationManager.Instance.EnsureLoadedForContext(contextType);
		}

		/// <summary>
		/// Attempts to discover and load the <see cref="T:System.Data.Entity.DbConfiguration" /> from the given assembly.
		/// This method is intended to be used by tooling to ensure that the correct configuration is loaded into
		/// the app domain. Tooling should use this method before accessing the <see cref="P:System.Data.Entity.DbConfiguration.DependencyResolver" />
		/// property. If the tooling knows the <see cref="T:System.Data.Entity.DbContext" /> type being used, then the
		/// <see cref="M:System.Data.Entity.DbConfiguration.LoadConfiguration(System.Type)" /> method should be used since it gives a greater chance that
		/// the correct configuration will be found.
		/// </summary>
		/// <param name="assemblyHint">An <see cref="T:System.Reflection.Assembly" /> to use for configuration discovery.</param>
		// Token: 0x0600057F RID: 1407 RVA: 0x00024999 File Offset: 0x00022B99
		public static void LoadConfiguration(Assembly assemblyHint)
		{
			Check.NotNull<Assembly>(assemblyHint, "assemblyHint");
			DbConfigurationManager.Instance.EnsureLoadedForAssembly(assemblyHint, null);
		}

		/// <summary>
		/// Occurs during EF initialization after the DbConfiguration has been constructed but just before
		/// it is locked ready for use. Use this event to inspect and/or override services that have been
		/// registered before the configuration is locked. Note that this event should be used carefully
		/// since it may prevent tooling from discovering the same configuration that is used at runtime.
		/// </summary>
		/// <remarks>
		/// Handlers can only be added before EF starts to use the configuration and so handlers should
		/// generally be added as part of application initialization. Do not access the DbConfiguration
		/// static methods inside the handler; instead use the the members of <see cref="T:System.Data.Entity.Infrastructure.DependencyResolution.DbConfigurationLoadedEventArgs" />
		/// to get current services and/or add overrides.
		/// </remarks>
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000580 RID: 1408 RVA: 0x000249B3 File Offset: 0x00022BB3
		// (remove) Token: 0x06000581 RID: 1409 RVA: 0x000249CC File Offset: 0x00022BCC
		public static event EventHandler<DbConfigurationLoadedEventArgs> Loaded
		{
			add
			{
				Check.NotNull<EventHandler<DbConfigurationLoadedEventArgs>>(value, "value");
				DbConfigurationManager.Instance.AddLoadedHandler(value);
			}
			remove
			{
				Check.NotNull<EventHandler<DbConfigurationLoadedEventArgs>>(value, "value");
				DbConfigurationManager.Instance.RemoveLoadedHandler(value);
			}
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to
		/// add a <see cref="T:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver" /> instance to the Chain of Responsibility of resolvers that
		/// are used to resolve dependencies needed by the Entity Framework.
		/// </summary>
		/// <remarks>
		/// Resolvers are asked to resolve dependencies in reverse order from which they are added. This means
		/// that a resolver can be added to override resolution of a dependency that would already have been
		/// resolved in a different way.
		/// The exceptions to this is that any dependency registered in the application's config file
		/// will always be used in preference to using a dependency resolver added here.
		/// </remarks>
		/// <param name="resolver"> The resolver to add. </param>
		// Token: 0x06000582 RID: 1410 RVA: 0x000249E5 File Offset: 0x00022BE5
		protected internal void AddDependencyResolver(IDbDependencyResolver resolver)
		{
			Check.NotNull<IDbDependencyResolver>(resolver, "resolver");
			this._internalConfiguration.CheckNotLocked("AddDependencyResolver");
			this._internalConfiguration.AddDependencyResolver(resolver, false);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to
		/// add a <see cref="T:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver" /> instance to the Chain of Responsibility of resolvers that
		/// are used to resolve dependencies needed by the Entity Framework. Unlike the AddDependencyResolver
		/// method, this method puts the resolver at the bottom of the Chain of Responsibility such that it will only
		/// be used to resolve a dependency that could not be resolved by any of the other resolvers.
		/// </summary>
		/// <remarks>
		/// A <see cref="T:System.Data.Entity.Core.Common.DbProviderServices" /> implementation is automatically registered as a default resolver
		/// when it is added with a call to <see cref="M:System.Data.Entity.DbConfiguration.SetProviderServices(System.String,System.Data.Entity.Core.Common.DbProviderServices)" />. This allows EF providers to act as
		/// resolvers for other services that may need to be overridden by the provider.
		/// </remarks>
		/// <param name="resolver"> The resolver to add. </param>
		// Token: 0x06000583 RID: 1411 RVA: 0x00024A10 File Offset: 0x00022C10
		protected internal void AddDefaultResolver(IDbDependencyResolver resolver)
		{
			Check.NotNull<IDbDependencyResolver>(resolver, "resolver");
			this._internalConfiguration.CheckNotLocked("AddDefaultResolver");
			this._internalConfiguration.AddDefaultResolver(resolver);
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver" /> that is being used to resolve service
		/// dependencies in the Entity Framework.
		/// </summary>
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x00024A3A File Offset: 0x00022C3A
		public static IDbDependencyResolver DependencyResolver
		{
			get
			{
				return InternalConfiguration.Instance.DependencyResolver;
			}
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to register
		/// an Entity Framework provider.
		/// </summary>
		/// <remarks>
		/// Note that the provider is both registered as a service itself and also registered as a default resolver with
		/// a call to AddDefaultResolver.  This allows EF providers to act as resolvers for other services that
		/// may need to be overridden by the provider.
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolver for
		/// <see cref="T:System.Data.Entity.Core.Common.DbProviderServices" /> and also using AddDefaultResolver to add the provider as a default
		/// resolver. This means that, if desired, the same functionality can be achieved using a custom resolver or a
		/// resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="providerInvariantName"> The ADO.NET provider invariant name indicating the type of ADO.NET connection for which this provider will be used. </param>
		/// <param name="provider"> The provider instance. </param>
		// Token: 0x06000585 RID: 1413 RVA: 0x00024A46 File Offset: 0x00022C46
		protected internal void SetProviderServices(string providerInvariantName, DbProviderServices provider)
		{
			Check.NotEmpty(providerInvariantName, "providerInvariantName");
			Check.NotNull<DbProviderServices>(provider, "provider");
			this._internalConfiguration.CheckNotLocked("SetProviderServices");
			this._internalConfiguration.RegisterSingleton<DbProviderServices>(provider, providerInvariantName);
			this.AddDefaultResolver(provider);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to register
		/// an ADO.NET provider.
		/// </summary>
		/// <remarks>
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolvers for
		/// <see cref="T:System.Data.Common.DbProviderFactory" /> and <see cref="T:System.Data.Entity.Infrastructure.IProviderInvariantName" />. This means that, if desired,
		/// the same functionality can be achieved using a custom resolver or a resolver backed by an
		/// Inversion-of-Control container.
		/// </remarks>
		/// <param name="providerInvariantName"> The ADO.NET provider invariant name indicating the type of ADO.NET connection for which this provider will be used. </param>
		/// <param name="providerFactory"> The provider instance. </param>
		// Token: 0x06000586 RID: 1414 RVA: 0x00024A84 File Offset: 0x00022C84
		protected internal void SetProviderFactory(string providerInvariantName, DbProviderFactory providerFactory)
		{
			Check.NotEmpty(providerInvariantName, "providerInvariantName");
			Check.NotNull<DbProviderFactory>(providerFactory, "providerFactory");
			this._internalConfiguration.CheckNotLocked("SetProviderFactory");
			this._internalConfiguration.RegisterSingleton<DbProviderFactory>(providerFactory, providerInvariantName);
			this._internalConfiguration.AddDependencyResolver(new InvariantNameResolver(providerFactory, providerInvariantName), false);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to register an
		/// <see cref="T:System.Data.Entity.Infrastructure.IDbExecutionStrategy" /> for use with the provider represented by the given invariant name.
		/// </summary>
		/// <remarks>
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolver for
		/// <see cref="T:System.Data.Entity.Infrastructure.IDbExecutionStrategy" />. This means that, if desired, the same functionality can be achieved using
		/// a custom resolver or a resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="providerInvariantName"> The ADO.NET provider invariant name indicating the type of ADO.NET connection for which this execution strategy will be used. </param>
		/// <param name="getExecutionStrategy"> A function that returns a new instance of an execution strategy. </param>
		// Token: 0x06000587 RID: 1415 RVA: 0x00024AD9 File Offset: 0x00022CD9
		protected internal void SetExecutionStrategy(string providerInvariantName, Func<IDbExecutionStrategy> getExecutionStrategy)
		{
			Check.NotEmpty(providerInvariantName, "providerInvariantName");
			Check.NotNull<Func<IDbExecutionStrategy>>(getExecutionStrategy, "getExecutionStrategy");
			this._internalConfiguration.CheckNotLocked("SetExecutionStrategy");
			this._internalConfiguration.AddDependencyResolver(new ExecutionStrategyResolver<IDbExecutionStrategy>(providerInvariantName, null, getExecutionStrategy), false);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to register an
		/// <see cref="T:System.Data.Entity.Infrastructure.IDbExecutionStrategy" /> for use with the provider represented by the given invariant name and
		/// for a given server name.
		/// </summary>
		/// <remarks>
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using <see cref="M:System.Data.Entity.DbConfiguration.AddDependencyResolver(System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver)" /> to add an appropriate resolver for
		/// <see cref="T:System.Data.Entity.Infrastructure.IDbExecutionStrategy" />. This means that, if desired, the same functionality can be achieved using
		/// a custom resolver or a resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="providerInvariantName">
		/// The ADO.NET provider invariant name indicating the type of ADO.NET connection for which this execution strategy will be used.
		/// </param>
		/// <param name="getExecutionStrategy"> A function that returns a new instance of an execution strategy. </param>
		/// <param name="serverName"> A string that will be matched against the server name in the connection string. </param>
		// Token: 0x06000588 RID: 1416 RVA: 0x00024B18 File Offset: 0x00022D18
		protected internal void SetExecutionStrategy(string providerInvariantName, Func<IDbExecutionStrategy> getExecutionStrategy, string serverName)
		{
			Check.NotEmpty(providerInvariantName, "providerInvariantName");
			Check.NotEmpty(serverName, "serverName");
			Check.NotNull<Func<IDbExecutionStrategy>>(getExecutionStrategy, "getExecutionStrategy");
			this._internalConfiguration.CheckNotLocked("SetExecutionStrategy");
			this._internalConfiguration.AddDependencyResolver(new ExecutionStrategyResolver<IDbExecutionStrategy>(providerInvariantName, serverName, getExecutionStrategy), false);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to register a
		/// <see cref="T:System.Data.Entity.Infrastructure.TransactionHandler" />.
		/// </summary>
		/// <remarks>
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using <see cref="M:System.Data.Entity.DbConfiguration.AddDependencyResolver(System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver)" /> to add an appropriate resolver for
		/// <see cref="T:System.Data.Entity.Infrastructure.TransactionHandler" />. This means that, if desired, the same functionality can be achieved using
		/// a custom resolver or a resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="transactionHandlerFactory"> A function that returns a new instance of a transaction handler. </param>
		// Token: 0x06000589 RID: 1417 RVA: 0x00024B6D File Offset: 0x00022D6D
		protected internal void SetDefaultTransactionHandler(Func<TransactionHandler> transactionHandlerFactory)
		{
			Check.NotNull<Func<TransactionHandler>>(transactionHandlerFactory, "transactionHandlerFactory");
			this._internalConfiguration.CheckNotLocked("SetTransactionHandler");
			this._internalConfiguration.AddDependencyResolver(new TransactionHandlerResolver(transactionHandlerFactory, null, null), false);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to register a
		/// <see cref="T:System.Data.Entity.Infrastructure.TransactionHandler" /> for use with the provider represented by the given invariant name.
		/// </summary>
		/// <remarks>
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using <see cref="M:System.Data.Entity.DbConfiguration.AddDependencyResolver(System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver)" /> to add an appropriate resolver for
		/// <see cref="T:System.Data.Entity.Infrastructure.TransactionHandler" />. This means that, if desired, the same functionality can be achieved using
		/// a custom resolver or a resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="providerInvariantName">
		/// The ADO.NET provider invariant name indicating the type of ADO.NET connection for which this transaction handler will be used.
		/// </param>
		/// <param name="transactionHandlerFactory"> A function that returns a new instance of a transaction handler. </param>
		// Token: 0x0600058A RID: 1418 RVA: 0x00024B9F File Offset: 0x00022D9F
		protected internal void SetTransactionHandler(string providerInvariantName, Func<TransactionHandler> transactionHandlerFactory)
		{
			Check.NotNull<Func<TransactionHandler>>(transactionHandlerFactory, "transactionHandlerFactory");
			Check.NotEmpty(providerInvariantName, "providerInvariantName");
			this._internalConfiguration.CheckNotLocked("SetTransactionHandler");
			this._internalConfiguration.AddDependencyResolver(new TransactionHandlerResolver(transactionHandlerFactory, providerInvariantName, null), false);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to register a
		/// <see cref="T:System.Data.Entity.Infrastructure.TransactionHandler" /> for use with the provider represented by the given invariant name and
		/// for a given server name.
		/// </summary>
		/// <remarks>
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using <see cref="M:System.Data.Entity.DbConfiguration.AddDependencyResolver(System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver)" /> to add an appropriate resolver for
		/// <see cref="T:System.Data.Entity.Infrastructure.TransactionHandler" />. This means that, if desired, the same functionality can be achieved using
		/// a custom resolver or a resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="providerInvariantName">
		/// The ADO.NET provider invariant name indicating the type of ADO.NET connection for which this transaction handler will be used.
		/// </param>
		/// <param name="transactionHandlerFactory"> A function that returns a new instance of a transaction handler. </param>
		/// <param name="serverName"> A string that will be matched against the server name in the connection string. </param>
		// Token: 0x0600058B RID: 1419 RVA: 0x00024BE0 File Offset: 0x00022DE0
		protected internal void SetTransactionHandler(string providerInvariantName, Func<TransactionHandler> transactionHandlerFactory, string serverName)
		{
			Check.NotEmpty(providerInvariantName, "providerInvariantName");
			Check.NotNull<Func<TransactionHandler>>(transactionHandlerFactory, "transactionHandlerFactory");
			Check.NotEmpty(serverName, "serverName");
			this._internalConfiguration.CheckNotLocked("SetTransactionHandler");
			this._internalConfiguration.AddDependencyResolver(new TransactionHandlerResolver(transactionHandlerFactory, providerInvariantName, serverName), false);
		}

		/// <summary>
		/// Sets the <see cref="T:System.Data.Entity.Infrastructure.IDbConnectionFactory" /> that is used to create connections by convention if no other
		/// connection string or connection is given to or can be discovered by <see cref="T:System.Data.Entity.DbContext" />.
		/// Note that a default connection factory is set in the app.config or web.config file whenever the
		/// EntityFramework NuGet package is installed. As for all config file settings, the default connection factory
		/// set in the config file will take precedence over any setting made with this method. Therefore the setting
		/// must be removed from the config file before calling this method will have any effect.
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to change
		/// the default connection factory being used.
		/// </summary>
		/// <remarks>
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolver for
		/// <see cref="T:System.Data.Entity.Infrastructure.IDbConnectionFactory" />. This means that, if desired, the same functionality can be achieved using
		/// a custom resolver or a resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="connectionFactory"> The connection factory. </param>
		// Token: 0x0600058C RID: 1420 RVA: 0x00024C35 File Offset: 0x00022E35
		protected internal void SetDefaultConnectionFactory(IDbConnectionFactory connectionFactory)
		{
			Check.NotNull<IDbConnectionFactory>(connectionFactory, "connectionFactory");
			this._internalConfiguration.CheckNotLocked("SetDefaultConnectionFactory");
			this._internalConfiguration.RegisterSingleton<IDbConnectionFactory>(connectionFactory);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to
		/// set the pluralization service.
		/// </summary>
		/// <param name="pluralizationService"> The pluralization service to use. </param>
		// Token: 0x0600058D RID: 1421 RVA: 0x00024C5F File Offset: 0x00022E5F
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pluralization")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "pluralization")]
		protected internal void SetPluralizationService(IPluralizationService pluralizationService)
		{
			Check.NotNull<IPluralizationService>(pluralizationService, "pluralizationService");
			this._internalConfiguration.CheckNotLocked("SetPluralizationService");
			this._internalConfiguration.RegisterSingleton<IPluralizationService>(pluralizationService);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to
		/// set the database initializer to use for the given context type.  The database initializer is called when a
		/// the given <see cref="T:System.Data.Entity.DbContext" /> type is used to access a database for the first time.
		/// The default strategy for Code First contexts is an instance of <see cref="T:System.Data.Entity.CreateDatabaseIfNotExists`1" />.
		/// </summary>
		/// <remarks>
		/// Calling this method is equivalent to calling <see cref="M:System.Data.Entity.Database.SetInitializer``1(System.Data.Entity.IDatabaseInitializer{``0})" />.
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolver for
		/// <see cref="T:System.Data.Entity.IDatabaseInitializer`1" />. This means that, if desired, the same functionality can be achieved using
		/// a custom resolver or a resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <typeparam name="TContext"> The type of the context. </typeparam>
		/// <param name="initializer"> The initializer to use, or null to disable initialization for the given context type. </param>
		// Token: 0x0600058E RID: 1422 RVA: 0x00024C89 File Offset: 0x00022E89
		protected internal void SetDatabaseInitializer<TContext>(IDatabaseInitializer<TContext> initializer) where TContext : DbContext
		{
			this._internalConfiguration.CheckNotLocked("SetDatabaseInitializer");
			this._internalConfiguration.RegisterSingleton<IDatabaseInitializer<TContext>>(initializer ?? new NullDatabaseInitializer<TContext>());
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to register a
		/// <see cref="T:System.Data.Entity.Migrations.Sql.MigrationSqlGenerator" /> for use with the provider represented by the given invariant name.
		/// </summary>
		/// <remarks>
		/// This method is typically used by providers to register an associated SQL generator for Code First Migrations.
		/// It is different from setting the generator in the <see cref="T:System.Data.Entity.Migrations.DbMigrationsConfiguration" /> because it allows
		/// EF to use the Migrations pipeline to create a database even when there is no Migrations configuration in the project
		/// and/or Migrations are not being explicitly used.
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolver for
		/// <see cref="T:System.Data.Entity.Migrations.Sql.MigrationSqlGenerator" />. This means that, if desired, the same functionality can be achieved using
		/// a custom resolver or a resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="providerInvariantName"> The invariant name of the ADO.NET provider for which this generator should be used. </param>
		/// <param name="sqlGenerator"> A delegate that returns a new instance of the SQL generator each time it is called. </param>
		// Token: 0x0600058F RID: 1423 RVA: 0x00024CB0 File Offset: 0x00022EB0
		protected internal void SetMigrationSqlGenerator(string providerInvariantName, Func<MigrationSqlGenerator> sqlGenerator)
		{
			Check.NotEmpty(providerInvariantName, "providerInvariantName");
			Check.NotNull<Func<MigrationSqlGenerator>>(sqlGenerator, "sqlGenerator");
			this._internalConfiguration.CheckNotLocked("SetMigrationSqlGenerator");
			this._internalConfiguration.RegisterSingleton<Func<MigrationSqlGenerator>>(sqlGenerator, providerInvariantName);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to set
		/// an implementation of <see cref="T:System.Data.Entity.Infrastructure.IManifestTokenResolver" /> which allows provider manifest tokens to
		/// be obtained from connections without necessarily opening the connection.
		/// </summary>
		/// <remarks>
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolver for
		/// <see cref="T:System.Data.Entity.Infrastructure.IManifestTokenResolver" />. This means that, if desired, the same functionality can be achieved using
		/// a custom resolver or a resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="resolver"> The manifest token resolver. </param>
		// Token: 0x06000590 RID: 1424 RVA: 0x00024CE7 File Offset: 0x00022EE7
		protected internal void SetManifestTokenResolver(IManifestTokenResolver resolver)
		{
			Check.NotNull<IManifestTokenResolver>(resolver, "resolver");
			this._internalConfiguration.CheckNotLocked("SetManifestTokenResolver");
			this._internalConfiguration.RegisterSingleton<IManifestTokenResolver>(resolver);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to set
		/// a factory for implementations of <see cref="T:System.Data.Entity.Infrastructure.IMetadataAnnotationSerializer" /> which allows custom annotations
		/// represented by <see cref="T:System.Data.Entity.Core.Metadata.Edm.MetadataProperty" /> instances to be serialized to and from the EDMX XML.
		/// </summary>
		/// <remarks>
		/// Note that an <see cref="T:System.Func`1" /> is not needed if the annotation uses a simple string value.
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolver for
		/// <see cref="T:System.Data.Entity.Infrastructure.IMetadataAnnotationSerializer" />. This means that, if desired, the same functionality can be achieved using
		/// a custom resolver or a resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="annotationName"> The name of custom annotation that will be handled by this serializer. </param>
		/// <param name="serializerFactory"> A delegate that will be used to create serializer instances. </param>
		// Token: 0x06000591 RID: 1425 RVA: 0x00024D11 File Offset: 0x00022F11
		protected internal void SetMetadataAnnotationSerializer(string annotationName, Func<IMetadataAnnotationSerializer> serializerFactory)
		{
			Check.NotEmpty(annotationName, "annotationName");
			Check.NotNull<Func<IMetadataAnnotationSerializer>>(serializerFactory, "serializerFactory");
			this._internalConfiguration.CheckNotLocked("SetMetadataAnnotationSerializer");
			this._internalConfiguration.RegisterSingleton<Func<IMetadataAnnotationSerializer>>(serializerFactory, annotationName);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to set
		/// an implementation of <see cref="T:System.Data.Entity.Infrastructure.IDbProviderFactoryResolver" /> which allows a <see cref="T:System.Data.Common.DbProviderFactory" />
		/// to be obtained from a <see cref="T:System.Data.Common.DbConnection" /> in cases where the default implementation is not
		/// sufficient.
		/// </summary>
		/// <remarks>
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolver for
		/// <see cref="T:System.Data.Entity.Infrastructure.IDbProviderFactoryResolver" />. This means that, if desired, the same functionality can be achieved using
		/// a custom resolver or a resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="providerFactoryResolver"> The provider factory service. </param>
		// Token: 0x06000592 RID: 1426 RVA: 0x00024D48 File Offset: 0x00022F48
		protected internal void SetProviderFactoryResolver(IDbProviderFactoryResolver providerFactoryResolver)
		{
			Check.NotNull<IDbProviderFactoryResolver>(providerFactoryResolver, "providerFactoryResolver");
			this._internalConfiguration.CheckNotLocked("SetProviderFactoryResolver");
			this._internalConfiguration.RegisterSingleton<IDbProviderFactoryResolver>(providerFactoryResolver);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to set
		/// a <see cref="T:System.Func`2" /> as the model cache key factory which allows the key
		/// used to cache the model behind a <see cref="T:System.Data.Entity.DbContext" /> to be changed.
		/// </summary>
		/// <remarks>
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolver for
		/// <see cref="T:System.Func`2" />. This means that, if desired, the same functionality can
		/// be achieved using a custom resolver or a resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="keyFactory"> The key factory. </param>
		// Token: 0x06000593 RID: 1427 RVA: 0x00024D72 File Offset: 0x00022F72
		protected internal void SetModelCacheKey(Func<DbContext, IDbModelCacheKey> keyFactory)
		{
			Check.NotNull<Func<DbContext, IDbModelCacheKey>>(keyFactory, "keyFactory");
			this._internalConfiguration.CheckNotLocked("SetModelCacheKey");
			this._internalConfiguration.RegisterSingleton<Func<DbContext, IDbModelCacheKey>>(keyFactory);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to set
		/// a <see cref="T:System.Func`3" /> delegate which which be used for 
		/// creation of the default  <see cref="T:System.Data.Entity.Migrations.History.HistoryContext" /> for a any
		/// <see cref="T:System.Data.Entity.Migrations.DbMigrationsConfiguration" />. This default factory will only be used if no factory is
		/// set explicitly in the <see cref="T:System.Data.Entity.Migrations.DbMigrationsConfiguration" /> and if no factory has been registered
		/// for the provider in use using the
		/// <see cref="M:System.Data.Entity.DbConfiguration.SetHistoryContext(System.String,System.Func{System.Data.Common.DbConnection,System.String,System.Data.Entity.Migrations.History.HistoryContext})" />
		/// method.
		/// </summary>
		/// <remarks>
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolver for
		/// <see cref="T:System.Func`3" />. This means that, if desired, the same functionality
		/// can be achieved using a custom resolver or a resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="factory"> 
		/// A factory for creating <see cref="T:System.Data.Entity.Migrations.History.HistoryContext" /> instances for a given <see cref="T:System.Data.Common.DbConnection" /> and
		/// <see cref="T:System.String" /> representing the default schema.
		/// </param>
		// Token: 0x06000594 RID: 1428 RVA: 0x00024D9C File Offset: 0x00022F9C
		protected internal void SetDefaultHistoryContext(Func<DbConnection, string, HistoryContext> factory)
		{
			Check.NotNull<Func<DbConnection, string, HistoryContext>>(factory, "factory");
			this._internalConfiguration.CheckNotLocked("SetDefaultHistoryContext");
			this._internalConfiguration.RegisterSingleton<Func<DbConnection, string, HistoryContext>>(factory);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to set
		/// a <see cref="T:System.Func`3" /> delegate which allows for creation of a customized
		/// <see cref="T:System.Data.Entity.Migrations.History.HistoryContext" /> for the given provider for any <see cref="T:System.Data.Entity.Migrations.DbMigrationsConfiguration" /> 
		/// that does not have an explicit factory set.
		/// </summary>
		/// <remarks>
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolver for
		/// <see cref="T:System.Func`3" />. This means that, if desired, the same functionality
		/// can be achieved using a custom resolver or a resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="providerInvariantName"> The invariant name of the ADO.NET provider for which this generator should be used. </param>
		/// <param name="factory"> 
		/// A factory for creating <see cref="T:System.Data.Entity.Migrations.History.HistoryContext" /> instances for a given <see cref="T:System.Data.Common.DbConnection" /> and
		/// <see cref="T:System.String" /> representing the default schema.
		/// </param>
		// Token: 0x06000595 RID: 1429 RVA: 0x00024DC6 File Offset: 0x00022FC6
		protected internal void SetHistoryContext(string providerInvariantName, Func<DbConnection, string, HistoryContext> factory)
		{
			Check.NotEmpty(providerInvariantName, "providerInvariantName");
			Check.NotNull<Func<DbConnection, string, HistoryContext>>(factory, "factory");
			this._internalConfiguration.CheckNotLocked("SetHistoryContext");
			this._internalConfiguration.RegisterSingleton<Func<DbConnection, string, HistoryContext>>(factory, providerInvariantName);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to set
		/// the global instance of <see cref="T:System.Data.Entity.Spatial.DbSpatialServices" /> which will be used whenever a spatial provider is
		/// required and a provider-specific spatial provider cannot be found. Normally, a provider-specific spatial provider
		/// is obtained from the a <see cref="T:System.Data.Entity.Core.Common.DbProviderServices" /> implementation which is in turn returned by resolving
		/// a service for <see cref="T:System.Data.Entity.Spatial.DbSpatialServices" /> passing the provider invariant name as a key. However, this
		/// cannot work for stand-alone instances of <see cref="T:System.Data.Entity.Spatial.DbGeometry" /> and <see cref="T:System.Data.Entity.Spatial.DbGeography" /> since
		/// it is impossible to know the spatial provider to use. Therefore, when creating stand-alone instances
		/// of <see cref="T:System.Data.Entity.Spatial.DbGeometry" /> and <see cref="T:System.Data.Entity.Spatial.DbGeography" /> the global spatial provider is always used.
		/// </summary>
		/// <remarks>
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolver for
		/// <see cref="T:System.Data.Entity.Spatial.DbSpatialServices" />. This means that, if desired, the same functionality can be achieved using
		/// a custom resolver or a resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="spatialProvider"> The spatial provider. </param>
		// Token: 0x06000596 RID: 1430 RVA: 0x00024DFD File Offset: 0x00022FFD
		protected internal void SetDefaultSpatialServices(DbSpatialServices spatialProvider)
		{
			Check.NotNull<DbSpatialServices>(spatialProvider, "spatialProvider");
			this._internalConfiguration.CheckNotLocked("SetDefaultSpatialServices");
			this._internalConfiguration.RegisterSingleton<DbSpatialServices>(spatialProvider);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to set
		/// an implementation of <see cref="T:System.Data.Entity.Spatial.DbSpatialServices" /> to use for a specific provider and provider
		/// manifest token.
		/// </summary>
		/// <remarks>
		/// Use <see cref="M:System.Data.Entity.DbConfiguration.SetSpatialServices(System.Data.Entity.Infrastructure.DbProviderInfo,System.Data.Entity.Spatial.DbSpatialServices)" />
		/// to register spatial services for use only when a specific manifest token is returned by the provider.
		/// Use <see cref="M:System.Data.Entity.DbConfiguration.SetDefaultSpatialServices(System.Data.Entity.Spatial.DbSpatialServices)" /> to register global
		/// spatial services to be used when provider information is not available or no provider-specific
		/// spatial services are found.
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolver for
		/// <see cref="T:System.Data.Entity.Spatial.DbSpatialServices" />. This means that, if desired, the same functionality can be achieved using
		/// a custom resolver or a resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="key">
		/// The <see cref="T:System.Data.Entity.Infrastructure.DbProviderInfo" /> indicating the type of ADO.NET connection for which this spatial provider will be used.
		/// </param>
		/// <param name="spatialProvider"> The spatial provider. </param>
		// Token: 0x06000597 RID: 1431 RVA: 0x00024E27 File Offset: 0x00023027
		protected internal void SetSpatialServices(DbProviderInfo key, DbSpatialServices spatialProvider)
		{
			Check.NotNull<DbProviderInfo>(key, "key");
			Check.NotNull<DbSpatialServices>(spatialProvider, "spatialProvider");
			this._internalConfiguration.CheckNotLocked("SetSpatialServices");
			this._internalConfiguration.RegisterSingleton<DbSpatialServices>(spatialProvider, key);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to set
		/// an implementation of <see cref="T:System.Data.Entity.Spatial.DbSpatialServices" /> to use for a specific provider with any
		/// manifest token.
		/// </summary>
		/// <remarks>
		/// Use <see cref="M:System.Data.Entity.DbConfiguration.SetSpatialServices(System.String,System.Data.Entity.Spatial.DbSpatialServices)" /> 
		/// to register spatial services for use when any manifest token is returned by the provider.
		/// Use <see cref="M:System.Data.Entity.DbConfiguration.SetDefaultSpatialServices(System.Data.Entity.Spatial.DbSpatialServices)" /> to register global
		/// spatial services to be used when provider information is not available or no provider-specific
		/// spatial services are found.
		///
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolver for
		/// <see cref="T:System.Data.Entity.Spatial.DbSpatialServices" />. This means that, if desired, the same functionality can be achieved using
		/// a custom resolver or a resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="providerInvariantName"> The ADO.NET provider invariant name indicating the type of ADO.NET connection for which this spatial provider will be used. </param>
		/// <param name="spatialProvider"> The spatial provider. </param>
		// Token: 0x06000598 RID: 1432 RVA: 0x00024E5E File Offset: 0x0002305E
		protected internal void SetSpatialServices(string providerInvariantName, DbSpatialServices spatialProvider)
		{
			Check.NotEmpty(providerInvariantName, "providerInvariantName");
			Check.NotNull<DbSpatialServices>(spatialProvider, "spatialProvider");
			this._internalConfiguration.CheckNotLocked("SetSpatialServices");
			this.RegisterSpatialServices(providerInvariantName, spatialProvider);
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x00024EC4 File Offset: 0x000230C4
		private void RegisterSpatialServices(string providerInvariantName, DbSpatialServices spatialProvider)
		{
			this._internalConfiguration.RegisterSingleton<DbSpatialServices>(spatialProvider, delegate(object k)
			{
				DbProviderInfo dbProviderInfo = k as DbProviderInfo;
				return dbProviderInfo != null && dbProviderInfo.ProviderInvariantName == providerInvariantName;
			});
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to set
		/// a factory for the type of <see cref="T:System.Data.Entity.Infrastructure.Interception.DatabaseLogFormatter" /> to use with <see cref="P:System.Data.Entity.Database.Log" />.
		/// </summary>
		/// <remarks>
		/// Note that setting the type of formatter to use with this method does change the way command are
		/// logged when <see cref="P:System.Data.Entity.Database.Log" /> is used. It is still necessary to set a <see cref="T:System.IO.TextWriter" />
		/// instance onto <see cref="P:System.Data.Entity.Database.Log" /> before any commands will be logged.
		/// For more low-level control over logging/interception see <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor" /> and
		/// <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" />.
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolver for
		/// <see cref="T:System.Func`1" />. This means that, if desired, the same functionality can be achieved using
		/// a custom resolver or a resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="logFormatterFactory">A delegate that will create formatter instances.</param>
		// Token: 0x0600059A RID: 1434 RVA: 0x00024EF6 File Offset: 0x000230F6
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		protected internal void SetDatabaseLogFormatter(Func<DbContext, Action<string>, DatabaseLogFormatter> logFormatterFactory)
		{
			Check.NotNull<Func<DbContext, Action<string>, DatabaseLogFormatter>>(logFormatterFactory, "logFormatterFactory");
			this._internalConfiguration.CheckNotLocked("SetDatabaseLogFormatter");
			this._internalConfiguration.RegisterSingleton<Func<DbContext, Action<string>, DatabaseLogFormatter>>(logFormatterFactory);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to
		/// register an <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbInterceptor" /> at application startup. Note that interceptors can also
		/// be added and removed at any time using <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" />.
		/// </summary>
		/// <remarks>
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolver for
		/// <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbInterceptor" />. This means that, if desired, the same functionality can be achieved using
		/// a custom resolver or a resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="interceptor">The interceptor to register.</param>
		// Token: 0x0600059B RID: 1435 RVA: 0x00024F20 File Offset: 0x00023120
		protected internal void AddInterceptor(IDbInterceptor interceptor)
		{
			Check.NotNull<IDbInterceptor>(interceptor, "interceptor");
			this._internalConfiguration.CheckNotLocked("AddInterceptor");
			this._internalConfiguration.RegisterSingleton<IDbInterceptor>(interceptor);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to set
		/// a factory to allow <see cref="T:System.Data.Entity.Infrastructure.DbContextInfo" /> to create instances of a context that does not have a public,
		/// parameterless constructor.
		/// </summary>
		/// <remarks>
		/// This is typically needed to allow design-time tools like Migrations or scaffolding code to use contexts that
		/// do not have public, parameterless constructors.
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolver for
		/// <see cref="T:System.Func`1" /> with the context <see cref="T:System.Type" /> as the key. This means that, if desired,
		/// the same functionality can be achieved using a custom resolver or a resolver backed by an
		/// Inversion-of-Control container.
		/// </remarks>
		/// <param name="contextType">The context type for which the factory should be used.</param>
		/// <param name="factory">The delegate to use to create context instances.</param>
		// Token: 0x0600059C RID: 1436 RVA: 0x00024F4C File Offset: 0x0002314C
		protected internal void SetContextFactory(Type contextType, Func<DbContext> factory)
		{
			Check.NotNull<Type>(contextType, "contextType");
			Check.NotNull<Func<DbContext>>(factory, "factory");
			if (!typeof(DbContext).IsAssignableFrom(contextType))
			{
				throw new ArgumentException(Strings.ContextFactoryContextType(contextType.FullName));
			}
			this._internalConfiguration.CheckNotLocked("SetContextFactory");
			this._internalConfiguration.RegisterSingleton<Func<DbContext>>(factory, contextType);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to set
		/// a factory to allow <see cref="T:System.Data.Entity.Infrastructure.DbContextInfo" /> to create instances of a context that does not have a public,
		/// parameterless constructor.
		/// </summary>
		/// <remarks>
		/// This is typically needed to allow design-time tools like Migrations or scaffolding code to use contexts that
		/// do not have public, parameterless constructors.
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolver for
		/// <see cref="T:System.Func`1" /> with the context <see cref="T:System.Type" /> as the key. This means that, if desired,
		/// the same functionality can be achieved using a custom resolver or a resolver backed by an
		/// Inversion-of-Control container.
		/// </remarks>
		/// <typeparam name="TContext">The context type for which the factory should be used.</typeparam>
		/// <param name="factory">The delegate to use to create context instances.</param>
		// Token: 0x0600059D RID: 1437 RVA: 0x00024FB1 File Offset: 0x000231B1
		protected internal void SetContextFactory<TContext>(Func<TContext> factory) where TContext : DbContext
		{
			Check.NotNull<Func<TContext>>(factory, "factory");
			this.SetContextFactory(typeof(TContext), factory);
		}

		/// <summary>
		/// Call this method from the constructor of a class derived from <see cref="T:System.Data.Entity.DbConfiguration" /> to register
		/// a database table existence checker for a given provider.
		/// </summary>
		/// <remarks>
		/// This method is provided as a convenient and discoverable way to add configuration to the Entity Framework.
		/// Internally it works in the same way as using AddDependencyResolver to add an appropriate resolver for
		/// <see cref="T:System.Data.Entity.Core.Common.DbProviderServices" /> and also using AddDefaultResolver to add the provider as a default
		/// resolver. This means that, if desired, the same functionality can be achieved using a custom resolver or a
		/// resolver backed by an Inversion-of-Control container.
		/// </remarks>
		/// <param name="providerInvariantName"> The ADO.NET provider invariant name indicating the type of ADO.NET connection for which this provider will be used. </param>
		/// <param name="tableExistenceChecker"> The table existence checker to use. </param>
		// Token: 0x0600059E RID: 1438 RVA: 0x00024FD0 File Offset: 0x000231D0
		protected internal void SetTableExistenceChecker(string providerInvariantName, TableExistenceChecker tableExistenceChecker)
		{
			Check.NotEmpty(providerInvariantName, "providerInvariantName");
			Check.NotNull<TableExistenceChecker>(tableExistenceChecker, "tableExistenceChecker");
			this._internalConfiguration.CheckNotLocked("SetTableExistenceChecker");
			this._internalConfiguration.RegisterSingleton<TableExistenceChecker>(tableExistenceChecker, providerInvariantName);
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x00025007 File Offset: 0x00023207
		internal virtual InternalConfiguration InternalConfiguration
		{
			get
			{
				return this._internalConfiguration;
			}
		}

		/// <inheritdoc />
		// Token: 0x060005A0 RID: 1440 RVA: 0x0002500F File Offset: 0x0002320F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x060005A1 RID: 1441 RVA: 0x00025017 File Offset: 0x00023217
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x060005A2 RID: 1442 RVA: 0x00025020 File Offset: 0x00023220
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>
		/// Gets the <see cref="T:System.Type" /> of the current instance.
		/// </summary>
		/// <returns>The exact runtime type of the current instance.</returns>
		// Token: 0x060005A3 RID: 1443 RVA: 0x00025028 File Offset: 0x00023228
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Type GetType()
		{
			return base.GetType();
		}

		/// <summary>
		/// Creates a shallow copy of the current <see cref="T:System.Object" />.
		/// </summary>
		/// <returns>A shallow copy of the current <see cref="T:System.Object" />.</returns>
		// Token: 0x060005A4 RID: 1444 RVA: 0x00025030 File Offset: 0x00023230
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected new object MemberwiseClone()
		{
			return base.MemberwiseClone();
		}

		// Token: 0x040001B8 RID: 440
		private readonly InternalConfiguration _internalConfiguration;
	}
}
