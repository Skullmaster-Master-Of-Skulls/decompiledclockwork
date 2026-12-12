using System;

namespace Telerik.Web.UI
{
	/// <summary>
	///             		Provides data for the <see cref="E:Telerik.Web.UI.RadTreeView.ContextMenuItemClick">ContextMenuItemClick</see>
	///             		event of the <see cref="T:Telerik.Web.UI.RadTreeView">RadTreeView</see> control. This class cannot be inherited. 
	/// </summary>
	/// <remarks>
	///             		<para>
	///             		The <see cref="E:Telerik.Web.UI.RadTreeView.ContextMenuItemClick">ContextMenuItemClick</see> event is raised
	///             		when an item in the <see cref="T:Telerik.Web.UI.RadTreeViewContextMenu">RadTreeViewContextMenu</see> of the
	///             		<see cref="T:Telerik.Web.UI.RadTreeView">RadTreeView</see> control is clicked.
	///             		</para>
	///             		<para>
	///             		A click on a <see cref="T:Telerik.Web.UI.RadTreeViewContextMenu">RadTreeViewContextMenu</see> item of the
	///             		<see cref="T:Telerik.Web.UI.RadTreeView">RadTreeView</see> makes a postback only if an event handler is attached
	///             		to the <see cref="E:Telerik.Web.UI.RadTreeView.ContextMenuItemClick">ContextMenuItemClick</see> event.
	///             		</para>
	///             </remarks>
	///             <example>
	///             		The following example demonstrates how to display information about the clicked item in the
	///             		<see cref="T:Telerik.Web.UI.RadTreeViewContextMenu">RadTreeViewContextMenu</see> shown after a right-click
	///             		on a <see cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</see>.
	/// <code lang="CS">
	///             		&lt;%@ Page Language="C#" AutoEventWireup="true" %&gt;
	///             		&lt;%@ Register TagPrefix="Telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %&gt;
	///
	///             		&lt;script runat="server"&gt;
	///             			void RadTreeView1_ContextMenuItemClick(object sender, RadTreeViewContextMenuEventArgs e)
	///             			{
	///             				lblInfo.Text = string.Format(@"You clicked on Menu Item {0}(""{1}"") of Node {2}(""{3}"")",
	///             					e.MenuItem.Index, e.MenuItem.Text, e.Node.Index, e.Node.Text);
	///             			}
	///             		&lt;/script&gt;
	///
	///             		&lt;html&gt;
	///             		&lt;body&gt;
	///             		&lt;form id="form1" runat="server"&gt;
	///             		&lt;Telerik:RadScriptManager ID="RadScriptManager1" runat="server"&gt;&lt;/Telerik:RadScriptManager&gt;
	///             		&lt;br /&gt;
	///             		&lt;asp:Label ID="lblInfo" style="border:solid 1px black; background-color:InfoBackground;font:normal 12px Courier New;" runat="server"&gt;Click on a context menu item to see the information for it.&lt;/asp:Label&gt;
	///             		&lt;br /&gt;
	///             		&lt;Telerik:RadTreeView ID="RadTreeView1" runat="server" OnContextMenuItemClick="RadTreeView1_ContextMenuItemClick"&gt;
	///             			&lt;ContextMenus&gt;
	///             				&lt;Telerik:RadTreeViewContextMenu ID="ContextMenu1"&gt;
	///             					&lt;Items&gt;
	///             						&lt;Telerik:RadMenuItem Text="Menu1Item1"&gt;&lt;/Telerik:RadMenuItem&gt;
	///             						&lt;Telerik:RadMenuItem Text="Menu1Item2"&gt;&lt;/Telerik:RadMenuItem&gt;
	///             					&lt;/Items&gt;
	///             				&lt;/Telerik:RadTreeViewContextMenu&gt;
	///             				&lt;Telerik:RadTreeViewContextMenu Skin="Outlook" ID="ContextMenu2"&gt;
	///             					&lt;Items&gt;
	///             						&lt;Telerik:RadMenuItem Text="Menu2Item1"&gt;&lt;/Telerik:RadMenuItem&gt;
	///             						&lt;Telerik:RadMenuItem Text="Menu2Item2"&gt;&lt;/Telerik:RadMenuItem&gt;
	///             					&lt;/Items&gt;
	///             				&lt;/Telerik:RadTreeViewContextMenu&gt;
	///             			&lt;/ContextMenus&gt;
	///             			&lt;Nodes&gt;
	///             				&lt;Telerik:RadTreeNode Text="Node1" ContextMenuID="ContextMenu2"&gt;
	///             					&lt;Nodes&gt;
	///             						&lt;Telerik:RadTreeNode Text="Node11" ContextMenuID="ContextMenu2"&gt;&lt;/Telerik:RadTreeNode&gt;
	///             						&lt;Telerik:RadTreeNode Text="Node12" ContextMenuID="ContextMenu2"&gt;&lt;/Telerik:RadTreeNode&gt;
	///             					&lt;/Nodes&gt;
	///             				&lt;/Telerik:RadTreeNode&gt;
	///             				&lt;Telerik:RadTreeNode Text="Node2" ContextMenuID="ContextMenu2"&gt;
	///             					&lt;Nodes&gt;
	///             						&lt;Telerik:RadTreeNode Text="Node21" ContextMenuID="ContextMenu2"&gt;&lt;/Telerik:RadTreeNode&gt;
	///             						&lt;Telerik:RadTreeNode Text="Node22" ContextMenuID="ContextMenu2"&gt;&lt;/Telerik:RadTreeNode&gt;
	///             					&lt;/Nodes&gt;
	///             				&lt;/Telerik:RadTreeNode&gt;
	///             			&lt;/Nodes&gt;
	///             		&lt;/Telerik:RadTreeView&gt;
	///
	///             		&lt;/form&gt;
	///             		&lt;/body&gt;
	///             		&lt;/html&gt;
	/// </code>
	/// <code lang="VB">
	///             		&lt;%@ Page Language="VB" AutoEventWireup="true" %&gt;
	///             		&lt;%@ Register TagPrefix="Telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %&gt;
	///
	///             		&lt;script runat="server"&gt;
	///             			Sub RadTreeView1_ContextMenuItemClick(ByVal sender as Object, ByVal e as RadTreeViewContextMenuEventArgs)
	///             				lblInfo.Text = String.Format("You clicked on Menu Item {0}(""{1}"") of Node {2}(""{3}"")", _
	///             		   e.MenuItem.Index, e.MenuItem.Text, e.Node.Index, e.Node.Text)
	///             			End Sub
	///             		&lt;/script&gt;
	///
	///             		&lt;html&gt;
	///             		&lt;body&gt;
	///             		&lt;form id="form1" runat="server"&gt;
	///             		&lt;Telerik:RadScriptManager ID="RadScriptManager1" runat="server"&gt;&lt;/Telerik:RadScriptManager&gt;
	///             		&lt;br /&gt;
	///             		&lt;asp:Label ID="lblInfo" style="border:solid 1px black; background-color:InfoBackground;font:normal 12px Courier New;" runat="server"&gt;Click on a context menu item to see the information for it.&lt;/asp:Label&gt;
	///             		&lt;br /&gt;
	///             		&lt;Telerik:RadTreeView ID="RadTreeView1" runat="server" OnContextMenuItemClick="RadTreeView1_ContextMenuItemClick"&gt;
	///             			&lt;ContextMenus&gt;
	///             				&lt;Telerik:RadTreeViewContextMenu ID="ContextMenu1"&gt;
	///             					&lt;Items&gt;
	///             						&lt;Telerik:RadMenuItem Text="Menu1Item1"&gt;&lt;/Telerik:RadMenuItem&gt;
	///             						&lt;Telerik:RadMenuItem Text="Menu1Item2"&gt;&lt;/Telerik:RadMenuItem&gt;
	///             					&lt;/Items&gt;
	///             				&lt;/Telerik:RadTreeViewContextMenu&gt;
	///             				&lt;Telerik:RadTreeViewContextMenu Skin="Outlook" ID="ContextMenu2"&gt;
	///             					&lt;Items&gt;
	///             						&lt;Telerik:RadMenuItem Text="Menu2Item1"&gt;&lt;/Telerik:RadMenuItem&gt;
	///             						&lt;Telerik:RadMenuItem Text="Menu2Item2"&gt;&lt;/Telerik:RadMenuItem&gt;
	///             					&lt;/Items&gt;
	///             				&lt;/Telerik:RadTreeViewContextMenu&gt;
	///             			&lt;/ContextMenus&gt;
	///             			&lt;Nodes&gt;
	///             				&lt;Telerik:RadTreeNode Text="Node1" ContextMenuID="ContextMenu2"&gt;
	///             					&lt;Nodes&gt;
	///             						&lt;Telerik:RadTreeNode Text="Node11" ContextMenuID="ContextMenu2"&gt;&lt;/Telerik:RadTreeNode&gt;
	///             						&lt;Telerik:RadTreeNode Text="Node12" ContextMenuID="ContextMenu2"&gt;&lt;/Telerik:RadTreeNode&gt;
	///             					&lt;/Nodes&gt;
	///             				&lt;/Telerik:RadTreeNode&gt;
	///             				&lt;Telerik:RadTreeNode Text="Node2" ContextMenuID="ContextMenu2"&gt;
	///             					&lt;Nodes&gt;
	///             						&lt;Telerik:RadTreeNode Text="Node21" ContextMenuID="ContextMenu2"&gt;&lt;/Telerik:RadTreeNode&gt;
	///             						&lt;Telerik:RadTreeNode Text="Node22" ContextMenuID="ContextMenu2"&gt;&lt;/Telerik:RadTreeNode&gt;
	///             					&lt;/Nodes&gt;
	///             				&lt;/Telerik:RadTreeNode&gt;
	///             			&lt;/Nodes&gt;
	///             		&lt;/Telerik:RadTreeView&gt;
	///
	///             		&lt;/form&gt;
	///             		&lt;/body&gt;
	///             		&lt;/html&gt;
	/// </code>
	///             </example>
	// Token: 0x02001A0F RID: 6671
	public sealed class RadSchedulerContextMenuEventArgs : EventArgs
	{
		/// <summary>
		///     Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadTreeViewContextMenuEventArgs">RadTreeViewContextMenuEventArgs</see> class.
		/// </summary>
		/// <param name="appointment">A <see cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</see> which represents a
		/// 	node in the <see cref="T:Telerik.Web.UI.RadTreeView">RadTreeView</see> control.
		/// </param>
		/// <param name="menuItem">A <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> which represents an
		/// 	item in the <see cref="T:Telerik.Web.UI.RadTreeViewContextMenu">RadTreeViewContextMenu</see> control.
		/// </param>
		// Token: 0x06010254 RID: 66132 RVA: 0x0039F9EE File Offset: 0x0039DBEE
		public RadSchedulerContextMenuEventArgs(Appointment appointment, RadMenuItem menuItem)
		{
			this._appointment = appointment;
			this._menuItem = menuItem;
		}

