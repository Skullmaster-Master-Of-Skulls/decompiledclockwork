using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Data.Entity.Core.Common;
using System.Data.Entity.Core.Mapping;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Infrastructure.DependencyResolution;
using System.Data.Entity.ModelConfiguration;
using System.Data.Entity.ModelConfiguration.Configuration;
using System.Data.Entity.ModelConfiguration.Configuration.Types;
using System.Data.Entity.ModelConfiguration.Conventions.Sets;
using System.Data.Entity.ModelConfiguration.Edm;
using System.Data.Entity.ModelConfiguration.Mappers;
using System.Data.Entity.ModelConfiguration.Utilities;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;

namespace System.Data.Entity
{
	/// <summary>
	/// DbModelBuilder is used to map CLR classes to a database schema.
	/// This code centric approach to building an Entity Data Model (EDM) model is known as 'Code First'.
	/// </summary>
	/// <remarks>
	/// DbModelBuilder is typically used to configure a model by overriding
	/// DbContext.OnModelCreating(DbModelBuilder)
	/// .
	/// You can also use DbModelBuilder independently of DbContext to build a model and then construct a
	/// <see cref="T:System.Data.Entity.DbContext" /> or <see cref="T:System.Data.Objects.ObjectContext" />.
	/// The recommended approach, however, is to use OnModelCreating in <see cref="T:System.Data.Entity.DbContext" /> as
	/// the workflow is more intuitive and takes care of common tasks, such as caching the created model.
	/// Types that form your model are registered with DbModelBuilder and optional configuration can be
	/// performed by applying data annotations to your classes and/or using the fluent style DbModelBuilder
	/// API.
	/// When the Build method is called a set of conventions are run to discover the initial model.
	/// These conventions will automatically discover aspects of the model, such as primary keys, and
	/// will also process any data annotations that were specified on your classes. Finally
	/// any configuration that was performed using the DbModelBuilder API is applied.
	/// Configuration done via the DbModelBuilder API takes precedence over data annotations which
	/// in turn take precedence over the default conventions.
	/// </remarks>
	// Token: 0x02000734 RID: 1844
	public class DbModelBuilder
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.DbModelBuilder" /> class.
		/// The process of discovering the initial model will use the set of conventions included
		/// in the most recent version of the Entity Framework installed on your machine.
		/// </summary>
		/// <remarks>
		/// Upgrading to newer versions of the Entity Framework may cause breaking changes
		/// in your application because new conventions may cause the initial model to be
		/// configured differently. There is an alternate constructor that allows a specific
		/// version of conventions to be specified.
		/// </remarks>
		// Token: 0x06005372 RID: 21362 RVA: 0x0016F84F File Offset: 0x0016DA4F
		public DbModelBuilder()
			: this(new ModelConfiguration(), DbModelBuilderVersion.Latest)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.DbModelBuilder" /> class that will use
		/// a specific set of conventions to discover the initial model.
		/// </summary>
		/// <param name="modelBuilderVersion"> The version of conventions to be used. </param>
		// Token: 0x06005373 RID: 21363 RVA: 0x0016F85D File Offset: 0x0016DA5D
		public DbModelBuilder(DbModelBuilderVersion modelBuilderVersion)
			: this(new ModelConfiguration(), modelBuilderVersion)
		{
			if (!Enum.IsDefined(typeof(DbModelBuilderVersion), modelBuilderVersion))
			{
				throw new ArgumentOutOfRangeException("modelBuilderVersion");
			}
		}

		// Token: 0x06005374 RID: 21364 RVA: 0x0016F88D File Offset: 0x0016DA8D
		internal DbModelBuilder(ModelConfiguration modelConfiguration, DbModelBuilderVersion modelBuilderVersion = DbModelBuilderVersion.Latest)
			: this(modelConfiguration, new ConventionsConfiguration(DbModelBuilder.SelectConventionSet(modelBuilderVersion)), modelBuilderVersion)
		{
		}

		// Token: 0x06005375 RID: 21365 RVA: 0x0016F8A4 File Offset: 0x0016DAA4
		private static ConventionSet SelectConventionSet(DbModelBuilderVersion modelBuilderVersion)
		{
			switch (modelBuilderVersion)
			{
			case DbModelBuilderVersion.Latest:
			case DbModelBuilderVersion.V5_0_Net4:
			case DbModelBuilderVersion.V5_0:
			case DbModelBuilderVersion.V6_0:
				return V2ConventionSet.Conventions;
			case DbModelBuilderVersion.V4_1:
				return V1ConventionSet.Conventions;
			default:
				throw new ArgumentOutOfRangeException("modelBuilderVersion");
			}
		}

