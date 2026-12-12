using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity
{
	/// <summary>
	/// Describes the state of an entity.
	/// </summary>
	// Token: 0x020006B1 RID: 1713
	[Flags]
	[SuppressMessage("Microsoft.Naming", "CA1714:FlagsEnumsShouldHavePluralNames")]
	public enum EntityState
	{
		/// <summary>
		/// The entity is not being tracked by the context.
		/// An entity is in this state immediately after it has been created with the new operator
		/// or with one of the <see cref="T:System.Data.Entity.DbSet" /> Create methods.
		/// </summary>
		// Token: 0x0400192B RID: 6443
		Detached = 1,
		/// <summary>
		/// The entity is being tracked by the context and exists in the database, and its property
		/// values have not changed from the values in the database.
		/// </summary>
		// Token: 0x0400192C RID: 6444
		Unchanged = 2,
		/// <summary>
		/// The entity is being tracked by the context but does not yet exist in the database.
		/// </summary>
		// Token: 0x0400192D RID: 6445
		Added = 4,
		/// <summary>
		/// The entity is being tracked by the context and exists in the database, but has been marked
		/// for deletion from the database the next time SaveChanges is called.
		/// </summary>
		// Token: 0x0400192E RID: 6446
		Deleted = 8,
		/// <summary>
		/// The entity is being tracked by the context and exists in the database, and some or all of its
		/// property values have been modified.
		/// </summary>
		// Token: 0x0400192F RID: 6447
		Modified = 16
	}
}
