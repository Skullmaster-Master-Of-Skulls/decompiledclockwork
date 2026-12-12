using System;
using System.Collections;
using System.Data.Entity.Core.Metadata.Edm;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Entity.Core.Objects.DataClasses
{
	/// <summary>
	/// Represents one end of a relationship.
	/// </summary>
	// Token: 0x0200053A RID: 1338
	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix")]
	public interface IRelatedEnd
	{
		/// <summary>
		/// Gets or sets a value indicating whether the entity (for an <see cref="T:System.Data.Entity.Core.Objects.DataClasses.EntityReference" /> or all entities 
		/// in the collection (for an <see cref="T:System.Data.Entity.Core.Objects.DataClasses.EntityCollection`1" /> have been loaded from the database.
		/// </summary>
		/// <remarks>
		/// Loading the related entities from the database either using lazy-loading, as part of a query, or explicitly
		/// with one of the Load methods will set the IsLoaded flag to true.
		/// IsLoaded can be explicitly set to true to prevent the related entities from being lazy-loaded.
		/// This can be useful if the application has caused a subset of related entities to be loaded
		/// and wants to prevent any other entities from being loaded automatically.
		/// Note that explicit loading using <see cref="M:System.Data.Entity.Core.Objects.DataClasses.IRelatedEnd.Load" /> will load all related entities from the database
		/// regardless of whether or not IsLoaded is true.
		/// When any related entity is detached the IsLoaded flag is reset to false indicating that not all related entities
		/// are now loaded.
		/// </remarks>
		/// <value>
		/// True if all the related entities are loaded or the IsLoaded has been explicitly set to true; otherwise false.
		/// </value>
		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x060032F6 RID: 13046
		// (set) Token: 0x060032F7 RID: 13047
		bool IsLoaded { get; set; }

		/// <summary>Gets the name of the relationship in which this related end participates.</summary>
		/// <returns>
		/// The name of the relationship in which this <see cref="T:System.Data.Entity.Core.Objects.DataClasses.IRelatedEnd" /> is participating. The relationship name is not namespace qualified.
		/// </returns>
		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x060032F8 RID: 13048
		string RelationshipName { get; }

		/// <summary>Gets the role name at the source end of the relationship.</summary>
		/// <returns>The role name at the source end of the relationship.</returns>
		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x060032F9 RID: 13049
		string SourceRoleName { get; }

		/// <summary>Gets the role name at the target end of the relationship.</summary>
		/// <returns>The role name at the target end of the relationship.</returns>
		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x060032FA RID: 13050
		string TargetRoleName { get; }

		/// <summary>Returns a reference to the metadata for the related end.</summary>
		/// <returns>
		/// A <see cref="T:System.Data.Entity.Core.Metadata.Edm.RelationshipSet" /> object that contains metadata for the end of a relationship.
		/// </returns>
		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x060032FB RID: 13051
		RelationshipSet RelationshipSet { get; }

		/// <summary>Loads the related object or objects into this related end with the default merge option.</summary>
		// Token: 0x060032FC RID: 13052
		void Load();

		/// <summary>Asynchronously loads the related object or objects into this related end with the default merge option.</summary>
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
		// Token: 0x060032FD RID: 13053
		Task LoadAsync(CancellationToken cancellationToken);

		/// <summary>Loads the related object or objects into the related end with the specified merge option.</summary>
		/// <param name="mergeOption">
		/// The <see cref="T:System.Data.Entity.Core.Objects.MergeOption" /> to use when merging objects into an existing
		/// <see cref="T:System.Data.Entity.Core.Objects.DataClasses.EntityCollection`1" />.
		/// </param>
		// Token: 0x060032FE RID: 13054
		void Load(MergeOption mergeOption);

		/// <summary>Asynchronously loads the related object or objects into the related end with the specified merge option.</summary>
		/// <remarks>
		/// Multiple active operations on the same context instance are not supported.  Use 'await' to ensure
		/// that any asynchronous operations have completed before calling another method on this context.
		/// </remarks>
		/// <param name="mergeOption">
		/// The <see cref="T:System.Data.Entity.Core.Objects.MergeOption" /> to use when merging objects into an existing
		/// <see cref="T:System.Data.Entity.Core.Objects.DataClasses.EntityCollection`1" />.
		/// </param>
		/// <param name="cancellationToken">
		/// A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.
		/// </param>
		/// <returns>
		/// A task that represents the asynchronous operation.
		/// </returns>
		// Token: 0x060032FF RID: 13055
		Task LoadAsync(MergeOption mergeOption, CancellationToken cancellationToken);

		/// <summary>Adds an object to the related end.</summary>
		/// <param name="entity">
		/// An object to add to the collection.  entity  must implement
		/// <see cref="T:System.Data.Entity.Core.Objects.DataClasses.IEntityWithRelationships" />
		/// .
		/// </param>
		// Token: 0x06003300 RID: 13056
		void Add(IEntityWithRelationships entity);

		/// <summary>Adds an object to the related end.</summary>
		/// <param name="entity">An object to add to the collection.</param>
		// Token: 0x06003301 RID: 13057
		void Add(object entity);

		/// <summary>Removes an object from the collection of objects at the related end.</summary>
		/// <returns>
		/// true if  entity  was successfully removed, false if  entity  was not part of the
		/// <see cref="T:System.Data.Entity.Core.Objects.DataClasses.IRelatedEnd" />
		/// .
		/// </returns>
		/// <param name="entity">
		/// The object to remove from the collection.  entity  must implement
		/// <see cref="T:System.Data.Entity.Core.Objects.DataClasses.IEntityWithRelationships" />
		/// .
		/// </param>
		// Token: 0x06003302 RID: 13058
		bool Remove(IEntityWithRelationships entity);

		/// <summary>Removes an object from the collection of objects at the related end.</summary>
		/// <returns>
		/// true if  entity  was successfully removed; false if  entity  was not part of the
		/// <see cref="T:System.Data.Entity.Core.Objects.DataClasses.IRelatedEnd" />
		/// .
		/// </returns>
		/// <param name="entity">An object to remove from the collection.</param>
		// Token: 0x06003303 RID: 13059
		bool Remove(object entity);

		/// <summary>Defines a relationship between two attached objects.</summary>
		/// <param name="entity">
		/// The object being attached.  entity  must implement
		/// <see cref="T:System.Data.Entity.Core.Objects.DataClasses.IEntityWithRelationships" />
		/// .
		/// </param>
		// Token: 0x06003304 RID: 13060
		void Attach(IEntityWithRelationships entity);

		/// <summary>Defines a relationship between two attached objects.</summary>
		/// <param name="entity">The object being attached.</param>
		// Token: 0x06003305 RID: 13061
		void Attach(object entity);

		/// <summary>
		/// Returns an <see cref="T:System.Collections.IEnumerable" /> that represents the objects that belong to the related end.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerable" /> that represents the objects that belong to the related end.
		/// </returns>
		// Token: 0x06003306 RID: 13062
		IEnumerable CreateSourceQuery();

		/// <summary>
		/// Returns an <see cref="T:System.Collections.IEnumerator" /> that iterates through the collection of related objects.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerator" /> that iterates through the collection of related objects.
		/// </returns>
		// Token: 0x06003307 RID: 13063
		IEnumerator GetEnumerator();
	}
}
