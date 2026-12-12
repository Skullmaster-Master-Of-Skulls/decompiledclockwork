using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.TreeView.TreeNodeCheckChanged" />, <see cref="E:System.Web.UI.WebControls.TreeView.TreeNodeCollapsed" />, <see cref="E:System.Web.UI.WebControls.TreeView.TreeNodeDataBound" />, <see cref="E:System.Web.UI.WebControls.TreeView.TreeNodeExpanded" />, and <see cref="E:System.Web.UI.WebControls.TreeView.TreeNodePopulate" /> events of the <see cref="T:System.Web.UI.WebControls.TreeView" /> control. This class cannot be inherited.</summary>
	// Token: 0x020004FD RID: 1277
	public sealed class TreeNodeEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.TreeNodeEventArgs" /> class using the specified <see cref="T:System.Web.UI.WebControls.TreeNode" /> object.</summary>
		/// <param name="node">A <see cref="T:System.Web.UI.WebControls.TreeNode" /> that represents the current node when the event is raised. </param>
		// Token: 0x0600400F RID: 16399 RVA: 0x000CEDD5 File Offset: 0x000CCFD5
		public TreeNodeEventArgs(TreeNode node)
		{
			this._node = node;
		}

		/// <summary>Gets the node that raised the event.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TreeNode" /> that represents the node that raised the event.</returns>
		// Token: 0x170012B9 RID: 4793
		// (get) Token: 0x06004010 RID: 16400 RVA: 0x000CEDE4 File Offset: 0x000CCFE4
		public TreeNode Node
		{
			get
			{
				return this._node;
			}
		}

		// Token: 0x04002467 RID: 9319
		private TreeNode _node;
	}
}
