using System;
using System.Data.Entity.Internal;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Instances of this class are returned from the Reference method of
	/// <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry`1" /> and allow operations such as loading to
	/// be performed on the an entity's reference navigation properties.
	/// </summary>
	/// <typeparam name="TEntity"> The type of the entity to which this property belongs. </typeparam>
	/// <typeparam name="TProperty"> The type of the property. </typeparam>
	// Token: 0x02000753 RID: 1875
	public class DbReferenceEntry<TEntity, TProperty> : DbMemberEntry<TEntity, TProperty> where TEntity : class
	{
		// Token: 0x06005506 RID: 21766 RVA: 0x00172747 File Offset: 0x00170947
		internal static DbReferenceEntry<TEntity, TProperty> Create(InternalReferenceEntry internalReferenceEntry)
		{
			return (DbReferenceEntry<TEntity, TProperty>)internalReferenceEntry.CreateDbMemberEntry<TEntity, TProperty>();
		}

		// Token: 0x06005507 RID: 21767 RVA: 0x00172754 File Offset: 0x00170954
		internal DbReferenceEntry(InternalReferenceEntry internalReferenceEntry)
		{
			this._internalReferenceEntry = internalReferenceEntry;
		}

		/// <summary>
		/// Gets the property name.
		/// </summary>
		/// <value> The property name. </value>
		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x06005508 RID: 21768 RVA: 0x00172763 File Offset: 0x00170963
		public override string Name
		{
			get
			{
				return this._internalReferenceEntry.Name;
			}
		}

		/// <summary>
		/// Gets or sets the current value of the navigation property.  The current value is
		/// the entity that the navigation property references.
		/// </summary>
		/// <value> The current value. </value>
		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06005509 RID: 21769 RVA: 0x00172770 File Offset: 0x00170970
		// (set) Token: 0x0600550A RID: 21770 RVA: 0x00172782 File Offset: 0x00170982
		public override TProperty CurrentValue
		{
			get
			{
				return (TProperty)((object)this._internalReferenceEntry.CurrentValue);
			}
			set
			{
				this._internalReferenceEntry.CurrentValue = value;
			}
		}

		/// <summary>
		/// Loads the entity from the database.
		/// Note that if the entity already exists in the context, then it will not overwritten with values from the database.
		/// </summary>
		// Token: 0x0600550B RID: 21771 RVA: 0x00172795 File Offset: 0x00170995
		public void Load()
		{
			this._internalReferenceEntry.Load();
		}

		/// <summary>
		/// Asynchronously loads the entity from the database.
		/// Note that if the entity already exists in the context, then it will not overwritten with values from the database.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// </returns>
		// Token: 0x0600550C RID: 21772 RVA: 0x001727A2 File Offset: 0x001709A2
		public Task LoadAsync()
		{
			return this.LoadAsync(CancellationToken.None);
		}

		/// <summary>
		/// Asynchronously loads the entity from the database.
		/// Note that if the entity already exists in the context, then it will not overwritten with values from the database.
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
		// Token: 0x0600550D RID: 21773 RVA: 0x001727AF File Offset: 0x001709AF
		public Task LoadAsync(CancellationToken cancellationToken)
		{
			return this._internalReferenceEntry.LoadAsync(cancellationToken);
		}

		/// <summary>
		/// Gets or sets a value indicating whether the entity has been loaded from the database.
		/// </summary>
		/// <remarks>
		/// Loading the related entity from the database either using lazy-loading, as part of a query, or explicitly
		/// with one of the Load methods will set the IsLoaded flag to true.
		/// IsLoaded can be explicitly set to true to prevent the related entity from being lazy-loaded.
		/// Note that explict loading using one of the Load methods will load the related entity from the database
		/// regardless of whether or not IsLoaded is true.
		/// When a related entity is detached the IsLoaded flag is reset to false indicating that the related entity is
		/// no longer loaded.
		/// </remarks>
		/// <value>
		/// <c>true</c> if the entity is loaded or the IsLoaded has been explicitly set to true; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x0600550E RID: 21774 RVA: 0x001727BD File Offset: 0x001709BD
		// (set) Token: 0x0600550F RID: 21775 RVA: 0x001727CA File Offset: 0x001709CA
		public bool IsLoaded
		{
			get
			{
				return this._internalReferenceEntry.IsLoaded;
			}
			set
			{
				this._internalReferenceEntry.IsLoaded = value;
			}
		}

		/// <summary>
		/// Returns the query that would be used to load this entity from the database.
		/// The returned query can be modified using LINQ to perform filtering or operations in the database.
		/// </summary>
		/// <returns> A query for the entity. </returns>
		// Token: 0x06005510 RID: 21776 RVA: 0x001727D8 File Offset: 0x001709D8
		public IQueryable<TProperty> Query()
		{
			return (IQueryable<TProperty>)this._internalReferenceEntry.Query();
		}

		/// <summary>
		/// Returns a new instance of the non-generic <see cref="T:System.Data.Entity.Infrastructure.DbReferenceEntry" /> class for
		/// the navigation property represented by this object.
		/// </summary>
		/// <param name="entry">The object representing the navigation property.</param>
		/// <returns> A non-generic version. </returns>
		// Token: 0x06005511 RID: 21777 RVA: 0x001727EA File Offset: 0x001709EA
		[SuppressMessage("Microsoft.Usage", "CA2225:OperatorOverloadsHaveNamedAlternates", Justification = "Intentionally just implicit to reduce API clutter.")]
		public static implicit operator DbReferenceEntry(DbReferenceEntry<TEntity, TProperty> entry)
		{
			return DbReferenceEntry.Create(entry._internalReferenceEntry);
		}

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x06005512 RID: 21778 RVA: 0x001727F7 File Offset: 0x001709F7
		internal override InternalMemberEntry InternalMemberEntry
		{
			get
			{
				return this._internalReferenceEntry;
			}
		}

		/// <summary>
		/// The <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry`1" /> to which this navigation property belongs.
		/// </summary>
		/// <value> An entry for the entity that owns this navigation property. </value>
		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x06005513 RID: 21779 RVA: 0x001727FF File Offset: 0x001709FF
		public override DbEntityEntry<TEntity> EntityEntry
		{
			get
			{
				return new DbEntityEntry<TEntity>(this._internalReferenceEntry.InternalEntityEntry);
			}
		}

		// Token: 0x0400229D RID: 8861
		private readonly InternalReferenceEntry _internalReferenceEntry;
	}
}
