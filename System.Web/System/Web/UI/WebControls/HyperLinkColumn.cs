using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>A column type for the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control that contains a hyperlink for each item in the column.</summary>
	// Token: 0x02000436 RID: 1078
	public class HyperLinkColumn : DataGridColumn
	{
		/// <summary>Gets or sets the field from a data source to bind to the URL of the hyperlinks in the <see cref="T:System.Web.UI.WebControls.HyperLinkColumn" />.</summary>
		/// <returns>The field from a data source to bind to the URL of the hyperlinks in the <see cref="T:System.Web.UI.WebControls.HyperLinkColumn" />.</returns>
		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x06003439 RID: 13369 RVA: 0x000A9D7C File Offset: 0x000A7F7C
		// (set) Token: 0x0600343A RID: 13370 RVA: 0x000A9DA9 File Offset: 0x000A7FA9
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("HyperLinkColumn_DataNavigateUrlField")]
		public virtual string DataNavigateUrlField
		{
			get
			{
				object obj = base.ViewState["DataNavigateUrlField"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["DataNavigateUrlField"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets the display format for the URL of the hyperlinks in the <see cref="T:System.Web.UI.WebControls.HyperLinkColumn" /> when the URL is data-bound to a field in a data source.</summary>
		/// <returns>The string that specifies the display format for the URL of the hyperlinks in the <see cref="T:System.Web.UI.WebControls.HyperLinkColumn" /> when the URL is data-bound to a field in a data source. The default value is <see cref="F:System.String.Empty" />, which indicates that this property is not set.</returns>
		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x0600343B RID: 13371 RVA: 0x000A9DC4 File Offset: 0x000A7FC4
		// (set) Token: 0x0600343C RID: 13372 RVA: 0x000A9DF1 File Offset: 0x000A7FF1
		[WebCategory("Data")]
		[DefaultValue("")]
		[Description("The formatting applied to the value bound to the NavigateUrl property.")]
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
				base.ViewState["DataNavigateUrlFormatString"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets the field from a data source to bind to the text caption of the hyperlinks in the <see cref="T:System.Web.UI.WebControls.HyperLinkColumn" />.</summary>
		/// <returns>The field name from a data source to bind to the text caption of the hyperlinks in <see cref="T:System.Web.UI.WebControls.HyperLinkColumn" />.</returns>
		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x0600343D RID: 13373 RVA: 0x000A9E0C File Offset: 0x000A800C
		// (set) Token: 0x0600343E RID: 13374 RVA: 0x00088045 File Offset: 0x00086245
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("HyperLinkColumn_DataTextField")]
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

		/// <summary>Gets or sets the display format for the text caption of the hyperlinks in the <see cref="T:System.Web.UI.WebControls.HyperLinkColumn" /> column.</summary>
		/// <returns>The string that specifies the display format for the text caption of the hyperlinks in the column. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x0600343F RID: 13375 RVA: 0x000A9E3C File Offset: 0x000A803C
		// (set) Token: 0x06003440 RID: 13376 RVA: 0x0008808D File Offset: 0x0008628D
		[WebCategory("Data")]
		[DefaultValue("")]
		[Description("The formatting applied to the value bound to the Text property.")]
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

		/// <summary>Gets or sets the URL to link to when a hyperlink in the column is clicked.</summary>
		/// <returns>The URL to link to when a hyperlink in the column is clicked.</returns>
		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x06003441 RID: 13377 RVA: 0x000A9E6C File Offset: 0x000A806C
		// (set) Token: 0x06003442 RID: 13378 RVA: 0x000A9E99 File Offset: 0x000A8099
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[UrlProperty]
		[WebSysDescription("HyperLinkColumn_NavigateUrl")]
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
				base.ViewState["NavigateUrl"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets the target window or frame to display the Web page content that is linked to when the hyperlink in the column is clicked.</summary>
		/// <returns>The target window or frame to load the Web page linked to when a hyperlink in the column is clicked. The default value is an empty string (""), which refreshes the window or frame with focus.</returns>
		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x06003443 RID: 13379 RVA: 0x000A9EB4 File Offset: 0x000A80B4
		// (set) Token: 0x06003444 RID: 13380 RVA: 0x000A9EE1 File Offset: 0x000A80E1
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
				base.ViewState["Target"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets the text caption to display for the hyperlinks in the column.</summary>
		/// <returns>The text caption for the hyperlinks in the column. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x06003445 RID: 13381 RVA: 0x000A9EFC File Offset: 0x000A80FC
		// (set) Token: 0x06003446 RID: 13382 RVA: 0x000880D5 File Offset: 0x000862D5
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("HyperLinkColumn_Text")]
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

		/// <summary>Formats a data-bound URL using the format specified by the <see cref="P:System.Web.UI.WebControls.HyperLinkColumn.DataNavigateUrlFormatString" /> property.</summary>
		/// <param name="dataUrlValue">The data-bound URL to format. </param>
		/// <returns>The data-bound URL in the format specified by the <see cref="P:System.Web.UI.WebControls.HyperLinkColumn.DataNavigateUrlFormatString" /> property.</returns>
		// Token: 0x06003447 RID: 13383 RVA: 0x000A9F2C File Offset: 0x000A812C
		protected virtual string FormatDataNavigateUrlValue(object dataUrlValue)
		{
			string text = string.Empty;
			if (!DataBinder.IsNull(dataUrlValue))
			{
				string dataNavigateUrlFormatString = this.DataNavigateUrlFormatString;
				if (dataNavigateUrlFormatString.Length == 0)
				{
					text = dataUrlValue.ToString();
				}
				else
				{
					text = string.Format(CultureInfo.CurrentCulture, dataNavigateUrlFormatString, new object[] { dataUrlValue });
				}
			}
			return text;
		}

		/// <summary>Formats a data-bound text caption using the format specified by the <see cref="P:System.Web.UI.WebControls.HyperLinkColumn.DataTextFormatString" /> property.</summary>
		/// <param name="dataTextValue">The data-bound URL to format. </param>
		/// <returns>The data-bound text caption in the format specified by the <see cref="P:System.Web.UI.WebControls.HyperLinkColumn.DataTextFormatString" /> property.</returns>
		// Token: 0x06003448 RID: 13384 RVA: 0x000A9F78 File Offset: 0x000A8178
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

		/// <summary>Provides the base implementation to reset a column derived from the <see cref="T:System.Web.UI.WebControls.DataGridColumn" /> class to its initial state.</summary>
		// Token: 0x06003449 RID: 13385 RVA: 0x000A9FC2 File Offset: 0x000A81C2
		public override void Initialize()
		{
			base.Initialize();
			this.textFieldDesc = null;
			this.urlFieldDesc = null;
		}

		/// <summary>Initializes the cell representing this column with the contained hyperlink.</summary>
		/// <param name="cell">The cell to be initialized. </param>
		/// <param name="columnIndex">The index of the column that contains the cell. </param>
		/// <param name="itemType">The type of item that the cell is part of. </param>
		// Token: 0x0600344A RID: 13386 RVA: 0x000A9FD8 File Offset: 0x000A81D8
		public override void InitializeCell(TableCell cell, int columnIndex, ListItemType itemType)
		{
			base.InitializeCell(cell, columnIndex, itemType);
			if (itemType != ListItemType.Header && itemType != ListItemType.Footer)
			{
				HyperLink hyperLink = new HyperLink();
				hyperLink.Text = this.Text;
				hyperLink.NavigateUrl = this.NavigateUrl;
				hyperLink.Target = this.Target;
				if (this.DataNavigateUrlField.Length != 0 || this.DataTextField.Length != 0)
				{
					hyperLink.DataBinding += this.OnDataBindColumn;
				}
				cell.Controls.Add(hyperLink);
			}
		}

		// Token: 0x0600344B RID: 13387 RVA: 0x000AA058 File Offset: 0x000A8258
		private void OnDataBindColumn(object sender, EventArgs e)
		{
			HyperLink hyperLink = (HyperLink)sender;
			DataGridItem dataGridItem = (DataGridItem)hyperLink.NamingContainer;
			object dataItem = dataGridItem.DataItem;
			if (this.textFieldDesc == null && this.urlFieldDesc == null)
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
				text = this.DataNavigateUrlField;
				if (text.Length != 0)
				{
					this.urlFieldDesc = properties.Find(text, true);
					if (this.urlFieldDesc == null && !base.DesignMode)
					{
						throw new HttpException(SR.GetString("Field_Not_Found", new object[] { text }));
					}
				}
			}
			if (this.textFieldDesc != null)
			{
				object value = this.textFieldDesc.GetValue(dataItem);
				string text2 = this.FormatDataTextValue(value);
				hyperLink.Text = text2;
			}
			else if (base.DesignMode && this.DataTextField.Length != 0)
			{
				hyperLink.Text = SR.GetString("Sample_Databound_Text");
			}
			if (this.urlFieldDesc != null)
			{
				object value2 = this.urlFieldDesc.GetValue(dataItem);
				string text3 = this.FormatDataNavigateUrlValue(value2);
				hyperLink.NavigateUrl = text3;
				return;
			}
			if (base.DesignMode && this.DataNavigateUrlField.Length != 0)
			{
				hyperLink.NavigateUrl = "url";
			}
		}

		// Token: 0x04002194 RID: 8596
		private PropertyDescriptor textFieldDesc;

		// Token: 0x04002195 RID: 8597
		private PropertyDescriptor urlFieldDesc;
	}
}
