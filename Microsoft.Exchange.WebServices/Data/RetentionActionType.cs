using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the action of a retention policy tag.
	/// </summary>
	// Token: 0x02000233 RID: 563
	public enum RetentionActionType
	{
		/// <summary>
		/// Never tags (RetentionEnabled = false) do not have retention action in the FAI.
		/// </summary>
		// Token: 0x04000F58 RID: 3928
		None,
		/// <summary>
		/// Expired items will be moved to the Deleted Items folder.
		/// </summary>
		// Token: 0x04000F59 RID: 3929
		MoveToDeletedItems,
		/// <summary>
		/// Expired items will be moved to the organizational folder specified
		/// in the ExpirationDestination field.
		/// </summary>
		// Token: 0x04000F5A RID: 3930
		MoveToFolder,
		/// <summary>
		/// Expired items will be soft deleted.
		/// </summary>
		// Token: 0x04000F5B RID: 3931
		DeleteAndAllowRecovery,
		/// <summary>
		/// Expired items will be hard deleted.
		/// </summary>
		// Token: 0x04000F5C RID: 3932
		PermanentlyDelete,
		/// <summary>
		/// Expired items will be tagged as expired.
		/// </summary>
		// Token: 0x04000F5D RID: 3933
		MarkAsPastRetentionLimit,
		/// <summary>
		/// Expired items will be moved to the archive.
		/// </summary>
		// Token: 0x04000F5E RID: 3934
		MoveToArchive
	}
}
