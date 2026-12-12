using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	Specifies the position at which the user has dragged and dropped the source node(s) with regards to the 
	/// 	destination node.
	/// </summary>
	// Token: 0x02001B60 RID: 7008
	public enum RadTreeViewDropPosition
	{
		/// <summary>
		/// The source node(s) is dropped over (onto) the destination node.
		/// </summary>
		// Token: 0x04004BF3 RID: 19443
		Over,
		/// <summary>
		/// The source node(s) is dropped above (before) the destination node.
		/// </summary>
		// Token: 0x04004BF4 RID: 19444
		Above,
		/// <summary>
		/// The source node(s) is dropped below (after) the destination node.
		/// </summary>
		// Token: 0x04004BF5 RID: 19445
		Below
	}
}
