using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a field that is displayed as a button in a data-bound control.</summary>
	// Token: 0x02000389 RID: 905
	public class ButtonField : ButtonFieldBase
	{
		/// <summary>Gets or sets a string that represents the action to perform when a button in a <see cref="T:System.Web.UI.WebControls.ButtonField" /> object is clicked.</summary>
		/// <returns>The name of the action to perform when a button in the <see cref="T:System.Web.UI.WebControls.ButtonField" /> is clicked.</returns>
		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06002A1F RID: 10783 RVA: 0x0008832C File Offset: 0x0008652C
		// (set) Token: 0x06002A20 RID: 10784 RVA: 0x00088359 File Offset: 0x00086559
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
				if (!object.Equals(value, base.ViewState["CommandName"]))
				{
					base.ViewState["CommandName"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the name of the data field for which the value is bound to the <see cref="P:System.Web.UI.WebControls.Button.Text" /> property of the <see cref="T:System.Web.UI.WebControls.Button" /> control that is rendered by the <see cref="T:System.Web.UI.WebControls.ButtonField" /> object.</summary>
		/// <returns>The name of the field to bind to the <see cref="T:System.Web.UI.WebControls.ButtonField" />. The default is an empty string (""), which indicates that the <see cref="P:System.Web.UI.WebControls.ButtonField.DataTextField" /> property is not set.</returns>
		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06002A21 RID: 10785 RVA: 0x0008838C File Offset: 0x0008658C
		// (set) Token: 0x06002A22 RID: 10786 RVA: 0x000883B9 File Offset: 0x000865B9
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("ButtonField_DataTextField")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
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
				if (!object.Equals(value, base.ViewState["DataTextField"]))
				{
					base.ViewState["DataTextField"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the string that specifies the display format for the value of the field.</summary>
		/// <returns>A format string that specifies the display format for the value of the field. The default is an empty string (""), which indicates that no special formatting is applied to the field value.</returns>
		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06002A23 RID: 10787 RVA: 0x000883EC File Offset: 0x000865EC
		// (set) Token: 0x06002A24 RID: 10788 RVA: 0x00088419 File Offset: 0x00086619
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("ButtonField_DataTextFormatString")]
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
				if (!object.Equals(value, base.ViewState["DataTextFormatString"]))
				{
					base.ViewState["DataTextFormatString"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the image to display for each button in the <see cref="T:System.Web.UI.WebControls.ButtonField" /> object.</summary>
		/// <returns>The image to display for each button in the <see cref="T:System.Web.UI.WebControls.ButtonField" />. The default is an empty string (""), which indicates that the <see cref="P:System.Web.UI.WebControls.ButtonField.ImageUrl" /> property is not set.</returns>
		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06002A25 RID: 10789 RVA: 0x0008844C File Offset: 0x0008664C
		// (set) Token: 0x06002A26 RID: 10790 RVA: 0x00088479 File Offset: 0x00086679
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebSysDescription("ButtonField_ImageUrl")]
		[UrlProperty]
		public virtual string ImageUrl
		{
			get
			{
				object obj = base.ViewState["ImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["ImageUrl"]))
				{
					base.ViewState["ImageUrl"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the static caption that is displayed for each button in the <see cref="T:System.Web.UI.WebControls.ButtonField" /> object.</summary>
		/// <returns>The caption displayed for each button in the <see cref="T:System.Web.UI.WebControls.ButtonField" />. The default is an empty string ("").</returns>
		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06002A27 RID: 10791 RVA: 0x000884AC File Offset: 0x000866AC
		// (set) Token: 0x06002A28 RID: 10792 RVA: 0x000884D9 File Offset: 0x000866D9
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("ButtonField_Text")]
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
				if (!object.Equals(value, base.ViewState["Text"]))
				{
					base.ViewState["Text"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Copies the properties of the current <see cref="T:System.Web.UI.WebControls.ButtonField" /> object to the specified <see cref="T:System.Web.UI.WebControls.DataControlField" /> object.</summary>
		/// <param name="newField">The <see cref="T:System.Web.UI.WebControls.DataControlField" /> to which to copy the properties of the current <see cref="T:System.Web.UI.WebControls.ButtonField" />.</param>
		// Token: 0x06002A29 RID: 10793 RVA: 0x0008850C File Offset: 0x0008670C
		protected override void CopyProperties(DataControlField newField)
		{
			((ButtonField)newField).CommandName = this.CommandName;
			((ButtonField)newField).DataTextField = this.DataTextField;
			((ButtonField)newField).DataTextFormatString = this.DataTextFormatString;
			((ButtonField)newField).ImageUrl = this.ImageUrl;
			((ButtonField)newField).Text = this.Text;
			base.CopyProperties(newField);
		}

		/// <summary>Creates and returns a new instance of the <see cref="T:System.Web.UI.WebControls.ButtonField" /> class.</summary>
		/// <returns>A new instance of the  <see cref="T:System.Web.UI.WebControls.ButtonField" /> class.</returns>
		// Token: 0x06002A2A RID: 10794 RVA: 0x00088575 File Offset: 0x00086775
		protected override DataControlField CreateField()
		{
			return new ButtonField();
		}

		/// <summary>Formats the specified field value for a cell in the <see cref="T:System.Web.UI.WebControls.ButtonField" /> object.</summary>
		/// <param name="dataTextValue">The field value to format. </param>
		/// <returns>The field value converted to the format specified by the <see cref="P:System.Web.UI.WebControls.ButtonField.DataTextFormatString" /> property.</returns>
		// Token: 0x06002A2B RID: 10795 RVA: 0x0008857C File Offset: 0x0008677C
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

		/// <summary>Initializes the current <see cref="T:System.Web.UI.WebControls.ButtonField" /> object.</summary>
		/// <param name="sortingEnabled">
		///       <see langword="true" /> to enable sorting; otherwise, <see langword="false" />. </param>
		/// <param name="control">The data control that owns the <see cref="T:System.Web.UI.WebControls.ButtonField" />. </param>
		/// <returns>
		///     <see langword="false" />, which indicates the control does not need to rebind to the data.</returns>
		// Token: 0x06002A2C RID: 10796 RVA: 0x000885C6 File Offset: 0x000867C6
		public override bool Initialize(bool sortingEnabled, Control control)
		{
			base.Initialize(sortingEnabled, control);
			this.textFieldDesc = null;
			return false;
		}

		/// <summary>Initializes the specified <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> object to the specified row state.</summary>
		/// <param name="cell">The <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> to initialize.</param>
		/// <param name="cellType">A <see cref="T:System.Web.UI.WebControls.DataControlCellType" /> value that indicates the type of row (header, footer, or data).</param>
		/// <param name="rowState">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> values.</param>
		/// <param name="rowIndex">The zero-based index of the row.</param>
		// Token: 0x06002A2D RID: 10797 RVA: 0x000885DC File Offset: 0x000867DC
		public override void InitializeCell(DataControlFieldCell cell, DataControlCellType cellType, DataControlRowState rowState, int rowIndex)
		{
			base.InitializeCell(cell, cellType, rowState, rowIndex);
			if (cellType != DataControlCellType.Header && cellType != DataControlCellType.Footer)
			{
				IPostBackContainer postBackContainer = base.Control as IPostBackContainer;
				bool causesValidation = this.CausesValidation;
				bool flag = true;
				IButtonControl buttonControl;
				switch (this.ButtonType)
				{
				case ButtonType.Button:
					if (postBackContainer != null && !causesValidation)
					{
						buttonControl = new DataControlButton(postBackContainer);
						flag = false;
						goto IL_00A5;
					}
					buttonControl = new Button();
					goto IL_00A5;
				case ButtonType.Link:
					if (postBackContainer != null && !causesValidation)
					{
						buttonControl = new DataControlLinkButton(postBackContainer);
						flag = false;
						goto IL_00A5;
					}
					buttonControl = new DataControlLinkButton(null);
					goto IL_00A5;
				}
				if (postBackContainer != null && !causesValidation)
				{
					buttonControl = new DataControlImageButton(postBackContainer);
					flag = false;
				}
				else
				{
					buttonControl = new ImageButton();
				}
				((ImageButton)buttonControl).ImageUrl = this.ImageUrl;
				IL_00A5:
				buttonControl.Text = this.Text;
				buttonControl.CommandName = this.CommandName;
				buttonControl.CommandArgument = rowIndex.ToString(CultureInfo.InvariantCulture);
				if (flag)
				{
					buttonControl.CausesValidation = causesValidation;
				}
				buttonControl.ValidationGroup = this.ValidationGroup;
				if (this.DataTextField.Length != 0 && base.Visible)
				{
					((WebControl)buttonControl).DataBinding += this.OnDataBindField;
				}
				cell.Controls.Add((WebControl)buttonControl);
			}
		}

		// Token: 0x06002A2E RID: 10798 RVA: 0x0008870C File Offset: 0x0008690C
		private void OnDataBindField(object sender, EventArgs e)
		{
			Control control = (Control)sender;
			Control namingContainer = control.NamingContainer;
			if (namingContainer == null)
			{
				throw new HttpException(SR.GetString("DataControlField_NoContainer"));
			}
			object dataItem = DataBinder.GetDataItem(namingContainer);
			if (dataItem == null && !base.DesignMode)
			{
				throw new HttpException(SR.GetString("DataItem_Not_Found"));
			}
			if (this.textFieldDesc == null && dataItem != null)
			{
				string dataTextField = this.DataTextField;
				this.textFieldDesc = TypeDescriptor.GetProperties(dataItem).Find(dataTextField, true);
				if (this.textFieldDesc == null && !base.DesignMode)
				{
					throw new HttpException(SR.GetString("Field_Not_Found", new object[] { dataTextField }));
				}
			}
			string text;
			if (this.textFieldDesc != null && dataItem != null)
			{
				object value = this.textFieldDesc.GetValue(dataItem);
				text = this.FormatDataTextValue(value);
			}
			else
			{
				text = SR.GetString("Sample_Databound_Text");
			}
			((IButtonControl)control).Text = text;
		}

		/// <summary>Determines whether the controls that are contained in a <see cref="T:System.Web.UI.WebControls.ButtonField" /> object support callbacks.</summary>
		// Token: 0x06002A2F RID: 10799 RVA: 0x00006164 File Offset: 0x00004364
		public override void ValidateSupportsCallback()
		{
		}

		// Token: 0x04001E95 RID: 7829
		private PropertyDescriptor textFieldDesc;
	}
}
