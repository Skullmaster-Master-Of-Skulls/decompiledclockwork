using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a column type for the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control that allows you to customize the layout of controls in the column.</summary>
	// Token: 0x020004F1 RID: 1265
	public class TemplateColumn : DataGridColumn
	{
		/// <summary>Gets or sets the template for displaying the item selected for editing in a <see cref="T:System.Web.UI.WebControls.TemplateColumn" /> object.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" />-implemented object that contains the template for displaying the item being edited in the <see cref="T:System.Web.UI.WebControls.TemplateColumn" />. The default value is <see langword="null" />, which indicates that this property is not set.</returns>
		// Token: 0x1700125E RID: 4702
		// (get) Token: 0x06003F01 RID: 16129 RVA: 0x000CA775 File Offset: 0x000C8975
		// (set) Token: 0x06003F02 RID: 16130 RVA: 0x000CA77D File Offset: 0x000C897D
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateColumn_EditItemTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DataGridItem))]
		public virtual ITemplate EditItemTemplate
		{
			get
			{
				return this.editItemTemplate;
			}
			set
			{
				this.editItemTemplate = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets the template for displaying the footer section of the <see cref="T:System.Web.UI.WebControls.TemplateColumn" /> object.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" />-implemented object that contains the template for displaying the footer section of the <see cref="T:System.Web.UI.WebControls.TemplateColumn" />. The default value is <see langword="null" />, which indicates that this property is not set.</returns>
		// Token: 0x1700125F RID: 4703
		// (get) Token: 0x06003F03 RID: 16131 RVA: 0x000CA78C File Offset: 0x000C898C
		// (set) Token: 0x06003F04 RID: 16132 RVA: 0x000CA794 File Offset: 0x000C8994
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateColumn_FooterTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DataGridItem))]
		public virtual ITemplate FooterTemplate
		{
			get
			{
				return this.footerTemplate;
			}
			set
			{
				this.footerTemplate = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets the template for displaying the heading section of the <see cref="T:System.Web.UI.WebControls.TemplateColumn" /> object.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" />-implemented object that contains the template for displaying the heading section of the <see cref="T:System.Web.UI.WebControls.TemplateColumn" />. The default value is <see langword="null" />, which indicates that this property is not set.</returns>
		// Token: 0x17001260 RID: 4704
		// (get) Token: 0x06003F05 RID: 16133 RVA: 0x000CA7A3 File Offset: 0x000C89A3
		// (set) Token: 0x06003F06 RID: 16134 RVA: 0x000CA7AB File Offset: 0x000C89AB
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateColumn_HeaderTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DataGridItem))]
		public virtual ITemplate HeaderTemplate
		{
			get
			{
				return this.headerTemplate;
			}
			set
			{
				this.headerTemplate = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets the template for displaying a data item in a <see cref="T:System.Web.UI.WebControls.TemplateColumn" /> object.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" />-implemented object that contains the template for displaying a data item in the <see cref="T:System.Web.UI.WebControls.TemplateColumn" />. The default value is <see langword="null" />, which indicates that this property is not set.</returns>
		// Token: 0x17001261 RID: 4705
		// (get) Token: 0x06003F07 RID: 16135 RVA: 0x000CA7BA File Offset: 0x000C89BA
		// (set) Token: 0x06003F08 RID: 16136 RVA: 0x000CA7C2 File Offset: 0x000C89C2
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateColumn_ItemTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DataGridItem))]
		public virtual ITemplate ItemTemplate
		{
			get
			{
				return this.itemTemplate;
			}
			set
			{
				this.itemTemplate = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Calls a <see cref="T:System.Web.UI.WebControls.TableCell" /> object's base class to initialize the instance and then applies a <see cref="T:System.Web.UI.WebControls.ListItemType" /> to the cell.</summary>
		/// <param name="cell">A <see cref="T:System.Web.UI.WebControls.TableCell" /> object that represents the cell to reset.</param>
		/// <param name="columnIndex">The column number where the cell is located.</param>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> values. </param>
		// Token: 0x06003F09 RID: 16137 RVA: 0x000CA7D4 File Offset: 0x000C89D4
		public override void InitializeCell(TableCell cell, int columnIndex, ListItemType itemType)
		{
			base.InitializeCell(cell, columnIndex, itemType);
			ITemplate template = null;
			switch (itemType)
			{
			case ListItemType.Header:
				template = this.headerTemplate;
				goto IL_0055;
			case ListItemType.Footer:
				template = this.footerTemplate;
				goto IL_0055;
			case ListItemType.Item:
			case ListItemType.AlternatingItem:
			case ListItemType.SelectedItem:
				break;
			case ListItemType.EditItem:
				if (this.editItemTemplate != null)
				{
					template = this.editItemTemplate;
					goto IL_0055;
				}
				break;
			default:
				goto IL_0055;
			}
			template = this.itemTemplate;
			IL_0055:
			if (template != null)
			{
				cell.Text = string.Empty;
				template.InstantiateIn(cell);
				return;
			}
			if (itemType == ListItemType.Item || itemType == ListItemType.AlternatingItem || itemType == ListItemType.SelectedItem || itemType == ListItemType.EditItem)
			{
				cell.Text = "&nbsp;";
			}
		}

		// Token: 0x04002424 RID: 9252
		private ITemplate headerTemplate;

		// Token: 0x04002425 RID: 9253
		private ITemplate footerTemplate;

		// Token: 0x04002426 RID: 9254
		private ITemplate itemTemplate;

		// Token: 0x04002427 RID: 9255
		private ITemplate editItemTemplate;
	}
}
