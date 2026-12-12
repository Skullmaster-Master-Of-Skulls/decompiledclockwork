using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the different node types (leaf, parent, and root) in the <see cref="T:System.Web.UI.WebControls.TreeView" /> control.</summary>
	// Token: 0x02000502 RID: 1282
	[Flags]
	public enum TreeNodeTypes
	{
		/// <summary>No nodes.</summary>
		// Token: 0x04002475 RID: 9333
		None = 0,
		/// <summary>A node with no parent node and one or more child nodes.</summary>
		// Token: 0x04002476 RID: 9334
		Root = 1,
		/// <summary>A node with a parent node and one or more child nodes.</summary>
		// Token: 0x04002477 RID: 9335
		Parent = 2,
		/// <summary>A node with no child nodes.</summary>
		// Token: 0x04002478 RID: 9336
		Leaf = 4,
		/// <summary>All nodes.</summary>
		// Token: 0x04002479 RID: 9337
		All = 7
	}
}
