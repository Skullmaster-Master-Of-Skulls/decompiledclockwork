using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a field that is displayed as an image in a data-bound control.</summary>
	// Token: 0x02000443 RID: 1091
	public class ImageField : DataControlField
	{
		/// <summary>Gets or sets the alternate text displayed for an image in the <see cref="T:System.Web.UI.WebControls.ImageField" /> object.</summary>
		/// <returns>The alternate text for an image displayed in the <see cref="T:System.Web.UI.WebControls.ImageField" /> object. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x060034CF RID: 13519 RVA: 0x000AB47C File Offset: 0x000A967C
		// (set) Token: 0x060034D0 RID: 13520 RVA: 0x000AB4A9 File Offset: 0x000A96A9
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("ImageField_AlternateText")]
		public virtual string AlternateText
		{
			get
			{
				object obj = base.ViewState["AlternateText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["AlternateText"]))
				{
					base.ViewState["AlternateText"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether empty string ("") values are converted to <see langword="null" /> when the field values are returned from the data source.</summary>
		/// <returns>
		///     <see langword="true" /> if <see cref="F:System.String.Empty" /> values should be converted to <see langword="null" />; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x060034D1 RID: 13521 RVA: 0x000AB4DC File Offset: 0x000A96DC
		// (set) Token: 0x060034D2 RID: 13522 RVA: 0x0008690D File Offset: 0x00084B0D
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("ImageField_ConvertEmptyStringToNull")]
		public virtual bool ConvertEmptyStringToNull
		{
			get
			{
				object obj = base.ViewState["ConvertEmptyStringToNull"];
				return obj == null || (bool)obj;
			}
			set
			{
				base.ViewState["ConvertEmptyStringToNull"] = value;
			}
		}

		/// <summary>Gets or sets the name of the field from the data source that contains the values to bind to the <see cref="P:System.Web.UI.WebControls.Image.AlternateText" /> property of each image in an <see cref="T:System.Web.UI.WebControls.ImageField" /> object.</summary>
		/// <returns>The name of the field to bind the <see cref="P:System.Web.UI.WebControls.Image.AlternateText" /> property of each image in an <see cref="T:System.Web.UI.WebControls.ImageField" /> object.</returns>
		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x060034D3 RID: 13523 RVA: 0x000AB508 File Offset: 0x000A9708
		// (set) Token: 0x060034D4 RID: 13524 RVA: 0x000AB535 File Offset: 0x000A9735
		[WebCategory("Data")]
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebSysDescription("ImageField_DataAlternateTextField")]
		public virtual string DataAlternateTextField
		{
			get
			{
				object obj = base.ViewState["DataAlternateTextField"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["DataAlternateTextField"]))
				{
					base.ViewState["DataAlternateTextField"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the string that specifies the format in which the alternate text for each image in an <see cref="T:System.Web.UI.WebControls.ImageField" /> object is rendered.</summary>
		/// <returns>A string that specifies the format in which the alternate text for each image in an <see cref="T:System.Web.UI.WebControls.ImageField" /> object is rendered. The default is an empty string (""), which indicates that now special formatting is applied to the alternate text.</returns>
		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x060034D5 RID: 13525 RVA: 0x000AB568 File Offset: 0x000A9768
		// (set) Token: 0x060034D6 RID: 13526 RVA: 0x000AB595 File Offset: 0x000A9795
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("ImageField_DataAlternateTextFormatString")]
		public virtual string DataAlternateTextFormatString
		{
			get
			{
				object obj = base.ViewState["DataAlternateTextFormatString"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["DataAlternateTextFormatString"]))
				{
					base.ViewState["DataAlternateTextFormatString"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the name of the field from the data source that contains the values to bind to the <see cref="P:System.Web.UI.MobileControls.Image.ImageUrl" /> property of each image in an <see cref="T:System.Web.UI.WebControls.ImageField" /> object.</summary>
		/// <returns>The name of the field to bind to the <see cref="P:System.Web.UI.MobileControls.Image.ImageUrl" /> property of each image in an <see cref="T:System.Web.UI.WebControls.ImageField" /> object.</returns>
		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x060034D7 RID: 13527 RVA: 0x000AB5C8 File Offset: 0x000A97C8
		// (set) Token: 0x060034D8 RID: 13528 RVA: 0x000AB610 File Offset: 0x000A9810
		[WebCategory("Data")]
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebSysDescription("ImageField_ImageUrlField")]
		public virtual string DataImageUrlField
		{
			get
			{
				if (this._dataField == null)
				{
					object obj = base.ViewState["DataImageUrlField"];
					if (obj != null)
					{
						this._dataField = (string)obj;
					}
					else
					{
						this._dataField = string.Empty;
					}
				}
				return this._dataField;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["DataImageUrlField"]))
				{
					base.ViewState["DataImageUrlField"] = value;
					this._dataField = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the string that specifies the format in which the URL for each image in an <see cref="T:System.Web.UI.WebControls.ImageField" /> object is rendered.</summary>
		/// <returns>A string that specifies the format in which the URL for each image in an <see cref="T:System.Web.UI.WebControls.ImageField" /> object is rendered. The default is the empty string ("") , which indicates that no special formatting is applied to the URLs.</returns>
		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x060034D9 RID: 13529 RVA: 0x000AB648 File Offset: 0x000A9848
		// (set) Token: 0x060034DA RID: 13530 RVA: 0x000AB675 File Offset: 0x000A9875
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("ImageField_ImageUrlFormatString")]
		public virtual string DataImageUrlFormatString
		{
			get
			{
				object obj = base.ViewState["DataImageUrlFormatString"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["DataImageUrlFormatString"]))
				{
					base.ViewState["DataImageUrlFormatString"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the text to display in an <see cref="T:System.Web.UI.WebControls.ImageField" /> object when the value of the field specified by the <see cref="P:System.Web.UI.WebControls.ImageField.DataImageUrlField" /> property is <see langword="null" />.</summary>
		/// <returns>The text to display when the value of a field is <see langword="null" />. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x060034DB RID: 13531 RVA: 0x000AB6A8 File Offset: 0x000A98A8
		// (set) Token: 0x060034DC RID: 13532 RVA: 0x000AB6D5 File Offset: 0x000A98D5
		[Localizable(true)]
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("BoundField_NullDisplayText")]
		public virtual string NullDisplayText
		{
			get
			{
				object obj = base.ViewState["NullDisplayText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["NullDisplayText"]))
				{
					base.ViewState["NullDisplayText"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the URL to an alternate image displayed in an <see cref="T:System.Web.UI.WebControls.ImageField" /> object when the value of the field specified by the <see cref="P:System.Web.UI.WebControls.ImageField.DataImageUrlField" /> property is <see langword="null" />.</summary>
		/// <returns>The URL to an alternate image displayed when the value of a field is <see langword="null" />. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x060034DD RID: 13533 RVA: 0x000AB708 File Offset: 0x000A9908
		// (set) Token: 0x060034DE RID: 13534 RVA: 0x000AB735 File Offset: 0x000A9935
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("ImageField_NullImageUrl")]
		public virtual string NullImageUrl
		{
			get
			{
				object obj = base.ViewState["NullImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["NullImageUrl"]))
				{
					base.ViewState["NullImageUrl"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether the values of the field specified by the <see cref="P:System.Web.UI.WebControls.ImageField.DataImageUrlField" /> property can be modified in edit mode.</summary>
		/// <returns>
		///     <see langword="true" /> to indicate that the field values cannot be modified in edit mode; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x060034DF RID: 13535 RVA: 0x000AB768 File Offset: 0x000A9968
		// (set) Token: 0x060034E0 RID: 13536 RVA: 0x000AB794 File Offset: 0x000A9994
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("ImageField_ReadOnly")]
		public virtual bool ReadOnly
		{
			get
			{
				object obj = base.ViewState["ReadOnly"];
				return obj != null && (bool)obj;
			}
			set
			{
				object obj = base.ViewState["ReadOnly"];
				if (obj == null || (bool)obj != value)
				{
					base.ViewState["ReadOnly"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Copies the properties of the current <see cref="T:System.Web.UI.WebControls.ImageField" /> object to the specified object.</summary>
		/// <param name="newField">The <see cref="T:System.Web.UI.WebControls.DataControlField" />-derived object that receives the copy.</param>
		// Token: 0x060034E1 RID: 13537 RVA: 0x000AB7DC File Offset: 0x000A99DC
		protected override void CopyProperties(DataControlField newField)
		{
			((ImageField)newField).AlternateText = this.AlternateText;
			((ImageField)newField).ConvertEmptyStringToNull = this.ConvertEmptyStringToNull;
			((ImageField)newField).DataAlternateTextField = this.DataAlternateTextField;
			((ImageField)newField).DataAlternateTextFormatString = this.DataAlternateTextFormatString;
			((ImageField)newField).DataImageUrlField = this.DataImageUrlField;
			((ImageField)newField).DataImageUrlFormatString = this.DataImageUrlFormatString;
			((ImageField)newField).NullDisplayText = this.NullDisplayText;
			((ImageField)newField).NullImageUrl = this.NullImageUrl;
			((ImageField)newField).ReadOnly = this.ReadOnly;
			base.CopyProperties(newField);
		}

		/// <summary>Returns a new instance of the <see cref="T:System.Web.UI.WebControls.ImageField" /> class.</summary>
		/// <returns>A new instance of the <see cref="T:System.Web.UI.WebControls.ImageField" /> class.</returns>
		// Token: 0x060034E2 RID: 13538 RVA: 0x000AB889 File Offset: 0x000A9A89
		protected override DataControlField CreateField()
		{
			return new ImageField();
		}

		/// <summary>Fills the specified <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> object with the values from the specified <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> object.</summary>
		/// <param name="dictionary">An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> used to store the values of the specified cell.</param>
		/// <param name="cell">The <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> that contains the values to retrieve.</param>
		/// <param name="rowState">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> values.</param>
		/// <param name="includeReadOnly">
		///       <see langword="true" /> to include the values of read-only fields; otherwise, <see langword="false" />.</param>
		// Token: 0x060034E3 RID: 13539 RVA: 0x000AB890 File Offset: 0x000A9A90
		public override void ExtractValuesFromCell(IOrderedDictionary dictionary, DataControlFieldCell cell, DataControlRowState rowState, bool includeReadOnly)
		{
			string dataImageUrlField = this.DataImageUrlField;
			object obj = null;
			bool flag = false;
			if ((rowState & DataControlRowState.Insert) != DataControlRowState.Normal && !this.InsertVisible)
			{
				return;
			}
			if (cell.Controls.Count == 0)
			{
				return;
			}
			Control control = cell.Controls[0];
			Image image = control as Image;
			if (image != null)
			{
				if (includeReadOnly)
				{
					flag = true;
					if (image.Visible)
					{
						obj = image.ImageUrl;
					}
				}
			}
			else
			{
				TextBox textBox = control as TextBox;
				if (textBox != null)
				{
					obj = textBox.Text;
					flag = true;
				}
			}
			if (obj != null || flag)
			{
				if (this.ConvertEmptyStringToNull && obj is string && ((string)obj).Length == 0)
				{
					obj = null;
				}
				if (dictionary.Contains(dataImageUrlField))
				{
					dictionary[dataImageUrlField] = obj;
					return;
				}
				dictionary.Add(dataImageUrlField, obj);
			}
		}

		/// <summary>Applies the format specified by the <see cref="P:System.Web.UI.WebControls.ImageField.DataImageUrlFormatString" /> property to a field value.</summary>
		/// <param name="dataValue">The value to transform.</param>
		/// <returns>The transformed value.</returns>
		// Token: 0x060034E4 RID: 13540 RVA: 0x000AB950 File Offset: 0x000A9B50
		protected virtual string FormatImageUrlValue(object dataValue)
		{
			string text = string.Empty;
			string dataImageUrlFormatString = this.DataImageUrlFormatString;
			if (!DataBinder.IsNull(dataValue))
			{
				string text2 = dataValue.ToString();
				if (text2.Length > 0)
				{
					if (dataImageUrlFormatString.Length == 0)
					{
						text = text2;
					}
					else
					{
						text = string.Format(CultureInfo.CurrentCulture, dataImageUrlFormatString, new object[] { dataValue });
					}
				}
				return text;
			}
			return null;
		}

		/// <summary>Applies the format specified by the <see cref="P:System.Web.UI.WebControls.ImageField.DataAlternateTextFormatString" /> property to the alternate text value contained in the specified <see cref="T:System.Web.UI.Control" /> object.</summary>
		/// <param name="controlContainer">The <see cref="T:System.Web.UI.Control" /> that contains the alternate text value to transform.</param>
		/// <returns>The transformed value.</returns>
		// Token: 0x060034E5 RID: 13541 RVA: 0x000AB9AC File Offset: 0x000A9BAC
		protected virtual string GetFormattedAlternateText(Control controlContainer)
		{
			string dataAlternateTextField = this.DataAlternateTextField;
			string dataAlternateTextFormatString = this.DataAlternateTextFormatString;
			string text2;
			if (dataAlternateTextField.Length > 0)
			{
				object value = this.GetValue(controlContainer, dataAlternateTextField, ref this._altTextFieldDesc);
				string text = string.Empty;
				if (!DataBinder.IsNull(value))
				{
					text = value.ToString();
				}
				if (dataAlternateTextFormatString.Length > 0)
				{
					text2 = string.Format(CultureInfo.CurrentCulture, dataAlternateTextFormatString, new object[] { value });
				}
				else
				{
					text2 = text;
				}
			}
			else
			{
				text2 = this.AlternateText;
			}
			return text2;
		}

		/// <summary>Retrieves the value used for a field's value when rendering the <see cref="T:System.Web.UI.WebControls.ImageField" /> object in a designer.</summary>
		/// <returns>The value to display in the designer as the field's value.</returns>
		// Token: 0x060034E6 RID: 13542 RVA: 0x00086F15 File Offset: 0x00085115
		protected virtual string GetDesignTimeValue()
		{
			return SR.GetString("Sample_Databound_Text");
		}

		/// <summary>Retrieves the value of the specified field from the specified control.</summary>
		/// <param name="controlContainer">The <see cref="T:System.Web.UI.Control" /> that contains the field value.</param>
		/// <param name="fieldName">The name of the field for which to retrieve the value.</param>
		/// <param name="cachedDescriptor">A <see cref="T:System.ComponentModel.PropertyDescriptor" />, passed by reference, that represents the properties of the field.</param>
		/// <returns>The value of the specified field.</returns>
		/// <exception cref="T:System.Web.HttpException">The <paramref name="controlContainer" /> parameter is <see langword="null" />.- or -The data item associated with the container control is <see langword="null" />.- or -The field specified by the <paramref name="fieldName" /> parameter could not be found.</exception>
		// Token: 0x060034E7 RID: 13543 RVA: 0x000ABA24 File Offset: 0x000A9C24
		protected virtual object GetValue(Control controlContainer, string fieldName, ref PropertyDescriptor cachedDescriptor)
		{
			object obj = null;
			if (controlContainer == null)
			{
				throw new HttpException(SR.GetString("DataControlField_NoContainer"));
			}
			object dataItem = DataBinder.GetDataItem(controlContainer);
			if (dataItem == null && !base.DesignMode)
			{
				throw new HttpException(SR.GetString("DataItem_Not_Found"));
			}
			if (cachedDescriptor == null && !fieldName.Equals(ImageField.ThisExpression))
			{
				cachedDescriptor = TypeDescriptor.GetProperties(dataItem).Find(fieldName, true);
				if (cachedDescriptor == null && !base.DesignMode)
				{
					throw new HttpException(SR.GetString("Field_Not_Found", new object[] { fieldName }));
				}
			}
			if (cachedDescriptor != null && dataItem != null)
			{
				obj = cachedDescriptor.GetValue(dataItem);
			}
			else if (!base.DesignMode)
			{
				obj = dataItem;
			}
			return obj;
		}

		/// <summary>Initializes the <see cref="T:System.Web.UI.WebControls.ImageField" /> object.</summary>
		/// <param name="enableSorting">
		///       <see langword="true" /> if sorting is supported; otherwise, <see langword="false" />. </param>
		/// <param name="control">The data control that contains the <see cref="T:System.Web.UI.WebControls.ImageField" />. </param>
		/// <returns>Always returns <see langword="true" />.</returns>
		// Token: 0x060034E8 RID: 13544 RVA: 0x000ABACD File Offset: 0x000A9CCD
		public override bool Initialize(bool enableSorting, Control control)
		{
			base.Initialize(enableSorting, control);
			this._imageFieldDesc = null;
			this._altTextFieldDesc = null;
			return false;
		}

		/// <summary>Initializes the specified <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> object with the specified cell type, row state, and row index.</summary>
		/// <param name="cell">The <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> to initialize. </param>
		/// <param name="cellType">One of the <see cref="T:System.Web.UI.WebControls.DataControlCellType" /> values. </param>
		/// <param name="rowState">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> values. </param>
		/// <param name="rowIndex">The zero-based index of the row. </param>
		// Token: 0x060034E9 RID: 13545 RVA: 0x000ABAE7 File Offset: 0x000A9CE7
		public override void InitializeCell(DataControlFieldCell cell, DataControlCellType cellType, DataControlRowState rowState, int rowIndex)
		{
			base.InitializeCell(cell, cellType, rowState, rowIndex);
			if (cellType == DataControlCellType.DataCell)
			{
				this.InitializeDataCell(cell, rowState);
			}
		}

		/// <summary>Initializes the specified <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> object with the specified row state.</summary>
		/// <param name="cell">The <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> to initialize. </param>
		/// <param name="rowState">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> values. </param>
		// Token: 0x060034EA RID: 13546 RVA: 0x000ABB00 File Offset: 0x000A9D00
		protected virtual void InitializeDataCell(DataControlFieldCell cell, DataControlRowState rowState)
		{
			Control control = null;
			if (((rowState & DataControlRowState.Edit) != DataControlRowState.Normal && !this.ReadOnly) || (rowState & DataControlRowState.Insert) != DataControlRowState.Normal)
			{
				TextBox textBox = new TextBox();
				cell.Controls.Add(textBox);
				if (this.DataImageUrlField.Length != 0 && (rowState & DataControlRowState.Edit) != DataControlRowState.Normal)
				{
					control = textBox;
				}
			}
			else if (this.DataImageUrlField.Length != 0)
			{
				control = cell;
				Image image = new Image();
				Label label = new Label();
				cell.Controls.Add(image);
				cell.Controls.Add(label);
			}
			if (control != null && base.Visible)
			{
				control.DataBinding += this.OnDataBindField;
			}
		}

		/// <summary>Binds the value of a field to the <see cref="T:System.Web.UI.WebControls.ImageField" /> object.</summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.UI.WebControls.ImageField" /> object contains a control that is not a <see cref="T:System.Web.UI.WebControls.TextBox" /> control in edit mode and is not an <see cref="T:System.Web.UI.WebControls.Image" /> control with a <see cref="T:System.Web.UI.WebControls.Label" /> control in read-only mode.</exception>
		// Token: 0x060034EB RID: 13547 RVA: 0x000ABB9C File Offset: 0x000A9D9C
		protected virtual void OnDataBindField(object sender, EventArgs e)
		{
			Control control = (Control)sender;
			Control namingContainer = control.NamingContainer;
			string nullImageUrl = this.NullImageUrl;
			string formattedAlternateText = this.GetFormattedAlternateText(namingContainer);
			if (base.DesignMode && control is TableCell)
			{
				if (control.Controls.Count == 0 || !(control.Controls[0] is Image))
				{
					throw new HttpException(SR.GetString("ImageField_WrongControlType", new object[] { this.DataImageUrlField }));
				}
				((Image)control.Controls[0]).Visible = false;
				((TableCell)control).Text = this.GetDesignTimeValue();
				return;
			}
			else
			{
				object value = this.GetValue(namingContainer, this.DataImageUrlField, ref this._imageFieldDesc);
				string text = this.FormatImageUrlValue(value);
				if (control is TableCell)
				{
					TableCell tableCell = (TableCell)control;
					if (tableCell.Controls.Count < 2 || !(tableCell.Controls[0] is Image) || !(tableCell.Controls[1] is Label))
					{
						throw new HttpException(SR.GetString("ImageField_WrongControlType", new object[] { this.DataImageUrlField }));
					}
					Image image = (Image)tableCell.Controls[0];
					Label label = (Label)tableCell.Controls[1];
					label.Visible = false;
					if (text == null || (this.ConvertEmptyStringToNull && text.Length == 0))
					{
						if (nullImageUrl.Length > 0)
						{
							text = nullImageUrl;
						}
						else
						{
							image.Visible = false;
							label.Text = this.NullDisplayText;
							label.Visible = true;
						}
					}
					if (!CrossSiteScriptingValidation.IsDangerousUrl(text))
					{
						image.ImageUrl = text;
					}
					image.AlternateText = formattedAlternateText;
					return;
				}
				else
				{
					if (!(control is TextBox))
					{
						throw new HttpException(SR.GetString("ImageField_WrongControlType", new object[] { this.DataImageUrlField }));
					}
					((TextBox)control).Text = value.ToString();
					((TextBox)control).ToolTip = formattedAlternateText;
					if (value != null && value.GetType().IsPrimitive)
					{
						((TextBox)control).Columns = 5;
					}
					return;
				}
			}
		}

		/// <summary>Determines whether the controls contained in an <see cref="T:System.Web.UI.WebControls.ImageField" /> object support callbacks.</summary>
		// Token: 0x060034EC RID: 13548 RVA: 0x00006164 File Offset: 0x00004364
		public override void ValidateSupportsCallback()
		{
		}

		/// <summary>Represents the "this" expression.</summary>
		// Token: 0x040021AD RID: 8621
		public static readonly string ThisExpression = "!";

		// Token: 0x040021AE RID: 8622
		private PropertyDescriptor _imageFieldDesc;

		// Token: 0x040021AF RID: 8623
		private PropertyDescriptor _altTextFieldDesc;

		// Token: 0x040021B0 RID: 8624
		private string _dataField;
	}
}
