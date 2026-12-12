using System;
using System.ComponentModel;
using System.Data.Common;
using System.Data.Entity.Core.EntityClient;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Infrastructure.DependencyResolution;
using System.Data.Entity.Infrastructure.Interception;
using System.Data.Entity.Internal;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Entity
{
	/// <summary>
	/// An instance of this class is obtained from an <see cref="T:System.Data.Entity.DbContext" /> object and can be used
	/// to manage the actual database backing a DbContext or connection.
	/// This includes creating, deleting, and checking for the existence of a database.
	/// Note that deletion and checking for existence of a database can be performed using just a
	/// connection (i.e. without a full context) by using the static methods of this class.
	/// </summary>
	// Token: 0x02000733 RID: 1843
	[SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable", Justification = "The DbContextTransaction and EntityTransaction should never be disposed by this class")]
	public class Database
	{
		// Token: 0x06005344 RID: 21316 RVA: 0x0016EFD1 File Offset: 0x0016D1D1
		internal Database(InternalContext internalContext)
		{
			this._internalContext = internalContext;
		}

		/// <summary>
		/// Gets the transaction the underlying store connection is enlisted in.  May be null.
		/// </summary>
		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x06005345 RID: 21317 RVA: 0x0016EFE0 File Offset: 0x0016D1E0
		public DbContextTransaction CurrentTransaction
		{
			get
			{
				EntityTransaction currentTransaction = ((EntityConnection)this._internalContext.ObjectContext.Connection).CurrentTransaction;
				if (this._dbContextTransaction == null || this._entityTransaction != currentTransaction)
				{
					this._entityTransaction = currentTransaction;
					if (currentTransaction != null)
					{
						this._dbContextTransaction = new DbContextTransaction(currentTransaction);
					}
					else
					{
						this._dbContextTransaction = null;
					}
				}
				return this._dbContextTransaction;
			}
		}

		/// <summary>
		/// Enables the user to pass in a database transaction created outside of the <see cref="T:System.Data.Entity.Database" /> object
		/// if you want the Entity Framework to execute commands within that external transaction.
		/// Alternatively, pass in null to clear the framework's knowledge of that transaction.
		/// </summary>
		/// <param name="transaction">the external transaction</param>
		/// <exception cref="T:System.InvalidOperationException">Thrown if the transaction is already completed</exception>
		/// <exception cref="T:System.InvalidOperationException">
		/// Thrown if the connection associated with the <see cref="T:System.Data.Entity.Database" /> object is already enlisted in a
		/// <see cref="T:System.Transactions.TransactionScope" />
		/// transaction
		/// </exception>
		/// <exception cref="T:System.InvalidOperationException">
		/// Thrown if the connection associated with the <see cref="T:System.Data.Entity.Database" /> object is already participating in a transaction
		/// </exception>
		/// <exception cref="T:System.InvalidOperationException">Thrown if the connection associated with the transaction does not match the Entity Framework's connection</exception>
		// Token: 0x06005346 RID: 21318 RVA: 0x0016F03E File Offset: 0x0016D23E
		public void UseTransaction(DbTransaction transaction)
		{
			this._entityTransaction = ((EntityConnection)this._internalContext.GetObjectContextWithoutDatabaseInitialization().Connection).UseStoreTransaction(transaction);
			this._dbContextTransaction = null;
		}

		/// <summary>
		/// Begins a transaction on the underlying store connection
		/// </summary>
		/// <returns>
		/// a <see cref="T:System.Data.Entity.DbContextTransaction" /> object wrapping access to the underlying store's transaction object
		/// </returns>
		// Token: 0x06005347 RID: 21319 RVA: 0x0016F068 File Offset: 0x0016D268
		public DbContextTransaction BeginTransaction()
		{
			EntityConnection entityConnection = (EntityConnection)this._internalContext.ObjectContext.Connection;
			this._dbContextTransaction = new DbContextTransaction(entityConnection);
			this._entityTransaction = entityConnection.CurrentTransaction;
			return this._dbContextTransaction;
		}

		/// <summary>
		/// Begins a transaction on the underlying store connection using the specified isolation level
		/// </summary>
		/// <param name="isolationLevel">The database isolation level with which the underlying store transaction will be created</param>
		/// <returns>
		/// a <see cref="T:System.Data.Entity.DbContextTransaction" /> object wrapping access to the underlying store's transaction object
		/// </returns>
		// Token: 0x06005348 RID: 21320 RVA: 0x0016F0AC File Offset: 0x0016D2AC
		public DbContextTransaction BeginTransaction(IsolationLevel isolationLevel)
		{
			EntityConnection entityConnection = (EntityConnection)this._internalContext.ObjectContext.Connection;
			this._dbContextTransaction = new DbContextTransaction(entityConnection, isolationLevel);
			this._entityTransaction = entityConnection.CurrentTransaction;
			return this._dbContextTransaction;
		}

		/// <summary>
		/// Returns the connection being used by this context.  This may cause the
		/// connection to be created if it does not already exist.
		/// </summary>
		/// <exception cref="T:System.InvalidOperationException">Thrown if the context has been disposed.</exception>
		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x06005349 RID: 21321 RVA: 0x0016F0EE File Offset: 0x0016D2EE
		public DbConnection Connection
		{
			get
			{
				return this._internalContext.Connection;
			}
		}

		/// <summary>
		/// Sets the database initializer to use for the given context type.  The database initializer is called when a
		/// the given <see cref="T:System.Data.Entity.DbContext" /> type is used to access a database for the first time.
		/// The default strategy for Code First contexts is an instance of <see cref="T:System.Data.Entity.CreateDatabaseIfNotExists`1" />.
		/// </summary>
		/// <typeparam name="TContext"> The type of the context. </typeparam>
		/// <param name="strategy"> The initializer to use, or null to disable initialization for the given context type. </param>
		// Token: 0x0600534A RID: 21322 RVA: 0x0016F0FB File Offset: 0x0016D2FB
		public static void SetInitializer<TContext>(IDatabaseInitializer<TContext> strategy) where TContext : DbContext
		{
			DbConfigurationManager.Instance.EnsureLoadedForContext(typeof(TContext));
			InternalConfiguration.Instance.RootResolver.DatabaseInitializerResolver.SetInitializer(typeof(TContext), strategy ?? new NullDatabaseInitializer<TContext>());
		}

		/// <summary>
		/// Runs the the registered <see cref="T:System.Data.Entity.IDatabaseInitializer`1" /> on this context.
		/// If "force" is set to true, then the initializer is run regardless of whether or not it
		/// has been run before.  This can be useful if a database is deleted while an app is running
		/// and needs to be reinitialized.
		/// If "force" is set to false, then the initializer is only run if it has not already been
		/// run for this context, model, and connection in this app domain. This method is typically
		/// used when it is necessary to ensure that the database has been created and seeded
		/// before starting some operation where doing so lazily will cause issues, such as when the
		/// operation is part of a transaction.
		/// </summary>
		/// <param name="force">
		/// If set to <c>true</c> the initializer is run even if it has already been run.
		/// </param>
		// Token: 0x0600534B RID: 21323 RVA: 0x0016F139 File Offset: 0x0016D339
		public void Initialize(bool force)
		{
			if (force)
			{
				this._internalContext.MarkDatabaseInitialized();
				this._internalContext.PerformDatabaseInitialization();
				return;
			}
			this._internalContext.Initialize();
		}

		/// <summary>
		/// Checks whether or not the database is compatible with the the current Code First model.
		/// </summary>
		/// <remarks>
		/// Model compatibility currently uses the following rules.
		/// If the context was created using either the Model First or Database First approach then the
		/// model is assumed to be compatible with the database and this method returns true.
		/// For Code First the model is considered compatible if the model is stored in the database
		/// in the Migrations history table and that model has no differences from the current model as
		/// determined by Migrations model differ.
		/// If the model is not stored in the database but an EF 4.1/4.2 model hash is found instead,
		/// then this is used to check for compatibility.
		/// </remarks>
		/// <param name="throwIfNoMetadata">
		/// If set to <c>true</c> then an exception will be thrown if no model metadata is found in the database. If set to <c>false</c> then this method will return <c>true</c> if metadata is not found.
		/// </param>
		/// <returns> True if the model hash in the context and the database match; false otherwise. </returns>
		// Token: 0x0600534C RID: 21324 RVA: 0x0016F160 File Offset: 0x0016D360
		public bool CompatibleWithModel(bool throwIfNoMetadata)
		{
			return this.CompatibleWithModel(throwIfNoMetadata, DatabaseExistenceState.Unknown);
		}

		// Token: 0x0600534D RID: 21325 RVA: 0x0016F16A File Offset: 0x0016D36A
		internal bool CompatibleWithModel(bool throwIfNoMetadata, DatabaseExistenceState existenceState)
		{
			return this._internalContext.CompatibleWithModel(throwIfNoMetadata, existenceState);
		}

		/// <summary>
		/// Creates a new database on the database server for the model defined in the backing context.
		/// Note that calling this method before the database initialization strategy has run will disable
		/// executing that strategy.
		/// </summary>
		// Token: 0x0600534E RID: 21326 RVA: 0x0016F179 File Offset: 0x0016D379
		public void Create()
		{
			this.Create(DatabaseExistenceState.Unknown);
		}

		// Token: 0x0600534F RID: 21327 RVA: 0x0016F184 File Offset: 0x0016D384
		internal void Create(DatabaseExistenceState existenceState)
		{
			if (existenceState == DatabaseExistenceState.Unknown)
			{
				if (this._internalContext.DatabaseOperations.Exists(this._internalContext.Connection, this._internalContext.CommandTimeout, new Lazy<StoreItemCollection>(new Func<StoreItemCollection>(this.CreateStoreItemCollection))))
				{
					DbInterceptionContext dbInterceptionContext = new DbInterceptionContext();
					dbInterceptionContext = dbInterceptionContext.WithDbContext(this._internalContext.Owner);
					throw Error.Database_DatabaseAlreadyExists(DbInterception.Dispatch.Connection.GetDatabase(this._internalContext.Connection, dbInterceptionContext));
				}
				existenceState = DatabaseExistenceState.DoesNotExist;
			}
			using (ClonedObjectContext clonedObjectContext = this._internalContext.CreateObjectContextForDdlOps())
			{
				this._internalContext.CreateDatabase(clonedObjectContext.ObjectContext, existenceState);
			}
		}

		/// <summary>
		/// Creates a new database on the database server for the model defined in the backing context, but only
		/// if a database with the same name does not already exist on the server.
		/// </summary>
		/// <returns> True if the database did not exist and was created; false otherwise. </returns>
		// Token: 0x06005350 RID: 21328 RVA: 0x0016F248 File Offset: 0x0016D448
		public bool CreateIfNotExists()
		{
			if (this._internalContext.DatabaseOperations.Exists(this._internalContext.Connection, this._internalContext.CommandTimeout, new Lazy<StoreItemCollection>(new Func<StoreItemCollection>(this.CreateStoreItemCollection))))
			{
				return false;
			}
			using (ClonedObjectContext clonedObjectContext = this._internalContext.CreateObjectContextForDdlOps())
			{
				this._internalContext.CreateDatabase(clonedObjectContext.ObjectContext, DatabaseExistenceState.DoesNotExist);
			}
			return true;
		}

		/// <summary>
		/// Checks whether or not the database exists on the server.
		/// </summary>
		/// <returns> True if the database exists; false otherwise. </returns>
		// Token: 0x06005351 RID: 21329 RVA: 0x0016F2D0 File Offset: 0x0016D4D0
		public bool Exists()
		{
			return this._internalContext.DatabaseOperations.Exists(this._internalContext.Connection, this._internalContext.CommandTimeout, new Lazy<StoreItemCollection>(new Func<StoreItemCollection>(this.CreateStoreItemCollection)));
		}

		/// <summary>
		/// Deletes the database on the database server if it exists, otherwise does nothing.
		/// Calling this method from outside of an initializer will mark the database as having
		/// not been initialized. This means that if an attempt is made to use the database again
		/// after it has been deleted, then any initializer set will run again and, usually, will
		/// try to create the database again automatically.
		/// </summary>
		/// <returns> True if the database did exist and was deleted; false otherwise. </returns>
		// Token: 0x06005352 RID: 21330 RVA: 0x0016F30C File Offset: 0x0016D50C
		public bool Delete()
		{
			if (!this._internalContext.DatabaseOperations.Exists(this._internalContext.Connection, this._internalContext.CommandTimeout, new Lazy<StoreItemCollection>(new Func<StoreItemCollection>(this.CreateStoreItemCollection))))
			{
				return false;
			}
			using (ClonedObjectContext clonedObjectContext = this._internalContext.CreateObjectContextForDdlOps())
			{
				this._internalContext.DatabaseOperations.Delete(clonedObjectContext.ObjectContext);
				this._internalContext.MarkDatabaseNotInitialized();
			}
			return true;
		}

		/// <summary>
		/// Checks whether or not the database exists on the server.
		/// The connection to the database is created using the given database name or connection string
		/// in the same way as is described in the documentation for the <see cref="T:System.Data.Entity.DbContext" /> class.
		/// </summary>
		/// <param name="nameOrConnectionString"> The database name or a connection string to the database. </param>
		/// <returns> True if the database exists; false otherwise. </returns>
		// Token: 0x06005353 RID: 21331 RVA: 0x0016F3AC File Offset: 0x0016D5AC
		[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
		public static bool Exists(string nameOrConnectionString)
		{
			Check.NotEmpty(nameOrConnectionString, "nameOrConnectionString");
			bool flag;
			using (LazyInternalConnection lazyInternalConnection = new LazyInternalConnection(nameOrConnectionString))
			{
				flag = new DatabaseOperations().Exists(lazyInternalConnection.Connection, null, new Lazy<StoreItemCollection>(() => new StoreItemCollection()));
			}
			return flag;
		}

		/// <summary>
		/// Deletes the database on the database server if it exists, otherwise does nothing.
		/// The connection to the database is created using the given database name or connection string
		/// in the same way as is described in the documentation for the <see cref="T:System.Data.Entity.DbContext" /> class.
		/// </summary>
		/// <param name="nameOrConnectionString"> The database name or a connection string to the database. </param>
		/// <returns> True if the database did exist and was deleted; false otherwise. </returns>
		// Token: 0x06005354 RID: 21332 RVA: 0x0016F428 File Offset: 0x0016D628
		[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
		public static bool Delete(string nameOrConnectionString)
		{
			Check.NotEmpty(nameOrConnectionString, "nameOrConnectionString");
			if (!Database.Exists(nameOrConnectionString))
			{
				return false;
			}
			using (LazyInternalConnection lazyInternalConnection = new LazyInternalConnection(nameOrConnectionString))
			{
				using (ObjectContext objectContext = Database.CreateEmptyObjectContext(lazyInternalConnection.Connection))
				{
					new DatabaseOperations().Delete(objectContext);
				}
			}
			return true;
		}

		/// <summary>
		/// Checks whether or not the database exists on the server.
		/// </summary>
		/// <param name="existingConnection"> An existing connection to the database. </param>
		/// <returns> True if the database exists; false otherwise. </returns>
		// Token: 0x06005355 RID: 21333 RVA: 0x0016F4A8 File Offset: 0x0016D6A8
		public static bool Exists(DbConnection existingConnection)
		{
			Check.NotNull<DbConnection>(existingConnection, "existingConnection");
			return new DatabaseOperations().Exists(existingConnection, null, new Lazy<StoreItemCollection>(() => new StoreItemCollection()));
		}

		/// <summary>
		/// Deletes the database on the database server if it exists, otherwise does nothing.
		/// </summary>
		/// <param name="existingConnection"> An existing connection to the database. </param>
		/// <returns> True if the database did exist and was deleted; false otherwise. </returns>
		// Token: 0x06005356 RID: 21334 RVA: 0x0016F4F8 File Offset: 0x0016D6F8
		public static bool Delete(DbConnection existingConnection)
		{
			Check.NotNull<DbConnection>(existingConnection, "existingConnection");
			if (!Database.Exists(existingConnection))
			{
				return false;
			}
			using (ObjectContext objectContext = Database.CreateEmptyObjectContext(existingConnection))
			{
				new DatabaseOperations().Delete(objectContext);
			}
			return true;
		}

		/// <summary>
		/// The connection factory to use when creating a <see cref="T:System.Data.Common.DbConnection" /> from just
		/// a database name or a connection string.
		/// </summary>
		/// <remarks>
		/// This is used when just a database name or connection string is given to <see cref="T:System.Data.Entity.DbContext" /> or when
		/// the no database name or connection is given to DbContext in which case the name of
		/// the context class is passed to this factory in order to generate a DbConnection.
		/// By default, the <see cref="T:System.Data.Entity.Infrastructure.IDbConnectionFactory" /> instance to use is read from the application's .config
		/// file from the "EntityFramework DefaultConnectionFactory" entry in appSettings. If no entry is found in
		/// the config file then <see cref="T:System.Data.Entity.Infrastructure.SqlConnectionFactory" /> is used. Setting this property in code
		/// always overrides whatever value is found in the config file.
		/// </remarks>
		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x06005357 RID: 21335 RVA: 0x0016F54C File Offset: 0x0016D74C
		// (set) Token: 0x06005358 RID: 21336 RVA: 0x0016F568 File Offset: 0x0016D768
		[Obsolete("The default connection factory should be set in the config file or using the DbConfiguration class. (See http://go.microsoft.com/fwlink/?LinkId=260883)")]
		public static IDbConnectionFactory DefaultConnectionFactory
		{
			get
			{
				return DbConfiguration.DependencyResolver.GetService<IDbConnectionFactory>();
			}
			set
			{
				Check.NotNull<IDbConnectionFactory>(value, "value");
				Database._defaultConnectionFactory = new Lazy<IDbConnectionFactory>(() => value, true);
			}
		}

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x06005359 RID: 21337 RVA: 0x0016F5AC File Offset: 0x0016D7AC
		internal static IDbConnectionFactory SetDefaultConnectionFactory
		{
			get
			{
				return Database._defaultConnectionFactory.Value;
			}
		}

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x0600535A RID: 21338 RVA: 0x0016F5BA File Offset: 0x0016D7BA
		internal static bool DefaultConnectionFactoryChanged
		{
			get
			{
				return !object.ReferenceEquals(Database._defaultConnectionFactory, Database._defaultDefaultConnectionFactory);
			}
		}

		// Token: 0x0600535B RID: 21339 RVA: 0x0016F5D0 File Offset: 0x0016D7D0
		internal static void ResetDefaultConnectionFactory()
		{
			Database._defaultConnectionFactory = Database._defaultDefaultConnectionFactory;
		}

		// Token: 0x0600535C RID: 21340 RVA: 0x0016F5DE File Offset: 0x0016D7DE
		private static ObjectContext CreateEmptyObjectContext(DbConnection connection)
		{
			return new DbModelBuilder().Build(connection).Compile().CreateObjectContext<ObjectContext>(connection);
		}

		/// <summary>
		/// Creates a raw SQL query that will return elements of the given generic type.
		/// The type can be any type that has properties that match the names of the columns returned
		/// from the query, or can be a simple primitive type.  The type does not have to be an
		/// entity type. The results of this query are never tracked by the context even if the
		/// type of object returned is an entity type.  Use the <see cref="M:System.Data.Entity.DbSet`1.SqlQuery(System.String,System.Object[])" />
		/// method to return entities that are tracked by the context.
		///
		/// As with any API that accepts SQL it is important to parameterize any user input to protect against a SQL injection attack. You can include parameter place holders in the SQL query string and then supply parameter values as additional arguments. Any parameter values you supply will automatically be converted to a DbParameter.
		/// context.Database.SqlQuery&lt;Post&gt;("SELECT * FROM dbo.Posts WHERE Author = @p0", userSuppliedAuthor);
		/// Alternatively, you can also construct a DbParameter and supply it to SqlQuery. This allows you to use named parameters in the SQL query string.
		/// context.Database.SqlQuery&lt;Post&gt;("SELECT * FROM dbo.Posts WHERE Author = @author", new SqlParameter("@author", userSuppliedAuthor));
		/// </summary>
		/// <typeparam name="TElement"> The type of object returned by the query. </typeparam>
		/// <param name="sql"> The SQL query string. </param>
		/// <param name="parameters"> 
		/// The parameters to apply to the SQL query string. If output parameters are used, their values will 
		/// not be available until the results have been read completely. This is due to the underlying behavior 
		/// of DbDataReader, see http://go.microsoft.com/fwlink/?LinkID=398589 for more details.
		/// </param>
		/// <returns>
		/// A <see cref="T:System.Data.Entity.Infrastructure.DbRawSqlQuery`1" /> object that will execute the query when it is enumerated.
		/// </returns>
		// Token: 0x0600535D RID: 21341 RVA: 0x0016F5F6 File Offset: 0x0016D7F6
		public DbRawSqlQuery<TElement> SqlQuery<TElement>(string sql, params object[] parameters)
		{
			Check.NotEmpty(sql, "sql");
			Check.NotNull<object[]>(parameters, "parameters");
			return new DbRawSqlQuery<TElement>(new InternalSqlNonSetQuery(this._internalContext, typeof(TElement), sql, parameters));
		}

		/// <summary>
		/// Creates a raw SQL query that will return elements of the given type.
		/// The type can be any type that has properties that match the names of the columns returned
		/// from the query, or can be a simple primitive type.  The type does not have to be an
		/// entity type. The results of this query are never tracked by the context even if the
		/// type of object returned is an entity type.  Use the <see cref="M:System.Data.Entity.DbSet.SqlQuery(System.String,System.Object[])" />
		/// method to return entities that are tracked by the context.
		///
		/// As with any API that accepts SQL it is important to parameterize any user input to protect against a SQL injection attack. You can include parameter place holders in the SQL query string and then supply parameter values as additional arguments. Any parameter values you supply will automatically be converted to a DbParameter.
		/// context.Database.SqlQuery(typeof(Post), "SELECT * FROM dbo.Posts WHERE Author = @p0", userSuppliedAuthor);
		/// Alternatively, you can also construct a DbParameter and supply it to SqlQuery. This allows you to use named parameters in the SQL query string.
		/// context.Database.SqlQuery(typeof(Post), "SELECT * FROM dbo.Posts WHERE Author = @author", new SqlParameter("@author", userSuppliedAuthor));
		/// </summary>
		/// <param name="elementType"> The type of object returned by the query. </param>
		/// <param name="sql"> The SQL query string. </param>
		/// <param name="parameters"> 
		/// The parameters to apply to the SQL query string. If output parameters are used, their values 
		/// will not be available until the results have been read completely. This is due to the underlying 
		/// behavior of DbDataReader, see http://go.microsoft.com/fwlink/?LinkID=398589 for more details.
		/// </param>
		/// <returns>
		/// A <see cref="T:System.Data.Entity.Infrastructure.DbRawSqlQuery" /> object that will execute the query when it is enumerated.
		/// </returns>
		// Token: 0x0600535E RID: 21342 RVA: 0x0016F62C File Offset: 0x0016D82C
		public DbRawSqlQuery SqlQuery(Type elementType, string sql, params object[] parameters)
		{
			Check.NotNull<Type>(elementType, "elementType");
			Check.NotEmpty(sql, "sql");
			Check.NotNull<object[]>(parameters, "parameters");
			return new DbRawSqlQuery(new InternalSqlNonSetQuery(this._internalContext, elementType, sql, parameters));
		}

		/// <summary>
		/// Executes the given DDL/DML command against the database.
		///
		/// As with any API that accepts SQL it is important to parameterize any user input to protect against a SQL injection attack. You can include parameter place holders in the SQL query string and then supply parameter values as additional arguments. Any parameter values you supply will automatically be converted to a DbParameter.
		/// context.Database.ExecuteSqlCommand("UPDATE dbo.Posts SET Rating = 5 WHERE Author = @p0", userSuppliedAuthor);
		/// Alternatively, you can also construct a DbParameter and supply it to SqlQuery. This allows you to use named parameters in the SQL query string.
		/// context.Database.ExecuteSqlCommand("UPDATE dbo.Posts SET Rating = 5 WHERE Author = @author", new SqlParameter("@author", userSuppliedAuthor));
		/// </summary>
		/// <remarks>
		/// If there isn't an existing local or ambient transaction a new transaction will be used
		/// to execute the command.
		/// </remarks>
		/// <param name="sql"> The command string. </param>
		/// <param name="parameters"> The parameters to apply to the command string. </param>
		/// <returns> The result returned by the database after executing the command. </returns>
		// Token: 0x0600535F RID: 21343 RVA: 0x0016F665 File Offset: 0x0016D865
		public int ExecuteSqlCommand(string sql, params object[] parameters)
		{
			return this.ExecuteSqlCommand(this._internalContext.EnsureTransactionsForFunctionsAndCommands ? TransactionalBehavior.EnsureTransaction : TransactionalBehavior.DoNotEnsureTransaction, sql, parameters);
		}

		/// <summary>
		/// Executes the given DDL/DML command against the database.
		///
		/// As with any API that accepts SQL it is important to parameterize any user input to protect against a SQL injection attack. You can include parameter place holders in the SQL query string and then supply parameter values as additional arguments. Any parameter values you supply will automatically be converted to a DbParameter.
		/// context.Database.ExecuteSqlCommand("UPDATE dbo.Posts SET Rating = 5 WHERE Author = @p0", userSuppliedAuthor);
		/// Alternatively, you can also construct a DbParameter and supply it to SqlQuery. This allows you to use named parameters in the SQL query string.
		/// context.Database.ExecuteSqlCommand("UPDATE dbo.Posts SET Rating = 5 WHERE Author = @author", new SqlParameter("@author", userSuppliedAuthor));
		/// </summary>
		/// <param name="transactionalBehavior"> Controls the creation of a transaction for this command. </param>
		/// <param name="sql"> The command string. </param>
		/// <param name="parameters"> The parameters to apply to the command string. </param>
		/// <returns> The result returned by the database after executing the command. </returns>
		// Token: 0x06005360 RID: 21344 RVA: 0x0016F680 File Offset: 0x0016D880
		public int ExecuteSqlCommand(TransactionalBehavior transactionalBehavior, string sql, params object[] parameters)
		{
			Check.NotEmpty(sql, "sql");
			Check.NotNull<object[]>(parameters, "parameters");
			return this._internalContext.ExecuteSqlCommand(transactionalBehavior, sql, parameters);
		}

		/// <summary>
		/// Asynchronously executes the given DDL/DML command against the database.
		///
		/// As with any API that accepts SQL it is important to parameterize any user input to protect against a SQL injection attack. You can include parameter place holders in the SQL query string and then supply parameter values as additional arguments. Any parameter values you supply will automatically be converted to a DbParameter.
		/// context.Database.ExecuteSqlCommandAsync("UPDATE dbo.Posts SET Rating = 5 WHERE Author = @p0", userSuppliedAuthor);
		/// Alternatively, you can also construct a DbParameter and supply it to SqlQuery. This allows you to use named parameters in the SQL query string.
		/// context.Database.ExecuteSqlCommandAsync("UPDATE dbo.Posts SET Rating = 5 WHERE Author = @author", new SqlParameter("@author", userSuppliedAuthor));
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		///
		/// If there isn't an existing local transaction a new transaction will be used
		/// to execute the command.
		/// </remarks>
		/// <param name="sql"> The command string. </param>
		/// <param name="parameters"> The parameters to apply to the command string. </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the result returned by the database after executing the command.
		/// </returns>
		// Token: 0x06005361 RID: 21345 RVA: 0x0016F6A8 File Offset: 0x0016D8A8
		public Task<int> ExecuteSqlCommandAsync(string sql, params object[] parameters)
		{
			return this.ExecuteSqlCommandAsync(sql, CancellationToken.None, parameters);
		}

		/// <summary>
		/// Asynchronously executes the given DDL/DML command against the database.
		///
		/// As with any API that accepts SQL it is important to parameterize any user input to protect against a SQL injection attack. You can include parameter place holders in the SQL query string and then supply parameter values as additional arguments. Any parameter values you supply will automatically be converted to a DbParameter.
		/// context.Database.ExecuteSqlCommandAsync("UPDATE dbo.Posts SET Rating = 5 WHERE Author = @p0", userSuppliedAuthor);
		/// Alternatively, you can also construct a DbParameter and supply it to SqlQuery. This allows you to use named parameters in the SQL query string.
		/// context.Database.ExecuteSqlCommandAsync("UPDATE dbo.Posts SET Rating = 5 WHERE Author = @author", new SqlParameter("@author", userSuppliedAuthor));
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="transactionalBehavior"> Controls the creation of a transaction for this command. </param>
		/// <param name="sql"> The command string. </param>
		/// <param name="parameters"> The parameters to apply to the command string. </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the result returned by the database after executing the command.
		/// </returns>
		// Token: 0x06005362 RID: 21346 RVA: 0x0016F6B7 File Offset: 0x0016D8B7
		public Task<int> ExecuteSqlCommandAsync(TransactionalBehavior transactionalBehavior, string sql, params object[] parameters)
		{
			return this.ExecuteSqlCommandAsync(transactionalBehavior, sql, CancellationToken.None, parameters);
		}

		/// <summary>
		/// Asynchronously executes the given DDL/DML command against the database.
		///
		/// As with any API that accepts SQL it is important to parameterize any user input to protect against a SQL injection attack. You can include parameter place holders in the SQL query string and then supply parameter values as additional arguments. Any parameter values you supply will automatically be converted to a DbParameter.
		/// context.Database.ExecuteSqlCommandAsync("UPDATE dbo.Posts SET Rating = 5 WHERE Author = @p0", userSuppliedAuthor);
		/// Alternatively, you can also construct a DbParameter and supply it to SqlQuery. This allows you to use named parameters in the SQL query string.
		/// context.Database.ExecuteSqlCommandAsync("UPDATE dbo.Posts SET Rating = 5 WHERE Author = @author", new SqlParameter("@author", userSuppliedAuthor));
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		///
		/// If there isn't an existing local transaction a new transaction will be used
		/// to execute the command.
		/// </remarks>
		/// <param name="sql"> The command string. </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <param name="parameters"> The parameters to apply to the command string. </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the result returned by the database after executing the command.
		/// </returns>
		// Token: 0x06005363 RID: 21347 RVA: 0x0016F6C7 File Offset: 0x0016D8C7
		public Task<int> ExecuteSqlCommandAsync(string sql, CancellationToken cancellationToken, params object[] parameters)
		{
			return this.ExecuteSqlCommandAsync(this._internalContext.EnsureTransactionsForFunctionsAndCommands ? TransactionalBehavior.EnsureTransaction : TransactionalBehavior.DoNotEnsureTransaction, sql, cancellationToken, parameters);
		}

		/// <summary>
		/// Asynchronously executes the given DDL/DML command against the database.
		///
		/// As with any API that accepts SQL it is important to parameterize any user input to protect against a SQL injection attack. You can include parameter place holders in the SQL query string and then supply parameter values as additional arguments. Any parameter values you supply will automatically be converted to a DbParameter.
		/// context.Database.ExecuteSqlCommandAsync("UPDATE dbo.Posts SET Rating = 5 WHERE Author = @p0", userSuppliedAuthor);
		/// Alternatively, you can also construct a DbParameter and supply it to SqlQuery. This allows you to use named parameters in the SQL query string.
		/// context.Database.ExecuteSqlCommandAsync("UPDATE dbo.Posts SET Rating = 5 WHERE Author = @author", new SqlParameter("@author", userSuppliedAuthor));
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="transactionalBehavior"> Controls the creation of a transaction for this command. </param>
		/// <param name="sql"> The command string. </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <param name="parameters"> The parameters to apply to the command string. </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the result returned by the database after executing the command.
		/// </returns>
		// Token: 0x06005364 RID: 21348 RVA: 0x0016F6E3 File Offset: 0x0016D8E3
		public Task<int> ExecuteSqlCommandAsync(TransactionalBehavior transactionalBehavior, string sql, CancellationToken cancellationToken, params object[] parameters)
		{
			Check.NotEmpty(sql, "sql");
			Check.NotNull<object[]>(parameters, "parameters");
			cancellationToken.ThrowIfCancellationRequested();
			return this._internalContext.ExecuteSqlCommandAsync(transactionalBehavior, sql, cancellationToken, parameters);
		}

		/// <inheritdoc />
		// Token: 0x06005365 RID: 21349 RVA: 0x0016F715 File Offset: 0x0016D915
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06005366 RID: 21350 RVA: 0x0016F71D File Offset: 0x0016D91D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06005367 RID: 21351 RVA: 0x0016F726 File Offset: 0x0016D926
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>
		/// Gets the <see cref="T:System.Type" /> of the current instance.
		/// </summary>
		/// <returns>The exact runtime type of the current instance.</returns>
		// Token: 0x06005368 RID: 21352 RVA: 0x0016F72E File Offset: 0x0016D92E
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x06005369 RID: 21353 RVA: 0x0016F738 File Offset: 0x0016D938
		private StoreItemCollection CreateStoreItemCollection()
		{
			StoreItemCollection storeItemCollection;
			using (ClonedObjectContext clonedObjectContext = this._internalContext.CreateObjectContextForDdlOps())
			{
				EntityConnection entityConnection = clonedObjectContext.ObjectContext.Connection;
				storeItemCollection = (StoreItemCollection)entityConnection.GetMetadataWorkspace().GetItemCollection(DataSpace.SSpace);
			}
			return storeItemCollection;
		}

		/// <summary>
		/// Gets or sets the timeout value, in seconds, for all context operations.
		/// The default value is null, where null indicates that the default value of the underlying
		/// provider will be used.
		/// </summary>
		/// <value>
		/// The timeout, in seconds, or null to use the provider default.
		/// </value>
		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x0600536A RID: 21354 RVA: 0x0016F794 File Offset: 0x0016D994
		// (set) Token: 0x0600536B RID: 21355 RVA: 0x0016F7A4 File Offset: 0x0016D9A4
		public int? CommandTimeout
		{
			get
			{
				return this._internalContext.CommandTimeout;
			}
			set
			{
				if (value != null && value < 0)
				{
					throw new ArgumentException(Strings.ObjectContext_InvalidCommandTimeout);
				}
				this._internalContext.CommandTimeout = value;
			}
		}

		/// <summary>
		/// Set this property to log the SQL generated by the <see cref="T:System.Data.Entity.DbContext" /> to the given
		/// delegate. For example, to log to the console, set this property to <see cref="M:System.Console.Write(System.String)" />.
		/// </summary>
		/// <remarks>
		/// The format of the log text can be changed by creating a new formatter that derives from
		/// <see cref="T:System.Data.Entity.Infrastructure.Interception.DatabaseLogFormatter" /> and setting it with <see cref="M:System.Data.Entity.DbConfiguration.SetDatabaseLogFormatter(System.Func{System.Data.Entity.DbContext,System.Action{System.String},System.Data.Entity.Infrastructure.Interception.DatabaseLogFormatter})" />.
		/// For more low-level control over logging/interception see <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor" /> and
		/// <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" />.
		/// </remarks>
		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x0600536C RID: 21356 RVA: 0x0016F7E9 File Offset: 0x0016D9E9
		// (set) Token: 0x0600536D RID: 21357 RVA: 0x0016F7F6 File Offset: 0x0016D9F6
		public Action<string> Log
		{
			get
			{
				return this._internalContext.Log;
			}
			set
			{
				this._internalContext.Log = value;
			}
		}

		// Token: 0x0400225A RID: 8794
		private static readonly Lazy<IDbConnectionFactory> _defaultDefaultConnectionFactory = new Lazy<IDbConnectionFactory>(() => AppConfig.DefaultInstance.TryGetDefaultConnectionFactory() ?? new SqlConnectionFactory(), true);

		// Token: 0x0400225B RID: 8795
		private static volatile Lazy<IDbConnectionFactory> _defaultConnectionFactory = Database._defaultDefaultConnectionFactory;

		// Token: 0x0400225C RID: 8796
		private readonly InternalContext _internalContext;

		// Token: 0x0400225D RID: 8797
		private EntityTransaction _entityTransaction;

		// Token: 0x0400225E RID: 8798
		private DbContextTransaction _dbContextTransaction;
	}
}
