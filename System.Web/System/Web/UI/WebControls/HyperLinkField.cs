using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a field that is displayed as a hyperlink in a data-bound control.</summary>
	// Token: 0x02000437 RID: 1079
	public class HyperLinkField : DataControlField
	{
		/// <summary>Gets or sets the names of the fields from the data source used to construct the URLs for the hyperlinks in the <see cref="T:System.Web.UI.WebControls.HyperLinkField" /> object.</summary>
		/// <returns>An array containing the names of the fields from the data source used to construct the URLs for the hyperlinks in the <see cref="T:System.Web.UI.WebControls.HyperLinkField" />. The default is an empty array, indicating that <see cref="P:System.Web.UI.WebControls.HyperLinkField.DataNavigateUrlFields" /> is not set.</returns>
		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x0600344D RID: 13389 RVA: 0x000AA1CC File Offset: 0x000A83CC
		// (set) Token: 0x0600344E RID: 13390 RVA: 0x000AA204 File Offset: 0x000A8404
		[WebCategory("Data")]
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.DataFieldEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[TypeConverter(typeof(StringArrayConverter))]
		[WebSysDescription("HyperLinkField_DataNavigateUrlFields")]
		public virtual string[] DataNavigateUrlFields
		{
			get
			{
				object obj = base.ViewState["DataNavigateUrlFields"];
				if (obj != null)
				{
					return (string[])((string[])obj).Clone();
				}
				return new string[0];
			}
			set
			{
				string[] array = base.ViewState["DataNavigateUrlFields"] as string[];
				if (!this.StringArraysEqual(array, value))
				{
					if (value != null)
					{
						base.ViewState["DataNavigateUrlFields"] = (string[])value.Clone();
					}
					else
					{
						base.ViewState["DataNavigateUrlFields"] = null;
					}
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the string that specifies the format in which the URLs for the hyperlinks in a <see cref="T:System.Web.UI.WebControls.HyperLinkField" /> object are rendered.</summary>
		/// <returns>A string that specifies the format in which the URLs for the hyperlinks in a <see cref="T:System.Web.UI.WebControls.HyperLinkField" /> are rendered. The default is an empty string (""), which indicates that no special formatting is applied to the URL values.</returns>
		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x0600344F RID: 13391 RVA: 0x000AA268 File Offset: 0x000A8468
		// (set) Token: 0x06003450 RID: 13392 RVA: 0x000AA295 File Offset: 0x000A8495
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("HyperLinkField_DataNavigateUrlFormatString")]
		public virtual string DataNavigateUrlFormatString
		{
			get
			{
				object obj = base.ViewState["DataNavigateUrlFormatString"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["DataNavigateUrlFormatString"]))
				{
					base.ViewState["DataNavigateUrlFormatString"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the name of the field from the data source containing the text to display for the hyperlink captions in the <see cref="T:System.Web.UI.WebControls.HyperLinkField" /> object.</summary>
		/// <returns>The name of the field from the data source containing the values to display for the hyperlink captions in the <see cref="T:System.Web.UI.WebControls.HyperLinkField" />. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x06003451 RID: 13393 RVA: 0x000AA2C8 File Offset: 0x000A84C8
		// (set) Token: 0x06003452 RID: 13394 RVA: 0x000883B9 File Offset: 0x000865B9
		[WebCategory("Data")]
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebSysDescription("HyperLinkField_DataTextField")]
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

		/// <summary>Get or sets the string that specifies the format in which the hyperlink captions in a <see cref="T:System.Web.UI.WebControls.HyperLinkField" /> object are displayed.</summary>
		/// <returns>A string that specifies the format in which the hyperlink captions in a <see cref="T:System.Web.UI.WebControls.HyperLinkField" /> are displayed. The default is an empty string (""), which indicates that no special formatting is applied to the hyperlink captions.</returns>
		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x06003453 RID: 13395 RVA: 0x000AA2F8 File Offset: 0x000A84F8
		// (set) Token: 0x06003454 RID: 13396 RVA: 0x00088419 File Offset: 0x00086619
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("HyperLinkField_DataTextFormatString")]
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

		/// <summary>Gets or sets the URL to navigate to when a hyperlink in a <see cref="T:System.Web.UI.WebControls.HyperLinkField" /> object is clicked.</summary>
		/// <returns>The URL to navigate to when a hyperlink in a <see cref="T:System.Web.UI.WebControls.HyperLinkField" /> is clicked. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x06003455 RID: 13397 RVA: 0x000AA328 File Offset: 0x000A8528
		// (set) Token: 0x06003456 RID: 13398 RVA: 0x000AA355 File Offset: 0x000A8555
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("HyperLinkField_NavigateUrl")]
		public virtual string NavigateUrl
		{
			get
			{
				object obj = base.ViewState["NavigateUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["NavigateUrl"]))
				{
					base.ViewState["NavigateUrl"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the target window or frame in which to display the Web page linked to when a hyperlink in a <see cref="T:System.Web.UI.WebControls.HyperLinkField" /> object is clicked.</summary>
		/// <returns>The target window or frame in which to load the Web page linked to when a hyperlink in a <see cref="T:System.Web.UI.WebControls.HyperLinkField" /> is clicked. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x06003457 RID: 13399 RVA: 0x000AA388 File Offset: 0x000A8588
		// (set) Token: 0x06003458 RID: 13400 RVA: 0x000AA3B5 File Offset: 0x000A85B5
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[TypeConverter(typeof(TargetConverter))]
		[WebSysDescription("HyperLink_Target")]
		public virtual string Target
		{
			get
			{
				object obj = base.ViewState["Target"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["Target"]))
				{
					base.ViewState["Target"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the text to display for each hyperlink in the <see cref="T:System.Web.UI.WebControls.HyperLinkField" /> object.</summary>
		/// <returns>The text to display for each hyperlink in the <see cref="T:System.Web.UI.WebControls.HyperLinkField" />. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x06003459 RID: 13401 RVA: 0x000AA3E8 File Offset: 0x000A85E8
		// (set) Token: 0x0600345A RID: 13402 RVA: 0x000884D9 File Offset: 0x000866D9
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("HyperLinkField_Text")]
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

		/// <summary>Copies the properties of the current <see cref="T:System.Web.UI.WebControls.HyperLinkField" /> object to the specified object.</summary>
		/// <param name="newField">The <see cref="T:System.Web.UI.WebControls.DataControlField" />-derived object that receives the copy.</param>
		// Token: 0x0600345B RID: 13403 RVA: 0x000AA418 File Offset: 0x000A8618
		protected override void CopyProperties(DataControlField newField)
		{
			((HyperLinkField)newField).DataNavigateUrlFields = this.DataNavigateUrlFields;
			((HyperLinkField)newField).DataNavigateUrlFormatString = this.DataNavigateUrlFormatString;
			((HyperLinkField)newField).DataTextField = this.DataTextField;
			((HyperLinkField)newField).DataTextFormatString = this.DataTextFormatString;
			((HyperLinkField)newField).NavigateUrl = this.NavigateUrl;
			((HyperLinkField)newField).Target = this.Target;
			((HyperLinkField)newField).Text = this.Text;
			base.CopyProperties(newField);
		}

		/// <summary>Returns a new instance of the <see cref="T:System.Web.UI.WebControls.HyperLinkField" /> class.</summary>
		/// <returns>A new instance of <see cref="T:System.Web.UI.WebControls.HyperLinkField" />.</returns>
		// Token: 0x0600345C RID: 13404 RVA: 0x000AA4A3 File Offset: 0x000A86A3
		protected override DataControlField CreateField()
		{
			return new HyperLinkField();
		}

		/// <summary>Formats the navigation URL using the format string specified by the <see cref="P:System.Web.UI.WebControls.HyperLinkField.DataNavigateUrlFormatString" /> property.</summary>
		/// <param name="dataUrlValues">An array of values to combine with the format string.</param>
		/// <returns>The formatted URL value.</returns>
		// Token: 0x0600345D RID: 13405 RVA: 0x000AA4AC File Offset: 0x000A86AC
		protected virtual string FormatDataNavigateUrlValue(object[] dataUrlValues)
		{
			string text = string.Empty;
			if (dataUrlValues != null)
			{
				string dataNavigateUrlFormatString = this.DataNavigateUrlFormatString;
				if (dataNavigateUrlFormatString.Length == 0)
				{
					if (dataUrlValues.Length != 0 && !DataBinder.IsNull(dataUrlValues[0]))
					{
						text = dataUrlValues[0].ToString();
					}
				}
				else
				{
					text = string.Format(CultureInfo.CurrentCulture, dataNavigateUrlFormatString, dataUrlValues);
				}
			}
			return text;
		}

		/// <summary>Formats the caption text using the format string specified by the <see cref="P:System.Web.UI.WebControls.HyperLinkField.DataTextFormatString" /> property.</summary>
		/// <param name="dataTextValue">The text value to format. </param>
		/// <returns>The formatted text value.</returns>
		// Token: 0x0600345E RID: 13406 RVA: 0x000AA4F8 File Offset: 0x000A86F8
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

		/// <summary>Initializes the <see cref="T:System.Web.UI.WebControls.HyperLinkField" /> object.</summary>
		/// <param name="enableSorting">
		///       <see langword="true" /> if sorting is supported; otherwise, <see langword="false" />.</param>
		/// <param name="control">The data control that acts as the parent for the <see cref="T:System.Web.UI.WebControls.HyperLinkField" />.</param>
		/// <returns>Always returns <see langword="false" />.</returns>
		// Token: 0x0600345F RID: 13407 RVA: 0x000AA542 File Offset: 0x000A8742
		public override bool Initialize(bool enableSorting, Control control)
		{
			base.Initialize(enableSorting, control);
			this.textFieldDesc = null;
			this.urlFieldDescs = null;
			return false;
		}

		/// <summary>Initializes a cell in a <see cref="T:System.Web.UI.WebControls.HyperLinkField" /> object.</summary>
		/// <param name="cell">A <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> that contains the text or controls of the <see cref="T:System.Web.UI.WebControls.HyperLinkField" />.</param>
		/// <param name="cellType">One of the <see cref="T:System.Web.UI.WebControls.DataControlCellType" /> values.</param>
		/// <param name="rowState">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> values that specifies the state of the row containing the <see cref="T:System.Web.UI.WebControls.HyperLinkField" />.</param>
		/// <param name="rowIndex">The index of the row in the table.</param>
		// Token: 0x06003460 RID: 13408 RVA: 0x000AA55C File Offset: 0x000A875C
		public override void InitializeCell(DataControlFieldCell cell, DataControlCellType cellType, DataControlRowState rowState, int rowIndex)
		{
			base.InitializeCell(cell, cellType, rowState, rowIndex);
			if (cellType == DataControlCellType.DataCell)
			{
				HyperLink hyperLink = new HyperLink();
				hyperLink.Text = this.Text;
				hyperLink.NavigateUrl = this.NavigateUrl;
				hyperLink.Target = this.Target;
				if ((rowState & DataControlRowState.Insert) == DataControlRowState.Normal && base.Visible)
				{
					if (this.DataNavigateUrlFields.Length != 0 || this.DataTextField.Length != 0)
					{
						hyperLink.DataBinding += this.OnDataBindField;
					}
					cell.Controls.Add(hyperLink);
				}
			}
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x000AA5E4 File Offset: 0x000A87E4
		private void OnDataBindField(object sender, EventArgs e)
		{
			HyperLink hyperLink = (HyperLink)sender;
			Control namingContainer = hyperLink.NamingContainer;
			if (namingContainer == null)
			{
				throw new HttpException(SR.GetString("DataControlField_NoContainer"));
			}
			object dataItem = DataBinder.GetDataItem(namingContainer);
			if (dataItem == null && !base.DesignMode)
			{
				throw new HttpException(SR.GetString("DataItem_Not_Found"));
			}
			if (this.textFieldDesc == null && this.urlFieldDescs == null)
			{
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(dataItem);
				string text = this.DataTextField;
				if (text.Length != 0)
				{
					this.textFieldDesc = properties.Find(text, true);
					if (this.textFieldDesc == null && !base.DesignMode)
					{
						throw new HttpException(SR.GetString("Field_Not_Found", new object[] { text }));
					}
				}
				string[] dataNavigateUrlFields = this.DataNavigateUrlFields;
				int num = dataNavigateUrlFields.Length;
				this.urlFieldDescs = new PropertyDescriptor[num];
				for (int i = 0; i < num; i++)
				{
					text = dataNavigateUrlFields[i];
					if (text.Length != 0)
					{
						this.urlFieldDescs[i] = properties.Find(text, true);
						if (this.urlFieldDescs[i] == null && !base.DesignMode)
						{
							throw new HttpException(SR.GetString("Field_Not_Found", new object[] { text }));
						}
					}
				}
			}
			string text2 = string.Empty;
			if (this.textFieldDesc != null && dataItem != null)
			{
				object value = this.textFieldDesc.GetValue(dataItem);
				text2 = this.FormatDataTextValue(value);
			}
			if (base.DesignMode && this.DataTextField.Length != 0 && text2.Length == 0)
			{
				text2 = SR.GetString("Sample_Databound_Text");
			}
			if (text2.Length > 0)
			{
				hyperLink.Text = text2;
			}
			int num2 = this.urlFieldDescs.Length;
			string text3 = string.Empty;
			if (this.urlFieldDescs != null && num2 > 0 && dataItem != null)
			{
				object[] array = new object[num2];
				for (int j = 0; j < num2; j++)
				{
					if (this.urlFieldDescs[j] != null)
					{
						array[j] = this.urlFieldDescs[j].GetValue(dataItem);
					}
				}
				string text4 = this.FormatDataNavigateUrlValue(array);
				if (!CrossSiteScriptingValidation.IsDangerousUrl(text4))
				{
					text3 = text4;
				}
			}
			if (base.DesignMode && this.DataNavigateUrlFields.Length != 0 && text3.Length == 0)
			{
				text3 = "url";
			}
			if (text3.Length > 0)
			{
				hyperLink.NavigateUrl = text3;
			}
		}

		// Token: 0x06003462 RID: 13410 RVA: 0x000AA824 File Offset: 0x000A8A24
		private bool StringArraysEqual(string[] arr1, string[] arr2)
		{
			if (arr1 == null && arr2 == null)
			{
				return true;
			}
			if (arr1 == null || arr2 == null)
			{
				return false;
			}
			if (arr1.Length != arr2.Length)
			{
				return false;
			}
			for (int i = 0; i < arr1.Length; i++)
			{
				if (!string.Equals(arr1[i], arr2[i]))
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>Indicates that the controls contained by the <see cref="T:System.Web.UI.WebControls.HyperLinkField" /> object support callbacks.</summary>
		// Token: 0x06003463 RID: 13411 RVA: 0x00006164 File Offset: 0x00004364
		public override void ValidateSupportsCallback()
		{
		}

		// Token: 0x04002196 RID: 8598
		private PropertyDescriptor textFieldDesc;

		// Token: 0x04002197 RID: 8599
		private PropertyDescriptor[] urlFieldDescs;
	}
}