		/// <summary>
		///     Gets the referenced <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> in the
		///     <see cref="T:Telerik.Web.UI.RadTreeViewContextMenu">RadTreeViewContextMenu</see> control
		/// 	when the event is raised.
		/// </summary>
		/// <remarks>
		///     Use this property to programmatically access the item referenced in the
		///     <see cref="T:Telerik.Web.UI.RadTreeViewContextMenu">RadTreeViewContextMenu</see> when the event is raised.
		/// </remarks>
		// Token: 0x17004DF0 RID: 19952
		// (get) Token: 0x06010255 RID: 66133 RVA: 0x0039FA04 File Offset: 0x0039DC04
		public RadMenuItem MenuItem
		{
			get
			{
				return this._menuItem;
			}
		}

		/// <summary>
		///     Gets the referenced <see cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</see> in the
		///     <see cref="T:Telerik.Web.UI.RadTreeView">RadTreeView</see> control when the event is raised.
		/// </summary>
		/// <remarks>
		///     Use this property to programmatically access the item referenced in the
		///     <see cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</see> when the event is raised.
		/// </remarks>
		// Token: 0x17004DF1 RID: 19953
		// (get) Token: 0x06010256 RID: 66134 RVA: 0x0039FA0C File Offset: 0x0039DC0C
		public Appointment Appointment
		{
			get
			{
				return this._appointment;
			}
		}

		// Token: 0x04004912 RID: 18706
		private readonly RadMenuItem _menuItem;

		// Token: 0x04004913 RID: 18707
		private readonly Appointment _appointment;
	}
}
