using System;

namespace NLog.Targets
{
	/// <summary>
	/// The action to be taken when there are more connections then the max.
	/// </summary>
	// Token: 0x02000167 RID: 359
	public enum NetworkTargetConnectionsOverflowAction
	{
		/// <summary>
		/// Just allow it.
		/// </summary>
		// Token: 0x040003B1 RID: 945
		AllowNewConnnection,
		/// <summary>
		/// Discard the connection item.
		/// </summary>
		// Token: 0x040003B2 RID: 946
		DiscardMessage,
		/// <summary>
		/// Block until there's more room in the queue.
		/// </summary>
		// Token: 0x040003B3 RID: 947
		Block
	}
}
