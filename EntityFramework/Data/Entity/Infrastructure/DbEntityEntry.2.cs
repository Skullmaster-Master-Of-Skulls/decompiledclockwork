using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity.Internal;
using System.Data.Entity.Utilities;
using System.Data.Entity.Validation;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Instances of this class provide access to information about and control of entities that
	/// are being tracked by the <see cref="T:System.Data.Entity.DbContext" />.  Use the Entity or Entities methods of
	/// the context to obtain objects of this type.
	/// </summary>
	/// <typeparam name="TEntity"> The type of the entity. </typeparam>
	// Token: 0x0200074E RID: 1870
	public class DbEntityEntry<TEntity> where TEntity : class
	{
		// Token: 0x060054B8 RID: 21688 RVA: 0x00171EB2 File Offset: 0x001700B2
		internal DbEntityEntry(InternalEntityEntry internalEntityEntry)
		{
			this._internalEntityEntry = internalEntityEntry;
		}

		/// <summary>
		/// Gets the entity.
		/// </summary>
		/// <value> The entity. </value>
		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x060054B9 RID: 21689 RVA: 0x00171EC1 File Offset: 0x001700C1
		public TEntity Entity
		{
			get
			{
				return (TEntity)((object)this._internalEntityEntry.Entity);
			}
		}

		/// <summary>
		/// Gets or sets the state of the entity.
		/// </summary>
		/// <value> The state. </value>
		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x060054BA RID: 21690 RVA: 0x00171ED3 File Offset: 0x001700D3
		// (set) Token: 0x060054BB RID: 21691 RVA: 0x00171EE0 File Offset: 0x001700E0
		public EntityState State
		{
			get
			{
				return this._internalEntityEntry.State;
			}
			set
			{
				this._internalEntityEntry.State = value;
			}
		}

		/// <summary>
		/// Gets the current property values for the tracked entity represented by this object.
		/// </summary>
		/// <value> The current values. </value>
		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x060054BC RID: 21692 RVA: 0x00171EEE File Offset: 0x001700EE
		public DbPropertyValues CurrentValues
		{
			get
			{
				return new DbPropertyValues(this._internalEntityEntry.CurrentValues);
			}
		}

		/// <summary>
		/// Gets the original property values for the tracked entity represented by this object.
		/// The original values are usually the entity's property values as they were when last queried from
		/// the database.
		/// </summary>
		/// <value> The original values. </value>
		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x060054BD RID: 21693 RVA: 0x00171F00 File Offset: 0x00170100
		public DbPropertyValues OriginalValues
		{
			get
			{
				return new DbPropertyValues(this._internalEntityEntry.OriginalValues);
			}
		}

		/// <summary>
		/// Queries the database for copies of the values of the tracked entity as they currently exist in the database.
		/// Note that changing the values in the returned dictionary will not update the values in the database.
		/// If the entity is not found in the database then null is returned.
		/// </summary>
		/// <returns> The store values. </returns>
		// Token: 0x060054BE RID: 21694 RVA: 0x00171F14 File Offset: 0x00170114
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public DbPropertyValues GetDatabaseValues()
		{
			InternalPropertyValues databaseValues = this._internalEntityEntry.GetDatabaseValues();
			if (databaseValues != null)
			{
				return new DbPropertyValues(databaseValues);
			}
			return null;
		}

		/// <summary>
		/// Asynchronously queries the database for copies of the values of the tracked entity as they currently exist in the database.
		/// Note that changing the values in the returned dictionary will not update the values in the database.
		/// If the entity is not found in the database then null is returned.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the store values.
		/// </returns>
		// Token: 0x060054BF RID: 21695 RVA: 0x00171F38 File Offset: 0x00170138
		public Task<DbPropertyValues> GetDatabaseValuesAsync()
		{
			return this.GetDatabaseValuesAsync(CancellationToken.None);
		}

		/// <summary>
		/// Asynchronously queries the database for copies of the values of the tracked entity as they currently exist in the database.
		/// Note that changing the values in the returned dictionary will not update the values in the database.
		/// If the entity is not found in the database then null is returned.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// The task result contains the store values.
		/// </returns>
		// Token: 0x060054C0 RID: 21696 RVA: 0x00172050 File Offset: 0x00170250
		public async Task<DbPropertyValues> GetDatabaseValuesAsync(CancellationToken cancellationToken)
		{
			InternalPropertyValues storeValues = await this._internalEntityEntry.GetDatabaseValuesAsync(cancellationToken).WithCurrentCulture<InternalPropertyValues>();
			return (storeValues == null) ? null : new DbPropertyValues(storeValues);
		}

		/// <summary>
		/// Reloads the entity from the database overwriting any property values with values from the database.
		/// The entity will be in the Unchanged state after calling this method.
		/// </summary>
		// Token: 0x060054C1 RID: 21697 RVA: 0x0017209E File Offset: 0x0017029E
		public void Reload()
		{
			this._internalEntityEntry.Reload();
		}

		/// <summary>
		/// Asynchronously reloads the entity from the database overwriting any property values with values from the database.
		/// The entity will be in the Unchanged state after calling this method.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// </returns>
		// Token: 0x060054C2 RID: 21698 RVA: 0x001720AB File Offset: 0x001702AB
		public Task ReloadAsync()
		{
			return this._internalEntityEntry.ReloadAsync(CancellationToken.None);
		}

		/// <summary>
		/// Asynchronously reloads the entity from the database overwriting any property values with values from the database.
		/// The entity will be in the Unchanged state after calling this method.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// </returns>
		// Token: 0x060054C3 RID: 21699 RVA: 0x001720BD File Offset: 0x001702BD
		public Task ReloadAsync(CancellationToken cancellationToken)
		{
			return this._internalEntityEntry.ReloadAsync(cancellationToken);
		}

		/// <summary>
		/// Gets an object that represents the reference (i.e. non-collection) navigation property from this
		/// entity to another entity.
		/// </summary>
		/// <param name="navigationProperty"> The name of the navigation property. </param>
		/// <returns> An object representing the navigation property. </returns>
		// Token: 0x060054C4 RID: 21700 RVA: 0x001720CB File Offset: 0x001702CB
		public DbReferenceEntry Reference(string navigationProperty)
		{
			Check.NotEmpty(navigationProperty, "navigationProperty");
			return DbReferenceEntry.Create(this._internalEntityEntry.Reference(navigationProperty, null));
		}

		/// <summary>
		/// Gets an object that represents the reference (i.e. non-collection) navigation property from this
		/// entity to another entity.
		/// </summary>
		/// <typeparam name="TProperty"> The type of the property. </typeparam>
		/// <param name="navigationProperty"> The name of the navigation property. </param>
		/// <returns> An object representing the navigation property. </returns>
		// Token: 0x060054C5 RID: 21701 RVA: 0x001720EB File Offset: 0x001702EB
		public DbReferenceEntry<TEntity, TProperty> Reference<TProperty>(string navigationProperty) where TProperty : class
		{
			Check.NotEmpty(navigationProperty, "navigationProperty");
			return DbReferenceEntry<TEntity, TProperty>.Create(this._internalEntityEntry.Reference(navigationProperty, typeof(TProperty)));
		}

		/// <summary>
		/// Gets an object that represents the reference (i.e. non-collection) navigation property from this
		/// entity to another entity.
		/// </summary>
		/// <typeparam name="TProperty"> The type of the property. </typeparam>
		/// <param name="navigationProperty"> An expression representing the navigation property. </param>
		/// <returns> An object representing the navigation property. </returns>
		// Token: 0x060054C6 RID: 21702 RVA: 0x00172114 File Offset: 0x00170314
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public DbReferenceEntry<TEntity, TProperty> Reference<TProperty>(Expression<Func<TEntity, TProperty>> navigationProperty) where TProperty : class
		{
			Check.NotNull<Expression<Func<TEntity, TProperty>>>(navigationProperty, "navigationProperty");
			return DbReferenceEntry<TEntity, TProperty>.Create(this._internalEntityEntry.Reference(DbHelpers.ParsePropertySelector<TEntity, TProperty>(navigationProperty, "Reference", "navigationProperty"), typeof(TProperty)));
		}

		/// <summary>
		/// Gets an object that represents the collection navigation property from this
		/// entity to a collection of related entities.
		/// </summary>
		/// <param name="navigationProperty"> The name of the navigation property. </param>
		/// <returns> An object representing the navigation property. </returns>
		// Token: 0x060054C7 RID: 21703 RVA: 0x0017214C File Offset: 0x0017034C
		public DbCollectionEntry Collection(string navigationProperty)
		{
			Check.NotEmpty(navigationProperty, "navigationProperty");
			return DbCollectionEntry.Create(this._internalEntityEntry.Collection(navigationProperty, null));
		}

		/// <summary>
		/// Gets an object that represents the collection navigation property from this
		/// entity to a collection of related entities.
		/// </summary>
		/// <typeparam name="TElement"> The type of elements in the collection. </typeparam>
		/// <param name="navigationProperty"> The name of the navigation property. </param>
		/// <returns> An object representing the navigation property. </returns>
		// Token: 0x060054C8 RID: 21704 RVA: 0x0017216C File Offset: 0x0017036C
		public DbCollectionEntry<TEntity, TElement> Collection<TElement>(string navigationProperty) where TElement : class
		{
			Check.NotEmpty(navigationProperty, "navigationProperty");
			return DbCollectionEntry<TEntity, TElement>.Create(this._internalEntityEntry.Collection(navigationProperty, typeof(TElement)));
		}

		/// <summary>
		/// Gets an object that represents the collection navigation property from this
		/// entity to a collection of related entities.
		/// </summary>
		/// <typeparam name="TElement"> The type of elements in the collection. </typeparam>
		/// <param name="navigationProperty"> An expression representing the navigation property. </param>
		/// <returns> An object representing the navigation property. </returns>
		// Token: 0x060054C9 RID: 21705 RVA: 0x00172195 File Offset: 0x00170395
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public DbCollectionEntry<TEntity, TElement> Collection<TElement>(Expression<Func<TEntity, ICollection<TElement>>> navigationProperty) where TElement : class
		{
			Check.NotNull<Expression<Func<TEntity, ICollection<TElement>>>>(navigationProperty, "navigationProperty");
			return this.Collection<TElement>(DbHelpers.ParsePropertySelector<TEntity, ICollection<TElement>>(navigationProperty, "Collection", "navigationProperty"));
		}

		/// <summary>
		/// Gets an object that represents a scalar or complex property of this entity.
		/// </summary>
		/// <param name="propertyName"> The name of the property. </param>
		/// <returns> An object representing the property. </returns>
		// Token: 0x060054CA RID: 21706 RVA: 0x001721B9 File Offset: 0x001703B9
		public DbPropertyEntry Property(string propertyName)
		{
			Check.NotEmpty(propertyName, "propertyName");
			return DbPropertyEntry.Create(this._internalEntityEntry.Property(propertyName, null, false));
		}

		/// <summary>
		/// Gets an object that represents a scalar or complex property of this entity.
		/// </summary>
		/// <typeparam name="TProperty"> The type of the property. </typeparam>
		/// <param name="propertyName"> The name of the property. </param>
		/// <returns> An object representing the property. </returns>
		// Token: 0x060054CB RID: 21707 RVA: 0x001721DA File Offset: 0x001703DA
		public DbPropertyEntry<TEntity, TProperty> Property<TProperty>(string propertyName)
		{
			Check.NotEmpty(propertyName, "propertyName");
			return DbPropertyEntry<TEntity, TProperty>.Create(this._internalEntityEntry.Property(propertyName, typeof(TProperty), false));
		}

		/// <summary>
		/// Gets an object that represents a scalar or complex property of this entity.
		/// </summary>
		/// <typeparam name="TProperty"> The type of the property. </typeparam>
		/// <param name="property"> An expression representing the property. </param>
		/// <returns> An object representing the property. </returns>
		// Token: 0x060054CC RID: 21708 RVA: 0x00172204 File Offset: 0x00170404
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		[SuppressMessage("Microsoft.Naming", "CA1719:ParameterNamesShouldNotMatchMemberNames", MessageId = "0#", Justification = "Rule predates more fluent naming conventions.")]
		public DbPropertyEntry<TEntity, TProperty> Property<TProperty>(Expression<Func<TEntity, TProperty>> property)
		{
			Check.NotNull<Expression<Func<TEntity, TProperty>>>(property, "property");
			return this.Property<TProperty>(DbHelpers.ParsePropertySelector<TEntity, TProperty>(property, "Property", "property"));
		}

		/// <summary>
		/// Gets an object that represents a complex property of this entity.
		/// </summary>
		/// <param name="propertyName"> The name of the complex property. </param>
		/// <returns> An object representing the complex property. </returns>
		// Token: 0x060054CD RID: 21709 RVA: 0x00172228 File Offset: 0x00170428
		public DbComplexPropertyEntry ComplexProperty(string propertyName)
		{
			Check.NotEmpty(propertyName, "propertyName");
			return DbComplexPropertyEntry.Create(this._internalEntityEntry.Property(propertyName, null, true));
		}

		/// <summary>
		/// Gets an object that represents a complex property of this entity.
		/// </summary>
		/// <typeparam name="TComplexProperty"> The type of the complex property. </typeparam>
		/// <param name="propertyName"> The name of the complex property. </param>
		/// <returns> An object representing the complex property. </returns>
		// Token: 0x060054CE RID: 21710 RVA: 0x00172249 File Offset: 0x00170449
		public DbComplexPropertyEntry<TEntity, TComplexProperty> ComplexProperty<TComplexProperty>(string propertyName)
		{
			Check.NotEmpty(propertyName, "propertyName");
			return DbComplexPropertyEntry<TEntity, TComplexProperty>.Create(this._internalEntityEntry.Property(propertyName, typeof(TComplexProperty), true));
		}

		/// <summary>
		/// Gets an object that represents a complex property of this entity.
		/// </summary>
		/// <typeparam name="TComplexProperty"> The type of the complex property. </typeparam>
		/// <param name="property"> An expression representing the complex property. </param>
		/// <returns> An object representing the complex property. </returns>
		// Token: 0x060054CF RID: 21711 RVA: 0x00172273 File Offset: 0x00170473
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		[SuppressMessage("Microsoft.Naming", "CA1719:ParameterNamesShouldNotMatchMemberNames", MessageId = "0#", Justification = "Rule predates more fluent naming conventions.")]
		public DbComplexPropertyEntry<TEntity, TComplexProperty> ComplexProperty<TComplexProperty>(Expression<Func<TEntity, TComplexProperty>> property)
		{
			Check.NotNull<Expression<Func<TEntity, TComplexProperty>>>(property, "property");
			return this.ComplexProperty<TComplexProperty>(DbHelpers.ParsePropertySelector<TEntity, TComplexProperty>(property, "Property", "property"));
		}

		/// <summary>
		/// Gets an object that represents a member of the entity.  The runtime type of the returned object will
		/// vary depending on what kind of member is asked for.  The currently supported member types and their return
		/// types are:
		/// Reference navigation property: <see cref="T:System.Data.Entity.Infrastructure.DbReferenceEntry" />.
		/// Collection navigation property: <see cref="T:System.Data.Entity.Infrastructure.DbCollectionEntry" />.
		/// Primitive/scalar property: <see cref="T:System.Data.Entity.Infrastructure.DbPropertyEntry" />.
		/// Complex property: <see cref="T:System.Data.Entity.Infrastructure.DbComplexPropertyEntry" />.
		/// </summary>
		/// <param name="propertyName"> The name of the member. </param>
		/// <returns> An object representing the member. </returns>
		// Token: 0x060054D0 RID: 21712 RVA: 0x00172297 File Offset: 0x00170497
		public DbMemberEntry Member(string propertyName)
		{
			Check.NotEmpty(propertyName, "propertyName");
			return DbMemberEntry.Create(this._internalEntityEntry.Member(propertyName, null));
		}

		/// <summary>
		/// Gets an object that represents a member of the entity.  The runtime type of the returned object will
		/// vary depending on what kind of member is asked for.  The currently supported member types and their return
		/// types are:
		/// Reference navigation property: <see cref="T:System.Data.Entity.Infrastructure.DbReferenceEntry`2" />.
		/// Collection navigation property: <see cref="T:System.Data.Entity.Infrastructure.DbCollectionEntry`2" />.
		/// Primitive/scalar property: <see cref="T:System.Data.Entity.Infrastructure.DbPropertyEntry`2" />.
		/// Complex property: <see cref="T:System.Data.Entity.Infrastructure.DbComplexPropertyEntry`2" />.
		/// </summary>
		/// <typeparam name="TMember"> The type of the member. </typeparam>
		/// <param name="propertyName"> The name of the member. </param>
		/// <returns> An object representing the member. </returns>
		// Token: 0x060054D1 RID: 21713 RVA: 0x001722B7 File Offset: 0x001704B7
		public DbMemberEntry<TEntity, TMember> Member<TMember>(string propertyName)
		{
			Check.NotEmpty(propertyName, "propertyName");
			return this._internalEntityEntry.Member(propertyName, typeof(TMember)).CreateDbMemberEntry<TEntity, TMember>();
		}

		/// <summary>
		/// Returns a new instance of the non-generic <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry" /> class for
		/// the tracked entity represented by this object.
		/// </summary>
		/// <param name="entry">The object representing the tracked entity.</param>
		/// <returns> A non-generic version. </returns>
		// Token: 0x060054D2 RID: 21714 RVA: 0x001722E0 File Offset: 0x001704E0
		[SuppressMessage("Microsoft.Usage", "CA2225:OperatorOverloadsHaveNamedAlternates", Justification = "Intentionally just implicit to reduce API clutter.")]
		public static implicit operator DbEntityEntry(DbEntityEntry<TEntity> entry)
		{
			return new DbEntityEntry(entry._internalEntityEntry);
		}

		/// <summary>
		/// Validates this <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry`1" /> instance and returns validation result.
		/// </summary>
		/// <returns>
		/// Entity validation result. Possibly null if
		/// DbContext.ValidateEntity(DbEntityEntry, IDictionary{object, object})
		/// method is overridden.
		/// </returns>
		// Token: 0x060054D3 RID: 21715 RVA: 0x001722ED File Offset: 0x001704ED
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public DbEntityValidationResult GetValidationResult()
		{
			return this._internalEntityEntry.InternalContext.Owner.CallValidateEntity(this);
		}

		/// <summary>
		/// Determines whether the specified <see cref="T:System.Object" /> is equal to this instance.
		/// Two <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry`1" /> instances are considered equal if they are both entries for
		/// the same entity on the same <see cref="T:System.Data.Entity.DbContext" />.
		/// </summary>
		/// <param name="obj">
		/// The <see cref="T:System.Object" /> to compare with this instance.
		/// </param>
		/// <returns>
		/// <c>true</c> if the specified <see cref="T:System.Object" /> is equal to this instance; otherwise, <c>false</c> .
		/// </returns>
		// Token: 0x060054D4 RID: 21716 RVA: 0x0017230A File Offset: 0x0017050A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && !(obj.GetType() != typeof(DbEntityEntry<TEntity>)) && this.Equals((DbEntityEntry<TEntity>)obj);
		}

		/// <summary>
		/// Determines whether the specified <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry`1" /> is equal to this instance.
		/// Two <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry`1" /> instances are considered equal if they are both entries for
		/// the same entity on the same <see cref="T:System.Data.Entity.DbContext" />.
		/// </summary>
		/// <param name="other">
		/// The <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry`1" /> to compare with this instance.
		/// </param>
		/// <returns>
		/// <c>true</c> if the specified <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry`1" /> is equal to this instance; otherwise, <c>false</c> .
		/// </returns>
		// Token: 0x060054D5 RID: 21717 RVA: 0x0017233A File Offset: 0x0017053A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Equals(DbEntityEntry<TEntity> other)
		{
			return object.ReferenceEquals(this, other) || (!object.ReferenceEquals(null, other) && this._internalEntityEntry.Equals(other._internalEntityEntry));
		}

		/// <summary>
		/// Returns a hash code for this instance.
		/// </summary>
		/// <returns> A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table. </returns>
		// Token: 0x060054D6 RID: 21718 RVA: 0x00172363 File Offset: 0x00170563
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return this._internalEntityEntry.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x060054D7 RID: 21719 RVA: 0x00172370 File Offset: 0x00170570
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <summary>
		/// Gets the <see cref="T:System.Type" /> of the current instance.
		/// </summary>
		/// <returns>The exact runtime type of the current instance.</returns>
		// Token: 0x060054D8 RID: 21720 RVA: 0x00172378 File Offset: 0x00170578
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x04002296 RID: 8854
		private readonly InternalEntityEntry _internalEntityEntry;
	}
}
