using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the location for mailbox search.
	/// </summary>
	// Token: 0x02000219 RID: 537
	public enum MailboxSearchLocation
	{
		/// <summary>
		/// Primary only (Exchange 2013 or later).
		/// </summary>
		// Token: 0x04000E99 RID: 3737
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		PrimaryOnly,
		/// <summary>
		/// Archive only (Exchange 2013 or later).
		/// </summary>
		// Token: 0x04000E9A RID: 3738
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		ArchiveOnly,
		/// <summary>
		/// Both Primary and Archive (Exchange 2013 or later).
		/// </summary>
		// Token: 0x04000E9B RID: 3739
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		All
	}
}
