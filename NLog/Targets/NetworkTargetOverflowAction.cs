using System;

namespace NLog.Targets
{
	/// <summary>
	/// Action that should be taken if the message overflows.
	/// </summary>
	// Token: 0x02000168 RID: 360
	public enum NetworkTargetOverflowAction
	{
		/// <summary>
		/// Report an error.
		/// </summary>
		// Token: 0x040003B5 RID: 949
		Error,
		/// <summary>
		/// Split the message into smaller pieces.
		/// </summary>
		// Token: 0x040003B6 RID: 950
		Split,
		/// <summary>
		/// Discard the entire message.
		/// </summary>
		// Token: 0x040003B7 RID: 951
		Discard
	}
}
