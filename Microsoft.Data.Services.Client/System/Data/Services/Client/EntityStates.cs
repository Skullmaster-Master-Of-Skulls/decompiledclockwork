using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Describes the insert/update/delete state of an entity or link.
	/// </summary>
	/// <remarks>
	/// Deleting an inserted resource will detach it.
	/// After SaveChanges, deleted resources will become detached and Added &amp; Modified resources will become unchanged.
	/// </remarks>
	// Token: 0x0200011D RID: 285
	[Flags]
	public enum EntityStates
	{
		/// <summary>
		/// The resource is not tracked by the context.
		/// </summary>
		// Token: 0x0400057D RID: 1405
		Detached = 1,
		/// <summary>
		/// The resource is tracked by a context with no changes.
		/// </summary>
		// Token: 0x0400057E RID: 1406
		Unchanged = 2,
		/// <summary>
		/// The resource is tracked by a context for insert.
		/// </summary>
		// Token: 0x0400057F RID: 1407
		Added = 4,
		/// <summary>
		/// The resource is tracked by a context for deletion.
		/// </summary>
		// Token: 0x04000580 RID: 1408
		Deleted = 8,
		/// <summary>
		/// The resource is tracked by a context for update.
		/// </summary>
		// Token: 0x04000581 RID: 1409
		Modified = 16
	}
}
