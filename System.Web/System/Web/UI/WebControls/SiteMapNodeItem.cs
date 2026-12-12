using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>The <see cref="T:System.Web.UI.WebControls.SiteMapNodeItem" /> class is used by the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control to functionally represent a <see cref="T:System.Web.SiteMapNode" />.</summary>
	// Token: 0x020004C9 RID: 1225
	[ToolboxItem(false)]
	public class SiteMapNodeItem : WebControl, INamingContainer, IDataItemContainer
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.SiteMapNodeItem" /> class, using the specified index and <see cref="T:System.Web.UI.WebControls.SiteMapNodeItemType" />.</summary>
		/// <param name="itemIndex">The index in the <see cref="P:System.Web.UI.Control.Controls" /> collection that the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control uses to track the <see cref="T:System.Web.UI.WebControls.SiteMapNodeItem" /> object. </param>
		/// <param name="itemType">The functional type of <see cref="T:System.Web.SiteMapNode" /> that this <see cref="T:System.Web.UI.WebControls.SiteMapNodeItem" /> represents. </param>
		// Token: 0x06003CE0 RID: 15584 RVA: 0x000C4C09 File Offset: 0x000C2E09
		public SiteMapNodeItem(int itemIndex, SiteMapNodeItemType itemType)
		{
			this._itemIndex = itemIndex;
			this._itemType = itemType;
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.SiteMapNode" /> object that the <see cref="T:System.Web.UI.WebControls.SiteMapNodeItem" /> represents.</summary>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> object that the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control uses to display a site navigation user interface.</returns>
		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x06003CE1 RID: 15585 RVA: 0x000C4C1F File Offset: 0x000C2E1F
		// (set) Token: 0x06003CE2 RID: 15586 RVA: 0x000C4C27 File Offset: 0x000C2E27
		public virtual SiteMapNode SiteMapNode
		{
			get
			{
				return this._siteMapNode;
			}
			set
			{
				this._siteMapNode = value;
			}
		}

		/// <summary>Retrieves the index that the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control uses to track and manage the <see cref="T:System.Web.UI.WebControls.SiteMapNodeItem" /> in its internal collections.</summary>
		/// <returns>An integer that represents the location of the <see cref="T:System.Web.UI.WebControls.SiteMapNodeItem" /> in the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control's internal collections.</returns>
		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x06003CE3 RID: 15587 RVA: 0x000C4C30 File Offset: 0x000C2E30
		public virtual int ItemIndex
		{
			get
			{
				return this._itemIndex;
			}
		}

		/// <summary>Retrieves the functional type of the <see cref="T:System.Web.UI.WebControls.SiteMapNodeItem" />.</summary>
		/// <returns>A member of the <see cref="T:System.Web.UI.WebControls.SiteMapNodeItemType" /> enumeration that indicates the functional role of the node item in the navigation path hierarchy.</returns>
		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x06003CE4 RID: 15588 RVA: 0x000C4C38 File Offset: 0x000C2E38
		public virtual SiteMapNodeItemType ItemType
		{
			get
			{
				return this._itemType;
			}
		}

		/// <summary>Sets the current <see cref="T:System.Web.UI.WebControls.SiteMapNodeItem" /><see cref="P:System.Web.UI.WebControls.SiteMapNodeItem.ItemType" /> property.</summary>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.SiteMapNodeItemType" /> values. </param>
		// Token: 0x06003CE5 RID: 15589 RVA: 0x000C4C40 File Offset: 0x000C2E40
		protected internal virtual void SetItemType(SiteMapNodeItemType itemType)
		{
			this._itemType = itemType;
		}

		/// <summary>Gets an object that is used in simplified data-binding operations.</summary>
		/// <returns>An object that represents the value to use when data-binding operations are performed.</returns>
		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x06003CE6 RID: 15590 RVA: 0x000C4C49 File Offset: 0x000C2E49
		object IDataItemContainer.DataItem
		{
			get
			{
				return this.SiteMapNode;
			}
		}

		/// <summary>Gets the index of the data item that is bound to the control.</summary>
		/// <returns>An integer that represents the location of the data item in the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control's internal collections.</returns>
		// Token: 0x170011C8 RID: 4552
		// (get) Token: 0x06003CE7 RID: 15591 RVA: 0x000C4C51 File Offset: 0x000C2E51
		int IDataItemContainer.DataItemIndex
		{
			get
			{
				return this.ItemIndex;
			}
		}

		/// <summary>Gets the position of the data item as displayed in the control.</summary>
		/// <returns>An integer that represents the location of the data item in the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control's internal collections.</returns>
		// Token: 0x170011C9 RID: 4553
		// (get) Token: 0x06003CE8 RID: 15592 RVA: 0x000C4C51 File Offset: 0x000C2E51
		int IDataItemContainer.DisplayIndex
		{
			get
			{
				return this.ItemIndex;
			}
		}

		// Token: 0x04002398 RID: 9112
		private int _itemIndex;

		// Token: 0x04002399 RID: 9113
		private SiteMapNodeItemType _itemType;

		// Token: 0x0400239A RID: 9114
		private SiteMapNode _siteMapNode;
	}
}
