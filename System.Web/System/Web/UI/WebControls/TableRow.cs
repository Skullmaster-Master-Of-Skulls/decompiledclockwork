using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a row in a <see cref="T:System.Web.UI.WebControls.Table" /> control.</summary>
	// Token: 0x020004EB RID: 1259
	[Bindable(false)]
	[DefaultProperty("Cells")]
	[ParseChildren(true, "Cells")]
	[ToolboxItem(false)]
	[Designer("System.Web.UI.Design.WebControls.PreviewControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class TableRow : WebControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.TableRow" /> class.</summary>
		// Token: 0x06003EC5 RID: 16069 RVA: 0x000C9ED0 File Offset: 0x000C80D0
		public TableRow()
			: base(HtmlTextWriterTag.Tr)
		{
			base.PreventAutoID();
		}

		/// <summary>Gets a collection of <see cref="T:System.Web.UI.WebControls.TableCell" /> objects that represent the cells of a row in a <see cref="T:System.Web.UI.WebControls.Table" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableCellCollection" /> object that represents a collection of cells from a row of a <see cref="T:System.Web.UI.WebControls.Table" /> control.</returns>
		// Token: 0x1700124C RID: 4684
		// (get) Token: 0x06003EC6 RID: 16070 RVA: 0x000C9EE0 File Offset: 0x000C80E0
		[MergableProperty(false)]
		[WebSysDescription("TableRow_Cells")]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public virtual TableCellCollection Cells
		{
			get
			{
				if (this.cells == null)
				{
					this.cells = new TableCellCollection(this);
				}
				return this.cells;
			}
		}

		/// <summary>Gets or sets the horizontal alignment of the contents in the row.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.HorizontalAlign" /> values. The default value is <see langword="NotSet" />.</returns>
		// Token: 0x1700124D RID: 4685
		// (get) Token: 0x06003EC7 RID: 16071 RVA: 0x000C9498 File Offset: 0x000C7698
		// (set) Token: 0x06003EC8 RID: 16072 RVA: 0x000C94B4 File Offset: 0x000C76B4
		[WebCategory("Layout")]
		[DefaultValue(HorizontalAlign.NotSet)]
		[WebSysDescription("TableItem_HorizontalAlign")]
		public virtual HorizontalAlign HorizontalAlign
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return HorizontalAlign.NotSet;
				}
				return ((TableItemStyle)base.ControlStyle).HorizontalAlign;
			}
			set
			{
				((TableItemStyle)base.ControlStyle).HorizontalAlign = value;
			}
		}

		/// <summary>Gets a value that indicates whether the control should set the <see langword="disabled" /> attribute of the rendered HTML element to "disabled" when the control's <see cref="P:System.Web.UI.WebControls.WebControl.IsEnabled" /> property is <see langword="false" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.UI.Control.RenderingCompatibility" /> property indicates an ASP.NET version lower than 4.0; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700124E RID: 4686
		// (get) Token: 0x06003EC9 RID: 16073 RVA: 0x00085070 File Offset: 0x00083270
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		/// <summary>Gets or sets the location for a <see cref="T:System.Web.UI.WebControls.TableRow" /> object in a <see cref="T:System.Web.UI.WebControls.Table" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableRowSection" /> value. The default is <see cref="F:System.Web.UI.WebControls.TableRowSection.TableBody" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="T:System.Web.UI.WebControls.TableRowSection" /> is not valid.</exception>
		// Token: 0x1700124F RID: 4687
		// (get) Token: 0x06003ECA RID: 16074 RVA: 0x000C9EFC File Offset: 0x000C80FC
		// (set) Token: 0x06003ECB RID: 16075 RVA: 0x000C9F28 File Offset: 0x000C8128
		[WebCategory("Accessibility")]
		[DefaultValue(TableRowSection.TableBody)]
		[WebSysDescription("TableRow_TableSection")]
		public virtual TableRowSection TableSection
		{
			get
			{
				object obj = this.ViewState["TableSection"];
				if (obj != null)
				{
					return (TableRowSection)obj;
				}
				return TableRowSection.TableBody;
			}
			set
			{
				if (value < TableRowSection.TableHeader || value > TableRowSection.TableFooter)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["TableSection"] = value;
				if (value != TableRowSection.TableBody)
				{
					Control parent = this.Parent;
					if (parent != null)
					{
						Table table = parent as Table;
						if (table != null)
						{
							table.HasRowSections = true;
						}
					}
				}
			}
		}

		/// <summary>Gets or sets the vertical alignment of the contents in the row.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.VerticalAlign" /> values. The default value is <see langword="NotSet" />.</returns>
		// Token: 0x17001250 RID: 4688
		// (get) Token: 0x06003ECC RID: 16076 RVA: 0x000C9545 File Offset: 0x000C7745
		// (set) Token: 0x06003ECD RID: 16077 RVA: 0x000C9561 File Offset: 0x000C7761
		[WebCategory("Layout")]
		[DefaultValue(VerticalAlign.NotSet)]
		[WebSysDescription("TableItem_VerticalAlign")]
		public virtual VerticalAlign VerticalAlign
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return VerticalAlign.NotSet;
				}
				return ((TableItemStyle)base.ControlStyle).VerticalAlign;
			}
			set
			{
				((TableItemStyle)base.ControlStyle).VerticalAlign = value;
			}
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object for the <see cref="T:System.Web.UI.WebControls.TableRow" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> object that specifies the style properties for the <see cref="T:System.Web.UI.WebControls.TableRow" /> control.The <see cref="M:System.Web.UI.WebControls.TableRow.CreateControlCollection" /> method is primarily of interest to control developers extending the functionality of the <see cref="T:System.Web.UI.WebControls.TableRow" /> control.</returns>
		// Token: 0x06003ECE RID: 16078 RVA: 0x000C972D File Offset: 0x000C792D
		protected override Style CreateControlStyle()
		{
			return new TableItemStyle(this.ViewState);
		}

		/// <summary>Creates a new <see cref="T:System.Web.UI.ControlCollection" /> object for the <see cref="T:System.Web.UI.WebControls.TableRow" /> control. </summary>
		/// <returns>A <see cref="T:System.Web.UI.ControlCollection" /> object that contains the <see cref="T:System.Web.UI.WebControls.TableRow" /> control's child server controls.</returns>
		// Token: 0x06003ECF RID: 16079 RVA: 0x000C9F7D File Offset: 0x000C817D
		protected override ControlCollection CreateControlCollection()
		{
			return new TableRow.CellControlCollection(this);
		}

		// Token: 0x04002417 RID: 9239
		private TableCellCollection cells;

		/// <summary>Represents a collection of <see cref="T:System.Web.UI.WebControls.TableCell" /> objects that are the cells of a <see cref="T:System.Web.UI.WebControls.TableRow" /> control. </summary>
		// Token: 0x020009C6 RID: 2502
		protected class CellControlCollection : ControlCollection
		{
			// Token: 0x06006C54 RID: 27732 RVA: 0x00061A10 File Offset: 0x0005FC10
			internal CellControlCollection(Control owner)
				: base(owner)
			{
			}

			/// <summary>Adds the specified <see cref="T:System.Web.UI.Control" /> object to the <see cref="T:System.Web.UI.WebControls.TableRow.CellControlCollection" /> collection.</summary>
			/// <param name="child">The <see cref="T:System.Web.UI.Control" /> to add to the <see cref="T:System.Web.UI.WebControls.TableRow.CellControlCollection" />. </param>
			/// <exception cref="T:System.ArgumentException">The added <see cref="T:System.Web.UI.Control" /> must be of the type <see cref="T:System.Web.UI.WebControls.TableCell" />. </exception>
			// Token: 0x06006C55 RID: 27733 RVA: 0x0018364C File Offset: 0x0018184C
			public override void Add(Control child)
			{
				if (child is TableCell)
				{
					base.Add(child);
					return;
				}
				throw new ArgumentException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
				{
					"TableRow",
					child.GetType().Name.ToString(CultureInfo.InvariantCulture)
				}));
			}

			/// <summary>Adds the specified <see cref="T:System.Web.UI.Control" /> object to the <see cref="T:System.Web.UI.WebControls.TableRow.CellControlCollection" /> collection. The new control is added to the array at the specified index location.</summary>
			/// <param name="index">The location in the array to add the child control. </param>
			/// <param name="child">The <see cref="T:System.Web.UI.Control" /> to add to the <see cref="T:System.Web.UI.WebControls.TableRow.CellControlCollection" />. </param>
			/// <exception cref="T:System.ArgumentException">The added <see cref="T:System.Web.UI.Control" /> must be of the type <see cref="T:System.Web.UI.WebControls.TableCell" />.</exception>
			// Token: 0x06006C56 RID: 27734 RVA: 0x001836A0 File Offset: 0x001818A0
			public override void AddAt(int index, Control child)
			{
				if (child is TableCell)
				{
					base.AddAt(index, child);
					return;
				}
				throw new ArgumentException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
				{
					"TableRow",
					child.GetType().Name.ToString(CultureInfo.InvariantCulture)
				}));
			}
		}
	}
}