		// Token: 0x06005376 RID: 21366 RVA: 0x0016F8E8 File Offset: 0x0016DAE8
		private DbModelBuilder(ModelConfiguration modelConfiguration, ConventionsConfiguration conventionsConfiguration, DbModelBuilderVersion modelBuilderVersion = DbModelBuilderVersion.Latest)
		{
			this._lock = new object();
			base..ctor();
			if (!Enum.IsDefined(typeof(DbModelBuilderVersion), modelBuilderVersion))
			{
				throw new ArgumentOutOfRangeException("modelBuilderVersion");
			}
			this._modelConfiguration = modelConfiguration;
			this._conventionsConfiguration = conventionsConfiguration;
			this._modelBuilderVersion = modelBuilderVersion;
		}

		// Token: 0x06005377 RID: 21367 RVA: 0x0016F940 File Offset: 0x0016DB40
		private DbModelBuilder(DbModelBuilder source)
		{
			this._lock = new object();
			base..ctor();
			this._modelConfiguration = source._modelConfiguration.Clone();
			this._conventionsConfiguration = source._conventionsConfiguration.Clone();
			this._modelBuilderVersion = source._modelBuilderVersion;
		}

		// Token: 0x06005378 RID: 21368 RVA: 0x0016F98C File Offset: 0x0016DB8C
		internal virtual DbModelBuilder Clone()
		{
			DbModelBuilder dbModelBuilder;
			lock (this._lock)
			{
				dbModelBuilder = new DbModelBuilder(this);
			}
			return dbModelBuilder;
		}

		// Token: 0x06005379 RID: 21369 RVA: 0x0016F9F0 File Offset: 0x0016DBF0
		internal DbModel BuildDynamicUpdateModel(DbProviderInfo providerInfo)
		{
			DbModel dbModel = this.Build(providerInfo);
			EntityContainerMapping entityContainerMapping = dbModel.DatabaseMapping.EntityContainerMappings.Single<EntityContainerMapping>();
			entityContainerMapping.EntitySetMappings.Each<EntitySetMapping>(delegate(EntitySetMapping esm)
			{
				esm.ClearModificationFunctionMappings();
			});
			entityContainerMapping.AssociationSetMappings.Each<AssociationSetMapping, AssociationSetModificationFunctionMapping>((AssociationSetMapping asm) => asm.ModificationFunctionMapping = null);
			return dbModel;
		}

