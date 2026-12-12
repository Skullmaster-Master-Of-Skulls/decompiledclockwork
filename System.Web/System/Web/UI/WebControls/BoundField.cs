using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a field that is displayed as text in a data-bound control.</summary>
	// Token: 0x02000380 RID: 896
	public class BoundField : DataControlField
	{
		/// <summary>Gets or sets a value that determines whether the control validates client input or not.</summary>
		/// <returns>A value that determines whether the control validates client input or not. The default is <see cref="F:System.Web.UI.ValidateRequestMode.Inherit" />.</returns>
		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x0600299E RID: 10654 RVA: 0x0008688C File Offset: 0x00084A8C
		// (set) Token: 0x0600299F RID: 10655 RVA: 0x00086894 File Offset: 0x00084A94
		[WebCategory("Behavior")]
		[WebSysDescription("Control_ValidateRequestMode")]
		[DefaultValue(ValidateRequestMode.Inherit)]
		public new ValidateRequestMode ValidateRequestMode
		{
			get
			{
				return base.ValidateRequestMode;
			}
			set
			{
				base.ValidateRequestMode = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the formatting string specified by the <see cref="P:System.Web.UI.WebControls.BoundField.DataFormatString" /> property is applied to field values when the data-bound control that contains the <see cref="T:System.Web.UI.WebControls.BoundField" /> object is in edit mode.</summary>
		/// <returns>
		///     <see langword="true" /> to apply the formatting string to field values in edit mode; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x060029A0 RID: 10656 RVA: 0x000868A0 File Offset: 0x00084AA0
		// (set) Token: 0x060029A1 RID: 10657 RVA: 0x000868C9 File Offset: 0x00084AC9
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("BoundField_ApplyFormatInEditMode")]
		public virtual bool ApplyFormatInEditMode
		{
			get
			{
				object obj = base.ViewState["ApplyFormatInEditMode"];
				return obj != null && (bool)obj;
			}
			set
			{
				base.ViewState["ApplyFormatInEditMode"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether empty string values ("") are automatically converted to null values when the data field is updated in the data source.</summary>
		/// <returns>
		///     <see langword="true" /> to automatically convert empty string values to null values; otherwise, the <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x060029A2 RID: 10658 RVA: 0x000868E4 File Offset: 0x00084AE4
		// (set) Token: 0x060029A3 RID: 10659 RVA: 0x0008690D File Offset: 0x00084B0D
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("BoundField_ConvertEmptyStringToNull")]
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

		/// <summary>Gets or sets the name of the data field to bind to the <see cref="T:System.Web.UI.WebControls.BoundField" /> object.</summary>
		/// <returns>The name of the data field to bind to the <see cref="T:System.Web.UI.WebControls.BoundField" />. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x060029A4 RID: 10660 RVA: 0x00086928 File Offset: 0x00084B28
		// (set) Token: 0x060029A5 RID: 10661 RVA: 0x00086970 File Offset: 0x00084B70
		[WebCategory("Data")]
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebSysDescription("BoundField_DataField")]
		public virtual string DataField
		{
			get
			{
				if (this._dataField == null)
				{
					object obj = base.ViewState["DataField"];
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
				if (!object.Equals(value, base.ViewState["DataField"]))
				{
					base.ViewState["DataField"] = value;
					this._dataField = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the string that specifies the display format for the value of the field.</summary>
		/// <returns>A formatting string that specifies the display format for the value of the field. The default is an empty string (""), which indicates that no special formatting is applied to the field value.</returns>
		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x060029A6 RID: 10662 RVA: 0x000869A8 File Offset: 0x00084BA8
		// (set) Token: 0x060029A7 RID: 10663 RVA: 0x000869F0 File Offset: 0x00084BF0
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("BoundField_DataFormatString")]
		public virtual string DataFormatString
		{
			get
			{
				if (this._dataFormatString == null)
				{
					object obj = base.ViewState["DataFormatString"];
					if (obj != null)
					{
						this._dataFormatString = (string)obj;
					}
					else
					{
						this._dataFormatString = string.Empty;
					}
				}
				return this._dataFormatString;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["DataFormatString"]))
				{
					base.ViewState["DataFormatString"] = value;
					this._dataFormatString = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the text that is displayed in the header of a data control.</summary>
		/// <returns>The text displayed in the header of a data control. The default value is an empty string ("").</returns>
		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x060029A8 RID: 10664 RVA: 0x00086A28 File Offset: 0x00084C28
		// (set) Token: 0x060029A9 RID: 10665 RVA: 0x00086A30 File Offset: 0x00084C30
		public override string HeaderText
		{
			get
			{
				return base.HeaderText;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["HeaderText"]))
				{
					base.ViewState["HeaderText"] = value;
					if (!this._suppressHeaderTextFieldChange)
					{
						this.OnFieldChanged();
					}
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether field values are HTML-encoded before they are displayed in a <see cref="T:System.Web.UI.WebControls.BoundField" /> object.</summary>
		/// <returns>
		///     <see langword="true" /> if field values are HTML-encoded before they are displayed in a <see cref="T:System.Web.UI.WebControls.BoundField" /> object; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x060029AA RID: 10666 RVA: 0x00086A6C File Offset: 0x00084C6C
		// (set) Token: 0x060029AB RID: 10667 RVA: 0x00086AB8 File Offset: 0x00084CB8
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("BoundField_HtmlEncode")]
		public virtual bool HtmlEncode
		{
			get
			{
				if (!this._htmlEncodeSet)
				{
					object obj = base.ViewState["HtmlEncode"];
					if (obj != null)
					{
						this._htmlEncode = (bool)obj;
					}
					else
					{
						this._htmlEncode = true;
					}
					this._htmlEncodeSet = true;
				}
				return this._htmlEncode;
			}
			set
			{
				object obj = base.ViewState["HtmlEncode"];
				if (obj == null || (bool)obj != value)
				{
					base.ViewState["HtmlEncode"] = value;
					this._htmlEncode = value;
					this._htmlEncodeSet = true;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets a value that indicates whether text that is created by applying the <see cref="P:System.Web.UI.WebControls.BoundField.DataFormatString" /> property to the <see cref="T:System.Web.UI.WebControls.BoundField" /> value should be HTML encoded when it is displayed.</summary>
		/// <returns>
		///     <see langword="true" /> if the text should be HTML-encoded; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x060029AC RID: 10668 RVA: 0x00086B0C File Offset: 0x00084D0C
		// (set) Token: 0x060029AD RID: 10669 RVA: 0x00086B58 File Offset: 0x00084D58
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		public virtual bool HtmlEncodeFormatString
		{
			get
			{
				if (!this._htmlEncodeFormatStringSet)
				{
					object obj = base.ViewState["HtmlEncodeFormatString"];
					if (obj != null)
					{
						this._htmlEncodeFormatString = (bool)obj;
					}
					else
					{
						this._htmlEncodeFormatString = true;
					}
					this._htmlEncodeFormatStringSet = true;
				}
				return this._htmlEncodeFormatString;
			}
			set
			{
				object obj = base.ViewState["HtmlEncodeFormatString"];
				if (obj == null || (bool)obj != value)
				{
					base.ViewState["HtmlEncodeFormatString"] = value;
					this._htmlEncodeFormatString = value;
					this._htmlEncodeFormatStringSet = true;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the caption displayed for a field when the field's value is null.</summary>
		/// <returns>The caption displayed for a field when the field's value is null. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x060029AE RID: 10670 RVA: 0x00086BAC File Offset: 0x00084DAC
		// (set) Token: 0x060029AF RID: 10671 RVA: 0x00086BD9 File Offset: 0x00084DD9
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

		/// <summary>Gets or sets a value indicating whether the value of the field can be modified in edit mode.</summary>
		/// <returns>
		///     <see langword="true" /> to prevent the value of the field from being modified in edit mode; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x060029B0 RID: 10672 RVA: 0x00086C0C File Offset: 0x00084E0C
		// (set) Token: 0x060029B1 RID: 10673 RVA: 0x00086C38 File Offset: 0x00084E38
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("BoundField_ReadOnly")]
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

		/// <summary>Gets a value indicating whether HTML encoding is supported by a <see cref="T:System.Web.UI.WebControls.BoundField" /> object.</summary>
		/// <returns>Always returns <see langword="true" /> to indicate that HTML encoding is supported by a <see cref="T:System.Web.UI.WebControls.BoundField" />.</returns>
		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x060029B2 RID: 10674 RVA: 0x000097B7 File Offset: 0x000079B7
		protected virtual bool SupportsHtmlEncode
		{
			get
			{
				return true;
			}
		}

		/// <summary>Copies the properties of the current <see cref="T:System.Web.UI.WebControls.BoundField" /> object to the specified <see cref="T:System.Web.UI.WebControls.DataControlField" /> object.</summary>
		/// <param name="newField">The <see cref="T:System.Web.UI.WebControls.DataControlField" /> to copy the properties of the current <see cref="T:System.Web.UI.WebControls.BoundField" /> to.</param>
		// Token: 0x060029B3 RID: 10675 RVA: 0x00086C80 File Offset: 0x00084E80
		protected override void CopyProperties(DataControlField newField)
		{
			((BoundField)newField).ApplyFormatInEditMode = this.ApplyFormatInEditMode;
			((BoundField)newField).ConvertEmptyStringToNull = this.ConvertEmptyStringToNull;
			((BoundField)newField).DataField = this.DataField;
			((BoundField)newField).DataFormatString = this.DataFormatString;
			((BoundField)newField).HtmlEncode = this.HtmlEncode;
			((BoundField)newField).HtmlEncodeFormatString = this.HtmlEncodeFormatString;
			((BoundField)newField).NullDisplayText = this.NullDisplayText;
			((BoundField)newField).ReadOnly = this.ReadOnly;
			base.CopyProperties(newField);
		}

		/// <summary>Creates an empty <see cref="T:System.Web.UI.WebControls.BoundField" /> object.</summary>
		/// <returns>An empty <see cref="T:System.Web.UI.WebControls.BoundField" />.</returns>
		// Token: 0x060029B4 RID: 10676 RVA: 0x00086D1C File Offset: 0x00084F1C
		protected override DataControlField CreateField()
		{
			return new BoundField();
		}

		/// <summary>Fills the specified <see cref="T:System.Collections.IDictionary" /> object with the values from the specified <see cref="T:System.Web.UI.WebControls.TableCell" /> object.</summary>
		/// <param name="dictionary">A <see cref="T:System.Collections.IDictionary" /> used to store the values of the specified cell.</param>
		/// <param name="cell">The <see cref="T:System.Web.UI.WebControls.TableCell" /> that contains the values to retrieve.</param>
		/// <param name="rowState">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> values.</param>
		/// <param name="includeReadOnly">
		///       <see langword="true" /> to include the values of read-only fields; otherwise, <see langword="false" />.</param>
		// Token: 0x060029B5 RID: 10677 RVA: 0x00086D24 File Offset: 0x00084F24
		public override void ExtractValuesFromCell(IOrderedDictionary dictionary, DataControlFieldCell cell, DataControlRowState rowState, bool includeReadOnly)
		{
			string dataField = this.DataField;
			object obj = null;
			string nullDisplayText = this.NullDisplayText;
			if ((rowState & DataControlRowState.Insert) != DataControlRowState.Normal && !this.InsertVisible)
			{
				return;
			}
			if (cell.Controls.Count > 0)
			{
				Control control = cell.Controls[0];
				TextBox textBox = control as TextBox;
				if (textBox != null)
				{
					obj = textBox.Text;
				}
			}
			else if (includeReadOnly)
			{
				string text = cell.Text;
				if (text == "&nbsp;")
				{
					obj = string.Empty;
				}
				else if (this.SupportsHtmlEncode && this.HtmlEncode)
				{
					obj = HttpUtility.HtmlDecode(text);
				}
				else
				{
					obj = text;
				}
			}
			if (obj != null)
			{
				if (obj is string && ((string)obj).Length == 0 && this.ConvertEmptyStringToNull)
				{
					obj = null;
				}
				if (obj is string && (string)obj == nullDisplayText && nullDisplayText.Length > 0)
				{
					obj = null;
				}
				if (dictionary.Contains(dataField))
				{
					dictionary[dataField] = obj;
					return;
				}
				dictionary.Add(dataField, obj);
			}
		}

		/// <summary>Formats the specified field value for a cell in the <see cref="T:System.Web.UI.WebControls.BoundField" /> object.</summary>
		/// <param name="dataValue">The field value to format.</param>
		/// <param name="encode">
		///       <see langword="true" /> to encode the value; otherwise, <see langword="false" />.</param>
		/// <returns>The field value converted to the format specified by <see cref="P:System.Web.UI.WebControls.BoundField.DataFormatString" />.</returns>
		// Token: 0x060029B6 RID: 10678 RVA: 0x00086E20 File Offset: 0x00085020
		protected virtual string FormatDataValue(object dataValue, bool encode)
		{
			string text = string.Empty;
			if (!DataBinder.IsNull(dataValue))
			{
				string text2 = dataValue.ToString();
				string dataFormatString = this.DataFormatString;
				int length = text2.Length;
				if (!this.HtmlEncodeFormatString)
				{
					if (length > 0 && encode)
					{
						text2 = HttpUtility.HtmlEncode(text2);
					}
					if (length == 0 && this.ConvertEmptyStringToNull)
					{
						text = this.NullDisplayText;
					}
					else if (dataFormatString.Length == 0)
					{
						text = text2;
					}
					else if (encode)
					{
						text = string.Format(CultureInfo.CurrentCulture, dataFormatString, new object[] { text2 });
					}
					else
					{
						text = string.Format(CultureInfo.CurrentCulture, dataFormatString, new object[] { dataValue });
					}
				}
				else
				{
					if (length == 0 && this.ConvertEmptyStringToNull)
					{
						text2 = this.NullDisplayText;
					}
					else
					{
						if (!string.IsNullOrEmpty(dataFormatString))
						{
							text2 = string.Format(CultureInfo.CurrentCulture, dataFormatString, new object[] { dataValue });
						}
						if (!string.IsNullOrEmpty(text2) && encode)
						{
							text2 = HttpUtility.HtmlEncode(text2);
						}
					}
					text = text2;
				}
			}
			else
			{
				text = this.NullDisplayText;
			}
			return text;
		}

		/// <summary>Retrieves the value used for a field's value when rendering the <see cref="T:System.Web.UI.WebControls.BoundField" /> object in a designer.</summary>
		/// <returns>The value to display in the designer as the field's value.</returns>
		// Token: 0x060029B7 RID: 10679 RVA: 0x00086F15 File Offset: 0x00085115
		protected virtual object GetDesignTimeValue()
		{
			return SR.GetString("Sample_Databound_Text");
		}

		/// <summary>Retrieves the value of the field bound to the <see cref="T:System.Web.UI.WebControls.BoundField" /> object.</summary>
		/// <param name="controlContainer">The container for the field value.</param>
		/// <returns>The value of the field bound to the <see cref="T:System.Web.UI.WebControls.BoundField" />.</returns>
		/// <exception cref="T:System.Web.HttpException">The container specified by the <paramref name="controlContainer" /> parameter is <see langword="null" />.- or - The container specified by the <paramref name="controlContainer" /> parameter does not have a data item.- or - The data field was not found. </exception>
		// Token: 0x060029B8 RID: 10680 RVA: 0x00086F24 File Offset: 0x00085124
		protected virtual object GetValue(Control controlContainer)
		{
			object obj = null;
			string dataField = this.DataField;
			if (controlContainer == null)
			{
				throw new HttpException(SR.GetString("DataControlField_NoContainer"));
			}
			object dataItem = DataBinder.GetDataItem(controlContainer);
			if (dataItem == null)
			{
				if (base.DesignMode)
				{
					return this.GetDesignTimeValue();
				}
				throw new HttpException(SR.GetString("DataItem_Not_Found"));
			}
			else
			{
				if (!dataField.Equals(BoundField.ThisExpression))
				{
					if (!this.TryGetSimplePropertyValue(dataItem, out obj))
					{
						obj = DataBinder.Eval(dataItem, dataField);
					}
					return obj;
				}
				if (base.DesignMode)
				{
					return this.GetDesignTimeValue();
				}
				return dataItem;
			}
		}

		// Token: 0x060029B9 RID: 10681 RVA: 0x00086FAC File Offset: 0x000851AC
		private bool TryGetSimplePropertyValue(object dataItem, out object data)
		{
			string dataField = this.DataField;
			data = null;
			if (!this._boundFieldDescInitialized)
			{
				this._boundFieldDesc = TypeDescriptor.GetProperties(dataItem).Find(dataField, true);
				this._boundFieldDescInitialized = true;
			}
			if (this._boundFieldDesc != null)
			{
				data = this._boundFieldDesc.GetValue(dataItem);
				return true;
			}
			if (base.DesignMode)
			{
				data = this.GetDesignTimeValue();
				return true;
			}
			if (!dataField.Contains(BoundField._expressionPartSeparator))
			{
				throw new HttpException(SR.GetString("Field_Not_Found", new object[] { dataField }));
			}
			return false;
		}

		/// <summary>Initializes the <see cref="T:System.Web.UI.WebControls.BoundField" /> object.</summary>
		/// <param name="enableSorting">
		///       <see langword="true" /> if sorting is supported; otherwise, <see langword="false" />.</param>
		/// <param name="control">The data control that owns the <see cref="T:System.Web.UI.WebControls.BoundField" />.</param>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x060029BA RID: 10682 RVA: 0x00087037 File Offset: 0x00085237
		public override bool Initialize(bool enableSorting, Control control)
		{
			base.Initialize(enableSorting, control);
			this._boundFieldDesc = null;
			this._boundFieldDescInitialized = false;
			return false;
		}

		/// <summary>Initializes the specified <see cref="T:System.Web.UI.WebControls.TableCell" /> object to the specified row state.</summary>
		/// <param name="cell">The <see cref="T:System.Web.UI.WebControls.TableCell" /> to initialize.</param>
		/// <param name="cellType">One of the <see cref="T:System.Web.UI.WebControls.DataControlCellType" /> values.</param>
		/// <param name="rowState">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> values.</param>
		/// <param name="rowIndex">The zero-based index of the row.</param>
		// Token: 0x060029BB RID: 10683 RVA: 0x00087054 File Offset: 0x00085254
		public override void InitializeCell(DataControlFieldCell cell, DataControlCellType cellType, DataControlRowState rowState, int rowIndex)
		{
			string text = null;
			bool flag = false;
			bool flag2 = false;
			if (cellType == DataControlCellType.Header && this.SupportsHtmlEncode && this.HtmlEncode)
			{
				text = this.HeaderText;
				flag2 = true;
			}
			if (flag2 && !string.IsNullOrEmpty(text))
			{
				this._suppressHeaderTextFieldChange = true;
				this.HeaderText = HttpUtility.HtmlEncode(text);
				flag = true;
			}
			base.InitializeCell(cell, cellType, rowState, rowIndex);
			if (flag)
			{
				this.HeaderText = text;
				this._suppressHeaderTextFieldChange = false;
			}
			if (cellType == DataControlCellType.DataCell)
			{
				this.InitializeDataCell(cell, rowState);
			}
		}

		/// <summary>Initializes the specified <see cref="T:System.Web.UI.WebControls.TableCell" /> object to the specified row state.</summary>
		/// <param name="cell">The <see cref="T:System.Web.UI.WebControls.TableCell" /> to initialize.</param>
		/// <param name="rowState">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> values.</param>
		// Token: 0x060029BC RID: 10684 RVA: 0x000870CC File Offset: 0x000852CC
		protected virtual void InitializeDataCell(DataControlFieldCell cell, DataControlRowState rowState)
		{
			Control control = null;
			Control control2 = null;
			if (((rowState & DataControlRowState.Edit) != DataControlRowState.Normal && !this.ReadOnly) || (rowState & DataControlRowState.Insert) != DataControlRowState.Normal)
			{
				TextBox textBox = new TextBox();
				textBox.ToolTip = this.HeaderText;
				control = textBox;
				if (this.DataField.Length != 0 && (rowState & DataControlRowState.Edit) != DataControlRowState.Normal)
				{
					control2 = textBox;
				}
			}
			else if (this.DataField.Length != 0)
			{
				control2 = cell;
			}
			if (control != null)
			{
				cell.Controls.Add(control);
			}
			if (control2 != null && base.Visible)
			{
				control2.DataBinding += this.OnDataBindField;
			}
		}

		/// <summary>Binds the value of a field to the <see cref="T:System.Web.UI.WebControls.BoundField" /> object.</summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		/// <exception cref="T:System.Web.HttpException">The control to which the field value is bound is not a <see cref="T:System.Web.UI.WebControls.TextBox" /> or a <see cref="T:System.Web.UI.WebControls.TableCell" />. </exception>
		// Token: 0x060029BD RID: 10685 RVA: 0x00087158 File Offset: 0x00085358
		protected virtual void OnDataBindField(object sender, EventArgs e)
		{
			Control control = (Control)sender;
			Control namingContainer = control.NamingContainer;
			object value = this.GetValue(namingContainer);
			bool flag = this.SupportsHtmlEncode && this.HtmlEncode && control is TableCell;
			string text = this.FormatDataValue(value, flag);
			if (control is TableCell)
			{
				if (text.Length == 0)
				{
					text = "&nbsp;";
				}
				((TableCell)control).Text = text;
				return;
			}
			if (!(control is TextBox))
			{
				throw new HttpException(SR.GetString("BoundField_WrongControlType", new object[] { this.DataField }));
			}
			if (this.ApplyFormatInEditMode)
			{
				((TextBox)control).Text = text;
			}
			else if (value != null)
			{
				((TextBox)control).Text = value.ToString();
			}
			if (value != null && value.GetType().IsPrimitive)
			{
				((TextBox)control).Columns = 5;
			}
		}

		/// <summary>Restores the previously stored view-state information for this field.</summary>
		/// <param name="state">Represents the control state to be restored.</param>
		// Token: 0x060029BE RID: 10686 RVA: 0x00087236 File Offset: 0x00085436
		protected override void LoadViewState(object state)
		{
			this._dataField = null;
			this._dataFormatString = null;
			this._htmlEncodeSet = false;
			this._htmlEncodeFormatStringSet = false;
			base.LoadViewState(state);
		}

		/// <summary>Determines whether the controls contained in a <see cref="T:System.Web.UI.WebControls.BoundField" /> object support callbacks.</summary>
		// Token: 0x060029BF RID: 10687 RVA: 0x00006164 File Offset: 0x00004364
		public override void ValidateSupportsCallback()
		{
		}

		/// <summary>Represents the "this" expression.</summary>
		// Token: 0x04001E70 RID: 7792
		public static readonly string ThisExpression = "!";

		// Token: 0x04001E71 RID: 7793
		private static readonly string _expressionPartSeparator = ".";

		// Token: 0x04001E72 RID: 7794
		private PropertyDescriptor _boundFieldDesc;

		// Token: 0x04001E73 RID: 7795
		private bool _boundFieldDescInitialized;

		// Token: 0x04001E74 RID: 7796
		private string _dataField;

		// Token: 0x04001E75 RID: 7797
		private string _dataFormatString;

		// Token: 0x04001E76 RID: 7798
		private bool _htmlEncode;

		// Token: 0x04001E77 RID: 7799
		private bool _htmlEncodeSet;

		// Token: 0x04001E78 RID: 7800
		private bool _suppressHeaderTextFieldChange;

		// Token: 0x04001E79 RID: 7801
		private bool _htmlEncodeFormatString;

		// Token: 0x04001E7A RID: 7802
		private bool _htmlEncodeFormatStringSet;
	}
}
