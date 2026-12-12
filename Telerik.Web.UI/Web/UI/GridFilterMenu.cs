using System;
using System.ComponentModel;

namespace Telerik.Web.UI
{
	/// <summary>Represents the filtering menu for Telerik RadGrid.</summary>
	// Token: 0x020011AC RID: 4524
	[ToolboxItem(false)]
	public class GridFilterMenu : GridContextMenu
	{
		/// <summary>
		/// Constructor for the filtering menu in RadGrid
		/// See <a href="http://docs.telerik.com/devtools/aspnet-ajax/controls/grid/columns/header-context-menu#using-header-context-menu-for-filtering">Using header context menu for filtering</a> topic for more information.
		/// </summary>
		// Token: 0x0600B9DA RID: 47578 RVA: 0x002940AF File Offset: 0x002922AF
		public GridFilterMenu()
			: this(null)
		{
		}

		/// <summary>
		/// Constructor for the filtering menu in RadGrid
		/// See <a href="http://docs.telerik.com/devtools/aspnet-ajax/controls/grid/columns/header-context-menu#using-header-context-menu-for-filtering">Using header context menu for filtering</a> topic for more information.
		/// </summary>
		/// <param name="ownerGrid">Owner RadGrid control</param>
		// Token: 0x0600B9DB RID: 47579 RVA: 0x002940B8 File Offset: 0x002922B8
		public GridFilterMenu(RadGrid ownerGrid)
		{
			this._ownerGrid = ownerGrid;
		}

		// Token: 0x04003120 RID: 12576
		private readonly RadGrid _ownerGrid;
	}
}
