using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines how messages are disposed of in CreateItem and UpdateItem operations.
	/// </summary>
	// Token: 0x02000221 RID: 545
	public enum MessageDisposition
	{
		/// <summary>
		/// Messages are saved but not sent.
		/// </summary>
		// Token: 0x04000EE1 RID: 3809
		SaveOnly,
		/// <summary>
		/// Messages are sent and a copy is saved.
		/// </summary>
		// Token: 0x04000EE2 RID: 3810
		SendAndSaveCopy,
		/// <summary>
		/// Messages are sent but no copy is saved.
		/// </summary>
		// Token: 0x04000EE3 RID: 3811
		SendOnly
	}
}