		/// <summary>
		/// Excludes a type from the model. This is used to remove types from the model that were added
		/// by convention during initial model discovery.
		/// </summary>
		/// <typeparam name="T"> The type to be excluded. </typeparam>
		/// <returns> The same DbModelBuilder instance so that multiple calls can be chained. </returns>
		// Token: 0x0600537A RID: 21370 RVA: 0x0016FA67 File Offset: 0x0016DC67
		[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter")]
		public virtual DbModelBuilder Ignore<T>() where T : class
		{
			this._modelConfiguration.Ignore(typeof(T));
			return this;
		}

		/// <summary>
		/// Configures the default database schema name. This default database schema name is used
		/// for database objects that do not have an explicitly configured schema name.
		/// </summary>
		/// <param name="schema"> The name of the default database schema. </param>
		/// <returns> The same DbModelBuilder instance so that multiple calls can be chained. </returns>
		// Token: 0x0600537B RID: 21371 RVA: 0x0016FA7F File Offset: 0x0016DC7F
		public virtual DbModelBuilder HasDefaultSchema(string schema)
		{
			this._modelConfiguration.DefaultSchema = schema;
			return this;
		}

		/// <summary>
		/// Excludes the specified type(s) from the model. This is used to remove types from the model that were added
		/// by convention during initial model discovery.
		/// </summary>
		/// <param name="types"> The types to be excluded from the model. </param>
		/// <returns> The same DbModelBuilder instance so that multiple calls can be chained. </returns>
		// Token: 0x0600537C RID: 21372 RVA: 0x0016FA90 File Offset: 0x0016DC90
		public virtual DbModelBuilder Ignore(IEnumerable<Type> types)
		{
			Check.NotNull<IEnumerable<Type>>(types, "types");
			foreach (Type type in types)
			{
				this._modelConfiguration.Ignore(type);
			}
			return this;
		}

		/// <summary>
		/// Registers an entity type as part of the model and returns an object that can be used to
		/// configure the entity. This method can be called multiple times for the same entity to
		/// perform multiple lines of configuration.
		/// </summary>
		/// <typeparam name="TEntityType"> The type to be registered or configured. </typeparam>
		/// <returns> The configuration object for the specified entity type. </returns>
		// Token: 0x0600537D RID: 21373 RVA: 0x0016FAEC File Offset: 0x0016DCEC
		public virtual EntityTypeConfiguration<TEntityType> Entity<TEntityType>() where TEntityType : class
		{
			return new EntityTypeConfiguration<TEntityType>(this._modelConfiguration.Entity(typeof(TEntityType), true));
		}

		/// <summary>
		/// Registers an entity type as part of the model.
		/// </summary>
		/// <param name="entityType"> The type to be registered. </param>
		/// <remarks>
		/// This method is provided as a convenience to allow entity types to be registered dynamically
		/// without the need to use MakeGenericMethod in order to call the normal generic Entity method.
		/// This method does not allow further configuration of the entity type using the fluent APIs since
		/// these APIs make extensive use of generic type parameters.
		/// </remarks>
		// Token: 0x0600537E RID: 21374 RVA: 0x0016FB09 File Offset: 0x0016DD09
		public virtual void RegisterEntityType(Type entityType)
		{
			Check.NotNull<Type>(entityType, "entityType");
			this.Entity(entityType);
		}

		// Token: 0x0600537F RID: 21375 RVA: 0x0016FB20 File Offset: 0x0016DD20
		internal virtual EntityTypeConfiguration Entity(Type entityType)
		{
			EntityTypeConfiguration entityTypeConfiguration = this._modelConfiguration.Entity(entityType);
			entityTypeConfiguration.IsReplaceable = true;
			return entityTypeConfiguration;
		}

		/// <summary>
		/// Registers a type as a complex type in the model and returns an object that can be used to
		/// configure the complex type. This method can be called multiple times for the same type to
		/// perform multiple lines of configuration.
		/// </summary>
		/// <typeparam name="TComplexType"> The type to be registered or configured. </typeparam>
		/// <returns> The configuration object for the specified complex type. </returns>
		// Token: 0x06005380 RID: 21376 RVA: 0x0016FB42 File Offset: 0x0016DD42
		public virtual ComplexTypeConfiguration<TComplexType> ComplexType<TComplexType>() where TComplexType : class
		{
			return new ComplexTypeConfiguration<TComplexType>(this._modelConfiguration.ComplexType(typeof(TComplexType)));
		}

		/// <summary>
		/// Begins configuration of a lightweight convention that applies to all entities and complex types in
		/// the model.
		/// </summary>
		/// <returns> A configuration object for the convention. </returns>
		// Token: 0x06005381 RID: 21377 RVA: 0x0016FB5E File Offset: 0x0016DD5E
		public TypeConventionConfiguration Types()
		{
			return new TypeConventionConfiguration(this._conventionsConfiguration);
		}

		/// <summary>
		/// Begins configuration of a lightweight convention that applies to all entities and complex types
		/// in the model that inherit from or implement the type specified by the generic argument.
		/// This method does not register types as part of the model.
		/// </summary>
		/// <typeparam name="T"> The type of the entities or complex types that this convention will apply to. </typeparam>
		/// <returns> A configuration object for the convention. </returns>
		// Token: 0x06005382 RID: 21378 RVA: 0x0016FB6B File Offset: 0x0016DD6B
		public TypeConventionConfiguration<T> Types<T>() where T : class
		{
			return new TypeConventionConfiguration<T>(this._conventionsConfiguration);
		}

		/// <summary>
		/// Begins configuration of a lightweight convention that applies to all properties
		/// in the model.
		/// </summary>
		/// <returns> A configuration object for the convention. </returns>
		// Token: 0x06005383 RID: 21379 RVA: 0x0016FB78 File Offset: 0x0016DD78
		public PropertyConventionConfiguration Properties()
		{
			return new PropertyConventionConfiguration(this._conventionsConfiguration);
		}

		/// <summary>
		/// Begins configuration of a lightweight convention that applies to all primitive
		/// properties of the specified type in the model.
		/// </summary>
		/// <typeparam name="T"> The type of the properties that the convention will apply to. </typeparam>
		/// <returns> A configuration object for the convention. </returns>
		/// <remarks>
		/// The convention will apply to both nullable and non-nullable properties of the
		/// specified type.
		/// </remarks>
		// Token: 0x06005384 RID: 21380 RVA: 0x0016FBB4 File Offset: 0x0016DDB4
		[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter")]
		public PropertyConventionConfiguration Properties<T>()
		{
			if (!typeof(T).IsValidEdmScalarType())
			{
				throw Error.ModelBuilder_PropertyFilterTypeMustBePrimitive(typeof(T));
			}
			PropertyConventionConfiguration propertyConventionConfiguration = new PropertyConventionConfiguration(this._conventionsConfiguration);
			return propertyConventionConfiguration.Where(delegate(PropertyInfo p)
			{
				Type type;
				p.PropertyType.TryUnwrapNullableType(out type);
				return type == typeof(T);
			});
		}

		/// <summary>
		/// Provides access to the settings of this DbModelBuilder that deal with conventions.
		/// </summary>
		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x06005385 RID: 21381 RVA: 0x0016FC00 File Offset: 0x0016DE00
		public virtual ConventionsConfiguration Conventions
		{
			get
			{
				return this._conventionsConfiguration;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.ModelConfiguration.Configuration.ConfigurationRegistrar" /> for this DbModelBuilder.
		/// The registrar allows derived entity and complex type configurations to be registered with this builder.
		/// </summary>
		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x06005386 RID: 21382 RVA: 0x0016FC08 File Offset: 0x0016DE08
		public virtual ConfigurationRegistrar Configurations
		{
			get
			{
				return new ConfigurationRegistrar(this._modelConfiguration);
			}
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Infrastructure.DbModel" /> based on the configuration performed using this builder.
		/// The connection is used to determine the database provider being used as this
		/// affects the database layer of the generated model.
		/// </summary>
		/// <param name="providerConnection"> Connection to use to determine provider information. </param>
		/// <returns> The model that was built. </returns>
		// Token: 0x06005387 RID: 21383 RVA: 0x0016FC18 File Offset: 0x0016DE18
		public virtual DbModel Build(DbConnection providerConnection)
		{
			Check.NotNull<DbConnection>(providerConnection, "providerConnection");
			DbProviderManifest dbProviderManifest;
			DbProviderInfo providerInfo = providerConnection.GetProviderInfo(out dbProviderManifest);
			return this.Build(dbProviderManifest, providerInfo);
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Infrastructure.DbModel" /> based on the configuration performed using this builder.
		/// Provider information must be specified because this affects the database layer of the generated model.
		/// For SqlClient the invariant name is 'System.Data.SqlClient' and the manifest token is the version year (i.e. '2005', '2008' etc.)
		/// </summary>
		/// <param name="providerInfo"> The database provider that the model will be used with. </param>
		/// <returns> The model that was built. </returns>
		// Token: 0x06005388 RID: 21384 RVA: 0x0016FC44 File Offset: 0x0016DE44
		public virtual DbModel Build(DbProviderInfo providerInfo)
		{
			Check.NotNull<DbProviderInfo>(providerInfo, "providerInfo");
			DbProviderManifest providerManifest = DbModelBuilder.GetProviderManifest(providerInfo);
			return this.Build(providerManifest, providerInfo);
		}

		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x06005389 RID: 21385 RVA: 0x0016FC6C File Offset: 0x0016DE6C
		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Used by test code.")]
		internal DbModelBuilderVersion Version
		{
			get
			{
				return this._modelBuilderVersion;
			}
		}

		// Token: 0x0600538A RID: 21386 RVA: 0x0016FC74 File Offset: 0x0016DE74
		private DbModel Build(DbProviderManifest providerManifest, DbProviderInfo providerInfo)
		{
			double edmVersion = this._modelBuilderVersion.GetEdmVersion();
			DbModelBuilder dbModelBuilder = this.Clone();
			DbModel dbModel = new DbModel(new DbDatabaseMapping
			{
				Model = EdmModel.CreateConceptualModel(edmVersion),
				Database = EdmModel.CreateStoreModel(providerInfo, providerManifest, edmVersion)
			}, dbModelBuilder);
			dbModel.ConceptualModel.Container.AddAnnotation("http://schemas.microsoft.com/ado/2013/11/edm/customannotation:UseClrTypes", "true");
			this._conventionsConfiguration.ApplyModelConfiguration(this._modelConfiguration);
			this._modelConfiguration.NormalizeConfigurations();
			this.MapTypes(dbModel.ConceptualModel);
			this._modelConfiguration.Configure(dbModel.ConceptualModel);
			this._conventionsConfiguration.ApplyConceptualModel(dbModel);
			dbModel.ConceptualModel.Validate();
			dbModel = new DbModel(dbModel.ConceptualModel.GenerateDatabaseMapping(providerInfo, providerManifest), dbModelBuilder);
			this._conventionsConfiguration.ApplyPluralizingTableNameConvention(dbModel);
			this._modelConfiguration.Configure(dbModel.DatabaseMapping, providerManifest);
			this._conventionsConfiguration.ApplyStoreModel(dbModel);
			this._conventionsConfiguration.ApplyMapping(dbModel.DatabaseMapping);
			dbModel.StoreModel.Validate();
			return dbModel;
		}

		// Token: 0x0600538B RID: 21387 RVA: 0x0016FD84 File Offset: 0x0016DF84
		private static DbProviderManifest GetProviderManifest(DbProviderInfo providerInfo)
		{
			DbProviderFactory service = DbConfiguration.DependencyResolver.GetService<DbProviderFactory>(providerInfo.ProviderInvariantName);
			DbProviderServices providerServices = service.GetProviderServices();
			return providerServices.GetProviderManifest(providerInfo.ProviderManifestToken);
		}

		// Token: 0x0600538C RID: 21388 RVA: 0x0016FDB8 File Offset: 0x0016DFB8
		private void MapTypes(EdmModel model)
		{
			TypeMapper typeMapper = new TypeMapper(new MappingContext(this._modelConfiguration, this._conventionsConfiguration, model, this._modelBuilderVersion, DbConfiguration.DependencyResolver.GetService<AttributeProvider>()));
			IList<Type> list = (this._modelConfiguration.Entities as IList<Type>) ?? this._modelConfiguration.Entities.ToList<Type>();
			for (int i = 0; i < list.Count; i++)
			{
				Type type = list[i];
				if (typeMapper.MapEntityType(type) == null)
				{
					throw Error.InvalidEntityType(type);
				}
			}
			IList<Type> list2 = (this._modelConfiguration.ComplexTypes as IList<Type>) ?? this._modelConfiguration.ComplexTypes.ToList<Type>();
			for (int j = 0; j < list2.Count; j++)
			{
				Type type2 = list2[j];
				if (typeMapper.MapComplexType(type2, false) == null)
				{
					throw Error.CodeFirstInvalidComplexType(type2);
				}
			}
		}

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x0600538D RID: 21389 RVA: 0x0016FE95 File Offset: 0x0016E095
		internal ModelConfiguration ModelConfiguration
		{
			get
			{
				return this._modelConfiguration;
			}
		}

		/// <inheritdoc />
		// Token: 0x0600538E RID: 21390 RVA: 0x0016FE9D File Offset: 0x0016E09D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x0600538F RID: 21391 RVA: 0x0016FEA5 File Offset: 0x0016E0A5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06005390 RID: 21392 RVA: 0x0016FEAE File Offset: 0x0016E0AE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>
		/// Gets the <see cref="T:System.Type" /> of the current instance.
		/// </summary>
		/// <returns>The exact runtime type of the current instance.</returns>
		// Token: 0x06005391 RID: 21393 RVA: 0x0016FEB6 File Offset: 0x0016E0B6
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x04002262 RID: 8802
		private readonly ModelConfiguration _modelConfiguration;

		// Token: 0x04002263 RID: 8803
		private readonly ConventionsConfiguration _conventionsConfiguration;

		// Token: 0x04002264 RID: 8804
		private readonly DbModelBuilderVersion _modelBuilderVersion;

		// Token: 0x04002265 RID: 8805
		private readonly object _lock;
	}
}
