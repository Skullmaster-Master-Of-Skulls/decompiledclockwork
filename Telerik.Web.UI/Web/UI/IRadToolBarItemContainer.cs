using System;

namespace Telerik.Web.UI
{
	/// <summary>
	///     Defines properties that toolbar item container (<see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see>)
	/// 	should implement
	/// </summary>
	// Token: 0x02000948 RID: 2376
	public interface IRadToolBarItemContainer : IControlItemContainer
	{
		/// <summary>Gets the collection of child items.</summary>
		/// <value>
		///     A <see cref="T:Telerik.Web.UI.RadToolBarItemCollection">RadToolBarItemCollection</see> that represents the child
		///     items.
		/// </value>
		/// <remarks>
		/// Use this property to retrieve the child items. You can also use it to
		/// programmatically add or remove items.
		/// </remarks>
		// Token: 0x17001DE8 RID: 7656
		// (get) Token: 0x06005A9B RID: 23195
		RadToolBarItemCollection Items { get; }
	}
}
