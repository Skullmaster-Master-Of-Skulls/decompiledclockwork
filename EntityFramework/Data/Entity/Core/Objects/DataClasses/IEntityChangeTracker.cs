using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Core.Objects.DataClasses
{
	/// <summary>
	/// This interface is implemented by a change tracker and is used by data classes to report changes
	/// </summary>
	// Token: 0x02000541 RID: 1345
	public interface IEntityChangeTracker
	{
		/// <summary>Notifies the change tracker of a pending change to a property of an entity type.</summary>
		/// <param name="entityMemberName">The name of the property that is changing.</param>
		// Token: 0x060033D4 RID: 13268
		void EntityMemberChanging(string entityMemberName);

		/// <summary>Notifies the change tracker that a property of an entity type has changed.</summary>
		/// <param name="entityMemberName">The name of the property that has changed.</param>
		// Token: 0x060033D5 RID: 13269
		void EntityMemberChanged(string entityMemberName);

		/// <summary>Notifies the change tracker of a pending change to a complex property.</summary>
		/// <param name="entityMemberName">The name of the top-level entity property that is changing.</param>
		/// <param name="complexObject">The complex type that contains the property that is changing.</param>
		/// <param name="complexObjectMemberName">The name of the property that is changing on complex type.</param>
		// Token: 0x060033D6 RID: 13270
		[SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "object")]
		void EntityComplexMemberChanging(string entityMemberName, object complexObject, string complexObjectMemberName);

		/// <summary>Notifies the change tracker that a property of a complex type has changed.</summary>
		/// <param name="entityMemberName">The name of the complex property of the entity type that has changed.</param>
		/// <param name="complexObject">The complex type that contains the property that changed.</param>
		/// <param name="complexObjectMemberName">The name of the property that changed on complex type.</param>
		// Token: 0x060033D7 RID: 13271
		[SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "object")]
		void EntityComplexMemberChanged(string entityMemberName, object complexObject, string complexObjectMemberName);

		/// <summary>Gets current state of a tracked object.</summary>
		/// <returns>
		/// An <see cref="T:System.Data.Entity.EntityState" /> that is the state of the tracked object.For more information, see Identity Resolution, State Managment, and Change Tracking and Tracking Changes in POCO Entities.
		/// </returns>
		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x060033D8 RID: 13272
		EntityState EntityState { get; }
	}
}
