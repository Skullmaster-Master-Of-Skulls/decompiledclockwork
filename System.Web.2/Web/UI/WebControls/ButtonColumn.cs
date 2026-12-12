using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004D7 RID: 1239
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ButtonColumn : DataGridColumn
	{
		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06003B91 RID: 15249 RVA: 0x000FA6C8 File Offset: 0x000F96C8
		// (set) Token: 0x06003B92 RID: 15250 RVA: 0x000FA6F1 File Offset: 0x000F96F1
		[WebCategory("Appearance")]
		[WebSysDescription("ButtonColumn_ButtonType")]
		[DefaultValue(ButtonColumnType.LinkButton)]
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

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x06003B93 RID: 15251 RVA: 0x000FA724 File Offset: 0x000F9724
		// (set) Token: 0x06003B94 RID: 15252 RVA: 0x000FA74D File Offset: 0x000F974D
		[WebSysDescription("ButtonColumn_CausesValidation")]
		[DefaultValue(false)]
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

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x06003B95 RID: 15253 RVA: 0x000FA76C File Offset: 0x000F976C
		// (set) Token: 0x06003B96 RID: 15254 RVA: 0x000FA799 File Offset: 0x000F9799
		[DefaultValue("")]
		[WebCategory("Behavior")]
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

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x06003B97 RID: 15255 RVA: 0x000FA7B4 File Offset: 0x000F97B4
		// (set) Token: 0x06003B98 RID: 15256 RVA: 0x000FA7E1 File Offset: 0x000F97E1
		[WebSysDescription("ButtonColumn_DataTextField")]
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

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06003B99 RID: 15257 RVA: 0x000FA7FC File Offset: 0x000F97FC
		// (set) Token: 0x06003B9A RID: 15258 RVA: 0x000FA829 File Offset: 0x000F9829
		[WebCategory("Data")]
		[WebSysDescription("ButtonColumn_DataTextFormatString")]
		[DefaultValue("")]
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

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06003B9B RID: 15259 RVA: 0x000FA844 File Offset: 0x000F9844
		// (set) Token: 0x06003B9C RID: 15260 RVA: 0x000FA871 File Offset: 0x000F9871
		[WebSysDescription("ButtonColumn_Text")]
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("Appearance")]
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

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x06003B9D RID: 15261 RVA: 0x000FA88C File Offset: 0x000F988C
		// (set) Token: 0x06003B9E RID: 15262 RVA: 0x000FA8B9 File Offset: 0x000F98B9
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

		// Token: 0x06003B9F RID: 15263 RVA: 0x000FA8D4 File Offset: 0x000F98D4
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

		// Token: 0x06003BA0 RID: 15264 RVA: 0x000FA920 File Offset: 0x000F9920
		public override void Initialize()
		{
			base.Initialize();
			this.textFieldDesc = null;
		}

		// Token: 0x06003BA1 RID: 15265 RVA: 0x000FA930 File Offset: 0x000F9930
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

		// Token: 0x06003BA2 RID: 15266 RVA: 0x000FA9FC File Offset: 0x000F99FC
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

		// Token: 0x040026CB RID: 9931
		private PropertyDescriptor textFieldDesc;
	}
}
