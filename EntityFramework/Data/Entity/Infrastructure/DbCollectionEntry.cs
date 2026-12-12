using System;
using System.Data.Entity.Internal;
using System.Data.Entity.Resources;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// A non-generic version of the <see cref="T:System.Data.Entity.Infrastructure.DbCollectionEntry`2" /> class.
	/// </summary>
	// Token: 0x02000742 RID: 1858
	public class DbCollectionEntry : DbMemberEntry
	{
		// Token: 0x06005413 RID: 21523 RVA: 0x001709E7 File Offset: 0x0016EBE7
		internal static DbCollectionEntry Create(InternalCollectionEntry internalCollectionEntry)
		{
			return (DbCollectionEntry)internalCollectionEntry.CreateDbMemberEntry();
		}

		// Token: 0x06005414 RID: 21524 RVA: 0x001709F4 File Offset: 0x0016EBF4
		internal DbCollectionEntry(InternalCollectionEntry internalCollectionEntry)
		{
			this._internalCollectionEntry = internalCollectionEntry;
		}

		/// <summary>
		/// Gets the property name.
		/// </summary>
		/// <value> The property name. </value>
		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x06005415 RID: 21525 RVA: 0x00170A03 File Offset: 0x0016EC03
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
		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06005416 RID: 21526 RVA: 0x00170A10 File Offset: 0x0016EC10
		// (set) Token: 0x06005417 RID: 21527 RVA: 0x00170A1D File Offset: 0x0016EC1D
		public override object CurrentValue
		{
			get
			{
				return this._internalCollectionEntry.CurrentValue;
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
		// Token: 0x06005418 RID: 21528 RVA: 0x00170A2B File Offset: 0x0016EC2B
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
		// Token: 0x06005419 RID: 21529 RVA: 0x00170A38 File Offset: 0x0016EC38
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
		// Token: 0x0600541A RID: 21530 RVA: 0x00170A45 File Offset: 0x0016EC45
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
		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x0600541B RID: 21531 RVA: 0x00170A53 File Offset: 0x0016EC53
		// (set) Token: 0x0600541C RID: 21532 RVA: 0x00170A60 File Offset: 0x0016EC60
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
		// Token: 0x0600541D RID: 21533 RVA: 0x00170A6E File Offset: 0x0016EC6E
		public IQueryable Query()
		{
			return this._internalCollectionEntry.Query();
		}

		/// <summary>
		/// The <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry" /> to which this navigation property belongs.
		/// </summary>
		/// <value> An entry for the entity that owns this navigation property. </value>
		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x0600541E RID: 21534 RVA: 0x00170A7B File Offset: 0x0016EC7B
		public override DbEntityEntry EntityEntry
		{
			get
			{
				return new DbEntityEntry(this._internalCollectionEntry.InternalEntityEntry);
			}
		}

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x0600541F RID: 21535 RVA: 0x00170A8D File Offset: 0x0016EC8D
		internal override InternalMemberEntry InternalMemberEntry
		{
			get
			{
				return this._internalCollectionEntry;
			}
		}

		/// <summary>
		/// Returns the equivalent generic <see cref="T:System.Data.Entity.Infrastructure.DbCollectionEntry`2" /> object.
		/// </summary>
		/// <typeparam name="TEntity"> The type of entity on which the member is declared. </typeparam>
		/// <typeparam name="TElement"> The type of the collection element. </typeparam>
		/// <returns> The equivalent generic object. </returns>
		// Token: 0x06005420 RID: 21536 RVA: 0x00170A98 File Offset: 0x0016EC98
		public new DbCollectionEntry<TEntity, TElement> Cast<TEntity, TElement>() where TEntity : class
		{
			MemberEntryMetadata entryMetadata = this._internalCollectionEntry.EntryMetadata;
			if (!typeof(TEntity).IsAssignableFrom(entryMetadata.DeclaringType) || !typeof(TElement).IsAssignableFrom(entryMetadata.ElementType))
			{
				throw Error.DbMember_BadTypeForCast(typeof(DbCollectionEntry).Name, typeof(TEntity).Name, typeof(TElement).Name, entryMetadata.DeclaringType.Name, entryMetadata.ElementType.Name);
			}
			return DbCollectionEntry<TEntity, TElement>.Create(this._internalCollectionEntry);
		}

		// Token: 0x04002274 RID: 8820
		private readonly InternalCollectionEntry _internalCollectionEntry;
	}
}
