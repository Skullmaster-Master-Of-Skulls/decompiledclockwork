using System;

namespace Telerik.Web.UI
{
	/// <summary>
	///     Defines properties that menu item containers (<see cref="T:Telerik.Web.UI.RadMenu">RadMenu</see>,
	///     <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see>) should implement
	/// </summary>
	// Token: 0x020005D4 RID: 1492
	public interface IRadMenuItemContainer
	{
		/// <summary>Gets the parent <see cref="T:Telerik.Web.UI.IRadMenuItemContainer">IRadMenuItemContainer</see>.</summary>
		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x060035C1 RID: 13761
		IRadMenuItemContainer Owner { get; }

		/// <summary>Gets the collection of child items.</summary>
		/// <value>
		///     A <see cref="T:Telerik.Web.UI.RadMenuItemCollection">RadMenuItemCollection</see> that represents the child
		///     items.
		/// </value>
		/// <remarks>
		/// Use this property to retrieve the child items. You can also use it to
		/// programmatically add or remove items.
		/// </remarks>
		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x060035C2 RID: 13762
		RadMenuItemCollection Items { get; }
	}
}
