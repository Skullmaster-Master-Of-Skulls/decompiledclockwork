using System;

namespace System.Data.Entity.Core.Objects.DataClasses
{
	/// <summary>
	/// Interface that a data class must implement if exposes relationships
	/// </summary>
	// Token: 0x0200053F RID: 1343
	public interface IEntityWithRelationships
	{
		/// <summary>Returns the relationship manager that manages relationships for an instance of an entity type.</summary>
		/// <remarks>
		/// Classes that expose relationships must implement this property
		/// by constructing and setting RelationshipManager in their constructor.
		/// The implementation of this property should use the static method RelationshipManager.Create
		/// to create a new RelationshipManager when needed. Once created, it is expected that this
		/// object will be stored on the entity and will be provided through this property.
		/// </remarks>
		/// <returns>
		/// The <see cref="T:System.Data.Entity.Core.Objects.DataClasses.RelationshipManager" /> for this entity.
		/// </returns>
		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x060033C5 RID: 13253
		RelationshipManager RelationshipManager { get; }
	}
}
