using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines supported Id formats in ConvertId operations.
	/// </summary>
	// Token: 0x02000211 RID: 529
	public enum IdFormat
	{
		/// <summary>
		/// The EWS Id format used in Exchange 2007 RTM.
		/// </summary>
		// Token: 0x04000E71 RID: 3697
		EwsLegacyId,
		/// <summary>
		/// The EWS Id format used in Exchange 2007 SP1 and above.
		/// </summary>
		// Token: 0x04000E72 RID: 3698
		EwsId,
		/// <summary>
		/// The base64-encoded PR_ENTRYID property.
		/// </summary>
		// Token: 0x04000E73 RID: 3699
		EntryId,
		/// <summary>
		/// The hexadecimal representation  of the PR_ENTRYID property.
		/// </summary>
		// Token: 0x04000E74 RID: 3700
		HexEntryId,
		/// <summary>
		/// The Store Id format.
		/// </summary>
		// Token: 0x04000E75 RID: 3701
		StoreId,
		/// <summary>
		/// The Outlook Web Access Id format.
		/// </summary>
		// Token: 0x04000E76 RID: 3702
		OwaId
	}
}
