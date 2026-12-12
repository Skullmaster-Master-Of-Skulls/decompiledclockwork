using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>A column type for the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control that contains a user-defined button.</summary>
	// Token: 0x02000387 RID: 903
	public class ButtonColumn : DataGridColumn
	{
		/// <summary>Gets or sets the type of button to display in the <see cref="T:System.Web.UI.WebControls.ButtonColumn" /> object.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ButtonColumnType" /> values. The default is <see langword="LinkButton" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified column type is not one of the <see cref="T:System.Web.UI.WebControls.ButtonColumnType" /> values. </exception>
		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x06002A0C RID: 10764 RVA: 0x00087F2C File Offset: 0x0008612C
		// (set) Token: 0x06002A0D RID: 10765 RVA: 0x00087F55 File Offset: 0x00086155
		[WebCategory("Appearance")]
		[DefaultValue(ButtonColumnType.LinkButton)]
		[WebSysDescription("ButtonColumn_ButtonType")]
		public virtual ButtonColumnType ButtonType
		{
			get
			{
				object obj = base.ViewState["ButtonType"];
				if (obj != null)
				{
					return (ButtonColumnType)obj;
				}
				return ButtonColumnType.LinkButton;
			}
			set
			{
				if (value < ButtonColumnType.LinkButton || value > ButtonColumnType.PushButton)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["ButtonType"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets a value indicating whether validation is performed when a button in the <see cref="T:System.Web.UI.WebControls.ButtonColumn" /> object is clicked.</summary>
		/// <returns>
		///     <see langword="true" /> if validation is performed when a button in the <see cref="T:System.Web.UI.WebControls.ButtonColumn" /> is clicked; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x06002A0E RID: 10766 RVA: 0x00087F88 File Offset: 0x00086188
		// (set) Token: 0x06002A0F RID: 10767 RVA: 0x00087FB1 File Offset: 0x000861B1
		[DefaultValue(false)]
		[WebSysDescription("ButtonColumn_CausesValidation")]
		public virtual bool CausesValidation
		{
			get
			{
				object obj = base.ViewState["CausesValidation"];
				return obj != null && (bool)obj;
			}
			set
			{
				base.ViewState["CausesValidation"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets a string that represents the command to perform when a button in the <see cref="T:System.Web.UI.WebControls.ButtonColumn" /> object is clicked.</summary>
		/// <returns>A string that represents the command to perform when a button in the <see cref="T:System.Web.UI.WebControls.ButtonColumn" /> is clicked. The default is an empty string ("").</returns>
		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x06002A10 RID: 10768 RVA: 0x00087FD0 File Offset: 0x000861D0
		// (set) Token: 0x06002A11 RID: 10769 RVA: 0x00087FFD File Offset: 0x000861FD
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("WebControl_CommandName")]
		public virtual string CommandName
		{
			get
			{
				object obj = base.ViewState["CommandName"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["CommandName"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets the field name from a data source to bind to the <see cref="T:System.Web.UI.WebControls.ButtonColumn" /> object.</summary>
		/// <returns>The field name to bind to the <see cref="T:System.Web.UI.WebControls.ButtonColumn" />. The default is an empty string ("").</returns>
		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x06002A12 RID: 10770 RVA: 0x00088018 File Offset: 0x00086218
		// (set) Token: 0x06002A13 RID: 10771 RVA: 0x00088045 File Offset: 0x00086245
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("ButtonColumn_DataTextField")]
		public virtual string DataTextField
		{
			get
			{
				object obj = base.ViewState["DataTextField"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["DataTextField"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets the string that specifies the display format for the caption in each button.</summary>
		/// <returns>The string that specifies the display format for the caption in each button. The default is an empty string ("").</returns>
		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x06002A14 RID: 10772 RVA: 0x00088060 File Offset: 0x00086260
		// (set) Token: 0x06002A15 RID: 10773 RVA: 0x0008808D File Offset: 0x0008628D
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("ButtonColumn_DataTextFormatString")]
		public virtual string DataTextFormatString
		{
			get
			{
				object obj = base.ViewState["DataTextFormatString"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["DataTextFormatString"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets the caption that is displayed in the buttons of the <see cref="T:System.Web.UI.WebControls.ButtonColumn" /> object.</summary>
		/// <returns>The caption displayed in the buttons of the <see cref="T:System.Web.UI.WebControls.ButtonColumn" />. The default is an empty string ("").</returns>
		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x06002A16 RID: 10774 RVA: 0x000880A8 File Offset: 0x000862A8
		// (set) Token: 0x06002A17 RID: 10775 RVA: 0x000880D5 File Offset: 0x000862D5
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("ButtonColumn_Text")]
		public virtual string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["Text"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets the group of validation controls for which the <see cref="T:System.Web.UI.WebControls.ButtonColumn" /> object causes validation when it posts back to the server.</summary>
		/// <returns>The group of validation controls for which the <see cref="T:System.Web.UI.WebControls.ButtonColumn" /> object causes validation when it posts back to the server. The default is an empty string ("").</returns>
		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06002A18 RID: 10776 RVA: 0x000880F0 File Offset: 0x000862F0
		// (set) Token: 0x06002A19 RID: 10777 RVA: 0x0008811D File Offset: 0x0008631D
		[DefaultValue("")]
		[WebSysDescription("ButtonColumn_ValidationGroup")]
		public virtual string ValidationGroup
		{
			get
			{
				object obj = base.ViewState["ValidationGroup"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["ValidationGroup"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Converts the specified value to the format that is indicated by the <see cref="P:System.Web.UI.WebControls.ButtonColumn.DataTextFormatString" /> property.</summary>
		/// <param name="dataTextValue">The value to format. </param>
		/// <returns>The <paramref name="dataTextValue" /> converted to the format indicated by the <see cref="P:System.Web.UI.WebControls.ButtonColumn.DataTextFormatString" />.</returns>
		// Token: 0x06002A1A RID: 10778 RVA: 0x00088138 File Offset: 0x00086338
		protected virtual string FormatDataTextValue(object dataTextValue)
		{
			string text = string.Empty;
			if (!DataBinder.IsNull(dataTextValue))
			{
				string dataTextFormatString = this.DataTextFormatString;
				if (dataTextFormatString.Length == 0)
				{
					text = dataTextValue.ToString();
				}
				else
				{
					text = string.Format(CultureInfo.CurrentCulture, dataTextFormatString, new object[] { dataTextValue });
				}
			}
			return text;
		}

		/// <summary>Resets the <see cref="T:System.Web.UI.WebControls.ButtonColumn" /> object to its initial state.</summary>
		// Token: 0x06002A1B RID: 10779 RVA: 0x00088182 File Offset: 0x00086382
		public override void Initialize()
		{
			base.Initialize();
			this.textFieldDesc = null;
		}

		/// <summary>Resets a cell in the <see cref="T:System.Web.UI.WebControls.ButtonColumn" /> object to its initial state.</summary>
		/// <param name="cell">A <see cref="T:System.Web.UI.WebControls.TableCell" /> that represents the cell to reset. </param>
		/// <param name="columnIndex">The column number where the cell is located. </param>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> values. </param>
		// Token: 0x06002A1C RID: 10780 RVA: 0x00088194 File Offset: 0x00086394
		public override void InitializeCell(TableCell cell, int columnIndex, ListItemType itemType)
		{
			base.InitializeCell(cell, columnIndex, itemType);
			if (itemType != ListItemType.Header && itemType != ListItemType.Footer)
			{
				WebControl webControl;
				if (this.ButtonType == ButtonColumnType.LinkButton)
				{
					webControl = new DataGridLinkButton
					{
						Text = this.Text,
						CommandName = this.CommandName,
						CausesValidation = this.CausesValidation,
						ValidationGroup = this.ValidationGroup
					};
				}
				else
				{
					webControl = new Button
					{
						Text = this.Text,
						CommandName = this.CommandName,
						CausesValidation = this.CausesValidation,
						ValidationGroup = this.ValidationGroup
					};
				}
				if (this.DataTextField.Length != 0)
				{
					webControl.DataBinding += this.OnDataBindColumn;
				}
				cell.Controls.Add(webControl);
			}
		}

		// Token: 0x06002A1D RID: 10781 RVA: 0x00088260 File Offset: 0x00086460
		private void OnDataBindColumn(object sender, EventArgs e)
		{
			Control control = (Control)sender;
			DataGridItem dataGridItem = (DataGridItem)control.NamingContainer;
			object dataItem = dataGridItem.DataItem;
			if (this.textFieldDesc == null)
			{
				string dataTextField = this.DataTextField;
				this.textFieldDesc = TypeDescriptor.GetProperties(dataItem).Find(dataTextField, true);
				if (this.textFieldDesc == null && !base.DesignMode)
				{
					throw new HttpException(SR.GetString("Field_Not_Found", new object[] { dataTextField }));
				}
			}
			string text;
			if (this.textFieldDesc != null)
			{
				object value = this.textFieldDesc.GetValue(dataItem);
				text = this.FormatDataTextValue(value);
			}
			else
			{
				text = SR.GetString("Sample_Databound_Text");
			}
			if (control is LinkButton)
			{
				((LinkButton)control).Text = text;
				return;
			}
			((Button)control).Text = text;
		}

		// Token: 0x04001E91 RID: 7825
		private PropertyDescriptor textFieldDesc;
	}
}
