using System;
using System.Collections.Generic;
using System.Data.Entity.Internal;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Instances of this class are returned from the Collection method of
	/// <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry`1" /> and allow operations such as loading to
	/// be performed on the an entity's collection navigation properties.
	/// </summary>
	/// <typeparam name="TEntity"> The type of the entity to which this property belongs. </typeparam>
	/// <typeparam name="TElement"> The type of the element in the collection of entities. </typeparam>
	// Token: 0x02000744 RID: 1860
	public class DbCollectionEntry<TEntity, TElement> : DbMemberEntry<TEntity, ICollection<TElement>> where TEntity : class
	{
		// Token: 0x0600542E RID: 21550 RVA: 0x00170B83 File Offset: 0x0016ED83
		internal static DbCollectionEntry<TEntity, TElement> Create(InternalCollectionEntry internalCollectionEntry)
		{
			return internalCollectionEntry.CreateDbCollectionEntry<TEntity, TElement>();
		}

		// Token: 0x0600542F RID: 21551 RVA: 0x00170B8B File Offset: 0x0016ED8B
		internal DbCollectionEntry(InternalCollectionEntry internalCollectionEntry)
		{
			this._internalCollectionEntry = internalCollectionEntry;
		}

		/// <summary>
		/// Gets the property name.
		/// </summary>
		/// <value> The property name. </value>
		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x06005430 RID: 21552 RVA: 0x00170B9A File Offset: 0x0016ED9A
		public override string Name
		{
			get
			{
				return this._internalCollectionEntry.Name;
			}
		}

		/// <summary>
		/// Gets or sets the current value of the navigation property.  The current value is
		/// the entity that the navigation property references.
		/// </summary>
		/// <value> The current value. </value>
		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x06005431 RID: 21553 RVA: 0x00170BA7 File Offset: 0x0016EDA7
		// (set) Token: 0x06005432 RID: 21554 RVA: 0x00170BB9 File Offset: 0x0016EDB9
		[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
		public override ICollection<TElement> CurrentValue
		{
			get
			{
				return (ICollection<TElement>)this._internalCollectionEntry.CurrentValue;
			}
			set
			{
				this._internalCollectionEntry.CurrentValue = value;
			}
		}

		/// <summary>
		/// Loads the collection of entities from the database.
		/// Note that entities that already exist in the context are not overwritten with values from the database.
		/// </summary>
		// Token: 0x06005433 RID: 21555 RVA: 0x00170BC7 File Offset: 0x0016EDC7
		public void Load()
		{
			this._internalCollectionEntry.Load();
		}

		/// <summary>
		/// Asynchronously loads the collection of entities from the database.
		/// Note that entities that already exist in the context are not overwritten with values from the database.
		/// </summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// </returns>
		// Token: 0x06005434 RID: 21556 RVA: 0x00170BD4 File Offset: 0x0016EDD4
		public Task LoadAsync()
		{
			return this.LoadAsync(CancellationToken.None);
		}

		/// <summary>
		/// Asynchronously loads the collection of entities from the database.
		/// Note that entities that already exist in the context are not overwritten with values from the database.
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
		// Token: 0x06005435 RID: 21557 RVA: 0x00170BE1 File Offset: 0x0016EDE1
		public Task LoadAsync(CancellationToken cancellationToken)
		{
			return this._internalCollectionEntry.LoadAsync(cancellationToken);
		}

		/// <summary>
		/// Gets or sets a value indicating whether all entities of this collection have been loaded from the database.
		/// </summary>
		/// <remarks>
		/// Loading the related entities from the database either using lazy-loading, as part of a query, or explicitly
		/// with one of the Load methods will set the IsLoaded flag to true.
		/// IsLoaded can be explicitly set to true to prevent the related entities of this collection from being lazy-loaded.
		/// This can be useful if the application has caused a subset of related entities to be loaded into this collection
		/// and wants to prevent any other entities from being loaded automatically.
		/// Note that explict loading using one of the Load methods will load all related entities from the database
		/// regardless of whether or not IsLoaded is true.
		/// When any related entity in the collection is detached the IsLoaded flag is reset to false indicating that the
		/// not all related entities are now loaded.
		/// </remarks>
		/// <value>
		/// <c>true</c> if all the related entities are loaded or the IsLoaded has been explicitly set to true; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06005436 RID: 21558 RVA: 0x00170BEF File Offset: 0x0016EDEF
		// (set) Token: 0x06005437 RID: 21559 RVA: 0x00170BFC File Offset: 0x0016EDFC
		public bool IsLoaded
		{
			get
			{
				return this._internalCollectionEntry.IsLoaded;
			}
			set
			{
				this._internalCollectionEntry.IsLoaded = value;
			}
		}

		/// <summary>
		/// Returns the query that would be used to load this collection from the database.
		/// The returned query can be modified using LINQ to perform filtering or operations in the database, such
		/// as counting the number of entities in the collection in the database without actually loading them.
		/// </summary>
		/// <returns> A query for the collection. </returns>
		// Token: 0x06005438 RID: 21560 RVA: 0x00170C0A File Offset: 0x0016EE0A
		public IQueryable<TElement> Query()
		{
			return (IQueryable<TElement>)this._internalCollectionEntry.Query();
		}

		/// <summary>
		/// Returns a new instance of the non-generic <see cref="T:System.Data.Entity.Infrastructure.DbCollectionEntry" /> class for
		/// the navigation property represented by this object.
		/// </summary>
		/// <param name="entry">The object representing the navigation property.</param>
		/// <returns> A non-generic version. </returns>
		// Token: 0x06005439 RID: 21561 RVA: 0x00170C1C File Offset: 0x0016EE1C
		[SuppressMessage("Microsoft.Usage", "CA2225:OperatorOverloadsHaveNamedAlternates", Justification = "Intentionally just implicit to reduce API clutter.")]
		public static implicit operator DbCollectionEntry(DbCollectionEntry<TEntity, TElement> entry)
		{
			return DbCollectionEntry.Create(entry._internalCollectionEntry);
		}

		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x0600543A RID: 21562 RVA: 0x00170C29 File Offset: 0x0016EE29
		internal override InternalMemberEntry InternalMemberEntry
		{
			get
			{
				return this._internalCollectionEntry;
			}
		}

		/// <summary>
		/// The <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry`1" /> to which this navigation property belongs.
		/// </summary>
		/// <value> An entry for the entity that owns this navigation property. </value>
		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x0600543B RID: 21563 RVA: 0x00170C31 File Offset: 0x0016EE31
		public override DbEntityEntry<TEntity> EntityEntry
		{
			get
			{
				return new DbEntityEntry<TEntity>(this._internalCollectionEntry.InternalEntityEntry);
			}
		}

		// Token: 0x04002275 RID: 8821
		private readonly InternalCollectionEntry _internalCollectionEntry;
	}
}
