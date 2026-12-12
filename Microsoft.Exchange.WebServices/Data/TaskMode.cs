using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the modes of a Task.
	/// </summary>
	// Token: 0x02000249 RID: 585
	public enum TaskMode
	{
		/// <summary>
		/// The task is normal
		/// </summary>
		// Token: 0x040011E2 RID: 4578
		Normal,
		/// <summary>
		/// The task is a task assignment request
		/// </summary>
		// Token: 0x040011E3 RID: 4579
		Request,
		/// <summary>
		/// The task assignment request was accepted
		/// </summary>
		// Token: 0x040011E4 RID: 4580
		RequestAccepted,
		/// <summary>
		/// The task assignment request was declined
		/// </summary>
		// Token: 0x040011E5 RID: 4581
		RequestDeclined,
		/// <summary>
		/// The task has been updated
		/// </summary>
		// Token: 0x040011E6 RID: 4582
		Update,
		/// <summary>
		/// The task is self delegated
		/// </summary>
		// Token: 0x040011E7 RID: 4583
		SelfDelegated
	}
}
