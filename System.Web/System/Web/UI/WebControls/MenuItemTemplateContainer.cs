using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a container that holds the contents of a templated menu item in a <see cref="T:System.Web.UI.WebControls.Menu" /> control.</summary>
	// Token: 0x0200046E RID: 1134
	public sealed class MenuItemTemplateContainer : Control, IDataItemContainer, INamingContainer
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.MenuItemTemplateContainer" /> class using the specified menu item index and menu item.</summary>
		/// <param name="itemIndex">The index of the menu item.</param>
		/// <param name="dataItem">The <see cref="T:System.Web.UI.WebControls.MenuItem" /> object associated with the container.</param>
		// Token: 0x060037D0 RID: 14288 RVA: 0x000B6169 File Offset: 0x000B4369
		public MenuItemTemplateContainer(int itemIndex, MenuItem dataItem)
		{
			this._itemIndex = itemIndex;
			this._dataItem = dataItem;
		}

		/// <summary>Gets or sets the menu item associated with the container.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.MenuItem" /> that represents the menu item associated with the container.</returns>
		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x060037D1 RID: 14289 RVA: 0x000B617F File Offset: 0x000B437F
		// (set) Token: 0x060037D2 RID: 14290 RVA: 0x000B6187 File Offset: 0x000B4387
		public object DataItem
		{
			get
			{
				return this._dataItem;
			}
			set
			{
				this._dataItem = value;
			}
		}

		/// <summary>Gets the index of the menu item associated with the container.</summary>
		/// <returns>The index of the menu item associated with the container.</returns>
		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x060037D3 RID: 14291 RVA: 0x000B6190 File Offset: 0x000B4390
		public int ItemIndex
		{
			get
			{
				return this._itemIndex;
			}
		}

		// Token: 0x060037D4 RID: 14292 RVA: 0x000B6198 File Offset: 0x000B4398
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			CommandEventArgs e2 = e as CommandEventArgs;
			if (e2 != null)
			{
				if (e2 is MenuEventArgs)
				{
					base.RaiseBubbleEvent(this, e2);
				}
				else
				{
					MenuEventArgs e3 = new MenuEventArgs((MenuItem)this._dataItem, source, e2);
					base.RaiseBubbleEvent(this, e3);
				}
				return true;
			}
			return false;
		}

		/// <summary>Gets the menu item associated with the container.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.MenuItem" /> object that represents the menu item associated with the container.</returns>
		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x060037D5 RID: 14293 RVA: 0x000B617F File Offset: 0x000B437F
		object IDataItemContainer.DataItem
		{
			get
			{
				return this._dataItem;
			}
		}

		/// <summary>Gets the index value of the <see cref="T:System.Web.UI.WebControls.MenuItem" /> object associated with the container.</summary>
		/// <returns>The index value of the <see cref="T:System.Web.UI.WebControls.MenuItem" /> object associated with the container.</returns>
		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x060037D6 RID: 14294 RVA: 0x000B61DF File Offset: 0x000B43DF
		int IDataItemContainer.DataItemIndex
		{
			get
			{
				return this.ItemIndex;
			}
		}

		/// <summary>Gets the index value of the menu item for the container.</summary>
		/// <returns>The index value of the menu item for the container.</returns>
		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x060037D7 RID: 14295 RVA: 0x000B61DF File Offset: 0x000B43DF
		int IDataItemContainer.DisplayIndex
		{
			get
			{
				return this.ItemIndex;
			}
		}

		// Token: 0x0400226A RID: 8810
		private int _itemIndex;

		// Token: 0x0400226B RID: 8811
		private object _dataItem;
	}
}
