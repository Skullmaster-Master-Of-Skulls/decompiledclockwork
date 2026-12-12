using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the delegation state of a task.
	/// </summary>
	// Token: 0x02000248 RID: 584
	public enum TaskDelegationState
	{
		/// <summary>
		/// The task is not delegated
		/// </summary>
		// Token: 0x040011DD RID: 4573
		NoDelegation,
		/// <summary>
		/// The task's delegation state is unknown.
		/// </summary>
		// Token: 0x040011DE RID: 4574
		Unknown,
		/// <summary>
		/// The task was delegated and the delegation was accepted.
		/// </summary>
		// Token: 0x040011DF RID: 4575
		Accepted,
		/// <summary>
		/// The task was delegated but the delegation was declined.
		/// </summary>
		// Token: 0x040011E0 RID: 4576
		Declined
	}
}
