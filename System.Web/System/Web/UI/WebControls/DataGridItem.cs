using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents an item (row) in a <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
	// Token: 0x020003BE RID: 958
	public class DataGridItem : TableRow, IDataItemContainer, INamingContainer
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DataGridItem" /> class.</summary>
		/// <param name="itemIndex">The index of the item from the <see cref="P:System.Web.UI.WebControls.DataGrid.Items" /> collection in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control. </param>
		/// <param name="dataSetIndex">The index number of the item, from the bound data source, that appears in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control. </param>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> values. </param>
		// Token: 0x06002E53 RID: 11859 RVA: 0x00097E7E File Offset: 0x0009607E
		public DataGridItem(int itemIndex, int dataSetIndex, ListItemType itemType)
		{
			this.itemIndex = itemIndex;
			this.dataSetIndex = dataSetIndex;
			this.itemType = itemType;
		}

		/// <summary>Gets or sets the data item represented by the <see cref="T:System.Web.UI.WebControls.DataGridItem" /> object in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>A <see cref="T:System.Object" /> that represents a data item in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</returns>
		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x06002E54 RID: 11860 RVA: 0x00097E9B File Offset: 0x0009609B
		// (set) Token: 0x06002E55 RID: 11861 RVA: 0x00097EA3 File Offset: 0x000960A3
		public virtual object DataItem
		{
			get
			{
				return this.dataItem;
			}
			set
			{
				this.dataItem = value;
			}
		}

		/// <summary>Gets the index of the <see cref="T:System.Web.UI.WebControls.DataGridItem" /> object from the bound data source.</summary>
		/// <returns>The index of the <see cref="T:System.Web.UI.WebControls.DataGridItem" /> from the bound data source.</returns>
		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06002E56 RID: 11862 RVA: 0x00097EAC File Offset: 0x000960AC
		public virtual int DataSetIndex
		{
			get
			{
				return this.dataSetIndex;
			}
		}

		/// <summary>Gets the index of the <see cref="T:System.Web.UI.WebControls.DataGridItem" /> object from the <see cref="P:System.Web.UI.WebControls.DataGrid.Items" /> collection of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>The index of the <see cref="T:System.Web.UI.WebControls.DataGridItem" /> from the <see cref="P:System.Web.UI.WebControls.DataGrid.Items" /> collection of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</returns>
		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06002E57 RID: 11863 RVA: 0x00097EB4 File Offset: 0x000960B4
		public virtual int ItemIndex
		{
			get
			{
				return this.itemIndex;
			}
		}

		/// <summary>Gets the type of the item represented by the <see cref="T:System.Web.UI.WebControls.DataGridItem" /> object in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> values.</returns>
		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06002E58 RID: 11864 RVA: 0x00097EBC File Offset: 0x000960BC
		public virtual ListItemType ItemType
		{
			get
			{
				return this.itemType;
			}
		}

		/// <summary>Used internally by the <see cref="T:System.Web.UI.WebControls.DataGridItem" /> class.</summary>
		/// <param name="source">The source of the event.</param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		/// <returns>
		///     <see langword="true" /> if the event has been canceled; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002E59 RID: 11865 RVA: 0x00097EC4 File Offset: 0x000960C4
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			if (e is CommandEventArgs)
			{
				DataGridCommandEventArgs e2 = new DataGridCommandEventArgs(this, source, (CommandEventArgs)e);
				base.RaiseBubbleEvent(this, e2);
				return true;
			}
			return false;
		}

		/// <summary>Used internally by the <see cref="T:System.Web.UI.WebControls.DataGridItem" /> class.</summary>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> values.</param>
		// Token: 0x06002E5A RID: 11866 RVA: 0x00097EF2 File Offset: 0x000960F2
		protected internal virtual void SetItemType(ListItemType itemType)
		{
			this.itemType = itemType;
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IDataItemContainer.DataItem" />.</summary>
		/// <returns>An object that represents a data item in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</returns>
		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06002E5B RID: 11867 RVA: 0x00097EFB File Offset: 0x000960FB
		object IDataItemContainer.DataItem
		{
			get
			{
				return this.DataItem;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IDataItemContainer.DataItemIndex" />.</summary>
		/// <returns>The index of the <see cref="T:System.Web.UI.WebControls.DataGridItem" /> from the bound data source.</returns>
		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06002E5C RID: 11868 RVA: 0x00097F03 File Offset: 0x00096103
		int IDataItemContainer.DataItemIndex
		{
			get
			{
				return this.DataSetIndex;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IDataItemContainer.DisplayIndex" />.</summary>
		/// <returns>The index of the <see cref="T:System.Web.UI.WebControls.DataGridItem" /> from the <see cref="P:System.Web.UI.WebControls.DataGrid.Items" /> collection of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</returns>
		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06002E5D RID: 11869 RVA: 0x00097F0B File Offset: 0x0009610B
		int IDataItemContainer.DisplayIndex
		{
			get
			{
				return this.ItemIndex;
			}
		}

		// Token: 0x04001FE8 RID: 8168
		private int itemIndex;

		// Token: 0x04001FE9 RID: 8169
		private int dataSetIndex;

		// Token: 0x04001FEA RID: 8170
		private ListItemType itemType;

		// Token: 0x04001FEB RID: 8171
		private object dataItem;
	}
}
