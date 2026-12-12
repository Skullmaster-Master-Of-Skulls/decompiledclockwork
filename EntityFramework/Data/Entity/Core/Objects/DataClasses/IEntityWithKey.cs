using System;

namespace System.Data.Entity.Core.Objects.DataClasses
{
	/// <summary>
	/// Interface that defines an entity containing a key.
	/// </summary>
	// Token: 0x0200053D RID: 1341
	public interface IEntityWithKey
	{
		/// <summary>
		/// Gets or sets the <see cref="T:System.Data.Entity.Core.EntityKey" /> for instances of entity types that implement this interface.
		/// </summary>
		/// <remarks>
		/// If an object is being managed by a change tracker, it is expected that
		/// IEntityChangeTracker methods EntityMemberChanging and EntityMemberChanged will be
		/// used to report changes on EntityKey. This allows the change tracker to validate the
		/// EntityKey's new value and to verify if the change tracker is in a state where it can
		/// allow updates to the EntityKey.
		/// </remarks>
		/// <returns>
		/// The <see cref="T:System.Data.Entity.Core.EntityKey" /> for instances of entity types that implement this interface.
		/// </returns>
		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x060033C2 RID: 13250
		// (set) Token: 0x060033C3 RID: 13251
		EntityKey EntityKey { get; set; }
	}
}
