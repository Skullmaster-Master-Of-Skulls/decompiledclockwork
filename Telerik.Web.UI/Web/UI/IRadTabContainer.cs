using System;

namespace Telerik.Web.UI
{
	/// <summary>
	///     Defines properties that tab containers (<see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see>,
	///     <see cref="T:Telerik.Web.UI.RadTab">RadTab</see>) should implement.
	/// </summary>
	// Token: 0x02000F14 RID: 3860
	public interface IRadTabContainer
	{
		/// <summary>
		/// Gets the parent <see cref="T:Telerik.Web.UI.IRadTabContainer">IRadTabContainer</see>.
		/// </summary>
		// Token: 0x17002E3A RID: 11834
		// (get) Token: 0x0600924D RID: 37453
		IRadTabContainer Owner { get; }

		/// <summary>
		/// Gets the collection of child tabs.
		/// </summary>
		/// <value>
		/// A <see cref="T:Telerik.Web.UI.RadTabCollection">RadTabCollection</see> which represents the child tabs of 
		/// the <see cref="T:Telerik.Web.UI.IRadTabContainer">IRadTabContainer</see>.
		/// </value>
		// Token: 0x17002E3B RID: 11835
		// (get) Token: 0x0600924E RID: 37454
		RadTabCollection Tabs { get; }

		/// <summary>
		/// 	Gets or sets the index of the selected child tab.
		/// </summary>
		/// <value>
		/// 	The zero based index of the selected tab. The default value is -1 (no child tab is selected).
		/// </value>
		/// <remarks>
		/// 	Use the <b>SelectedIndex</b> property to programmatically specify the selected
		/// 	child tab in a <b>IRadTabContainer</b> (<b>RadTabStrip</b> or <b>RadTab</b>). 
		/// 	To clear the selection set the <b>SelectedIndex</b> property to <c>-1</c>.
		/// </remarks>
		// Token: 0x17002E3C RID: 11836
		// (get) Token: 0x0600924F RID: 37455
		// (set) Token: 0x06009250 RID: 37456
		int SelectedIndex { get; set; }

		/// <summary>
		/// 	Gets the selected child tab.
		/// </summary>
		/// <value>
		/// 	Returns the child tab which is currently selected. If no tab is selected
		/// 	(the <see cref="P:Telerik.Web.UI.IRadTabContainer.SelectedIndex">SelectedIndex</see> property is <c>-1</c>) the <b>SelectedTab</b> 
		/// 	property will return <c>null</c> (<c>Nothing</c> in VB.NET).
		/// </value>
		// Token: 0x17002E3D RID: 11837
		// (get) Token: 0x06009251 RID: 37457
		RadTab SelectedTab { get; }

		/// <summary>
		/// 	Gets or sets a value indicating whether the children of the tab will be
		/// 	scrollable.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if the child tabs will be scrolled; otherwise
		/// 	<c>false</c>. The default value is <c>false</c>.
		/// </value>
		// Token: 0x17002E3E RID: 11838
		// (get) Token: 0x06009252 RID: 37458
		// (set) Token: 0x06009253 RID: 37459
		bool ScrollChildren { get; set; }

		/// <summary>
		/// 	Gets or sets a value indicating whether the tabstrip should scroll directly to
		/// 	the next tab.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if the tabstrip should scroll to the next (or previous) tab; otherwise <c>false</c>. 
		/// 	The default value is <c>false</c>.
		/// </value>
		// Token: 0x17002E3F RID: 11839
		// (get) Token: 0x06009254 RID: 37460
		// (set) Token: 0x06009255 RID: 37461
		bool PerTabScrolling { get; set; }

		/// <summary>The position of the scroll buttons with regards to the tab band.</summary>
		/// <remarks>
		///     This property is applicable when the
		///     <see cref="P:Telerik.Web.UI.IRadTabContainer.ScrollChildren">ScrollChildren</see> property is set to
		///     <c>true</c>; otherwise it is ignored.
		/// </remarks>
		/// <value>
		///     One of the <see cref="T:Telerik.Web.UI.TabStripScrollButtonsPosition">TabStripScrollButtonsPosition</see>
		///     enumeration values. The default value is <c>Right</c>.
		/// </value>
		// Token: 0x17002E40 RID: 11840
		// (get) Token: 0x06009256 RID: 37462
		// (set) Token: 0x06009257 RID: 37463
		TabStripScrollButtonsPosition ScrollButtonsPosition { get; set; }

		/// <summary>
		/// 	Gets or sets the position of the scrollable band of tabs relative to the
		/// 	beginning of the scrolling area.
		/// </summary>
		/// <remarks>
		///     This property is applicable when the
		///     <see cref="P:Telerik.Web.UI.IRadTabContainer.ScrollChildren">ScrollChildren</see> property is set to
		///     <strong>true</strong>; otherwise it is ignored.
		/// </remarks>
		/// <value>
		/// 	An integer specifying the initial scrolling position (measured in pixels). The default value is 0
		///     (no offset from the default scrolling position). Use negative values to move the tabs to the left.
		/// </value>
		// Token: 0x17002E41 RID: 11841
		// (get) Token: 0x06009258 RID: 37464
		// (set) Token: 0x06009259 RID: 37465
		int ScrollPosition { get; set; }
	}
}
