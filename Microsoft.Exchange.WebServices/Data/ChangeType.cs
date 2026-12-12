using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the type of change of a synchronization event.
	/// </summary>
	// Token: 0x020001EA RID: 490
	public enum ChangeType
	{
		/// <summary>
		/// An item or folder was created.
		/// </summary>
		// Token: 0x04000D4F RID: 3407
		Create,
		/// <summary>
		/// An item or folder was modified.
		/// </summary>
		// Token: 0x04000D50 RID: 3408
		Update,
		/// <summary>
		/// An item or folder was deleted.
		/// </summary>
		// Token: 0x04000D51 RID: 3409
		Delete,
		/// <summary>
		/// An item's IsRead flag was changed.
		/// </summary>
		// Token: 0x04000D52 RID: 3410
		ReadFlagChange
	}
}
