using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	Provides data for the <see cref="E:Telerik.Web.UI.RadTreeView.NodeClick" />, <see cref="E:Telerik.Web.UI.RadTreeView.NodeExpand" />,
	/// 	<see cref="E:Telerik.Web.UI.RadTreeView.NodeCheck" />, <see cref="E:Telerik.Web.UI.RadTreeView.NodeDataBound" />,
	/// 	<see cref="E:Telerik.Web.UI.RadTreeView.NodeCollapse" /> and <see cref="E:Telerik.Web.UI.RadTreeView.NodeCreated" />
	/// 	events of the <see cref="T:Telerik.Web.UI.RadTreeView" /> control.
	/// </summary>
	// Token: 0x02001B62 RID: 7010
	public class RadTreeNodeEventArgs : EventArgs
	{
		/// <summary>
		///    Gets the referenced node in the <see cref="T:Telerik.Web.UI.RadTreeView" /> control when the event is raised.
		/// </summary>
		/// <value>
		///     The referenced node in the <see cref="T:Telerik.Web.UI.RadTreeView" /> control when the event is raised.
		/// </value>
		/// <remarks>
		///     Use this property to programmatically access the node referenced in the <see cref="T:Telerik.Web.UI.RadTreeView" /> control when the event is raised.
		/// </remarks>
		// Token: 0x170052D4 RID: 21204
		// (get) Token: 0x06010F85 RID: 69509 RVA: 0x003C1463 File Offset: 0x003BF663
		// (set) Token: 0x06010F86 RID: 69510 RVA: 0x003C146B File Offset: 0x003BF66B
		public RadTreeNode Node
		{
			get
			{
				return this._node;
			}
			set
			{
				this._node = value;
			}
		}

		/// <summary>
		///     Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadTreeNodeEventArgs" /> class.
		/// </summary>
		/// <param name="node">
		///     A <see cref="T:Telerik.Web.UI.RadTreeNode" /> which represents a node in the <see cref="T:Telerik.Web.UI.RadTreeView" /> control.
		/// </param>
		// Token: 0x06010F87 RID: 69511 RVA: 0x003C1474 File Offset: 0x003BF674
		public RadTreeNodeEventArgs(RadTreeNode node)
		{
			this._node = node;
		}

		// Token: 0x04004BFA RID: 19450
		private RadTreeNode _node;
	}
}
