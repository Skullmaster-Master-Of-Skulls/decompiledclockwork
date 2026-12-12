using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the effective user rights associated with an item or folder.
	/// </summary>
	// Token: 0x02000201 RID: 513
	[Flags]
	public enum EffectiveRights
	{
		/// <summary>
		/// The user has no acces right on the item or folder.
		/// </summary>
		// Token: 0x04000DCC RID: 3532
		None = 0,
		/// <summary>
		/// The user can create associated items (FAI)
		/// </summary>
		// Token: 0x04000DCD RID: 3533
		CreateAssociated = 1,
		/// <summary>
		/// The user can create items.
		/// </summary>
		// Token: 0x04000DCE RID: 3534
		CreateContents = 2,
		/// <summary>
		/// The user can create sub-folders.
		/// </summary>
		// Token: 0x04000DCF RID: 3535
		CreateHierarchy = 4,
		/// <summary>
		/// The user can delete items and/or folders.
		/// </summary>
		// Token: 0x04000DD0 RID: 3536
		Delete = 8,
		/// <summary>
		/// The user can modify the properties of items and/or folders.
		/// </summary>
		// Token: 0x04000DD1 RID: 3537
		Modify = 16,
		/// <summary>
		/// The user can read the contents of items.
		/// </summary>
		// Token: 0x04000DD2 RID: 3538
		Read = 32,
		/// <summary>
		/// The user can view private items.
		/// </summary>
		// Token: 0x04000DD3 RID: 3539
		ViewPrivateItems = 64
	}
}
