using System;

namespace Telerik.Web.UI
{
	/// <summary>
	///     Defines properties that menu item containers (<see cref="T:Telerik.Web.UI.RadTreeView">RadTreeView</see>,
	///     <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see>) should implement
	/// </summary>
	// Token: 0x0200064A RID: 1610
	public interface IRadPanelItemContainer
	{
		/// <summary>Gets the parent <see cref="T:Telerik.Web.UI.IRadPanelItemContainer">IMenuItemContainer</see>.</summary>
		// Token: 0x17001359 RID: 4953
		// (get) Token: 0x06003AD7 RID: 15063
		IRadPanelItemContainer Owner { get; }

		/// <summary>Gets the collection of child items.</summary>
		/// <value>
		///     A <see cref="T:Telerik.Web.UI.RadPanelItemCollection">RadPanelItemCollection</see> that represents the child
		///     items.
		/// </value>
		/// <remarks>
		/// Use this property to retrieve the child items. You can also use it to
		/// programmatically add or remove items.
		/// </remarks>
		// Token: 0x1700135A RID: 4954
		// (get) Token: 0x06003AD8 RID: 15064
		RadPanelItemCollection Items { get; }
	}
}
