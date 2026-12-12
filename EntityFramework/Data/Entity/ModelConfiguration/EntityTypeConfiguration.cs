using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity.ModelConfiguration.Configuration;
using System.Data.Entity.ModelConfiguration.Configuration.Properties.Primitive;
using System.Data.Entity.ModelConfiguration.Configuration.Types;
using System.Data.Entity.ModelConfiguration.Utilities;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace System.Data.Entity.ModelConfiguration
{
	/// <summary>
	/// Allows configuration to be performed for an entity type in a model.
	/// An EntityTypeConfiguration can be obtained via the Entity method on
	/// <see cref="T:System.Data.Entity.DbModelBuilder" /> or a custom type derived from EntityTypeConfiguration
	/// can be registered via the Configurations property on <see cref="T:System.Data.Entity.DbModelBuilder" />.
	/// </summary>
	/// <typeparam name="TEntityType">The entity type being configured.</typeparam>
	// Token: 0x02000821 RID: 2081
	public class EntityTypeConfiguration<TEntityType> : StructuralTypeConfiguration<TEntityType> where TEntityType : class
	{
		/// <summary>
		/// Initializes a new instance of EntityTypeConfiguration
		/// </summary>
		// Token: 0x06005D75 RID: 23925 RVA: 0x00193E88 File Offset: 0x00192088
		public EntityTypeConfiguration()
			: this(new EntityTypeConfiguration(typeof(TEntityType)))
		{
		}

		// Token: 0x06005D76 RID: 23926 RVA: 0x00193E9F File Offset: 0x0019209F
		internal EntityTypeConfiguration(EntityTypeConfiguration entityTypeConfiguration)
		{
			this._entityTypeConfiguration = entityTypeConfiguration;
		}

		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x06005D77 RID: 23927 RVA: 0x00193EAE File Offset: 0x001920AE
		internal override StructuralTypeConfiguration Configuration
		{
			get
			{
				return this._entityTypeConfiguration;
			}
		}

		// Token: 0x06005D78 RID: 23928 RVA: 0x00193EDA File Offset: 0x001920DA
		internal override TPrimitivePropertyConfiguration Property<TPrimitivePropertyConfiguration>(LambdaExpression lambdaExpression)
		{
			return this.Configuration.Property<TPrimitivePropertyConfiguration>(lambdaExpression.GetComplexPropertyAccess(), delegate
			{
				TPrimitivePropertyConfiguration tprimitivePropertyConfiguration = new TPrimitivePropertyConfiguration();
				tprimitivePropertyConfiguration.OverridableConfigurationParts = OverridableConfigurationParts.None;
				return tprimitivePropertyConfiguration;
			});
		}

		/// <summary>
		/// Configures the primary key property(s) for this entity type.
		/// </summary>
		/// <typeparam name="TKey"> The type of the key. </typeparam>
		/// <param name="keyExpression"> A lambda expression representing the property to be used as the primary key. C#: t =&gt; t.Id VB.Net: Function(t) t.Id If the primary key is made up of multiple properties then specify an anonymous type including the properties. C#: t =&gt; new { t.Id1, t.Id2 } VB.Net: Function(t) New With { t.Id1, t.Id2 } </param>
		/// <returns> The same EntityTypeConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005D79 RID: 23929 RVA: 0x00193F01 File Offset: 0x00192101
		[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters")]
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public EntityTypeConfiguration<TEntityType> HasKey<TKey>(Expression<Func<TEntityType, TKey>> keyExpression)
		{
			Check.NotNull<Expression<Func<TEntityType, TKey>>>(keyExpression, "keyExpression");
			this._entityTypeConfiguration.Key(from p in keyExpression.GetSimplePropertyAccessList()
				select p.Single<PropertyInfo>());
			return this;
		}

		/// <summary>
		/// Configures the entity set name to be used for this entity type.
		/// The entity set name can only be configured for the base type in each set.
		/// </summary>
		/// <param name="entitySetName"> The name of the entity set. </param>
		/// <returns> The same EntityTypeConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005D7A RID: 23930 RVA: 0x00193F32 File Offset: 0x00192132
		public EntityTypeConfiguration<TEntityType> HasEntitySetName(string entitySetName)
		{
			Check.NotEmpty(entitySetName, "entitySetName");
			this._entityTypeConfiguration.EntitySetName = entitySetName;
			return this;
		}

		/// <summary>
		/// Excludes a property from the model so that it will not be mapped to the database.
		/// </summary>
		/// <typeparam name="TProperty"> The type of the property to be ignored. </typeparam>
		/// <param name="propertyExpression"> A lambda expression representing the property to be configured. C#: t =&gt; t.MyProperty VB.Net: Function(t) t.MyProperty </param>
		/// <returns> The same EntityTypeConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005D7B RID: 23931 RVA: 0x00193F4D File Offset: 0x0019214D
		[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters")]
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public EntityTypeConfiguration<TEntityType> Ignore<TProperty>(Expression<Func<TEntityType, TProperty>> propertyExpression)
		{
			Check.NotNull<Expression<Func<TEntityType, TProperty>>>(propertyExpression, "propertyExpression");
			this.Configuration.Ignore(propertyExpression.GetSimplePropertyAccess().Single<PropertyInfo>());
			return this;
		}

		/// <summary>
		/// Configures the table name that this entity type is mapped to.
		/// </summary>
		/// <param name="tableName"> The name of the table. </param>
		/// <returns> The same EntityTypeConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005D7C RID: 23932 RVA: 0x00193F74 File Offset: 0x00192174
		public EntityTypeConfiguration<TEntityType> ToTable(string tableName)
		{
			Check.NotEmpty(tableName, "tableName");
			DatabaseName databaseName = DatabaseName.Parse(tableName);
			this._entityTypeConfiguration.ToTable(databaseName.Name, databaseName.Schema);
			return this;
		}

		/// <summary>
		/// Configures the table name that this entity type is mapped to.
		/// </summary>
		/// <param name="tableName"> The name of the table. </param>
		/// <param name="schemaName"> The database schema of the table. </param>
		/// <returns> The same EntityTypeConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005D7D RID: 23933 RVA: 0x00193FAC File Offset: 0x001921AC
		public EntityTypeConfiguration<TEntityType> ToTable(string tableName, string schemaName)
		{
			Check.NotEmpty(tableName, "tableName");
			this._entityTypeConfiguration.ToTable(tableName, schemaName);
			return this;
		}

		/// <summary>
		/// Sets an annotation in the model for the table to which this entity is mapped. The annotation
		/// value can later be used when processing the table such as when creating migrations.
		/// </summary>
		/// <remarks>
		/// It will likely be necessary to register a <see cref="T:System.Data.Entity.Infrastructure.IMetadataAnnotationSerializer" /> if the type of
		/// the annotation value is anything other than a string. Passing a null value clears any annotation with
		/// the given name on the column that had been previously set.
		/// </remarks>
		/// <param name="name">The annotation name, which must be a valid C#/EDM identifier.</param>
		/// <param name="value">The annotation value, which may be a string or some other type that
		/// can be serialized with an <see cref="T:System.Data.Entity.Infrastructure.IMetadataAnnotationSerializer" /></param>.
		/// <returns>The same configuration instance so that multiple calls can be chained.</returns>
		// Token: 0x06005D7E RID: 23934 RVA: 0x00193FC8 File Offset: 0x001921C8
		public EntityTypeConfiguration<TEntityType> HasTableAnnotation(string name, object value)
		{
			Check.NotEmpty(name, "name");
			this._entityTypeConfiguration.SetAnnotation(name, value);
			return this;
		}

		/// <summary>
		/// Configures this type to use stored procedures for insert, update and delete.
		/// The default conventions for procedure and parameter names will be used.
		/// </summary>
		/// <returns> The same configuration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005D7F RID: 23935 RVA: 0x00193FE4 File Offset: 0x001921E4
		public EntityTypeConfiguration<TEntityType> MapToStoredProcedures()
		{
			this._entityTypeConfiguration.MapToStoredProcedures();
			return this;
		}

		/// <summary>
		/// Configures this type to use stored procedures for insert, update and delete.
		/// </summary>
		/// <param name="modificationStoredProcedureMappingConfigurationAction">
		/// Configuration to override the default conventions for procedure and parameter names.
		/// </param>
		/// <returns> The same configuration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005D80 RID: 23936 RVA: 0x00193FF4 File Offset: 0x001921F4
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public EntityTypeConfiguration<TEntityType> MapToStoredProcedures(Action<ModificationStoredProceduresConfiguration<TEntityType>> modificationStoredProcedureMappingConfigurationAction)
		{
			Check.NotNull<Action<ModificationStoredProceduresConfiguration<TEntityType>>>(modificationStoredProcedureMappingConfigurationAction, "modificationStoredProcedureMappingConfigurationAction");
			ModificationStoredProceduresConfiguration<TEntityType> modificationStoredProceduresConfiguration = new ModificationStoredProceduresConfiguration<TEntityType>();
			modificationStoredProcedureMappingConfigurationAction(modificationStoredProceduresConfiguration);
			this._entityTypeConfiguration.MapToStoredProcedures(modificationStoredProceduresConfiguration.Configuration, true);
			return this;
		}

		/// <summary>
		/// Allows advanced configuration related to how this entity type is mapped to the database schema.
		/// By default, any configuration will also apply to any type derived from this entity type.
		/// Derived types can be configured via the overload of Map that configures a derived type or
		/// by using an EntityTypeConfiguration for the derived type.
		/// The properties of an entity can be split between multiple tables using multiple Map calls.
		/// Calls to Map are additive, subsequent calls will not override configuration already preformed via Map.
		/// </summary>
		/// <param name="entityMappingConfigurationAction">
		/// An action that performs configuration against an
		/// <see cref="T:System.Data.Entity.ModelConfiguration.Configuration.EntityMappingConfiguration`1" />
		/// .
		/// </param>
		/// <returns> The same EntityTypeConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005D81 RID: 23937 RVA: 0x00194030 File Offset: 0x00192230
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public EntityTypeConfiguration<TEntityType> Map(Action<EntityMappingConfiguration<TEntityType>> entityMappingConfigurationAction)
		{
			Check.NotNull<Action<EntityMappingConfiguration<TEntityType>>>(entityMappingConfigurationAction, "entityMappingConfigurationAction");
			EntityMappingConfiguration<TEntityType> entityMappingConfiguration = new EntityMappingConfiguration<TEntityType>();
			entityMappingConfigurationAction(entityMappingConfiguration);
			this._entityTypeConfiguration.AddMappingConfiguration(entityMappingConfiguration.EntityMappingConfigurationInstance, true);
			return this;
		}

		/// <summary>
		/// Allows advanced configuration related to how a derived entity type is mapped to the database schema.
		/// Calls to Map are additive, subsequent calls will not override configuration already preformed via Map.
		/// </summary>
		/// <typeparam name="TDerived"> The derived entity type to be configured. </typeparam>
		/// <param name="derivedTypeMapConfigurationAction">
		/// An action that performs configuration against an
		/// <see cref="T:System.Data.Entity.ModelConfiguration.Configuration.EntityMappingConfiguration`1" />
		/// .
		/// </param>
		/// <returns> The same EntityTypeConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005D82 RID: 23938 RVA: 0x0019406C File Offset: 0x0019226C
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public EntityTypeConfiguration<TEntityType> Map<TDerived>(Action<EntityMappingConfiguration<TDerived>> derivedTypeMapConfigurationAction) where TDerived : class, TEntityType
		{
			Check.NotNull<Action<EntityMappingConfiguration<TDerived>>>(derivedTypeMapConfigurationAction, "derivedTypeMapConfigurationAction");
			EntityMappingConfiguration<TDerived> entityMappingConfiguration = new EntityMappingConfiguration<TDerived>();
			DatabaseName tableName = this._entityTypeConfiguration.GetTableName();
			if (tableName != null)
			{
				entityMappingConfiguration.EntityMappingConfigurationInstance.TableName = tableName;
			}
			derivedTypeMapConfigurationAction(entityMappingConfiguration);
			if (typeof(TDerived) == typeof(TEntityType))
			{
				this._entityTypeConfiguration.AddMappingConfiguration(entityMappingConfiguration.EntityMappingConfigurationInstance, true);
			}
			else
			{
				this._entityTypeConfiguration.AddSubTypeMappingConfiguration(typeof(TDerived), entityMappingConfiguration.EntityMappingConfigurationInstance);
			}
			return this;
		}

		/// <summary>
		/// Configures an optional relationship from this entity type.
		/// Instances of the entity type will be able to be saved to the database without this relationship being specified.
		/// The foreign key in the database will be nullable.
		/// </summary>
		/// <typeparam name="TTargetEntity"> The type of the entity at the other end of the relationship. </typeparam>
		/// <param name="navigationPropertyExpression"> A lambda expression representing the navigation property for the relationship. C#: t =&gt; t.MyProperty VB.Net: Function(t) t.MyProperty </param>
		/// <returns> A configuration object that can be used to further configure the relationship. </returns>
		// Token: 0x06005D83 RID: 23939 RVA: 0x001940F8 File Offset: 0x001922F8
		[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters")]
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public OptionalNavigationPropertyConfiguration<TEntityType, TTargetEntity> HasOptional<TTargetEntity>(Expression<Func<TEntityType, TTargetEntity>> navigationPropertyExpression) where TTargetEntity : class
		{
			Check.NotNull<Expression<Func<TEntityType, TTargetEntity>>>(navigationPropertyExpression, "navigationPropertyExpression");
			return new OptionalNavigationPropertyConfiguration<TEntityType, TTargetEntity>(this._entityTypeConfiguration.Navigation(navigationPropertyExpression.GetSimplePropertyAccess().Single<PropertyInfo>()));
		}

		/// <summary>
		/// Configures a required relationship from this entity type.
		/// Instances of the entity type will not be able to be saved to the database unless this relationship is specified.
		/// The foreign key in the database will be non-nullable.
		/// </summary>
		/// <typeparam name="TTargetEntity"> The type of the entity at the other end of the relationship. </typeparam>
		/// <param name="navigationPropertyExpression"> A lambda expression representing the navigation property for the relationship. C#: t =&gt; t.MyProperty VB.Net: Function(t) t.MyProperty </param>
		/// <returns> A configuration object that can be used to further configure the relationship. </returns>
		// Token: 0x06005D84 RID: 23940 RVA: 0x00194121 File Offset: 0x00192321
		[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters")]
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public RequiredNavigationPropertyConfiguration<TEntityType, TTargetEntity> HasRequired<TTargetEntity>(Expression<Func<TEntityType, TTargetEntity>> navigationPropertyExpression) where TTargetEntity : class
		{
			Check.NotNull<Expression<Func<TEntityType, TTargetEntity>>>(navigationPropertyExpression, "navigationPropertyExpression");
			return new RequiredNavigationPropertyConfiguration<TEntityType, TTargetEntity>(this._entityTypeConfiguration.Navigation(navigationPropertyExpression.GetSimplePropertyAccess().Single<PropertyInfo>()));
		}

		/// <summary>
		/// Configures a many relationship from this entity type.
		/// </summary>
		/// <typeparam name="TTargetEntity"> The type of the entity at the other end of the relationship. </typeparam>
		/// <param name="navigationPropertyExpression"> A lambda expression representing the navigation property for the relationship. C#: t =&gt; t.MyProperty VB.Net: Function(t) t.MyProperty </param>
		/// <returns> A configuration object that can be used to further configure the relationship. </returns>
		// Token: 0x06005D85 RID: 23941 RVA: 0x0019414A File Offset: 0x0019234A
		[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters")]
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public ManyNavigationPropertyConfiguration<TEntityType, TTargetEntity> HasMany<TTargetEntity>(Expression<Func<TEntityType, ICollection<TTargetEntity>>> navigationPropertyExpression) where TTargetEntity : class
		{
			Check.NotNull<Expression<Func<TEntityType, ICollection<TTargetEntity>>>>(navigationPropertyExpression, "navigationPropertyExpression");
			return new ManyNavigationPropertyConfiguration<TEntityType, TTargetEntity>(this._entityTypeConfiguration.Navigation(navigationPropertyExpression.GetSimplePropertyAccess().Single<PropertyInfo>()));
		}

		/// <inheritdoc />
		// Token: 0x06005D86 RID: 23942 RVA: 0x00194173 File Offset: 0x00192373
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06005D87 RID: 23943 RVA: 0x0019417B File Offset: 0x0019237B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06005D88 RID: 23944 RVA: 0x00194184 File Offset: 0x00192384
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x06005D89 RID: 23945 RVA: 0x0019418C File Offset: 0x0019238C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x040024F4 RID: 9460
		private readonly EntityTypeConfiguration _entityTypeConfiguration;
	}
}
