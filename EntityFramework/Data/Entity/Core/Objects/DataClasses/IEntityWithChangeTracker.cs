using System;

namespace System.Data.Entity.Core.Objects.DataClasses
{
	/// <summary>
	/// Minimum interface that a data class must implement in order to be managed by a change tracker.
	/// </summary>
	// Token: 0x0200053E RID: 1342
	public interface IEntityWithChangeTracker
	{
		/// <summary>
		/// Gets or sets the <see cref="T:System.Data.Entity.Core.Objects.DataClasses.IEntityChangeTracker" /> used to report changes.
		/// </summary>
		/// <param name="changeTracker">
		/// The <see cref="T:System.Data.Entity.Core.Objects.DataClasses.IEntityChangeTracker" /> used to report changes.
		/// </param>
		// Token: 0x060033C4 RID: 13252
		void SetChangeTracker(IEntityChangeTracker changeTracker);
	}
}
