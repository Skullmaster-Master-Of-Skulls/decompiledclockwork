using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides an editor control that enables end users to edit several user interface (UI) properties on an associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control. This class cannot be inherited.</summary>
	// Token: 0x02000528 RID: 1320
	public sealed class BehaviorEditorPart : EditorPart
	{
		/// <summary>Gets or sets the ID of the default button on the control.</summary>
		/// <returns>A string that contains the ID of the default button.</returns>
		// Token: 0x1700139D RID: 5021
		// (get) Token: 0x060042D9 RID: 17113 RVA: 0x000D9AE6 File Offset: 0x000D7CE6
		// (set) Token: 0x060042DA RID: 17114 RVA: 0x000D9AEE File Offset: 0x000D7CEE
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override string DefaultButton
		{
			get
			{
				return base.DefaultButton;
			}
			set
			{
				base.DefaultButton = value;
			}
		}

		/// <summary>Gets a value that indicates whether a control should be displayed when its associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control is in edit mode.</summary>
		/// <returns>A Boolean value that indicates whether the control should be displayed. </returns>
		// Token: 0x1700139E RID: 5022
		// (get) Token: 0x060042DB RID: 17115 RVA: 0x000DA3A3 File Offset: 0x000D85A3
		public override bool Display
		{
			get
			{
				return (base.WebPartToEdit == null || !base.WebPartToEdit.IsShared || base.WebPartManager == null || base.WebPartManager.Personalization.Scope != PersonalizationScope.User) && base.Display;
			}
		}

		// Token: 0x1700139F RID: 5023
		// (get) Token: 0x060042DC RID: 17116 RVA: 0x000DA3DC File Offset: 0x000D85DC
		private bool HasError
		{
			get
			{
				return this._allowCloseErrorMessage != null || this._allowConnectErrorMessage != null || this._allowHideErrorMessage != null || this._allowMinimizeErrorMessage != null || this._allowZoneChangeErrorMessage != null || this._exportModeErrorMessage != null || this._helpModeErrorMessage != null || this._descriptionErrorMessage != null || this._titleUrlErrorMessage != null || this._titleIconImageUrlErrorMessage != null || this._catalogIconImageUrlErrorMessage != null || this._helpUrlErrorMessage != null || this._importErrorMessageErrorMessage != null || this._authorizationFilterErrorMessage != null || this._allowEditErrorMessage != null;
			}
		}

		/// <summary>Gets or sets a title for the editor control.</summary>
		/// <returns>A string that is used as the title of the control. The default value is a calculated control name supplied by the Web Parts control set.</returns>
		// Token: 0x170013A0 RID: 5024
		// (get) Token: 0x060042DD RID: 17117 RVA: 0x000DA464 File Offset: 0x000D8664
		// (set) Token: 0x060042DE RID: 17118 RVA: 0x000D9B5E File Offset: 0x000D7D5E
		[WebSysDefaultValue("BehaviorEditorPart_PartTitle")]
		public override string Title
		{
			get
			{
				string text = (string)this.ViewState["Title"];
				if (text == null)
				{
					return SR.GetString("BehaviorEditorPart_PartTitle");
				}
				return text;
			}
			set
			{
				this.ViewState["Title"] = value;
			}
		}

		/// <summary>Saves the values from a <see cref="T:System.Web.UI.WebControls.WebParts.BehaviorEditorPart" /> control to the corresponding properties in the associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> if the action of saving values from the <see cref="T:System.Web.UI.WebControls.WebParts.BehaviorEditorPart" /> control to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control is successful; otherwise (if an error occurs), <see langword="false" />.</returns>
		/// <exception cref="T:System.Exception">An error occurred when trying to set the value for a property on the associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</exception>
		// Token: 0x060042DF RID: 17119 RVA: 0x000DA498 File Offset: 0x000D8698
		public override bool ApplyChanges()
		{
			WebPart webPartToEdit = base.WebPartToEdit;
			if (webPartToEdit != null)
			{
				this.EnsureChildControls();
				bool allowLayoutChange = webPartToEdit.Zone.AllowLayoutChange;
				if (allowLayoutChange)
				{
					try
					{
						webPartToEdit.AllowClose = this._allowClose.Checked;
					}
					catch (Exception ex)
					{
						this._allowCloseErrorMessage = base.CreateErrorMessage(ex.Message);
					}
				}
				try
				{
					webPartToEdit.AllowConnect = this._allowConnect.Checked;
				}
				catch (Exception ex2)
				{
					this._allowConnectErrorMessage = base.CreateErrorMessage(ex2.Message);
				}
				if (allowLayoutChange)
				{
					try
					{
						webPartToEdit.AllowHide = this._allowHide.Checked;
					}
					catch (Exception ex3)
					{
						this._allowHideErrorMessage = base.CreateErrorMessage(ex3.Message);
					}
				}
				if (allowLayoutChange)
				{
					try
					{
						webPartToEdit.AllowMinimize = this._allowMinimize.Checked;
					}
					catch (Exception ex4)
					{
						this._allowMinimizeErrorMessage = base.CreateErrorMessage(ex4.Message);
					}
				}
				if (allowLayoutChange)
				{
					try
					{
						webPartToEdit.AllowZoneChange = this._allowZoneChange.Checked;
					}
					catch (Exception ex5)
					{
						this._allowZoneChangeErrorMessage = base.CreateErrorMessage(ex5.Message);
					}
				}
				try
				{
					TypeConverter converter = TypeDescriptor.GetConverter(typeof(WebPartExportMode));
					webPartToEdit.ExportMode = (WebPartExportMode)converter.ConvertFromString(this._exportMode.SelectedValue);
				}
				catch (Exception ex6)
				{
					this._exportModeErrorMessage = base.CreateErrorMessage(ex6.Message);
				}
				try
				{
					TypeConverter converter2 = TypeDescriptor.GetConverter(typeof(WebPartHelpMode));
					webPartToEdit.HelpMode = (WebPartHelpMode)converter2.ConvertFromString(this._helpMode.SelectedValue);
				}
				catch (Exception ex7)
				{
					this._helpModeErrorMessage = base.CreateErrorMessage(ex7.Message);
				}
				try
				{
					webPartToEdit.Description = this._description.Text;
				}
				catch (Exception ex8)
				{
					this._descriptionErrorMessage = base.CreateErrorMessage(ex8.Message);
				}
				string text = this._titleUrl.Text;
				if (CrossSiteScriptingValidation.IsDangerousUrl(text))
				{
					this._titleUrlErrorMessage = SR.GetString("EditorPart_ErrorBadUrl");
				}
				else
				{
					try
					{
						webPartToEdit.TitleUrl = text;
					}
					catch (Exception ex9)
					{
						this._titleUrlErrorMessage = base.CreateErrorMessage(ex9.Message);
					}
				}
				text = this._titleIconImageUrl.Text;
				if (CrossSiteScriptingValidation.IsDangerousUrl(text))
				{
					this._titleIconImageUrlErrorMessage = SR.GetString("EditorPart_ErrorBadUrl");
				}
				else
				{
					try
					{
						webPartToEdit.TitleIconImageUrl = text;
					}
					catch (Exception ex10)
					{
						this._titleIconImageUrlErrorMessage = base.CreateErrorMessage(ex10.Message);
					}
				}
				text = this._catalogIconImageUrl.Text;
				if (CrossSiteScriptingValidation.IsDangerousUrl(text))
				{
					this._catalogIconImageUrlErrorMessage = SR.GetString("EditorPart_ErrorBadUrl");
				}
				else
				{
					try
					{
						webPartToEdit.CatalogIconImageUrl = text;
					}
					catch (Exception ex11)
					{
						this._catalogIconImageUrlErrorMessage = base.CreateErrorMessage(ex11.Message);
					}
				}
				text = this._helpUrl.Text;
				if (CrossSiteScriptingValidation.IsDangerousUrl(text))
				{
					this._helpUrlErrorMessage = SR.GetString("EditorPart_ErrorBadUrl");
				}
				else
				{
					try
					{
						webPartToEdit.HelpUrl = text;
					}
					catch (Exception ex12)
					{
						this._helpUrlErrorMessage = base.CreateErrorMessage(ex12.Message);
					}
				}
				try
				{
					webPartToEdit.ImportErrorMessage = this._importErrorMessage.Text;
				}
				catch (Exception ex13)
				{
					this._importErrorMessageErrorMessage = base.CreateErrorMessage(ex13.Message);
				}
				try
				{
					webPartToEdit.AuthorizationFilter = this._authorizationFilter.Text;
				}
				catch (Exception ex14)
				{
					this._authorizationFilterErrorMessage = base.CreateErrorMessage(ex14.Message);
				}
				try
				{
					webPartToEdit.AllowEdit = this._allowEdit.Checked;
				}
				catch (Exception ex15)
				{
					this._allowEditErrorMessage = base.CreateErrorMessage(ex15.Message);
				}
			}
			return !this.HasError;
		}

		// Token: 0x060042E0 RID: 17120 RVA: 0x000DA8BC File Offset: 0x000D8ABC
		protected internal override void CreateChildControls()
		{
			ControlCollection controls = this.Controls;
			controls.Clear();
			this._allowClose = new CheckBox();
			controls.Add(this._allowClose);
			this._allowConnect = new CheckBox();
			controls.Add(this._allowConnect);
			this._allowHide = new CheckBox();
			controls.Add(this._allowHide);
			this._allowMinimize = new CheckBox();
			controls.Add(this._allowMinimize);
			this._allowZoneChange = new CheckBox();
			controls.Add(this._allowZoneChange);
			TypeConverter converter = TypeDescriptor.GetConverter(typeof(WebPartExportMode));
			this._exportMode = new DropDownList();
			this._exportMode.Items.AddRange(new ListItem[]
			{
				new ListItem(SR.GetString("BehaviorEditorPart_ExportModeNone"), converter.ConvertToString(WebPartExportMode.None)),
				new ListItem(SR.GetString("BehaviorEditorPart_ExportModeAll"), converter.ConvertToString(WebPartExportMode.All)),
				new ListItem(SR.GetString("BehaviorEditorPart_ExportModeNonSensitiveData"), converter.ConvertToString(WebPartExportMode.NonSensitiveData))
			});
			controls.Add(this._exportMode);
			TypeConverter converter2 = TypeDescriptor.GetConverter(typeof(WebPartHelpMode));
			this._helpMode = new DropDownList();
			this._helpMode.Items.AddRange(new ListItem[]
			{
				new ListItem(SR.GetString("BehaviorEditorPart_HelpModeModal"), converter2.ConvertToString(WebPartHelpMode.Modal)),
				new ListItem(SR.GetString("BehaviorEditorPart_HelpModeModeless"), converter2.ConvertToString(WebPartHelpMode.Modeless)),
				new ListItem(SR.GetString("BehaviorEditorPart_HelpModeNavigate"), converter2.ConvertToString(WebPartHelpMode.Navigate))
			});
			controls.Add(this._helpMode);
			this._description = new TextBox();
			this._description.Columns = 30;
			controls.Add(this._description);
			this._titleUrl = new TextBox();
			this._titleUrl.Columns = 30;
			controls.Add(this._titleUrl);
			this._titleIconImageUrl = new TextBox();
			this._titleIconImageUrl.Columns = 30;
			controls.Add(this._titleIconImageUrl);
			this._catalogIconImageUrl = new TextBox();
			this._catalogIconImageUrl.Columns = 30;
			controls.Add(this._catalogIconImageUrl);
			this._helpUrl = new TextBox();
			this._helpUrl.Columns = 30;
			controls.Add(this._helpUrl);
			this._importErrorMessage = new TextBox();
			this._importErrorMessage.Columns = 30;
			controls.Add(this._importErrorMessage);
			this._authorizationFilter = new TextBox();
			this._authorizationFilter.Columns = 30;
			controls.Add(this._authorizationFilter);
			this._allowEdit = new CheckBox();
			controls.Add(this._allowEdit);
			foreach (object obj in controls)
			{
				Control control = (Control)obj;
				control.EnableViewState = false;
			}
		}

		// Token: 0x060042E1 RID: 17121 RVA: 0x000DABD8 File Offset: 0x000D8DD8
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Display && this.Visible && !this.HasError)
			{
				this.SyncChanges();
			}
		}

		// Token: 0x060042E2 RID: 17122 RVA: 0x000DAC00 File Offset: 0x000D8E00
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			this.EnsureChildControls();
			string[] array = new string[]
			{
				SR.GetString("BehaviorEditorPart_Description"),
				SR.GetString("BehaviorEditorPart_TitleLink"),
				SR.GetString("BehaviorEditorPart_TitleIconImageLink"),
				SR.GetString("BehaviorEditorPart_CatalogIconImageLink"),
				SR.GetString("BehaviorEditorPart_HelpLink"),
				SR.GetString("BehaviorEditorPart_HelpMode"),
				SR.GetString("BehaviorEditorPart_ImportErrorMessage"),
				SR.GetString("BehaviorEditorPart_ExportMode"),
				SR.GetString("BehaviorEditorPart_AuthorizationFilter"),
				SR.GetString("BehaviorEditorPart_AllowClose"),
				SR.GetString("BehaviorEditorPart_AllowConnect"),
				SR.GetString("BehaviorEditorPart_AllowEdit"),
				SR.GetString("BehaviorEditorPart_AllowHide"),
				SR.GetString("BehaviorEditorPart_AllowMinimize"),
				SR.GetString("BehaviorEditorPart_AllowZoneChange")
			};
			WebControl[] array2 = new WebControl[]
			{
				this._description, this._titleUrl, this._titleIconImageUrl, this._catalogIconImageUrl, this._helpUrl, this._helpMode, this._importErrorMessage, this._exportMode, this._authorizationFilter, this._allowClose,
				this._allowConnect, this._allowEdit, this._allowHide, this._allowMinimize, this._allowZoneChange
			};
			string[] array3 = new string[]
			{
				this._descriptionErrorMessage, this._titleUrlErrorMessage, this._titleIconImageUrlErrorMessage, this._catalogIconImageUrlErrorMessage, this._helpUrlErrorMessage, this._helpModeErrorMessage, this._importErrorMessageErrorMessage, this._exportModeErrorMessage, this._authorizationFilterErrorMessage, this._allowCloseErrorMessage,
				this._allowConnectErrorMessage, this._allowEditErrorMessage, this._allowHideErrorMessage, this._allowMinimizeErrorMessage, this._allowZoneChangeErrorMessage
			};
			base.RenderPropertyEditors(writer, array, null, array2, array3);
		}

		/// <summary>Retrieves the property values from a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control and assigns them to the associated <see cref="T:System.Web.UI.WebControls.WebParts.BehaviorEditorPart" /> control.</summary>
		// Token: 0x060042E3 RID: 17123 RVA: 0x000DAE30 File Offset: 0x000D9030
		public override void SyncChanges()
		{
			WebPart webPartToEdit = base.WebPartToEdit;
			if (webPartToEdit != null)
			{
				bool allowLayoutChange = webPartToEdit.Zone.AllowLayoutChange;
				this.EnsureChildControls();
				this._allowClose.Checked = webPartToEdit.AllowClose;
				this._allowClose.Enabled = allowLayoutChange;
				this._allowConnect.Checked = webPartToEdit.AllowConnect;
				this._allowHide.Checked = webPartToEdit.AllowHide;
				this._allowHide.Enabled = allowLayoutChange;
				this._allowMinimize.Checked = webPartToEdit.AllowMinimize;
				this._allowMinimize.Enabled = allowLayoutChange;
				this._allowZoneChange.Checked = webPartToEdit.AllowZoneChange;
				this._allowZoneChange.Enabled = allowLayoutChange;
				TypeConverter converter = TypeDescriptor.GetConverter(typeof(WebPartExportMode));
				this._exportMode.SelectedValue = converter.ConvertToString(webPartToEdit.ExportMode);
				TypeConverter converter2 = TypeDescriptor.GetConverter(typeof(WebPartHelpMode));
				this._helpMode.SelectedValue = converter2.ConvertToString(webPartToEdit.HelpMode);
				this._description.Text = webPartToEdit.Description;
				this._titleUrl.Text = webPartToEdit.TitleUrl;
				this._titleIconImageUrl.Text = webPartToEdit.TitleIconImageUrl;
				this._catalogIconImageUrl.Text = webPartToEdit.CatalogIconImageUrl;
				this._helpUrl.Text = webPartToEdit.HelpUrl;
				this._importErrorMessage.Text = webPartToEdit.ImportErrorMessage;
				this._authorizationFilter.Text = webPartToEdit.AuthorizationFilter;
				this._allowEdit.Checked = webPartToEdit.AllowEdit;
			}
		}

		// Token: 0x04002593 RID: 9619
		private CheckBox _allowClose;

		// Token: 0x04002594 RID: 9620
		private CheckBox _allowConnect;

		// Token: 0x04002595 RID: 9621
		private CheckBox _allowHide;

		// Token: 0x04002596 RID: 9622
		private CheckBox _allowMinimize;

		// Token: 0x04002597 RID: 9623
		private CheckBox _allowZoneChange;

		// Token: 0x04002598 RID: 9624
		private DropDownList _exportMode;

		// Token: 0x04002599 RID: 9625
		private DropDownList _helpMode;

		// Token: 0x0400259A RID: 9626
		private TextBox _description;

		// Token: 0x0400259B RID: 9627
		private TextBox _titleUrl;

		// Token: 0x0400259C RID: 9628
		private TextBox _titleIconImageUrl;

		// Token: 0x0400259D RID: 9629
		private TextBox _catalogIconImageUrl;

		// Token: 0x0400259E RID: 9630
		private TextBox _helpUrl;

		// Token: 0x0400259F RID: 9631
		private TextBox _importErrorMessage;

		// Token: 0x040025A0 RID: 9632
		private TextBox _authorizationFilter;

		// Token: 0x040025A1 RID: 9633
		private CheckBox _allowEdit;

		// Token: 0x040025A2 RID: 9634
		private string _allowCloseErrorMessage;

		// Token: 0x040025A3 RID: 9635
		private string _allowConnectErrorMessage;

		// Token: 0x040025A4 RID: 9636
		private string _allowHideErrorMessage;

		// Token: 0x040025A5 RID: 9637
		private string _allowMinimizeErrorMessage;

		// Token: 0x040025A6 RID: 9638
		private string _allowZoneChangeErrorMessage;

		// Token: 0x040025A7 RID: 9639
		private string _exportModeErrorMessage;

		// Token: 0x040025A8 RID: 9640
		private string _helpModeErrorMessage;

		// Token: 0x040025A9 RID: 9641
		private string _descriptionErrorMessage;

		// Token: 0x040025AA RID: 9642
		private string _titleUrlErrorMessage;

		// Token: 0x040025AB RID: 9643
		private string _titleIconImageUrlErrorMessage;

		// Token: 0x040025AC RID: 9644
		private string _catalogIconImageUrlErrorMessage;

		// Token: 0x040025AD RID: 9645
		private string _helpUrlErrorMessage;

		// Token: 0x040025AE RID: 9646
		private string _importErrorMessageErrorMessage;

		// Token: 0x040025AF RID: 9647
		private string _authorizationFilterErrorMessage;

		// Token: 0x040025B0 RID: 9648
		private string _allowEditErrorMessage;

		// Token: 0x040025B1 RID: 9649
		private const int TextBoxColumns = 30;
	}
}
