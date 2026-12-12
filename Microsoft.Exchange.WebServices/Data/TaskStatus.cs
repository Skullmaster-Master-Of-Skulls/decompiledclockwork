using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the execution status of a task.
	/// </summary>
	// Token: 0x0200024A RID: 586
	public enum TaskStatus
	{
		/// <summary>
		/// The execution of the task is not started.
		/// </summary>
		// Token: 0x040011E9 RID: 4585
		NotStarted,
		/// <summary>
		/// The execution of the task is in progress.
		/// </summary>
		// Token: 0x040011EA RID: 4586
		InProgress,
		/// <summary>
		/// The execution of the task is completed.
		/// </summary>
		// Token: 0x040011EB RID: 4587
		Completed,
		/// <summary>
		/// The execution of the task is waiting on others.
		/// </summary>
		// Token: 0x040011EC RID: 4588
		WaitingOnOthers,
		/// <summary>
		/// The execution of the task is deferred.
		/// </summary>
		// Token: 0x040011ED RID: 4589
		Deferred
	}
}
