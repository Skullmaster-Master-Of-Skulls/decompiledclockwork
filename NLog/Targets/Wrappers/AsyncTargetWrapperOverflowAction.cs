using System;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// The action to be taken when the queue overflows.
	/// </summary>
	// Token: 0x02000176 RID: 374
	public enum AsyncTargetWrapperOverflowAction
	{
		/// <summary>
		/// Grow the queue.
		/// </summary>
		// Token: 0x040003F7 RID: 1015
		Grow,
		/// <summary>
		/// Discard the overflowing item.
		/// </summary>
		// Token: 0x040003F8 RID: 1016
		Discard,
		/// <summary>
		/// Block until there's more room in the queue.
		/// </summary>
		// Token: 0x040003F9 RID: 1017
		Block
	}
}
