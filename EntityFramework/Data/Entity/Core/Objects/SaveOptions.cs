using System;

namespace System.Data.Entity.Core.Objects
{
	/// <summary>
	/// Flags used to modify behavior of ObjectContext.SaveChanges()
	/// </summary>
	// Token: 0x020005BB RID: 1467
	[Flags]
	public enum SaveOptions
	{
		/// <summary>
		/// Changes are saved without the DetectChanges or the AcceptAllChangesAfterSave methods being called.
		/// </summary>
		// Token: 0x0400163F RID: 5695
		None = 0,
		/// <summary>
		/// After changes are saved, the AcceptAllChangesAfterSave method is called, which resets change tracking in the ObjectStateManager.
		/// </summary>
		// Token: 0x04001640 RID: 5696
		AcceptAllChangesAfterSave = 1,
		/// <summary>
		/// Before changes are saved, the DetectChanges method is called to synchronize the property values of objects that are attached to the object context with data in the ObjectStateManager.
		/// </summary>
		// Token: 0x04001641 RID: 5697
		DetectChangesBeforeSave = 2
	}
}
