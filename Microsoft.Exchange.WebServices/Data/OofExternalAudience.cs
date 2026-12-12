using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the external audience of an Out of Office notification.
	/// </summary>
	// Token: 0x02000224 RID: 548
	public enum OofExternalAudience
	{
		/// <summary>
		/// No external recipients should receive Out of Office notifications.
		/// </summary>
		// Token: 0x04000EF5 RID: 3829
		None,
		/// <summary>
		/// Only recipients that are in the user's Contacts frolder should receive Out of Office notifications.
		/// </summary>
		// Token: 0x04000EF6 RID: 3830
		Known,
		/// <summary>
		/// All recipients should receive Out of Office notifications.
		/// </summary>
		// Token: 0x04000EF7 RID: 3831
		All
	}
}
