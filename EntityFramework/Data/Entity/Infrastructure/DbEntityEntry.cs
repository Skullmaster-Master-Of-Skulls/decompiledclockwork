using System;
using System.ComponentModel;
using System.Data.Entity.Internal;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Data.Entity.Validation;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// A non-generic version of the <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry`1" /> class.
	/// </summary>
	// Token: 0x0200074D RID: 1869
	public class DbEntityEntry
	{
		// Token: 0x0600549F RID: 21663 RVA: 0x00171AFB File Offset: 0x0016FCFB
		internal DbEntityEntry(InternalEntityEntry internalEntityEntry)
		{
			this._internalEntityEntry = internalEntityEntry;
		}

		/// <summary>
		/// Gets the entity.
		/// </summary>
		/// <value> The entity. </value>
		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x060054A0 RID: 21664 RVA: 0x00171B0A File Offset: 0x0016FD0A
		public object Entity
		{
			get
			{
				return this._internalEntityEntry.Entity;
			}
		}

		/// <summary>
		/// Gets or sets the state of the entity.
		/// </summary>
		/// <value> The state. </value>
		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x060054A1 RID: 21665 RVA: 0x00171B17 File Offset: 0x0016FD17
		// (set) Token: 0x060054A2 RID: 21666 RVA: 0x00171B24 File Offset: 0x0016FD24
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
		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x060054A3 RID: 21667 RVA: 0x00171B32 File Offset: 0x0016FD32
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
		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x060054A4 RID: 21668 RVA: 0x00171B44 File Offset: 0x0016FD44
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
		// Token: 0x060054A5 RID: 21669 RVA: 0x00171B58 File Offset: 0x0016FD58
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
		// Token: 0x060054A6 RID: 21670 RVA: 0x00171B7C File Offset: 0x0016FD7C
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
		// Token: 0x060054A7 RID: 21671 RVA: 0x00171C94 File Offset: 0x0016FE94
		public async Task<DbPropertyValues> GetDatabaseValuesAsync(CancellationToken cancellationToken)
		{
			InternalPropertyValues storeValues = await this._internalEntityEntry.GetDatabaseValuesAsync(cancellationToken).WithCurrentCulture<InternalPropertyValues>();
			return (storeValues == null) ? null : new DbPropertyValues(storeValues);
		}

		/// <summary>
		/// Reloads the entity from the database overwriting any property values with values from the database.
		/// The entity will be in the Unchanged state after calling this method.
		/// </summary>
		// Token: 0x060054A8 RID: 21672 RVA: 0x00171CE2 File Offset: 0x0016FEE2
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
		// Token: 0x060054A9 RID: 21673 RVA: 0x00171CEF File Offset: 0x0016FEEF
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
		// Token: 0x060054AA RID: 21674 RVA: 0x00171D01 File Offset: 0x0016FF01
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
		// Token: 0x060054AB RID: 21675 RVA: 0x00171D0F File Offset: 0x0016FF0F
		public DbReferenceEntry Reference(string navigationProperty)
		{
			Check.NotEmpty(navigationProperty, "navigationProperty");
			return DbReferenceEntry.Create(this._internalEntityEntry.Reference(navigationProperty, null));
		}

		/// <summary>
		/// Gets an object that represents the collection navigation property from this
		/// entity to a collection of related entities.
		/// </summary>
		/// <param name="navigationProperty"> The name of the navigation property. </param>
		/// <returns> An object representing the navigation property. </returns>
		// Token: 0x060054AC RID: 21676 RVA: 0x00171D2F File Offset: 0x0016FF2F
		public DbCollectionEntry Collection(string navigationProperty)
		{
			Check.NotEmpty(navigationProperty, "navigationProperty");
			return DbCollectionEntry.Create(this._internalEntityEntry.Collection(navigationProperty, null));
		}

		/// <summary>
		/// Gets an object that represents a scalar or complex property of this entity.
		/// </summary>
		/// <param name="propertyName"> The name of the property. </param>
		/// <returns> An object representing the property. </returns>
		// Token: 0x060054AD RID: 21677 RVA: 0x00171D4F File Offset: 0x0016FF4F
		public DbPropertyEntry Property(string propertyName)
		{
			Check.NotEmpty(propertyName, "propertyName");
			return DbPropertyEntry.Create(this._internalEntityEntry.Property(propertyName, null, false));
		}

		/// <summary>
		/// Gets an object that represents a complex property of this entity.
		/// </summary>
		/// <param name="propertyName"> The name of the complex property. </param>
		/// <returns> An object representing the complex property. </returns>
		// Token: 0x060054AE RID: 21678 RVA: 0x00171D70 File Offset: 0x0016FF70
		public DbComplexPropertyEntry ComplexProperty(string propertyName)
		{
			Check.NotEmpty(propertyName, "propertyName");
			return DbComplexPropertyEntry.Create(this._internalEntityEntry.Property(propertyName, null, true));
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
		// Token: 0x060054AF RID: 21679 RVA: 0x00171D91 File Offset: 0x0016FF91
		public DbMemberEntry Member(string propertyName)
		{
			Check.NotEmpty(propertyName, "propertyName");
			return DbMemberEntry.Create(this._internalEntityEntry.Member(propertyName, null));
		}

		/// <summary>
		/// Returns a new instance of the generic <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry`1" /> class for the given
		/// generic type for the tracked entity represented by this object.
		/// Note that the type of the tracked entity must be compatible with the generic type or
		/// an exception will be thrown.
		/// </summary>
		/// <typeparam name="TEntity"> The type of the entity. </typeparam>
		/// <returns> A generic version. </returns>
		// Token: 0x060054B0 RID: 21680 RVA: 0x00171DB4 File Offset: 0x0016FFB4
		public DbEntityEntry<TEntity> Cast<TEntity>() where TEntity : class
		{
			if (!typeof(TEntity).IsAssignableFrom(this._internalEntityEntry.EntityType))
			{
				throw Error.DbEntity_BadTypeForCast(typeof(DbEntityEntry).Name, typeof(TEntity).Name, this._internalEntityEntry.EntityType.Name);
			}
			return new DbEntityEntry<TEntity>(this._internalEntityEntry);
		}

		/// <summary>
		/// Validates this <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry" /> instance and returns validation result.
		/// </summary>
		/// <returns>
		/// Entity validation result. Possibly null if
		/// DbContext.ValidateEntity(DbEntityEntry, IDictionary{object,object})
		/// method is overridden.
		/// </returns>
		// Token: 0x060054B1 RID: 21681 RVA: 0x00171E1C File Offset: 0x0017001C
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public DbEntityValidationResult GetValidationResult()
		{
			return this._internalEntityEntry.InternalContext.Owner.CallValidateEntity(this);
		}

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x060054B2 RID: 21682 RVA: 0x00171E34 File Offset: 0x00170034
		internal InternalEntityEntry InternalEntry
		{
			get
			{
				return this._internalEntityEntry;
			}
		}

		/// <summary>
		/// Determines whether the specified <see cref="T:System.Object" /> is equal to this instance.
		/// Two <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry" /> instances are considered equal if they are both entries for
		/// the same entity on the same <see cref="T:System.Data.Entity.DbContext" />.
		/// </summary>
		/// <param name="obj">
		/// The <see cref="T:System.Object" /> to compare with this instance.
		/// </param>
		/// <returns>
		/// <c>true</c> if the specified <see cref="T:System.Object" /> is equal to this instance; otherwise, <c>false</c> .
		/// </returns>
		// Token: 0x060054B3 RID: 21683 RVA: 0x00171E3C File Offset: 0x0017003C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && !(obj.GetType() != typeof(DbEntityEntry)) && this.Equals((DbEntityEntry)obj);
		}

		/// <summary>
		/// Determines whether the specified <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry" /> is equal to this instance.
		/// Two <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry" /> instances are considered equal if they are both entries for
		/// the same entity on the same <see cref="T:System.Data.Entity.DbContext" />.
		/// </summary>
		/// <param name="other">
		/// The <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry" /> to compare with this instance.
		/// </param>
		/// <returns>
		/// <c>true</c> if the specified <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry" /> is equal to this instance; otherwise, <c>false</c> .
		/// </returns>
		// Token: 0x060054B4 RID: 21684 RVA: 0x00171E6C File Offset: 0x0017006C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Equals(DbEntityEntry other)
		{
			return object.ReferenceEquals(this, other) || (!object.ReferenceEquals(null, other) && this._internalEntityEntry.Equals(other._internalEntityEntry));
		}

		/// <summary>
		/// Returns a hash code for this instance.
		/// </summary>
		/// <returns> A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table. </returns>
		// Token: 0x060054B5 RID: 21685 RVA: 0x00171E95 File Offset: 0x00170095
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return this._internalEntityEntry.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x060054B6 RID: 21686 RVA: 0x00171EA2 File Offset: 0x001700A2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <summary>
		/// Gets the <see cref="T:System.Type" /> of the current instance.
		/// </summary>
		/// <returns>The exact runtime type of the current instance.</returns>
		// Token: 0x060054B7 RID: 21687 RVA: 0x00171EAA File Offset: 0x001700AA
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x04002295 RID: 8853
		private readonly InternalEntityEntry _internalEntityEntry;
	}
}
