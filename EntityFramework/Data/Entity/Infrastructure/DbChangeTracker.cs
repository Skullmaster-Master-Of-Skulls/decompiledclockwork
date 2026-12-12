using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity.Internal;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Returned by the ChangeTracker method of <see cref="T:System.Data.Entity.DbContext" /> to provide access to features of
	/// the context that are related to change tracking of entities.
	/// </summary>
	// Token: 0x02000740 RID: 1856
	public class DbChangeTracker
	{
		// Token: 0x060053FB RID: 21499 RVA: 0x00170846 File Offset: 0x0016EA46
		internal DbChangeTracker(InternalContext internalContext)
		{
			this._internalContext = internalContext;
		}

		/// <summary>
		/// Gets <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry" /> objects for all the entities tracked by this context.
		/// </summary>
		/// <returns> The entries. </returns>
		// Token: 0x060053FC RID: 21500 RVA: 0x00170868 File Offset: 0x0016EA68
		public IEnumerable<DbEntityEntry> Entries()
		{
			return from e in this._internalContext.GetStateEntries()
				select new DbEntityEntry(new InternalEntityEntry(this._internalContext, e));
		}

		/// <summary>
		/// Gets <see cref="T:System.Data.Entity.Infrastructure.DbEntityEntry" /> objects for all the entities of the given type
		/// tracked by this context.
		/// </summary>
		/// <typeparam name="TEntity"> The type of the entity. </typeparam>
		/// <returns> The entries. </returns>
		// Token: 0x060053FD RID: 21501 RVA: 0x00170899 File Offset: 0x0016EA99
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public IEnumerable<DbEntityEntry<TEntity>> Entries<TEntity>() where TEntity : class
		{
			return from e in this._internalContext.GetStateEntries<TEntity>()
				select new DbEntityEntry<TEntity>(new InternalEntityEntry(this._internalContext, e));
		}

		/// <summary>
		/// Checks if the <see cref="T:System.Data.Entity.DbContext" /> is tracking any new, deleted, or changed entities or
		/// relationships that will be sent to the database if <see cref="M:System.Data.Entity.DbContext.SaveChanges" /> is called.
		/// </summary>
		/// <remarks>
		/// Functionally, calling this method is equivalent to checking if there are any entities or
		/// relationships in the Added, Updated, or Deleted state.
		/// Note that this method calls <see cref="M:System.Data.Entity.Infrastructure.DbChangeTracker.DetectChanges" /> unless
		/// <see cref="P:System.Data.Entity.Infrastructure.DbContextConfiguration.AutoDetectChangesEnabled" /> has been set to false.
		/// </remarks>
		/// <returns>
		/// True if underlying <see cref="T:System.Data.Entity.DbContext" /> have changes, else false.
		/// </returns>
		// Token: 0x060053FE RID: 21502 RVA: 0x001708B7 File Offset: 0x0016EAB7
		public bool HasChanges()
		{
			this._internalContext.DetectChanges(false);
			return this._internalContext.ObjectContext.ObjectStateManager.HasChanges();
		}

		/// <summary>
		/// Detects changes made to the properties and relationships of POCO entities.  Note that some types of
		/// entity (such as change tracking proxies and entities that derive from
		/// <see cref="T:System.Data.Entity.Core.Objects.DataClasses.EntityObject" />)
		/// report changes automatically and a call to DetectChanges is not normally needed for these types of entities.
		/// Also note that normally DetectChanges is called automatically by many of the methods of <see cref="T:System.Data.Entity.DbContext" />
		/// and its related classes such that it is rare that this method will need to be called explicitly.
		/// However, it may be desirable, usually for performance reasons, to turn off this automatic calling of
		/// DetectChanges using the AutoDetectChangesEnabled flag from <see cref="P:System.Data.Entity.DbContext.Configuration" />.
		/// </summary>
		// Token: 0x060053FF RID: 21503 RVA: 0x001708DA File Offset: 0x0016EADA
		public void DetectChanges()
		{
			this._internalContext.DetectChanges(true);
		}

		/// <inheritdoc />
		// Token: 0x06005400 RID: 21504 RVA: 0x001708E8 File Offset: 0x0016EAE8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06005401 RID: 21505 RVA: 0x001708F0 File Offset: 0x0016EAF0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06005402 RID: 21506 RVA: 0x001708F9 File Offset: 0x0016EAF9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>
		/// Gets the <see cref="T:System.Type" /> of the current instance.
		/// </summary>
		/// <returns>The exact runtime type of the current instance.</returns>
		// Token: 0x06005403 RID: 21507 RVA: 0x00170901 File Offset: 0x0016EB01
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x04002273 RID: 8819
		private readonly InternalContext _internalContext;
	}
}
