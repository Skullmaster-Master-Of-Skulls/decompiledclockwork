using System;
using System.Web.UI.WebControls;

namespace Telerik.Web.UI
{
	/// <summary>
	///     It's an item, displaying input controls, which allows user to enter a filter values
	///     for each visible column in a GridTableView. By default the columns render a textbox
	///     and a button, displaying the filtering menu on click. This item is visible based on
	///     the settings of <see cref="P:Telerik.Web.UI.GridTableView.AllowFilteringByColumn" /> property.
	///     The items is displayed right under the header row of a GridTabelView.
	/// </summary>
	/// <seealso cref="!:grdSettingFilterTextBoxDimensions.html" cat="RadGrid Manual: How-To">Setting filter textbox dimensions/changing default filter image</seealso>
	/// <example>
	/// 	<code lang="VB" title="Access controls of FilteringMenuItem" description="Setting filter textbox dimensions/changing default filter image">
	/// Protected Sub RadGrid1_ItemCreated(sender As Object, e As GridItemEventArgs) Handles RadGrid1.ItemCreated
	///    If Typeof e.Item Is GridFilteringItem Then
	///       Dim filteringItem As GridFilteringItem = CType(e.Item, GridFilteringItem)
	///
	///       'set dimensions for the filter textbox 
	///       Dim box As TextBox = CType(filteringItem("ContactName").Controls(0), TextBox)
	///       box.Width = Unit.Pixel(30)
	///
	///       'set ImageUrl which points to your custom image
	///       Dim image As Image = CType(filteringItem("ContactName").Controls(1), Image)
	///      image.ImageUrl = "&lt;my_image_url&gt;"
	///    End If
	/// End Sub 'RadGrid1_ItemCreated
	///     </code>
	/// 	<code lang="CS" title="Access controls of FilteringMenuItem" description="Setting filter textbox dimensions/changing default filter image">
	/// Protected void RadGrid1_ItemCreated(Object sender, GridItemEventArgs e)
	/// {
	///          If (e.Item Is GridFilteringItem)
	///         {
	///             GridFilteringItem filteringItem = e.Item As GridFilteringItem;
	///
	///             //Set dimensions For the filter textbox 
	///             TextBox box = filteringItem["ContactName"].Controls[0] As TextBox;
	///             box.Width = Unit.Pixel(30);
	///
	///            //Set ImageUrl which points To your custom image
	///            Image image = filteringItem["ContactName"].Controls[1] As Image;
	///           image.ImageUrl = "&lt;my_image_url&gt;";
	///         }
	/// }
	///     </code>
	/// </example>
	// Token: 0x02001141 RID: 4417
	public class GridFilteringItem : GridItem
	{
		/// <exclude />
		/// <excludetoc />
		// Token: 0x0600B404 RID: 46084 RVA: 0x00275C33 File Offset: 0x00273E33
		public GridFilteringItem(GridTableView ownerTableView, int itemIndex, int dataSetIndex)
			: base(ownerTableView, itemIndex, dataSetIndex, GridItemType.FilteringItem)
		{
			this.Expanded = ownerTableView.IsFilterItemExpanded;
		}

		// Token: 0x0600B405 RID: 46085 RVA: 0x00275C4C File Offset: 0x00273E4C
		internal override void SetItemDecorator(GridItemDecorator newDecorator)
		{
			base.SetItemDecorator(new GridFilterItemDecorator(this));
		}

		// Token: 0x0600B406 RID: 46086 RVA: 0x00275C5A File Offset: 0x00273E5A
		protected override TableCell CreateCellObject()
		{
			return new GridTableCell();
		}

		/// <summary>
		/// Gets a value indicating whether the item can be "expanded" to show its child items
		/// </summary>
		/// <example>
		/// Shows whether an item can be "expanded" to show its child items
		/// <code lang="CS" title="C#">
		/// protected void RadGrid1_ItemCreated(object sender, GridItemEventArgs e)
		/// {
		/// if (e.Item is GridItem &amp;&amp; (e.Item as GridItem).CanExpand == true)
		/// {
		/// Label1.Text = "Item was expanded";
		/// }
		/// }
		/// </code>
		/// <code lang="VB" title="VB">
		/// Protected Sub RadGrid1_ItemCreated(ByVal sender As Object, ByVal e As GridItemEventArgs)
		/// If (Typeof e.Item Is GridItem AndAlso CType(e.Item, GridItem).CanExpand = True)
		/// Label1.Text = "Item was expanded"
		/// End If
		/// End Sub
		/// </code>
		/// </example>
		/// <value></value>
		// Token: 0x17003A2E RID: 14894
		// (get) Token: 0x0600B407 RID: 46087 RVA: 0x00275C61 File Offset: 0x00273E61
		public override bool CanExpand
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600B408 RID: 46088 RVA: 0x00275C64 File Offset: 0x00273E64
		protected override bool GetExpandedDefaultValue()
		{
			return true;
		}

		/// <summary>
		/// Gets or sets a value indicating whether the grid item is expanded or
		/// collapsed.
		/// </summary>
		/// <example>
		/// The example below sets all expanded items to collapsed
		/// <code lang="CS" title="C#">
		/// for(int i = 0; i &lt; RadGrid.Items.Count - 1;i++)
		/// if(RadGrid.Items[i].Expanded)
		/// {
		/// RadGrid.Items[i].Expanded = false;
		/// }
		/// </code>
		/// <code lang="VB" title="VB">
		/// Dim i As Integer
		/// For i = 0 To (RadGrid.Items.Count - 1) Step -1
		/// If RadGrid.Items(i).Expanded Then
		/// RadGrid.Items(i).Expanded = False
		/// End If
		/// Next i
		/// </code>
		/// </example>
		/// <value></value>
		// Token: 0x17003A2F RID: 14895
		// (get) Token: 0x0600B409 RID: 46089 RVA: 0x00275C67 File Offset: 0x00273E67
		// (set) Token: 0x0600B40A RID: 46090 RVA: 0x00275C6F File Offset: 0x00273E6F
		public override bool Expanded
		{
			get
			{
				return base.Expanded;
			}
			set
			{
				base.Expanded = value;
				base.OwnerTableView.IsFilterItemExpanded = value;
			}
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x17003A30 RID: 14896
		public TableCell this[string columnUniqueName]
		{
			get
			{
				GridColumn[] renderColumns = base.OwnerTableView.RenderColumns;
				int num = 0;
				bool flag = false;
				foreach (GridColumn gridColumn in renderColumns)
				{
					if (gridColumn.UniqueName.Trim().ToUpper() == columnUniqueName.Trim().ToUpper())
					{
						flag = true;
						break;
					}
					num++;
				}
				if (flag)
				{
					return this.Cells[num];
				}
				throw new GridException("Cannot find a cell bound to column name '" + columnUniqueName + "'");
			}
		}
	}
}
