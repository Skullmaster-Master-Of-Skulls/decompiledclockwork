using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x020005BA RID: 1466
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class HyperLinkColumn : DataGridColumn
	{
		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x060047A1 RID: 18337 RVA: 0x00124A3C File Offset: 0x00123A3C
		// (set) Token: 0x060047A2 RID: 18338 RVA: 0x00124A69 File Offset: 0x00123A69
		[WebSysDescription("HyperLinkColumn_DataNavigateUrlField")]
		[DefaultValue("")]
		[WebCategory("Data")]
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

		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x060047A3 RID: 18339 RVA: 0x00124A84 File Offset: 0x00123A84
		// (set) Token: 0x060047A4 RID: 18340 RVA: 0x00124AB1 File Offset: 0x00123AB1
		[DefaultValue("")]
		[WebCategory("Data")]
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

		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x060047A5 RID: 18341 RVA: 0x00124ACC File Offset: 0x00123ACC
		// (set) Token: 0x060047A6 RID: 18342 RVA: 0x00124AF9 File Offset: 0x00123AF9
		[WebSysDescription("HyperLinkColumn_DataTextField")]
		[WebCategory("Data")]
		[DefaultValue("")]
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

		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x060047A7 RID: 18343 RVA: 0x00124B14 File Offset: 0x00123B14
		// (set) Token: 0x060047A8 RID: 18344 RVA: 0x00124B41 File Offset: 0x00123B41
		[DefaultValue("")]
		[Description("The formatting applied to the value bound to the Text property.")]
		[WebCategory("Data")]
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

		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x060047A9 RID: 18345 RVA: 0x00124B5C File Offset: 0x00123B5C
		// (set) Token: 0x060047AA RID: 18346 RVA: 0x00124B89 File Offset: 0x00123B89
		[WebCategory("Behavior")]
		[WebSysDescription("HyperLinkColumn_NavigateUrl")]
		[DefaultValue("")]
		[UrlProperty]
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

		// Token: 0x170011AA RID: 4522
		// (get) Token: 0x060047AB RID: 18347 RVA: 0x00124BA4 File Offset: 0x00123BA4
		// (set) Token: 0x060047AC RID: 18348 RVA: 0x00124BD1 File Offset: 0x00123BD1
		[WebCategory("Behavior")]
		[TypeConverter(typeof(TargetConverter))]
		[WebSysDescription("HyperLink_Target")]
		[DefaultValue("")]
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

		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x060047AD RID: 18349 RVA: 0x00124BEC File Offset: 0x00123BEC
		// (set) Token: 0x060047AE RID: 18350 RVA: 0x00124C19 File Offset: 0x00123C19
		[DefaultValue("")]
		[WebSysDescription("HyperLinkColumn_Text")]
		[WebCategory("Appearance")]
		[Localizable(true)]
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

		// Token: 0x060047AF RID: 18351 RVA: 0x00124C34 File Offset: 0x00123C34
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

		// Token: 0x060047B0 RID: 18352 RVA: 0x00124C80 File Offset: 0x00123C80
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

		// Token: 0x060047B1 RID: 18353 RVA: 0x00124CCC File Offset: 0x00123CCC
		public override void Initialize()
		{
			base.Initialize();
			this.textFieldDesc = null;
			this.urlFieldDesc = null;
		}

		// Token: 0x060047B2 RID: 18354 RVA: 0x00124CE4 File Offset: 0x00123CE4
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

		// Token: 0x060047B3 RID: 18355 RVA: 0x00124D64 File Offset: 0x00123D64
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

		// Token: 0x04002AAA RID: 10922
		private PropertyDescriptor textFieldDesc;

		// Token: 0x04002AAB RID: 10923
		private PropertyDescriptor urlFieldDesc;
	}
}
