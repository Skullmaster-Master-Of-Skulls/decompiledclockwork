using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents an item in the <see cref="T:System.Web.UI.WebControls.Repeater" /> control.</summary>
	// Token: 0x020004B4 RID: 1204
	[ToolboxItem(false)]
	public class RepeaterItem : Control, IDataItemContainer, INamingContainer
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.RepeaterItem" /> class.</summary>
		/// <param name="itemIndex">The index of the item in the <see cref="T:System.Web.UI.WebControls.Repeater" /> control from the <see cref="P:System.Web.UI.WebControls.Repeater.Items" /> collection of the control. </param>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> values. </param>
		// Token: 0x06003C43 RID: 15427 RVA: 0x000C3531 File Offset: 0x000C1731
		public RepeaterItem(int itemIndex, ListItemType itemType)
		{
			this.itemIndex = itemIndex;
			this.itemType = itemType;
		}

		/// <summary>Gets or sets a data item associated with the <see cref="T:System.Web.UI.WebControls.RepeaterItem" /> object in the <see cref="T:System.Web.UI.WebControls.Repeater" /> control.</summary>
		/// <returns>A <see cref="T:System.Object" /> that represents a data item in the <see cref="T:System.Web.UI.WebControls.Repeater" /> control.</returns>
		// Token: 0x17001197 RID: 4503
		// (get) Token: 0x06003C44 RID: 15428 RVA: 0x000C3547 File Offset: 0x000C1747
		// (set) Token: 0x06003C45 RID: 15429 RVA: 0x000C354F File Offset: 0x000C174F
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

		/// <summary>Gets the index of the item in the <see cref="T:System.Web.UI.WebControls.Repeater" /> control from the <see cref="P:System.Web.UI.WebControls.Repeater.Items" /> collection of the control.</summary>
		/// <returns>The index of the item in the <see cref="T:System.Web.UI.WebControls.Repeater" /> control from the <see cref="P:System.Web.UI.WebControls.Repeater.Items" /> collection of the control.</returns>
		// Token: 0x17001198 RID: 4504
		// (get) Token: 0x06003C46 RID: 15430 RVA: 0x000C3558 File Offset: 0x000C1758
		public virtual int ItemIndex
		{
			get
			{
				return this.itemIndex;
			}
		}

		/// <summary>Gets the type of the item in the <see cref="T:System.Web.UI.WebControls.Repeater" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> values.</returns>
		// Token: 0x17001199 RID: 4505
		// (get) Token: 0x06003C47 RID: 15431 RVA: 0x000C3560 File Offset: 0x000C1760
		public virtual ListItemType ItemType
		{
			get
			{
				return this.itemType;
			}
		}

		/// <summary>Assigns any sources of the event and its information to the parent <see cref="T:System.Web.UI.WebControls.Repeater" /> control, if the <see cref="T:System.EventArgs" /> parameter is an instance of <see cref="T:System.Web.UI.WebControls.RepeaterCommandEventArgs" />.</summary>
		/// <param name="source">The source of the event. </param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		/// <returns>
		///     <see langword="true" /> if the event assigned to the parent was raised, otherwise <see langword="false" />.</returns>
		// Token: 0x06003C48 RID: 15432 RVA: 0x000C3568 File Offset: 0x000C1768
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			if (e is CommandEventArgs)
			{
				RepeaterCommandEventArgs e2 = new RepeaterCommandEventArgs(this, source, (CommandEventArgs)e);
				base.RaiseBubbleEvent(this, e2);
				return true;
			}
			return false;
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IDataItemContainer.DataItemIndex" />.</summary>
		/// <returns>An <see cref="P:System.Web.UI.WebControls.RepeaterItem.ItemIndex" /> property.</returns>
		// Token: 0x1700119A RID: 4506
		// (get) Token: 0x06003C49 RID: 15433 RVA: 0x000C3596 File Offset: 0x000C1796
		int IDataItemContainer.DataItemIndex
		{
			get
			{
				return this.ItemIndex;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IDataItemContainer.DisplayIndex" />.</summary>
		/// <returns>An <see cref="P:System.Web.UI.WebControls.RepeaterItem.ItemIndex" /> property.</returns>
		// Token: 0x1700119B RID: 4507
		// (get) Token: 0x06003C4A RID: 15434 RVA: 0x000C3596 File Offset: 0x000C1796
		int IDataItemContainer.DisplayIndex
		{
			get
			{
				return this.ItemIndex;
			}
		}

		// Token: 0x04002370 RID: 9072
		private int itemIndex;

		// Token: 0x04002371 RID: 9073
		private ListItemType itemType;

		// Token: 0x04002372 RID: 9074
		private object dataItem;
	}
}
