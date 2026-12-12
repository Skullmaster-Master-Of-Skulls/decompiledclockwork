using System;

namespace Telerik.Web.UI
{
	/// <summary>
	///             		Represents the method that handles the <see cref="E:Telerik.Web.UI.RadTreeView.ContextMenuItemClick">ContextMenuItemClick</see>
	///             		event of a <see cref="T:Telerik.Web.UI.RadTreeView">RadTreeView</see> control.
	/// </summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">A <see cref="T:Telerik.Web.UI.RadTreeViewContextMenuEventArgs">RadTreeViewContextMenuEventArgs</see>
	///             		that contains the event data.</param>
	///             	<remarks>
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
	/// </remarks>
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
	// Token: 0x02001A0E RID: 6670
	// (Invoke) Token: 0x06010251 RID: 66129
	public delegate void RadSchedulerContextMenuEventHandler(object sender, RadSchedulerContextMenuEventArgs e);
}
