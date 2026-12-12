using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// PrivilegedUserId BudgetType enum
	/// </summary>
	// Token: 0x020002A4 RID: 676
	internal enum PrivilegedUserIdBudgetType
	{
		/// <summary>
		/// Interactive, charge against a copy of target mailbox budget.
		/// </summary>
		// Token: 0x04001387 RID: 4999
		Default,
		/// <summary>
		/// Running as background load
		/// </summary>
		// Token: 0x04001388 RID: 5000
		RunningAsBackgroundLoad,
		/// <summary>
		/// Unthrottled budget.
		/// </summary>
		// Token: 0x04001389 RID: 5001
		Unthrottled
	}
}
