using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the event or events to raise when a node in the <see cref="T:System.Web.UI.WebControls.TreeView" /> control is selected.</summary>
	// Token: 0x020004FF RID: 1279
	public enum TreeNodeSelectAction
	{
		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.TreeView.SelectedNodeChanged" /> event when a node is selected.</summary>
		// Token: 0x04002469 RID: 9321
		Select,
		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.TreeView.TreeNodeExpanded" /> event when a node is selected.</summary>
		// Token: 0x0400246A RID: 9322
		Expand,
		/// <summary>Raises both the <see cref="E:System.Web.UI.WebControls.TreeView.SelectedNodeChanged" /> and <see cref="E:System.Web.UI.WebControls.TreeView.TreeNodeExpanded" /> events when a node is selected.</summary>
		// Token: 0x0400246B RID: 9323
		SelectExpand,
		/// <summary>Raises no events when a node is selected.</summary>
		// Token: 0x0400246C RID: 9324
		None
	}
}
