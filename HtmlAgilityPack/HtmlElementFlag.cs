using System;

namespace HtmlAgilityPack
{
	/// <summary>
	/// Flags that describe the behavior of an Element node.
	/// </summary>
	// Token: 0x0200000B RID: 11
	[Flags]
	public enum HtmlElementFlag
	{
		/// <summary>
		/// The node is a CDATA node.
		/// </summary>
		// Token: 0x04000049 RID: 73
		CData = 1,
		/// <summary>
		/// The node is empty. META or IMG are example of such nodes.
		/// </summary>
		// Token: 0x0400004A RID: 74
		Empty = 2,
		/// <summary>
		/// The node will automatically be closed during parsing.
		/// </summary>
		// Token: 0x0400004B RID: 75
		Closed = 4,
		/// <summary>
		/// The node can overlap.
		/// </summary>
		// Token: 0x0400004C RID: 76
		CanOverlap = 8
	}
}
