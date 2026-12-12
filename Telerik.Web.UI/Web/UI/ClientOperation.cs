using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	Represents an client-side operation (e.g. adding an item, removing an item, updating an item etc.)
	/// </summary>
	/// <typeparam name="T">The type of the item (e.g. <see cref="T:Telerik.Web.UI.RadTreeNode" />, <see cref="T:Telerik.Web.UI.RadMenuItem" />,
	/// 	<see cref="T:Telerik.Web.UI.RadComboBoxItem" />, <see cref="T:Telerik.Web.UI.RadToolBarItem" />, <see cref="T:Telerik.Web.UI.RadTab" />, <see cref="T:Telerik.Web.UI.RadPanelItem" />)
	/// </typeparam>
	// Token: 0x02001846 RID: 6214
	public class ClientOperation<T> where T : ControlItem
	{
		/// <summary>
		/// Returns the item (<see cref="T:Telerik.Web.UI.RadTreeNode" />, <see cref="T:Telerik.Web.UI.RadMenuItem" />,
		/// <see cref="T:Telerik.Web.UI.RadComboBoxItem" />, <see cref="T:Telerik.Web.UI.RadToolBarItem" />, <see cref="T:Telerik.Web.UI.RadTab" />, <see cref="T:Telerik.Web.UI.RadPanelItem" />)
		/// associated with this client operation.
		/// </summary>
		/// <remarks>
		/// When the <see cref="P:Telerik.Web.UI.ClientOperation`1.Type" /> of the operation is <see cref="F:Telerik.Web.UI.ClientOperationType.Clear" /> the Item property will
		/// return null (Nothing in VB.NET) in case the items of the control have been cleared.
		/// </remarks>
		// Token: 0x170048E5 RID: 18661
		// (get) Token: 0x0600F150 RID: 61776 RVA: 0x0036DB74 File Offset: 0x0036BD74
		// (set) Token: 0x0600F151 RID: 61777 RVA: 0x0036DB7C File Offset: 0x0036BD7C
		public T Item
		{
			get
			{
				return this._item;
			}
			internal set
			{
				this._item = value;
			}
		}

		/// <summary>
		/// Gets the type of the client operation
		/// </summary>
		/// <value>
		/// 	One of the <see cref="T:Telerik.Web.UI.ClientOperationType" /> enumeration values.
		/// </value>
		/// <remarks>
		/// 	If the Type property is equal to <see cref="F:Telerik.Web.UI.ClientOperationType.Update" /> the <see cref="T:Telerik.Web.UI.UpdateClientOperation`1" /> type will be used.
		/// </remarks>
		// Token: 0x170048E6 RID: 18662
		// (get) Token: 0x0600F152 RID: 61778 RVA: 0x0036DB85 File Offset: 0x0036BD85
		// (set) Token: 0x0600F153 RID: 61779 RVA: 0x0036DB8D File Offset: 0x0036BD8D
		public ClientOperationType Type
		{
			get
			{
				return this._type;
			}
			internal set
			{
				this._type = value;
			}
		}

		// Token: 0x0400456B RID: 17771
		private T _item;

		// Token: 0x0400456C RID: 17772
		private ClientOperationType _type;
	}
}
