using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Indicates the hierarchical order in which navigation nodes are rendered for site-navigation controls.</summary>
	// Token: 0x0200049E RID: 1182
	public enum PathDirection
	{
		/// <summary>Nodes are rendered in a hierarchical order from the top-most node to the current node, from left to right.</summary>
		// Token: 0x0400233D RID: 9021
		RootToCurrent,
		/// <summary>Nodes are rendered in a hierarchical order from the current node to the top-most node, from left to right.</summary>
		// Token: 0x0400233E RID: 9022
		CurrentToRoot
	}
}
