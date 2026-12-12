using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines how meeting requests are sent to delegates.
	/// </summary>
	// Token: 0x0200021F RID: 543
	public enum MeetingRequestsDeliveryScope
	{
		/// <summary>
		/// Meeting requests are sent to delegates only.
		/// </summary>
		// Token: 0x04000ED4 RID: 3796
		DelegatesOnly,
		/// <summary>
		/// Meeting requests are sent to delegates and to the owner of the mailbox.
		/// </summary>
		// Token: 0x04000ED5 RID: 3797
		DelegatesAndMe,
		/// <summary>
		/// Meeting requests are sent to delegates and informational messages are sent to the owner of the mailbox.
		/// </summary>
		// Token: 0x04000ED6 RID: 3798
		DelegatesAndSendInformationToMe,
		/// <summary>
		/// Meeting requests are not sent to delegates.  This value is supported only for Exchange 2010 SP1 or later
		/// server versions.
		/// </summary>
		// Token: 0x04000ED7 RID: 3799
		[RequiredServerVersion(ExchangeVersion.Exchange2010_SP1)]
		NoForward
	}
}
