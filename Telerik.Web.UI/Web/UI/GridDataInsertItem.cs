using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The grid data item which will be used for inserting a records in the data souce.
	/// </summary>
	// Token: 0x0200113D RID: 4413
	public class GridDataInsertItem : GridDataItem, IGridInsertItem
	{
		// Token: 0x0600B3D2 RID: 46034 RVA: 0x00273E10 File Offset: 0x00272010
		public GridDataInsertItem(GridTableView ownerTableView)
			: base(ownerTableView, -1, -1, GridItemType.EditItem)
		{
		}

		/// <summary>
		/// Gets a value indicating whether the grid item is in edit mode at the
		/// moment.
		/// </summary>
		/// <example>
		/// Will locate the TextBox for Item in Edit mode:
		/// <code lang="CS" title="C#">
		/// if (e.Item is GridEditableItem &amp;&amp; e.Item.IsInEditMode)
		/// {
		/// TextBox txt = (e.Item as GridEditableItem)["SomeColumnName"].Controls[0] as TextBox;
		/// }
		/// </code>
		/// <code lang="VB" title="VB">
		/// If Typeof e.Item Is GridEditableItem And e.Item.IsInEditMode Then
		/// ...
		/// End If
		/// </code>
		/// </example>
		/// <value></value>
		// Token: 0x17003A1B RID: 14875
		// (get) Token: 0x0600B3D3 RID: 46035 RVA: 0x00273E1C File Offset: 0x0027201C
		public override bool IsInEditMode
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Sets the Item in edit mode. Requires Telerik RadGrid to rebind.
		/// </summary>
		/// <remarks>
		/// <para>
		/// If <see cref="P:Telerik.Web.UI.GridTableView.EditMode" /> is set to InPlace, the grid column
		/// editors will be displayed inline of this item.
		/// </para>
		/// <para>
		/// If <see cref="P:Telerik.Web.UI.GridTableView.EditMode" /> is set to EditForms, a new
		/// GridItem will be created, which will be child of this item
		/// (<strong>GridEditFormItem</strong>). The new item will hold the edit form.
		/// </para>
		/// </remarks>
		/// <example>
		/// We suggest using IsInEditMode instead of Edit to check whether an Item is in
		/// edit more or not.
		/// </example>
		/// <value></value>
		// Token: 0x17003A1C RID: 14876
		// (get) Token: 0x0600B3D4 RID: 46036 RVA: 0x00273E1F File Offset: 0x0027201F
		// (set) Token: 0x0600B3D5 RID: 46037 RVA: 0x00273E22 File Offset: 0x00272022
		public override bool Edit
		{
			get
			{
				return true;
			}
			set
			{
				if (!value)
				{
					base.OwnerTableView.IsItemInserted = false;
				}
			}
		}

		/// <summary>
		/// Gets a value indicating whether this item has child items - or items somehow
		/// related to this.
		/// </summary>
		/// <example>
		/// For example the <strong>GridDataItem</strong> has child
		/// <strong>NestedViewItem</strong> that holds the hierarchy tables when grid is
		/// rendering hierarchy.<br />
		/// <strong>GroupHeaderItems</strong> has the items with a group for children, and so
		/// on.
		/// <code lang="CS" title="C#">
		/// protected void RadGrid1_ItemCreated(object sender, GridItemEventArgs e)
		/// {
		/// if (e.Item is GridItem &amp;&amp; (e.Item as GridItem).HasChildItems == true)
		/// {
		/// Label1.Text = "has items";
		/// }
		/// }
		/// </code>
		/// <code lang="VB" title="VB">
		/// Protected Sub RadGrid1_ItemCreated(ByVal sender As Object, ByVal e As GridItemEventArgs)
		/// If (Typeof e.Item Is GridItem AndAlso CType(e.Item, GridItem).HasChildItems = True) Then
		/// Label1.Text = "has items"
		/// End If
		/// End Sub
		/// </code>
		/// </example>
		/// <value></value>
		// Token: 0x17003A1D RID: 14877
		// (get) Token: 0x0600B3D6 RID: 46038 RVA: 0x00273E33 File Offset: 0x00272033
		public override bool HasChildItems
		{
			get
			{
				return false;
			}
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
		// Token: 0x17003A1E RID: 14878
		// (get) Token: 0x0600B3D7 RID: 46039 RVA: 0x00273E36 File Offset: 0x00272036
		public override bool CanExpand
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// This method is not intended to be used directly from your code.
		/// </summary>
		/// <param name="columns"></param>
		/// <exclude />
		/// <excludetoc />
		// Token: 0x0600B3D8 RID: 46040 RVA: 0x00273E3C File Offset: 0x0027203C
		public override void Initialize(GridColumn[] columns)
		{
			base.Initialize(columns);
			if (base.OwnerTableView.OwnerGrid.ClientSettings.AllowKeyboardNavigation && base.OwnerTableView.OwnerGrid.ResolvedRenderMode != RenderMode.Mobile)
			{
				base.Attributes["onkeypress"] = string.Format("$find('{0}')._handlerKeyDownInInserItem(event);", base.OwnerTableView.ClientID);
			}
		}
	}
}
