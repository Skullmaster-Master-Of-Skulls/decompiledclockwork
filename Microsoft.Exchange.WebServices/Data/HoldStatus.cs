using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the hold status.
	/// </summary>
	// Token: 0x0200020F RID: 527
	public enum HoldStatus
	{
		/// <summary>
		/// Not on hold
		/// </summary>
		// Token: 0x04000E46 RID: 3654
		NotOnHold,
		/// <summary>
		/// Placing/removing hold is in-progress
		/// </summary>
		// Token: 0x04000E47 RID: 3655
		Pending,
		/// <summary>
		/// On hold
		/// </summary>
		// Token: 0x04000E48 RID: 3656
		OnHold,
		/// <summary>
		/// Some mailboxes are on hold and some are not
		/// </summary>
		// Token: 0x04000E49 RID: 3657
		PartialHold,
		/// <summary>
		/// The hold operation failed
		/// </summary>
		// Token: 0x04000E4A RID: 3658
		Failed
	}
}
