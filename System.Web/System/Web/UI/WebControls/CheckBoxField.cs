using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a Boolean field that is displayed as a check box in a data-bound control.</summary>
	// Token: 0x02000391 RID: 913
	public class CheckBoxField : BoundField
	{
		/// <summary>Overrides the <see cref="P:System.Web.UI.WebControls.BoundField.ApplyFormatInEditMode" /> property. This property is not supported by the <see cref="T:System.Web.UI.WebControls.CheckBoxField" /> class.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases. This property is not supported, and throws a <see cref="T:System.NotSupportedException" />.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt is made to read or set the value of this property. </exception>
		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x06002B6D RID: 11117 RVA: 0x0008DEC2 File Offset: 0x0008C0C2
		// (set) Token: 0x06002B6E RID: 11118 RVA: 0x0008DEEB File Offset: 0x0008C0EB
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool ApplyFormatInEditMode
		{
			get
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[] { "ApplyFormatInEditMode" }));
				}
				return false;
			}
			set
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[] { "ApplyFormatInEditMode" }));
				}
			}
		}

		/// <summary>Gets or sets the name of the data field to bind to the <see cref="T:System.Web.UI.WebControls.CheckBoxField" /> object.</summary>
		/// <returns>The name of the data field to bind to the <see cref="T:System.Web.UI.WebControls.CheckBoxField" />. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x06002B6F RID: 11119 RVA: 0x0008DF13 File Offset: 0x0008C113
		// (set) Token: 0x06002B70 RID: 11120 RVA: 0x0008DF1B File Offset: 0x0008C11B
		[TypeConverter("System.Web.UI.Design.DataSourceBooleanViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		public override string DataField
		{
			get
			{
				return base.DataField;
			}
			set
			{
				base.DataField = value;
			}
		}

		/// <summary>Gets or sets the string that specifies the display format for the value of the field. This property is not supported by the <see cref="T:System.Web.UI.WebControls.CheckBoxField" /> class.</summary>
		/// <returns>A formatting string that specifies the display format for the value of the field. This property is not supported, and throws a <see cref="T:System.NotSupportedException" />.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt is made to read or set the value of this property. </exception>
		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06002B71 RID: 11121 RVA: 0x0008DF24 File Offset: 0x0008C124
		// (set) Token: 0x06002B72 RID: 11122 RVA: 0x0008DF51 File Offset: 0x0008C151
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string DataFormatString
		{
			get
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[] { "DataFormatString" }));
				}
				return string.Empty;
			}
			set
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[] { "DataFormatString" }));
				}
			}
		}

		/// <summary>Overrides the <see cref="P:System.Web.UI.WebControls.BoundField.HtmlEncode" /> property. This property is not supported by the <see cref="T:System.Web.UI.WebControls.CheckBoxField" /> class.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases. This property is not supported and throws a <see cref="T:System.NotSupportedException" />.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt is made to read or set the value of this property. </exception>
		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x06002B73 RID: 11123 RVA: 0x0008DF79 File Offset: 0x0008C179
		// (set) Token: 0x06002B74 RID: 11124 RVA: 0x0008DFA2 File Offset: 0x0008C1A2
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool HtmlEncode
		{
			get
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[] { "HtmlEncode" }));
				}
				return false;
			}
			set
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[] { "HtmlEncode" }));
				}
			}
		}

		/// <summary>Gets or sets a value that indicates whether the formatted text should be HTML encoded before it is displayed.</summary>
		/// <returns>
		///     <see langword="true" /> if the text should be HTML encoded; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x06002B75 RID: 11125 RVA: 0x0008DFCA File Offset: 0x0008C1CA
		// (set) Token: 0x06002B76 RID: 11126 RVA: 0x0008DFF3 File Offset: 0x0008C1F3
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool HtmlEncodeFormatString
		{
			get
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[] { "HtmlEncodeFormatString" }));
				}
				return false;
			}
			set
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[] { "HtmlEncodeFormatString" }));
				}
			}
		}

		/// <summary>Gets or sets the text displayed for a field when the field's value is <see langword="null" />. This property is not supported by the <see cref="T:System.Web.UI.WebControls.CheckBoxField" /> class.</summary>
		/// <returns>The text displayed for a field with a value of <see langword="null" />. This property is not supported, and throws a <see cref="T:System.NotSupportedException" />.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt is made to read or set the value of this property. </exception>
		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x06002B77 RID: 11127 RVA: 0x0008E01B File Offset: 0x0008C21B
		// (set) Token: 0x06002B78 RID: 11128 RVA: 0x0008E048 File Offset: 0x0008C248
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string NullDisplayText
		{
			get
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[] { "NullDisplayText" }));
				}
				return string.Empty;
			}
			set
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[] { "NullDisplayText" }));
				}
			}
		}

		/// <summary>Gets a Boolean value indicating whether the control supports HTML encoding.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x06002B79 RID: 11129 RVA: 0x00007722 File Offset: 0x00005922
		protected override bool SupportsHtmlEncode
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets or sets the caption to display next to each check box in a <see cref="T:System.Web.UI.WebControls.CheckBoxField" /> object.</summary>
		/// <returns>The caption displayed next to each check box in the <see cref="T:System.Web.UI.WebControls.CheckBoxField" />. The default is an empty string ("").</returns>
		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x06002B7A RID: 11130 RVA: 0x0008E070 File Offset: 0x0008C270
		// (set) Token: 0x06002B7B RID: 11131 RVA: 0x000884D9 File Offset: 0x000866D9
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("CheckBoxField_Text")]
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

		/// <summary>Overrides the <see cref="P:System.Web.UI.WebControls.BoundField.ConvertEmptyStringToNull" /> property. This property is not supported by the <see cref="T:System.Web.UI.WebControls.CheckBoxField" /> class.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases. This property is not supported and throws a <see cref="T:System.NotSupportedException" />.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt is made to read or set the value of this property. </exception>
		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x06002B7C RID: 11132 RVA: 0x0008E09D File Offset: 0x0008C29D
		// (set) Token: 0x06002B7D RID: 11133 RVA: 0x0008E0C6 File Offset: 0x0008C2C6
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool ConvertEmptyStringToNull
		{
			get
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[] { "ConvertEmptyStringToNull" }));
				}
				return false;
			}
			set
			{
				if (!this._suppressPropertyThrows)
				{
					throw new NotSupportedException(SR.GetString("CheckBoxField_NotSupported", new object[] { "ConvertEmptyStringToNull" }));
				}
			}
		}

		/// <summary>Copies the properties of the current <see cref="T:System.Web.UI.WebControls.CheckBoxField" /> object to the specified <see cref="T:System.Web.UI.WebControls.DataControlField" /> object.</summary>
		/// <param name="newField">The <see cref="T:System.Web.UI.WebControls.DataControlField" /> to copy the properties of the current <see cref="T:System.Web.UI.WebControls.CheckBoxField" /> to.</param>
		// Token: 0x06002B7E RID: 11134 RVA: 0x0008E0EE File Offset: 0x0008C2EE
		protected override void CopyProperties(DataControlField newField)
		{
			((CheckBoxField)newField).Text = this.Text;
			this._suppressPropertyThrows = true;
			((CheckBoxField)newField)._suppressPropertyThrows = true;
			base.CopyProperties(newField);
			this._suppressPropertyThrows = false;
			((CheckBoxField)newField)._suppressPropertyThrows = false;
		}

		/// <summary>Creates an empty <see cref="T:System.Web.UI.WebControls.CheckBoxField" /> object.</summary>
		/// <returns>An empty <see cref="T:System.Web.UI.WebControls.CheckBoxField" />.</returns>
		// Token: 0x06002B7F RID: 11135 RVA: 0x0008E12E File Offset: 0x0008C32E
		protected override DataControlField CreateField()
		{
			return new CheckBoxField();
		}

		/// <summary>Fills the specified <see cref="T:System.Collections.IDictionary" /> object with the values from the specified <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> object.</summary>
		/// <param name="dictionary">A <see cref="T:System.Collections.IDictionary" /> used to store the values of the specified cell.</param>
		/// <param name="cell">The <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> that contains the values to retrieve.</param>
		/// <param name="rowState">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> values.</param>
		/// <param name="includeReadOnly">
		///       <see langword="true" /> to include the values of read-only fields; otherwise, <see langword="false" />.</param>
		// Token: 0x06002B80 RID: 11136 RVA: 0x0008E138 File Offset: 0x0008C338
		public override void ExtractValuesFromCell(IOrderedDictionary dictionary, DataControlFieldCell cell, DataControlRowState rowState, bool includeReadOnly)
		{
			string dataField = this.DataField;
			object obj = null;
			if (cell.Controls.Count > 0)
			{
				Control control = cell.Controls[0];
				CheckBox checkBox = control as CheckBox;
				if (checkBox != null && (includeReadOnly || checkBox.Enabled))
				{
					obj = checkBox.Checked;
				}
			}
			if (obj != null)
			{
				if (dictionary.Contains(dataField))
				{
					dictionary[dataField] = obj;
					return;
				}
				dictionary.Add(dataField, obj);
			}
		}

		/// <summary>Retrieves the value used for the field's value when rendering the <see cref="T:System.Web.UI.WebControls.CheckBoxField" /> object in a designer.</summary>
		/// <returns>Always returns <see langword="true" />.</returns>
		// Token: 0x06002B81 RID: 11137 RVA: 0x0008E1AA File Offset: 0x0008C3AA
		protected override object GetDesignTimeValue()
		{
			return true;
		}

		/// <summary>Initializes the specified <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> object to the specified row state.</summary>
		/// <param name="cell">The <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> to initialize.</param>
		/// <param name="rowState">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> values.</param>
		// Token: 0x06002B82 RID: 11138 RVA: 0x0008E1B4 File Offset: 0x0008C3B4
		protected override void InitializeDataCell(DataControlFieldCell cell, DataControlRowState rowState)
		{
			CheckBox checkBox = null;
			CheckBox checkBox2 = null;
			if (((rowState & DataControlRowState.Edit) != DataControlRowState.Normal && !this.ReadOnly) || (rowState & DataControlRowState.Insert) != DataControlRowState.Normal)
			{
				CheckBox checkBox3 = new CheckBox();
				checkBox3.ToolTip = this.HeaderText;
				checkBox = checkBox3;
				if (this.DataField.Length != 0 && (rowState & DataControlRowState.Edit) != DataControlRowState.Normal)
				{
					checkBox2 = checkBox3;
				}
			}
			else if (this.DataField.Length != 0)
			{
				CheckBox checkBox4 = new CheckBox();
				checkBox4.Text = this.Text;
				checkBox4.Enabled = false;
				checkBox = checkBox4;
				checkBox2 = checkBox4;
			}
			if (checkBox != null)
			{
				cell.Controls.Add(checkBox);
			}
			if (checkBox2 != null && base.Visible)
			{
				checkBox2.DataBinding += this.OnDataBindField;
			}
		}

		/// <summary>Binds the value of a field to a check box in the <see cref="T:System.Web.UI.WebControls.CheckBoxField" /> object.</summary>
		/// <param name="sender">The source of the event. </param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		/// <exception cref="T:System.Web.HttpException">The control to which the field value is bound is not a <see cref="T:System.Web.UI.WebControls.CheckBox" /> control.- or -The field value cannot be converted to a Boolean value. </exception>
		// Token: 0x06002B83 RID: 11139 RVA: 0x0008E258 File Offset: 0x0008C458
		protected override void OnDataBindField(object sender, EventArgs e)
		{
			Control control = (Control)sender;
			Control namingContainer = control.NamingContainer;
			object value = this.GetValue(namingContainer);
			if (!(control is CheckBox))
			{
				throw new HttpException(SR.GetString("CheckBoxField_WrongControlType", new object[] { this.DataField }));
			}
			if (DataBinder.IsNull(value))
			{
				((CheckBox)control).Checked = false;
			}
			else if (value is bool)
			{
				((CheckBox)control).Checked = (bool)value;
			}
			else
			{
				try
				{
					((CheckBox)control).Checked = bool.Parse(value.ToString());
				}
				catch (FormatException ex)
				{
					throw new HttpException(SR.GetString("CheckBoxField_CouldntParseAsBoolean", new object[] { this.DataField }), ex);
				}
			}
			((CheckBox)control).Text = this.Text;
		}

		/// <summary>Determines whether the controls contained in a <see cref="T:System.Web.UI.WebControls.CheckBoxField" /> object support callbacks.</summary>
		// Token: 0x06002B84 RID: 11140 RVA: 0x00006164 File Offset: 0x00004364
		public override void ValidateSupportsCallback()
		{
		}

		// Token: 0x04001F13 RID: 7955
		private bool _suppressPropertyThrows;
	}
}
