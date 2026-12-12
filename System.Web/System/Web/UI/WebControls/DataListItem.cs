using System;
using System.Collections;
using System.ComponentModel;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents an item in a <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
	// Token: 0x020003CE RID: 974
	[ToolboxItem(false)]
	public class DataListItem : WebControl, IDataItemContainer, INamingContainer
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DataListItem" /> class.</summary>
		/// <param name="itemIndex">The index of the item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control from the <see cref="P:System.Web.UI.WebControls.DataList.Items" /> collection. </param>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> values. </param>
		// Token: 0x06002F14 RID: 12052 RVA: 0x00099E20 File Offset: 0x00098020
		public DataListItem(int itemIndex, ListItemType itemType)
		{
			this.itemIndex = itemIndex;
			this.itemType = itemType;
		}

		/// <summary>Gets or sets a data item associated with the <see cref="T:System.Web.UI.WebControls.DataListItem" /> object in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>An <see cref="T:System.Object" /> that represents a data item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</returns>
		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x06002F15 RID: 12053 RVA: 0x00099E36 File Offset: 0x00098036
		// (set) Token: 0x06002F16 RID: 12054 RVA: 0x00099E3E File Offset: 0x0009803E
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

		/// <summary>Gets the index of the <see cref="T:System.Web.UI.WebControls.DataListItem" /> object from the <see cref="P:System.Web.UI.WebControls.DataList.Items" /> collection of the control.</summary>
		/// <returns>The index of the <see cref="T:System.Web.UI.WebControls.DataListItem" /> object from the <see cref="P:System.Web.UI.WebControls.DataList.Items" /> collection.</returns>
		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x06002F17 RID: 12055 RVA: 0x00099E47 File Offset: 0x00098047
		public virtual int ItemIndex
		{
			get
			{
				return this.itemIndex;
			}
		}

		/// <summary>Gets the type of the item represented by the <see cref="T:System.Web.UI.WebControls.DataListItem" /> object in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> values.</returns>
		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x06002F18 RID: 12056 RVA: 0x00099E4F File Offset: 0x0009804F
		public virtual ListItemType ItemType
		{
			get
			{
				return this.itemType;
			}
		}

		/// <summary>Gets a value that indicates whether the control should set the <see langword="disabled" /> attribute of the rendered HTML element to "disabled" when the control's <see cref="P:System.Web.UI.WebControls.WebControl.IsEnabled" /> property is <see langword="false" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.UI.Control.RenderingCompatibility" /> property indicates an ASP.NET version lower than 4.0; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06002F19 RID: 12057 RVA: 0x00085070 File Offset: 0x00083270
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object for the <see cref="T:System.Web.UI.WebControls.DataListItem" /> control, which contains the style properties for the control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains the style properties of the control.</returns>
		// Token: 0x06002F1A RID: 12058 RVA: 0x00099E57 File Offset: 0x00098057
		protected override Style CreateControlStyle()
		{
			return new TableItemStyle();
		}

		/// <summary>Determines whether the event for the control is passed up the server control hierarchy.</summary>
		/// <param name="source">The source of the event.</param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		/// <returns>
		///     <see langword="true" /> if the event has been canceled; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002F1B RID: 12059 RVA: 0x00099E60 File Offset: 0x00098060
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			if (e is CommandEventArgs)
			{
				DataListCommandEventArgs e2 = new DataListCommandEventArgs(this, source, (CommandEventArgs)e);
				base.RaiseBubbleEvent(this, e2);
				return true;
			}
			return false;
		}

		/// <summary>Displays the <see cref="T:System.Web.UI.WebControls.DataListItem" /> object on the client.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> object that contains the output stream for rendering on the client. </param>
		/// <param name="extractRows">
		///       <see langword="true" /> to extract rows; otherwise <see langword="false" />. </param>
		/// <param name="tableLayout">
		///       <see langword="true" /> to display as a table; otherwise <see langword="false" />. </param>
		// Token: 0x06002F1C RID: 12060 RVA: 0x00099E90 File Offset: 0x00098090
		public virtual void RenderItem(HtmlTextWriter writer, bool extractRows, bool tableLayout)
		{
			HttpContext context = this.Context;
			if (context != null && context.TraceIsEnabled)
			{
				int bufferedLength = context.Response.GetBufferedLength();
				this.RenderItemInternal(writer, extractRows, tableLayout);
				int bufferedLength2 = context.Response.GetBufferedLength();
				context.Trace.AddControlSize(this.UniqueID, bufferedLength2 - bufferedLength);
				return;
			}
			this.RenderItemInternal(writer, extractRows, tableLayout);
		}

		// Token: 0x06002F1D RID: 12061 RVA: 0x00099EF0 File Offset: 0x000980F0
		private void RenderItemInternal(HtmlTextWriter writer, bool extractRows, bool tableLayout)
		{
			if (!extractRows)
			{
				if (tableLayout)
				{
					this.RenderContents(writer);
					return;
				}
				this.RenderControl(writer);
				return;
			}
			else
			{
				IEnumerator enumerator = this.Controls.GetEnumerator();
				Table table = null;
				bool flag = false;
				while (enumerator.MoveNext())
				{
					flag = true;
					Control control = (Control)enumerator.Current;
					if (control is Table)
					{
						table = (Table)control;
						break;
					}
				}
				if (table != null)
				{
					foreach (object obj in table.Rows)
					{
						TableRow tableRow = (TableRow)obj;
						tableRow.RenderControl(writer);
					}
					return;
				}
				if (flag)
				{
					throw new HttpException(SR.GetString("DataList_TemplateTableNotFound", new object[]
					{
						this.Parent.ID,
						this.itemType.ToString()
					}));
				}
				return;
			}
		}

		/// <summary>Sets the current <see cref="P:System.Web.UI.WebControls.DataListItem.ItemType" /> property for the <see cref="T:System.Web.UI.WebControls.DataListItem" /> control.</summary>
		/// <param name="itemType">A <see cref="T:System.Web.UI.WebControls.ListItemType" />  value.</param>
		// Token: 0x06002F1E RID: 12062 RVA: 0x00099FB9 File Offset: 0x000981B9
		protected internal virtual void SetItemType(ListItemType itemType)
		{
			this.itemType = itemType;
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IDataItemContainer.DataItem" />.</summary>
		/// <returns>An <see cref="T:System.Object" /> that represents the value to use when data-binding operations are performed.</returns>
		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06002F1F RID: 12063 RVA: 0x00099FC2 File Offset: 0x000981C2
		object IDataItemContainer.DataItem
		{
			get
			{
				return this.DataItem;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IDataItemContainer.DataItemIndex" />.</summary>
		/// <returns>An integer representing the index of the data item bound to a control.</returns>
		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06002F20 RID: 12064 RVA: 0x00099FCA File Offset: 0x000981CA
		int IDataItemContainer.DataItemIndex
		{
			get
			{
				return this.ItemIndex;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IDataItemContainer.DisplayIndex" />.</summary>
		/// <returns>An integer representing the position of the data item as displayed in a control.</returns>
		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x06002F21 RID: 12065 RVA: 0x00099FCA File Offset: 0x000981CA
		int IDataItemContainer.DisplayIndex
		{
			get
			{
				return this.ItemIndex;
			}
		}

		// Token: 0x04002021 RID: 8225
		private int itemIndex;

		// Token: 0x04002022 RID: 8226
		private ListItemType itemType;

		// Token: 0x04002023 RID: 8227
		private object dataItem;
	}
}
