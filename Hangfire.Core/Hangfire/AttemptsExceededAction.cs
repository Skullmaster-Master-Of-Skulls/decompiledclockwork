using System;

namespace Hangfire
{
	/// <summary>
	/// Specifies a candidate state for a background job that will be chosen
	/// by the <see cref="T:Hangfire.AutomaticRetryAttribute" /> filter after exceeding
	/// the number of retry attempts.
	/// </summary>
	// Token: 0x0200000F RID: 15
	public enum AttemptsExceededAction
	{
		/// <summary>
		/// Background job will be moved to the <see cref="T:Hangfire.States.FailedState" />.
		/// </summary>
		// Token: 0x0400001C RID: 28
		Fail,
		/// <summary>
		/// Background job will be moved to the <see cref="T:Hangfire.States.DeletedState" />.
		/// </summary>
		// Token: 0x0400001D RID: 29
		Delete
	}
}
