using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents deletion modes.
	/// </summary>
	// Token: 0x020001FE RID: 510
	public enum DeleteMode
	{
		/// <summary>
		/// The item or folder will be permanently deleted.
		/// </summary>
		// Token: 0x04000DBC RID: 3516
		HardDelete,
		/// <summary>
		/// The item or folder will be moved to the dumpster. Items and folders in the dumpster can be recovered.
		/// </summary>
		// Token: 0x04000DBD RID: 3517
		SoftDelete,
		/// <summary>
		/// The item or folder will be moved to the mailbox' Deleted Items folder.
		/// </summary>
		// Token: 0x04000DBE RID: 3518
		MoveToDeletedItems
	}
}
