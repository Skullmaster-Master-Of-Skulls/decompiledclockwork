using System;
using System.ComponentModel;
using System.Web.UI.WebControls;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This column appears when row resizing is enabled. It provides an easy location 
	/// for users to click in order to resize the respective row. This column always 
	/// appears immediately before the first data column.
	/// </summary>
	// Token: 0x02001168 RID: 4456
	public class GridRowIndicatorColumn : GridColumn
	{
		/// <summary>
		/// Gets or Sets the text value which should be added to alt attribute of the filter control
		/// </summary>
		// Token: 0x17003ABA RID: 15034
		// (get) Token: 0x0600B5A1 RID: 46497 RVA: 0x00280180 File Offset: 0x0027E380
		// (set) Token: 0x0600B5A2 RID: 46498 RVA: 0x00280188 File Offset: 0x0027E388
		[DefaultValue("Filter RowIndicator column")]
		public override string FilterControlAltText
		{
			get
			{
				return base.FilterControlAltText;
			}
			set
			{
				base.FilterControlAltText = value;
			}
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x0600B5A3 RID: 46499 RVA: 0x00280191 File Offset: 0x0027E391
		public override void InitializeCell(TableCell cell, int columnIndex, GridItem inItem)
		{
			base.InitializeCell(cell, columnIndex, inItem);
			cell.Text = "&nbsp;";
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x0600B5A4 RID: 46500 RVA: 0x002801A8 File Offset: 0x0027E3A8
		public override GridColumn Clone()
		{
			GridRowIndicatorColumn gridRowIndicatorColumn = new GridRowIndicatorColumn();
			gridRowIndicatorColumn.CopyBaseProperties(this);
			return gridRowIndicatorColumn;
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x17003ABB RID: 15035
		// (get) Token: 0x0600B5A5 RID: 46501 RVA: 0x002801C3 File Offset: 0x0027E3C3
		// (set) Token: 0x0600B5A6 RID: 46502 RVA: 0x002801C6 File Offset: 0x0027E3C6
		[DefaultValue(false)]
		public override bool Groupable
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x17003ABC RID: 15036
		// (get) Token: 0x0600B5A7 RID: 46503 RVA: 0x002801C8 File Offset: 0x0027E3C8
		// (set) Token: 0x0600B5A8 RID: 46504 RVA: 0x002801CB File Offset: 0x0027E3CB
		[DefaultValue(false)]
		public override bool Reorderable
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x17003ABD RID: 15037
		// (get) Token: 0x0600B5A9 RID: 46505 RVA: 0x002801CD File Offset: 0x0027E3CD
		// (set) Token: 0x0600B5AA RID: 46506 RVA: 0x002801D5 File Offset: 0x0027E3D5
		[DefaultValue(false)]
		public override bool Resizable
		{
			get
			{
				return base.Resizable;
			}
			set
			{
				base.Resizable = value;
			}
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x17003ABE RID: 15038
		// (get) Token: 0x0600B5AB RID: 46507 RVA: 0x002801DE File Offset: 0x0027E3DE
		// (set) Token: 0x0600B5AC RID: 46508 RVA: 0x002801E6 File Offset: 0x0027E3E6
		[DefaultValue(true)]
		public override bool Visible
		{
			get
			{
				return base.Visible;
			}
			set
			{
				base.Visible = value;
			}
		}

		/// <summary>
		/// Each column in Telerik RadGrid has an <strong>UniqueName</strong>
		/// property (string). This property is assigned automatically by the designer (or the
		/// first time you want to access the columns if they are built dynamically).
		/// </summary>
		/// <remarks>
		/// <para>You can also set it explicitly, if you prefer. However, the automatic
		/// generation handles most of the cases. For example a
		/// <strong>GridBoundColumn</strong> with <strong>DataField</strong> 'ContactName'
		/// would generate an <strong>UniqueName</strong> of 'ContactName'.</para>
		/// <para>Additionally, there may be occasions when you will want to set the UniqueName
		/// explicitly. You can do so simply by specifying the custom name that you want to
		/// choose:</para>
		/// <div class="LanguageSpecific" name="Code_VB">
		/// <table class="CodeContainerTable" cellspacing="0" cellpadding="0" border="0">
		/// <tbody>
		/// <tr>
		/// <td nowrap="nowrap">
		/// <code class="Vb">
		/// <font size="2">&lt;radG:GridTemplateColumn<br /> UniqueName=<font class="string">"ColumnUniqueName"</font>&gt;<br />&lt;/radG:GridTemplateColumn&gt;</font>
		/// </code>
		/// </td>
		/// </tr>
		/// </tbody>
		/// </table>
		/// </div>
		/// </remarks>
		/// <example>
		/// <para>When you want to access a cell within a <strong>grid</strong> item, you
		/// should use the following code to obtain the right cell:</para>
		/// <para class="sourcecode">TableCell cell = gridDataItem["ColumnUniqueName"];</para>
		/// <para>or</para>
		/// <para class="sourcecode">gridDataItem["ColumnUniqueName"].Text =</para>
		/// <para>to access the <strong>Text</strong> property</para>
		/// <para>Using this property you can index objects of type
		/// <strong>%</strong>GridDataItem:GridDataItem% or
		/// <strong>%</strong>GridEditFormItem:GridEditFormItem% (or all descendants of
		/// <strong>%</strong>GridEditableItem:GridEditableItem% class)</para>
		/// <para>In events related to creating, binding or for commands in items, the event
		/// argument has a property <strong>Item</strong> to access the item that event is
		/// fired for. To get an instance of type <strong>GridDataItem</strong>, you should use
		/// the following:</para>
		/// <para class="sourcecode">//presume e is the event argument object<br />
		/// if (e.Item is GridDataItem)<br />
		/// {<br />
		/// GridDataItem gridDataItem = e.Item as GridDataItem;</para>
		/// </example>
		/// <value></value>
		// Token: 0x17003ABF RID: 15039
		// (get) Token: 0x0600B5AD RID: 46509 RVA: 0x002801EF File Offset: 0x0027E3EF
		// (set) Token: 0x0600B5AE RID: 46510 RVA: 0x002801F7 File Offset: 0x0027E3F7
		[DefaultValue("RowIndicator")]
		[NotifyParentProperty(true)]
		[Browsable(true)]
		public override string UniqueName
		{
			get
			{
				return base.UniqueName;
			}
			set
			{
				base.UniqueName = value;
			}
		}

		// Token: 0x0600B5AF RID: 46511 RVA: 0x00280200 File Offset: 0x0027E400
		protected override string GenerateUniqueName()
		{
			return base.GenerateUniqueNameBase("RowIndicator");
		}

		// Token: 0x0600B5B0 RID: 46512 RVA: 0x00280210 File Offset: 0x0027E410
		public override void Initialize()
		{
			base.Initialize();
			if (!base.Owner.IsDesignMode)
			{
				Unit unit = Unit.Pixel(20);
				if (base.Owner.OwnerGrid.ResolvedRenderMode == RenderMode.Mobile)
				{
					unit = Unit.Pixel(41);
				}
				this.HeaderStyle.Width = unit;
			}
		}
	}
}
