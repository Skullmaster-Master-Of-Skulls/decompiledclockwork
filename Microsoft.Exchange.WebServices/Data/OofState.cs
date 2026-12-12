using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines a user's Out of Office Assistant status.
	/// </summary>
	// Token: 0x02000225 RID: 549
	public enum OofState
	{
		/// <summary>
		/// The assistant is diabled.
		/// </summary>
		// Token: 0x04000EF9 RID: 3833
		Disabled,
		/// <summary>
		/// The assistant is enabled.
		/// </summary>
		// Token: 0x04000EFA RID: 3834
		Enabled,
		/// <summary>
		/// The assistant is scheduled.
		/// </summary>
		// Token: 0x04000EFB RID: 3835
		Scheduled
	}
}
