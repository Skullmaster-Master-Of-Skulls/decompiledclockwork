using System;
using System.Data.Entity.Internal;
using System.Data.Entity.Resources;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// A non-generic version of the <see cref="T:System.Data.Entity.Infrastructure.DbReferenceEntry`2" /> class.
	/// </summary>
	// Token: 0x02000752 RID: 1874
	public class DbReferenceEntry : DbMemberEntry
	{
		// Token: 0x060054F8 RID: 21752 RVA: 0x001725FB File Offset: 0x001707FB
		internal static DbReferenceEntry Create(InternalReferenceEntry internalReferenceEntry)
		{
			return (DbReferenceEntry)internalReferenceEntry.CreateDbMemberEntry();
		}

		// Token: 0x060054F9 RID: 21753 RVA: 0x00172608 File Offset: 0x00170808
		internal DbReferenceEntry(InternalReferenceEntry internalReferenceEntry)
		{
			this._internalReferenceEntry = internalReferenceEntry;
		}

		/// <summary>
		/// Gets the property name.
		/// </summary>
		/// <value> The property name. </value>
		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x060054FA RID: 21754 RVA: 0x00172617 File Offset: 0x00170817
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
		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x060054FB RID: 21755 RVA: 0x00172624 File Offset: 0x00170824
		// (set) Token: 0x060054FC RID: 21756 RVA: 0x00172631 File Offset: 0x00170831
		public override object CurrentValue
		{
			get
			{
				return this._internalReferenceEntry.CurrentValue;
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
		// Token: 0x060054FD RID: 21757 RVA: 0x0017263F File Offset: 0x0017083F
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
		// Token: 0x060054FE RID: 21758 RVA: 0x0017264C File Offset: 0x0017084C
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
		// Token: 0x060054FF RID: 21759 RVA: 0x00172659 File Offset: 0x00170859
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
		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06005500 RID: 21760 RVA: 0x00172667 File Offset: 0x00170867
		// (set) Token: 0x06005501 RID: 21761 RVA: 0x00172674 File Offset: 0x00170874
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
		// Token: 0x06005502 RID: 21762 RVA: 0x00172682 File Offset: 0x00170882
		public IQueryable Query()
		{
			return this._internalReferenceEntry.Query();
		}

		/// <summary>
		/// The <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry" /> to which this navigation property belongs.
		/// </summary>
		/// <value> An entry for the entity that owns this navigation property. </value>
		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06005503 RID: 21763 RVA: 0x0017268F File Offset: 0x0017088F
		public override DbEntityEntry EntityEntry
		{
			get
			{
				return new DbEntityEntry(this._internalReferenceEntry.InternalEntityEntry);
			}
		}

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06005504 RID: 21764 RVA: 0x001726A1 File Offset: 0x001708A1
		internal override InternalMemberEntry InternalMemberEntry
		{
			get
			{
				return this._internalReferenceEntry;
			}
		}

		/// <summary>
		/// Returns the equivalent generic <see cref="T:System.Data.Entity.Infrastructure.DbReferenceEntry`2" /> object.
		/// </summary>
		/// <typeparam name="TEntity"> The type of entity on which the member is declared. </typeparam>
		/// <typeparam name="TProperty"> The type of the property. </typeparam>
		/// <returns> The equivalent generic object. </returns>
		// Token: 0x06005505 RID: 21765 RVA: 0x001726AC File Offset: 0x001708AC
		public new DbReferenceEntry<TEntity, TProperty> Cast<TEntity, TProperty>() where TEntity : class
		{
			MemberEntryMetadata entryMetadata = this._internalReferenceEntry.EntryMetadata;
			if (!typeof(TEntity).IsAssignableFrom(entryMetadata.DeclaringType) || !typeof(TProperty).IsAssignableFrom(entryMetadata.ElementType))
			{
				throw Error.DbMember_BadTypeForCast(typeof(DbReferenceEntry).Name, typeof(TEntity).Name, typeof(TProperty).Name, entryMetadata.DeclaringType.Name, entryMetadata.MemberType.Name);
			}
			return DbReferenceEntry<TEntity, TProperty>.Create(this._internalReferenceEntry);
		}

		// Token: 0x0400229C RID: 8860
		private readonly InternalReferenceEntry _internalReferenceEntry;
	}
}
