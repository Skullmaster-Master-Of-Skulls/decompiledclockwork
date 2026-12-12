using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>A column type for the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control that is bound to a field in a data source. </summary>
	// Token: 0x0200037F RID: 895
	public class BoundColumn : DataGridColumn
	{
		/// <summary>Gets or sets the field name from the data source to bind to the <see cref="T:System.Web.UI.WebControls.BoundColumn" />.</summary>
		/// <returns>The name of the field to bind to the <see cref="T:System.Web.UI.WebControls.BoundColumn" />. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x06002992 RID: 10642 RVA: 0x00086594 File Offset: 0x00084794
		// (set) Token: 0x06002993 RID: 10643 RVA: 0x000865C1 File Offset: 0x000847C1
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("BoundColumn_DataField")]
		public virtual string DataField
		{
			get
			{
				object obj = base.ViewState["DataField"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["DataField"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets the string that specifies the display format for items in the column.</summary>
		/// <returns>A formatting string that specifies the display format of items in the column. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x06002994 RID: 10644 RVA: 0x000865DC File Offset: 0x000847DC
		// (set) Token: 0x06002995 RID: 10645 RVA: 0x00086609 File Offset: 0x00084809
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("BoundColumn_DataFormatString")]
		public virtual string DataFormatString
		{
			get
			{
				object obj = base.ViewState["DataFormatString"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["DataFormatString"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets a value that indicates whether the items in the <see cref="T:System.Web.UI.WebControls.BoundColumn" /> can be edited.</summary>
		/// <returns>
		///     <see langword="true" /> if the items in the <see cref="T:System.Web.UI.WebControls.BoundColumn" /> cannot be edited; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x06002996 RID: 10646 RVA: 0x00086624 File Offset: 0x00084824
		// (set) Token: 0x06002997 RID: 10647 RVA: 0x0008664D File Offset: 0x0008484D
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("BoundColumn_ReadOnly")]
		public virtual bool ReadOnly
		{
			get
			{
				object obj = base.ViewState["ReadOnly"];
				return obj != null && (bool)obj;
			}
			set
			{
				base.ViewState["ReadOnly"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Converts the specified value to the format indicated by the <see cref="P:System.Web.UI.WebControls.BoundColumn.DataFormatString" /> property.</summary>
		/// <param name="dataValue">The value to format. </param>
		/// <returns>The specified value converted to the format indicated by the <see cref="P:System.Web.UI.WebControls.BoundColumn.DataFormatString" /> property.</returns>
		// Token: 0x06002998 RID: 10648 RVA: 0x0008666C File Offset: 0x0008486C
		protected virtual string FormatDataValue(object dataValue)
		{
			string text = string.Empty;
			if (!DataBinder.IsNull(dataValue))
			{
				if (this.formatting.Length == 0)
				{
					text = dataValue.ToString();
				}
				else
				{
					text = string.Format(CultureInfo.CurrentCulture, this.formatting, new object[] { dataValue });
				}
			}
			return text;
		}

		/// <summary>Resets the <see cref="T:System.Web.UI.WebControls.BoundColumn" /> to its initial state.</summary>
		// Token: 0x06002999 RID: 10649 RVA: 0x000866B9 File Offset: 0x000848B9
		public override void Initialize()
		{
			base.Initialize();
			this.boundFieldDesc = null;
			this.boundFieldDescValid = false;
			this.boundField = this.DataField;
			this.formatting = this.DataFormatString;
		}

		/// <summary>Resets the specified cell in the <see cref="T:System.Web.UI.WebControls.BoundColumn" /> to its initial state.</summary>
		/// <param name="cell">A <see cref="T:System.Web.UI.WebControls.TableCell" /> object that represents the cell to reset. </param>
		/// <param name="columnIndex">The column number where the cell is located. </param>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> values. </param>
		// Token: 0x0600299A RID: 10650 RVA: 0x000866E8 File Offset: 0x000848E8
		public override void InitializeCell(TableCell cell, int columnIndex, ListItemType itemType)
		{
			base.InitializeCell(cell, columnIndex, itemType);
			Control control = null;
			Control control2 = null;
			switch (itemType)
			{
			case ListItemType.Header:
			case ListItemType.Footer:
				goto IL_005D;
			case ListItemType.Item:
			case ListItemType.AlternatingItem:
			case ListItemType.SelectedItem:
				break;
			case ListItemType.EditItem:
				if (!this.ReadOnly)
				{
					TextBox textBox = new TextBox();
					control = textBox;
					if (this.boundField.Length != 0)
					{
						control2 = textBox;
						goto IL_005D;
					}
					goto IL_005D;
				}
				break;
			default:
				goto IL_005D;
			}
			if (this.DataField.Length != 0)
			{
				control2 = cell;
			}
			IL_005D:
			if (control != null)
			{
				cell.Controls.Add(control);
			}
			if (control2 != null)
			{
				control2.DataBinding += this.OnDataBindColumn;
			}
		}

		// Token: 0x0600299B RID: 10651 RVA: 0x00086778 File Offset: 0x00084978
		private void OnDataBindColumn(object sender, EventArgs e)
		{
			Control control = (Control)sender;
			DataGridItem dataGridItem = (DataGridItem)control.NamingContainer;
			object dataItem = dataGridItem.DataItem;
			if (!this.boundFieldDescValid)
			{
				if (!this.boundField.Equals(BoundColumn.thisExpr))
				{
					this.boundFieldDesc = TypeDescriptor.GetProperties(dataItem).Find(this.boundField, true);
					if (this.boundFieldDesc == null && !base.DesignMode)
					{
						throw new HttpException(SR.GetString("Field_Not_Found", new object[] { this.boundField }));
					}
				}
				this.boundFieldDescValid = true;
			}
			object obj = dataItem;
			string text;
			if (this.boundFieldDesc == null && base.DesignMode)
			{
				text = SR.GetString("Sample_Databound_Text");
			}
			else
			{
				if (this.boundFieldDesc != null)
				{
					obj = this.boundFieldDesc.GetValue(dataItem);
				}
				text = this.FormatDataValue(obj);
			}
			if (control is TableCell)
			{
				if (text.Length == 0)
				{
					text = "&nbsp;";
				}
				((TableCell)control).Text = text;
				return;
			}
			((TextBox)control).Text = text;
		}

		/// <summary>Represents the string "!". This field is read-only.</summary>
		// Token: 0x04001E6B RID: 7787
		public static readonly string thisExpr = "!";

		// Token: 0x04001E6C RID: 7788
		private PropertyDescriptor boundFieldDesc;

		// Token: 0x04001E6D RID: 7789
		private bool boundFieldDescValid;

		// Token: 0x04001E6E RID: 7790
		private string boundField;

		// Token: 0x04001E6F RID: 7791
		private string formatting;
	}
}
