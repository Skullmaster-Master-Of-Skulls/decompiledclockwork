using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Security.Permissions;
using System.Web.Configuration;
using System.Web.Security;

namespace System.Web.UI.WebControls
{
	// Token: 0x020005D1 RID: 1489
	[DefaultEvent("Authenticate")]
	[Bindable(false)]
	[Designer("System.Web.UI.Design.WebControls.LoginDesigner, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class Login : CompositeControl
	{
		// Token: 0x170011DE RID: 4574
		// (get) Token: 0x06004887 RID: 18567 RVA: 0x00127830 File Offset: 0x00126830
		// (set) Token: 0x06004888 RID: 18568 RVA: 0x00127859 File Offset: 0x00126859
		[WebSysDescription("Login_BorderPadding")]
		[WebCategory("Appearance")]
		[DefaultValue(1)]
		public virtual int BorderPadding
		{
			get
			{
				object obj = this.ViewState["BorderPadding"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 1;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("Login_InvalidBorderPadding"));
				}
				this.ViewState["BorderPadding"] = value;
			}
		}

		// Token: 0x170011DF RID: 4575
		// (get) Token: 0x06004889 RID: 18569 RVA: 0x0012788A File Offset: 0x0012688A
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[WebSysDescription("Login_CheckBoxStyle")]
		public TableItemStyle CheckBoxStyle
		{
			get
			{
				if (this._checkBoxStyle == null)
				{
					this._checkBoxStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._checkBoxStyle).TrackViewState();
					}
				}
				return this._checkBoxStyle;
			}
		}

		// Token: 0x170011E0 RID: 4576
		// (get) Token: 0x0600488A RID: 18570 RVA: 0x001278B8 File Offset: 0x001268B8
		// (set) Token: 0x0600488B RID: 18571 RVA: 0x001278E5 File Offset: 0x001268E5
		[WebSysDescription("ChangePassword_CreateUserText")]
		[Localizable(true)]
		[WebCategory("Links")]
		[DefaultValue("")]
		public virtual string CreateUserText
		{
			get
			{
				object obj = this.ViewState["CreateUserText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["CreateUserText"] = value;
			}
		}

		// Token: 0x170011E1 RID: 4577
		// (get) Token: 0x0600488C RID: 18572 RVA: 0x001278F8 File Offset: 0x001268F8
		private bool ConvertingToTemplate
		{
			get
			{
				return base.DesignMode && this._convertingToTemplate;
			}
		}

		// Token: 0x170011E2 RID: 4578
		// (get) Token: 0x0600488D RID: 18573 RVA: 0x0012790C File Offset: 0x0012690C
		// (set) Token: 0x0600488E RID: 18574 RVA: 0x00127939 File Offset: 0x00126939
		[WebSysDescription("Login_CreateUserUrl")]
		[WebCategory("Links")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		public virtual string CreateUserUrl
		{
			get
			{
				object obj = this.ViewState["CreateUserUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["CreateUserUrl"] = value;
			}
		}

		// Token: 0x170011E3 RID: 4579
		// (get) Token: 0x0600488F RID: 18575 RVA: 0x0012794C File Offset: 0x0012694C
		// (set) Token: 0x06004890 RID: 18576 RVA: 0x00127979 File Offset: 0x00126979
		[WebCategory("Behavior")]
		[UrlProperty]
		[DefaultValue("")]
		[WebSysDescription("Login_DestinationPageUrl")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Themeable(false)]
		public virtual string DestinationPageUrl
		{
			get
			{
				object obj = this.ViewState["DestinationPageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["DestinationPageUrl"] = value;
			}
		}

		// Token: 0x170011E4 RID: 4580
		// (get) Token: 0x06004891 RID: 18577 RVA: 0x0012798C File Offset: 0x0012698C
		// (set) Token: 0x06004892 RID: 18578 RVA: 0x001279B5 File Offset: 0x001269B5
		[WebCategory("Behavior")]
		[WebSysDescription("Login_DisplayRememberMe")]
		[DefaultValue(true)]
		[Themeable(false)]
		public virtual bool DisplayRememberMe
		{
			get
			{
				object obj = this.ViewState["DisplayRememberMe"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["DisplayRememberMe"] = value;
			}
		}

		// Token: 0x170011E5 RID: 4581
		// (get) Token: 0x06004893 RID: 18579 RVA: 0x001279D0 File Offset: 0x001269D0
		// (set) Token: 0x06004894 RID: 18580 RVA: 0x001279FD File Offset: 0x001269FD
		[WebCategory("Links")]
		[Localizable(true)]
		[WebSysDescription("ChangePassword_HelpPageText")]
		[DefaultValue("")]
		public virtual string HelpPageText
		{
			get
			{
				object obj = this.ViewState["HelpPageText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["HelpPageText"] = value;
			}
		}

		// Token: 0x170011E6 RID: 4582
		// (get) Token: 0x06004895 RID: 18581 RVA: 0x00127A10 File Offset: 0x00126A10
		// (set) Token: 0x06004896 RID: 18582 RVA: 0x00127A3D File Offset: 0x00126A3D
		[UrlProperty]
		[WebCategory("Links")]
		[DefaultValue("")]
		[WebSysDescription("LoginControls_HelpPageUrl")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public virtual string HelpPageUrl
		{
			get
			{
				object obj = this.ViewState["HelpPageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["HelpPageUrl"] = value;
			}
		}

		// Token: 0x170011E7 RID: 4583
		// (get) Token: 0x06004897 RID: 18583 RVA: 0x00127A50 File Offset: 0x00126A50
		// (set) Token: 0x06004898 RID: 18584 RVA: 0x00127A7D File Offset: 0x00126A7D
		[WebCategory("Links")]
		[UrlProperty]
		[DefaultValue("")]
		[WebSysDescription("Login_CreateUserIconUrl")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public virtual string CreateUserIconUrl
		{
			get
			{
				object obj = this.ViewState["CreateUserIconUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["CreateUserIconUrl"] = value;
			}
		}

		// Token: 0x170011E8 RID: 4584
		// (get) Token: 0x06004899 RID: 18585 RVA: 0x00127A90 File Offset: 0x00126A90
		// (set) Token: 0x0600489A RID: 18586 RVA: 0x00127ABD File Offset: 0x00126ABD
		[WebSysDescription("Login_HelpPageIconUrl")]
		[WebCategory("Links")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		public virtual string HelpPageIconUrl
		{
			get
			{
				object obj = this.ViewState["HelpPageIconUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["HelpPageIconUrl"] = value;
			}
		}

		// Token: 0x170011E9 RID: 4585
		// (get) Token: 0x0600489B RID: 18587 RVA: 0x00127AD0 File Offset: 0x00126AD0
		[WebCategory("Styles")]
		[WebSysDescription("WebControl_HyperLinkStyle")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle HyperLinkStyle
		{
			get
			{
				if (this._hyperLinkStyle == null)
				{
					this._hyperLinkStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._hyperLinkStyle).TrackViewState();
					}
				}
				return this._hyperLinkStyle;
			}
		}

		// Token: 0x170011EA RID: 4586
		// (get) Token: 0x0600489C RID: 18588 RVA: 0x00127B00 File Offset: 0x00126B00
		// (set) Token: 0x0600489D RID: 18589 RVA: 0x00127B2D File Offset: 0x00126B2D
		[WebCategory("Appearance")]
		[Localizable(true)]
		[DefaultValue("")]
		[WebSysDescription("WebControl_InstructionText")]
		public virtual string InstructionText
		{
			get
			{
				object obj = this.ViewState["InstructionText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["InstructionText"] = value;
			}
		}

		// Token: 0x170011EB RID: 4587
		// (get) Token: 0x0600489E RID: 18590 RVA: 0x00127B40 File Offset: 0x00126B40
		[DefaultValue(null)]
		[WebCategory("Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("WebControl_InstructionTextStyle")]
		public TableItemStyle InstructionTextStyle
		{
			get
			{
				if (this._instructionTextStyle == null)
				{
					this._instructionTextStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._instructionTextStyle).TrackViewState();
					}
				}
				return this._instructionTextStyle;
			}
		}

		// Token: 0x170011EC RID: 4588
		// (get) Token: 0x0600489F RID: 18591 RVA: 0x00127B6E File Offset: 0x00126B6E
		[WebSysDescription("LoginControls_LabelStyle")]
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle LabelStyle
		{
			get
			{
				if (this._labelStyle == null)
				{
					this._labelStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._labelStyle).TrackViewState();
					}
				}
				return this._labelStyle;
			}
		}

		// Token: 0x170011ED RID: 4589
		// (get) Token: 0x060048A0 RID: 18592 RVA: 0x00127B9C File Offset: 0x00126B9C
		// (set) Token: 0x060048A1 RID: 18593 RVA: 0x00127BA4 File Offset: 0x00126BA4
		[Browsable(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(Login))]
		public virtual ITemplate LayoutTemplate
		{
			get
			{
				return this._loginTemplate;
			}
			set
			{
				this._loginTemplate = value;
				base.ChildControlsCreated = false;
			}
		}

		// Token: 0x170011EE RID: 4590
		// (get) Token: 0x060048A2 RID: 18594 RVA: 0x00127BB4 File Offset: 0x00126BB4
		// (set) Token: 0x060048A3 RID: 18595 RVA: 0x00127BDD File Offset: 0x00126BDD
		[DefaultValue(LoginFailureAction.Refresh)]
		[WebCategory("Behavior")]
		[Themeable(false)]
		[WebSysDescription("Login_FailureAction")]
		public virtual LoginFailureAction FailureAction
		{
			get
			{
				object obj = this.ViewState["FailureAction"];
				if (obj != null)
				{
					return (LoginFailureAction)obj;
				}
				return LoginFailureAction.Refresh;
			}
			set
			{
				if (value < LoginFailureAction.Refresh || value > LoginFailureAction.RedirectToLoginPage)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["FailureAction"] = value;
			}
		}

		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x060048A4 RID: 18596 RVA: 0x00127C08 File Offset: 0x00126C08
		// (set) Token: 0x060048A5 RID: 18597 RVA: 0x00127C3A File Offset: 0x00126C3A
		[WebSysDefaultValue("Login_DefaultFailureText")]
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDescription("Login_FailureText")]
		public virtual string FailureText
		{
			get
			{
				object obj = this.ViewState["FailureText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("Login_DefaultFailureText");
			}
			set
			{
				this.ViewState["FailureText"] = value;
			}
		}

		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x060048A6 RID: 18598 RVA: 0x00127C4D File Offset: 0x00126C4D
		[WebCategory("Styles")]
		[WebSysDescription("WebControl_FailureTextStyle")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle FailureTextStyle
		{
			get
			{
				if (this._failureTextStyle == null)
				{
					this._failureTextStyle = new ErrorTableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._failureTextStyle).TrackViewState();
					}
				}
				return this._failureTextStyle;
			}
		}

		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x060048A7 RID: 18599 RVA: 0x00127C7C File Offset: 0x00126C7C
		// (set) Token: 0x060048A8 RID: 18600 RVA: 0x00127CA9 File Offset: 0x00126CA9
		[WebCategory("Appearance")]
		[UrlProperty]
		[DefaultValue("")]
		[WebSysDescription("Login_LoginButtonImageUrl")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public virtual string LoginButtonImageUrl
		{
			get
			{
				object obj = this.ViewState["LoginButtonImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["LoginButtonImageUrl"] = value;
			}
		}

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x060048A9 RID: 18601 RVA: 0x00127CBC File Offset: 0x00126CBC
		[WebCategory("Styles")]
		[WebSysDescription("Login_LoginButtonStyle")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public Style LoginButtonStyle
		{
			get
			{
				if (this._loginButtonStyle == null)
				{
					this._loginButtonStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._loginButtonStyle).TrackViewState();
					}
				}
				return this._loginButtonStyle;
			}
		}

		// Token: 0x170011F3 RID: 4595
		// (get) Token: 0x060048AA RID: 18602 RVA: 0x00127CEC File Offset: 0x00126CEC
		// (set) Token: 0x060048AB RID: 18603 RVA: 0x00127D1E File Offset: 0x00126D1E
		[WebCategory("Appearance")]
		[Localizable(true)]
		[WebSysDefaultValue("Login_DefaultLoginButtonText")]
		[WebSysDescription("Login_LoginButtonText")]
		public virtual string LoginButtonText
		{
			get
			{
				object obj = this.ViewState["LoginButtonText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("Login_DefaultLoginButtonText");
			}
			set
			{
				this.ViewState["LoginButtonText"] = value;
			}
		}

		// Token: 0x170011F4 RID: 4596
		// (get) Token: 0x060048AC RID: 18604 RVA: 0x00127D34 File Offset: 0x00126D34
		// (set) Token: 0x060048AD RID: 18605 RVA: 0x00127D5D File Offset: 0x00126D5D
		[WebCategory("Appearance")]
		[DefaultValue(ButtonType.Button)]
		[WebSysDescription("Login_LoginButtonType")]
		public virtual ButtonType LoginButtonType
		{
			get
			{
				object obj = this.ViewState["LoginButtonType"];
				if (obj != null)
				{
					return (ButtonType)obj;
				}
				return ButtonType.Button;
			}
			set
			{
				if (value < ButtonType.Button || value > ButtonType.Link)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["LoginButtonType"] = value;
			}
		}

		// Token: 0x170011F5 RID: 4597
		// (get) Token: 0x060048AE RID: 18606 RVA: 0x00127D88 File Offset: 0x00126D88
		// (set) Token: 0x060048AF RID: 18607 RVA: 0x00127DB1 File Offset: 0x00126DB1
		[DefaultValue(Orientation.Vertical)]
		[WebSysDescription("Login_Orientation")]
		[WebCategory("Layout")]
		public virtual Orientation Orientation
		{
			get
			{
				object obj = this.ViewState["Orientation"];
				if (obj != null)
				{
					return (Orientation)obj;
				}
				return Orientation.Vertical;
			}
			set
			{
				if (value < Orientation.Horizontal || value > Orientation.Vertical)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["Orientation"] = value;
				base.ChildControlsCreated = false;
			}
		}

		// Token: 0x170011F6 RID: 4598
		// (get) Token: 0x060048B0 RID: 18608 RVA: 0x00127DE4 File Offset: 0x00126DE4
		// (set) Token: 0x060048B1 RID: 18609 RVA: 0x00127E11 File Offset: 0x00126E11
		[WebCategory("Data")]
		[Themeable(false)]
		[WebSysDescription("MembershipProvider_Name")]
		[DefaultValue("")]
		public virtual string MembershipProvider
		{
			get
			{
				object obj = this.ViewState["MembershipProvider"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["MembershipProvider"] = value;
			}
		}

		// Token: 0x170011F7 RID: 4599
		// (get) Token: 0x060048B2 RID: 18610 RVA: 0x00127E24 File Offset: 0x00126E24
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual string Password
		{
			get
			{
				if (this._password != null)
				{
					return this._password;
				}
				return string.Empty;
			}
		}

		// Token: 0x170011F8 RID: 4600
		// (get) Token: 0x060048B3 RID: 18611 RVA: 0x00127E3C File Offset: 0x00126E3C
		private string PasswordInternal
		{
			get
			{
				string password = this.Password;
				if (string.IsNullOrEmpty(password) && this._templateContainer != null)
				{
					ITextControl textControl = (ITextControl)this._templateContainer.PasswordTextBox;
					if (textControl != null && textControl.Text != null)
					{
						return textControl.Text;
					}
				}
				return password;
			}
		}

		// Token: 0x170011F9 RID: 4601
		// (get) Token: 0x060048B4 RID: 18612 RVA: 0x00127E84 File Offset: 0x00126E84
		// (set) Token: 0x060048B5 RID: 18613 RVA: 0x00127EB6 File Offset: 0x00126EB6
		[WebCategory("Appearance")]
		[Localizable(true)]
		[WebSysDefaultValue("LoginControls_DefaultPasswordLabelText")]
		[WebSysDescription("LoginControls_PasswordLabelText")]
		public virtual string PasswordLabelText
		{
			get
			{
				object obj = this.ViewState["PasswordLabelText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("LoginControls_DefaultPasswordLabelText");
			}
			set
			{
				this.ViewState["PasswordLabelText"] = value;
			}
		}

		// Token: 0x170011FA RID: 4602
		// (get) Token: 0x060048B6 RID: 18614 RVA: 0x00127ECC File Offset: 0x00126ECC
		// (set) Token: 0x060048B7 RID: 18615 RVA: 0x00127EF9 File Offset: 0x00126EF9
		[DefaultValue("")]
		[WebCategory("Links")]
		[Localizable(true)]
		[WebSysDescription("ChangePassword_PasswordRecoveryText")]
		public virtual string PasswordRecoveryText
		{
			get
			{
				object obj = this.ViewState["PasswordRecoveryText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["PasswordRecoveryText"] = value;
			}
		}

		// Token: 0x170011FB RID: 4603
		// (get) Token: 0x060048B8 RID: 18616 RVA: 0x00127F0C File Offset: 0x00126F0C
		// (set) Token: 0x060048B9 RID: 18617 RVA: 0x00127F39 File Offset: 0x00126F39
		[WebCategory("Links")]
		[DefaultValue("")]
		[WebSysDescription("Login_PasswordRecoveryUrl")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		public virtual string PasswordRecoveryUrl
		{
			get
			{
				object obj = this.ViewState["PasswordRecoveryUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["PasswordRecoveryUrl"] = value;
			}
		}

		// Token: 0x170011FC RID: 4604
		// (get) Token: 0x060048BA RID: 18618 RVA: 0x00127F4C File Offset: 0x00126F4C
		// (set) Token: 0x060048BB RID: 18619 RVA: 0x00127F79 File Offset: 0x00126F79
		[WebSysDescription("Login_PasswordRecoveryIconUrl")]
		[WebCategory("Links")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		public virtual string PasswordRecoveryIconUrl
		{
			get
			{
				object obj = this.ViewState["PasswordRecoveryIconUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["PasswordRecoveryIconUrl"] = value;
			}
		}

		// Token: 0x170011FD RID: 4605
		// (get) Token: 0x060048BC RID: 18620 RVA: 0x00127F8C File Offset: 0x00126F8C
		// (set) Token: 0x060048BD RID: 18621 RVA: 0x00127FBE File Offset: 0x00126FBE
		[WebSysDescription("Login_PasswordRequiredErrorMessage")]
		[Localizable(true)]
		[WebCategory("Validation")]
		[WebSysDefaultValue("Login_DefaultPasswordRequiredErrorMessage")]
		public virtual string PasswordRequiredErrorMessage
		{
			get
			{
				object obj = this.ViewState["PasswordRequiredErrorMessage"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("Login_DefaultPasswordRequiredErrorMessage");
			}
			set
			{
				this.ViewState["PasswordRequiredErrorMessage"] = value;
			}
		}

		// Token: 0x170011FE RID: 4606
		// (get) Token: 0x060048BE RID: 18622 RVA: 0x00127FD4 File Offset: 0x00126FD4
		// (set) Token: 0x060048BF RID: 18623 RVA: 0x00127FFD File Offset: 0x00126FFD
		[Themeable(false)]
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("Login_RememberMeSet")]
		public virtual bool RememberMeSet
		{
			get
			{
				object obj = this.ViewState["RememberMeSet"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["RememberMeSet"] = value;
			}
		}

		// Token: 0x170011FF RID: 4607
		// (get) Token: 0x060048C0 RID: 18624 RVA: 0x00128018 File Offset: 0x00127018
		// (set) Token: 0x060048C1 RID: 18625 RVA: 0x0012804A File Offset: 0x0012704A
		[Localizable(true)]
		[WebSysDefaultValue("Login_DefaultRememberMeText")]
		[WebSysDescription("Login_RememberMeText")]
		[WebCategory("Appearance")]
		public virtual string RememberMeText
		{
			get
			{
				object obj = this.ViewState["RememberMeText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("Login_DefaultRememberMeText");
			}
			set
			{
				this.ViewState["RememberMeText"] = value;
			}
		}

		// Token: 0x17001200 RID: 4608
		// (get) Token: 0x060048C2 RID: 18626 RVA: 0x0012805D File Offset: 0x0012705D
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.Table;
			}
		}

		// Token: 0x17001201 RID: 4609
		// (get) Token: 0x060048C3 RID: 18627 RVA: 0x00128061 File Offset: 0x00127061
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		private Login.LoginContainer TemplateContainer
		{
			get
			{
				this.EnsureChildControls();
				return this._templateContainer;
			}
		}

		// Token: 0x17001202 RID: 4610
		// (get) Token: 0x060048C4 RID: 18628 RVA: 0x0012806F File Offset: 0x0012706F
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[WebSysDescription("LoginControls_TextBoxStyle")]
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public Style TextBoxStyle
		{
			get
			{
				if (this._textBoxStyle == null)
				{
					this._textBoxStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._textBoxStyle).TrackViewState();
					}
				}
				return this._textBoxStyle;
			}
		}

		// Token: 0x17001203 RID: 4611
		// (get) Token: 0x060048C5 RID: 18629 RVA: 0x001280A0 File Offset: 0x001270A0
		// (set) Token: 0x060048C6 RID: 18630 RVA: 0x001280C9 File Offset: 0x001270C9
		[WebCategory("Layout")]
		[WebSysDescription("LoginControls_TextLayout")]
		[DefaultValue(LoginTextLayout.TextOnLeft)]
		public virtual LoginTextLayout TextLayout
		{
			get
			{
				object obj = this.ViewState["TextLayout"];
				if (obj != null)
				{
					return (LoginTextLayout)obj;
				}
				return LoginTextLayout.TextOnLeft;
			}
			set
			{
				if (value < LoginTextLayout.TextOnLeft || value > LoginTextLayout.TextOnTop)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["TextLayout"] = value;
				base.ChildControlsCreated = false;
			}
		}

		// Token: 0x17001204 RID: 4612
		// (get) Token: 0x060048C7 RID: 18631 RVA: 0x001280FC File Offset: 0x001270FC
		// (set) Token: 0x060048C8 RID: 18632 RVA: 0x0012812E File Offset: 0x0012712E
		[Localizable(true)]
		[WebSysDescription("LoginControls_TitleText")]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("Login_DefaultTitleText")]
		public virtual string TitleText
		{
			get
			{
				object obj = this.ViewState["TitleText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("Login_DefaultTitleText");
			}
			set
			{
				this.ViewState["TitleText"] = value;
			}
		}

		// Token: 0x17001205 RID: 4613
		// (get) Token: 0x060048C9 RID: 18633 RVA: 0x00128141 File Offset: 0x00127141
		[DefaultValue(null)]
		[WebCategory("Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("LoginControls_TitleTextStyle")]
		public TableItemStyle TitleTextStyle
		{
			get
			{
				if (this._titleTextStyle == null)
				{
					this._titleTextStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._titleTextStyle).TrackViewState();
					}
				}
				return this._titleTextStyle;
			}
		}

		// Token: 0x17001206 RID: 4614
		// (get) Token: 0x060048CA RID: 18634 RVA: 0x00128170 File Offset: 0x00127170
		// (set) Token: 0x060048CB RID: 18635 RVA: 0x0012819D File Offset: 0x0012719D
		[DefaultValue("")]
		[WebCategory("Appearance")]
		[WebSysDescription("UserName_InitialValue")]
		public virtual string UserName
		{
			get
			{
				object obj = this.ViewState["UserName"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["UserName"] = value;
			}
		}

		// Token: 0x17001207 RID: 4615
		// (get) Token: 0x060048CC RID: 18636 RVA: 0x001281B0 File Offset: 0x001271B0
		private string UserNameInternal
		{
			get
			{
				string userName = this.UserName;
				if (string.IsNullOrEmpty(userName) && this._templateContainer != null)
				{
					ITextControl textControl = (ITextControl)this._templateContainer.UserNameTextBox;
					if (textControl != null && textControl.Text != null)
					{
						return textControl.Text;
					}
				}
				return userName;
			}
		}

		// Token: 0x17001208 RID: 4616
		// (get) Token: 0x060048CD RID: 18637 RVA: 0x001281F8 File Offset: 0x001271F8
		// (set) Token: 0x060048CE RID: 18638 RVA: 0x0012822A File Offset: 0x0012722A
		[WebCategory("Appearance")]
		[Localizable(true)]
		[WebSysDescription("LoginControls_UserNameLabelText")]
		[WebSysDefaultValue("Login_DefaultUserNameLabelText")]
		public virtual string UserNameLabelText
		{
			get
			{
				object obj = this.ViewState["UserNameLabelText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("Login_DefaultUserNameLabelText");
			}
			set
			{
				this.ViewState["UserNameLabelText"] = value;
			}
		}

		// Token: 0x17001209 RID: 4617
		// (get) Token: 0x060048CF RID: 18639 RVA: 0x00128240 File Offset: 0x00127240
		// (set) Token: 0x060048D0 RID: 18640 RVA: 0x00128272 File Offset: 0x00127272
		[Localizable(true)]
		[WebSysDescription("ChangePassword_UserNameRequiredErrorMessage")]
		[WebCategory("Validation")]
		[WebSysDefaultValue("Login_DefaultUserNameRequiredErrorMessage")]
		public virtual string UserNameRequiredErrorMessage
		{
			get
			{
				object obj = this.ViewState["UserNameRequiredErrorMessage"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("Login_DefaultUserNameRequiredErrorMessage");
			}
			set
			{
				this.ViewState["UserNameRequiredErrorMessage"] = value;
			}
		}

		// Token: 0x1700120A RID: 4618
		// (get) Token: 0x060048D1 RID: 18641 RVA: 0x00128285 File Offset: 0x00127285
		[DefaultValue(null)]
		[WebSysDescription("Login_ValidatorTextStyle")]
		[WebCategory("Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public Style ValidatorTextStyle
		{
			get
			{
				if (this._validatorTextStyle == null)
				{
					this._validatorTextStyle = new ErrorStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._validatorTextStyle).TrackViewState();
					}
				}
				return this._validatorTextStyle;
			}
		}

		// Token: 0x1700120B RID: 4619
		// (get) Token: 0x060048D2 RID: 18642 RVA: 0x001282B4 File Offset: 0x001272B4
		// (set) Token: 0x060048D3 RID: 18643 RVA: 0x001282DD File Offset: 0x001272DD
		[WebCategory("Behavior")]
		[WebSysDescription("Login_VisibleWhenLoggedIn")]
		[DefaultValue(true)]
		[Themeable(false)]
		public virtual bool VisibleWhenLoggedIn
		{
			get
			{
				object obj = this.ViewState["VisibleWhenLoggedIn"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["VisibleWhenLoggedIn"] = value;
			}
		}

		// Token: 0x140000CE RID: 206
		// (add) Token: 0x060048D4 RID: 18644 RVA: 0x001282F5 File Offset: 0x001272F5
		// (remove) Token: 0x060048D5 RID: 18645 RVA: 0x00128308 File Offset: 0x00127308
		[WebCategory("Action")]
		[WebSysDescription("Login_LoggedIn")]
		public event EventHandler LoggedIn
		{
			add
			{
				base.Events.AddHandler(Login.EventLoggedIn, value);
			}
			remove
			{
				base.Events.RemoveHandler(Login.EventLoggedIn, value);
			}
		}

		// Token: 0x140000CF RID: 207
		// (add) Token: 0x060048D6 RID: 18646 RVA: 0x0012831B File Offset: 0x0012731B
		// (remove) Token: 0x060048D7 RID: 18647 RVA: 0x0012832E File Offset: 0x0012732E
		[WebCategory("Action")]
		[WebSysDescription("Login_Authenticate")]
		public event AuthenticateEventHandler Authenticate
		{
			add
			{
				base.Events.AddHandler(Login.EventAuthenticate, value);
			}
			remove
			{
				base.Events.RemoveHandler(Login.EventAuthenticate, value);
			}
		}

		// Token: 0x140000D0 RID: 208
		// (add) Token: 0x060048D8 RID: 18648 RVA: 0x00128341 File Offset: 0x00127341
		// (remove) Token: 0x060048D9 RID: 18649 RVA: 0x00128354 File Offset: 0x00127354
		[WebCategory("Action")]
		[WebSysDescription("Login_LoggingIn")]
		public event LoginCancelEventHandler LoggingIn
		{
			add
			{
				base.Events.AddHandler(Login.EventLoggingIn, value);
			}
			remove
			{
				base.Events.RemoveHandler(Login.EventLoggingIn, value);
			}
		}

		// Token: 0x140000D1 RID: 209
		// (add) Token: 0x060048DA RID: 18650 RVA: 0x00128367 File Offset: 0x00127367
		// (remove) Token: 0x060048DB RID: 18651 RVA: 0x0012837A File Offset: 0x0012737A
		[WebCategory("Action")]
		[WebSysDescription("Login_LoginError")]
		public event EventHandler LoginError
		{
			add
			{
				base.Events.AddHandler(Login.EventLoginError, value);
			}
			remove
			{
				base.Events.RemoveHandler(Login.EventLoginError, value);
			}
		}

		// Token: 0x060048DC RID: 18652 RVA: 0x00128390 File Offset: 0x00127390
		private void AttemptLogin()
		{
			if (this.Page != null && !this.Page.IsValid)
			{
				return;
			}
			LoginCancelEventArgs e = new LoginCancelEventArgs();
			this.OnLoggingIn(e);
			if (e.Cancel)
			{
				return;
			}
			AuthenticateEventArgs e2 = new AuthenticateEventArgs();
			this.OnAuthenticate(e2);
			if (e2.Authenticated)
			{
				FormsAuthentication.SetAuthCookie(this.UserNameInternal, this.RememberMeSet);
				this.OnLoggedIn(EventArgs.Empty);
				this.Page.Response.Redirect(this.GetRedirectUrl(), false);
				return;
			}
			this.OnLoginError(EventArgs.Empty);
			if (this.FailureAction == LoginFailureAction.RedirectToLoginPage)
			{
				FormsAuthentication.RedirectToLoginPage("loginfailure=1");
			}
			ITextControl textControl = (ITextControl)this.TemplateContainer.FailureTextLabel;
			if (textControl != null)
			{
				textControl.Text = this.FailureText;
			}
		}

		// Token: 0x060048DD RID: 18653 RVA: 0x00128450 File Offset: 0x00127450
		private void AuthenticateUsingMembershipProvider(AuthenticateEventArgs e)
		{
			MembershipProvider provider = LoginUtil.GetProvider(this.MembershipProvider);
			e.Authenticated = provider.ValidateUser(this.UserNameInternal, this.PasswordInternal);
		}

		// Token: 0x060048DE RID: 18654 RVA: 0x00128484 File Offset: 0x00127484
		protected internal override void CreateChildControls()
		{
			this.Controls.Clear();
			this._templateContainer = new Login.LoginContainer(this);
			this._templateContainer.RenderDesignerRegion = this._renderDesignerRegion;
			ITemplate template = this.LayoutTemplate;
			if (template == null)
			{
				this._templateContainer.EnableViewState = false;
				this._templateContainer.EnableTheming = false;
				template = new Login.LoginTemplate(this);
			}
			template.InstantiateIn(this._templateContainer);
			this._templateContainer.Visible = true;
			this.Controls.Add(this._templateContainer);
			this.SetEditableChildProperties();
			IEditableTextControl editableTextControl = this._templateContainer.UserNameTextBox as IEditableTextControl;
			if (editableTextControl != null)
			{
				editableTextControl.TextChanged += this.UserNameTextChanged;
			}
			IEditableTextControl editableTextControl2 = this._templateContainer.PasswordTextBox as IEditableTextControl;
			if (editableTextControl2 != null)
			{
				editableTextControl2.TextChanged += this.PasswordTextChanged;
			}
			ICheckBoxControl checkBoxControl = (ICheckBoxControl)this._templateContainer.RememberMeCheckBox;
			if (checkBoxControl != null)
			{
				checkBoxControl.CheckedChanged += this.RememberMeCheckedChanged;
			}
		}

		// Token: 0x060048DF RID: 18655 RVA: 0x00128584 File Offset: 0x00127584
		private string GetRedirectUrl()
		{
			if (this.OnLoginPage())
			{
				string returnUrl = FormsAuthentication.GetReturnUrl(false);
				if (!string.IsNullOrEmpty(returnUrl))
				{
					return returnUrl;
				}
				string destinationPageUrl = this.DestinationPageUrl;
				if (!string.IsNullOrEmpty(destinationPageUrl))
				{
					return base.ResolveClientUrl(destinationPageUrl);
				}
				return FormsAuthentication.DefaultUrl;
			}
			else
			{
				string destinationPageUrl2 = this.DestinationPageUrl;
				if (!string.IsNullOrEmpty(destinationPageUrl2))
				{
					return base.ResolveClientUrl(destinationPageUrl2);
				}
				if (this.Page.Form != null && string.Equals(this.Page.Form.Method, "get", StringComparison.OrdinalIgnoreCase))
				{
					return this.Page.Request.Path;
				}
				return this.Page.Request.PathWithQueryString;
			}
		}

		// Token: 0x060048E0 RID: 18656 RVA: 0x0012862C File Offset: 0x0012762C
		protected override void LoadViewState(object savedState)
		{
			if (savedState == null)
			{
				base.LoadViewState(null);
				return;
			}
			object[] array = (object[])savedState;
			if (array.Length != 10)
			{
				throw new ArgumentException(SR.GetString("ViewState_InvalidViewState"));
			}
			base.LoadViewState(array[0]);
			if (array[1] != null)
			{
				((IStateManager)this.LoginButtonStyle).LoadViewState(array[1]);
			}
			if (array[2] != null)
			{
				((IStateManager)this.LabelStyle).LoadViewState(array[2]);
			}
			if (array[3] != null)
			{
				((IStateManager)this.TextBoxStyle).LoadViewState(array[3]);
			}
			if (array[4] != null)
			{
				((IStateManager)this.HyperLinkStyle).LoadViewState(array[4]);
			}
			if (array[5] != null)
			{
				((IStateManager)this.InstructionTextStyle).LoadViewState(array[5]);
			}
			if (array[6] != null)
			{
				((IStateManager)this.TitleTextStyle).LoadViewState(array[6]);
			}
			if (array[7] != null)
			{
				((IStateManager)this.CheckBoxStyle).LoadViewState(array[7]);
			}
			if (array[8] != null)
			{
				((IStateManager)this.FailureTextStyle).LoadViewState(array[8]);
			}
			if (array[9] != null)
			{
				((IStateManager)this.ValidatorTextStyle).LoadViewState(array[9]);
			}
		}

		// Token: 0x060048E1 RID: 18657 RVA: 0x00128718 File Offset: 0x00127718
		protected virtual void OnLoggedIn(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[Login.EventLoggedIn];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060048E2 RID: 18658 RVA: 0x00128748 File Offset: 0x00127748
		protected virtual void OnAuthenticate(AuthenticateEventArgs e)
		{
			AuthenticateEventHandler authenticateEventHandler = (AuthenticateEventHandler)base.Events[Login.EventAuthenticate];
			if (authenticateEventHandler != null)
			{
				authenticateEventHandler(this, e);
				return;
			}
			this.AuthenticateUsingMembershipProvider(e);
		}

		// Token: 0x060048E3 RID: 18659 RVA: 0x00128780 File Offset: 0x00127780
		protected virtual void OnLoggingIn(LoginCancelEventArgs e)
		{
			LoginCancelEventHandler loginCancelEventHandler = (LoginCancelEventHandler)base.Events[Login.EventLoggingIn];
			if (loginCancelEventHandler != null)
			{
				loginCancelEventHandler(this, e);
			}
		}

		// Token: 0x060048E4 RID: 18660 RVA: 0x001287B0 File Offset: 0x001277B0
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			bool flag = false;
			if (e is CommandEventArgs)
			{
				CommandEventArgs e2 = (CommandEventArgs)e;
				if (string.Equals(e2.CommandName, Login.LoginButtonCommandName, StringComparison.OrdinalIgnoreCase))
				{
					this.AttemptLogin();
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060048E5 RID: 18661 RVA: 0x001287EC File Offset: 0x001277EC
		protected virtual void OnLoginError(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[Login.EventLoginError];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060048E6 RID: 18662 RVA: 0x0012881A File Offset: 0x0012781A
		private bool OnLoginPage()
		{
			return AuthenticationConfig.AccessingLoginPage(this.Context, FormsAuthentication.LoginUrl);
		}

		// Token: 0x060048E7 RID: 18663 RVA: 0x0012882C File Offset: 0x0012782C
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.SetEditableChildProperties();
			this.TemplateContainer.Visible = this.VisibleWhenLoggedIn || !this.Page.Request.IsAuthenticated || this.OnLoginPage();
		}

		// Token: 0x060048E8 RID: 18664 RVA: 0x00128869 File Offset: 0x00127869
		private void PasswordTextChanged(object source, EventArgs e)
		{
			this._password = ((ITextControl)source).Text;
		}

		// Token: 0x060048E9 RID: 18665 RVA: 0x0012887C File Offset: 0x0012787C
		private bool RedirectedFromFailedLogin()
		{
			return !base.DesignMode && this.Page != null && !this.Page.IsPostBack && this.Page.Request.QueryString["loginfailure"] != null;
		}

		// Token: 0x060048EA RID: 18666 RVA: 0x001288CF File Offset: 0x001278CF
		private void RememberMeCheckedChanged(object source, EventArgs e)
		{
			this.RememberMeSet = ((ICheckBoxControl)source).Checked;
		}

		// Token: 0x060048EB RID: 18667 RVA: 0x001288E4 File Offset: 0x001278E4
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			if (base.DesignMode)
			{
				base.ChildControlsCreated = false;
				this.EnsureChildControls();
			}
			if (this.TemplateContainer.Visible)
			{
				this.SetChildProperties();
				this.RenderContents(writer);
			}
		}

		// Token: 0x060048EC RID: 18668 RVA: 0x00128934 File Offset: 0x00127934
		protected override object SaveViewState()
		{
			object[] array = new object[]
			{
				base.SaveViewState(),
				(this._loginButtonStyle != null) ? ((IStateManager)this._loginButtonStyle).SaveViewState() : null,
				(this._labelStyle != null) ? ((IStateManager)this._labelStyle).SaveViewState() : null,
				(this._textBoxStyle != null) ? ((IStateManager)this._textBoxStyle).SaveViewState() : null,
				(this._hyperLinkStyle != null) ? ((IStateManager)this._hyperLinkStyle).SaveViewState() : null,
				(this._instructionTextStyle != null) ? ((IStateManager)this._instructionTextStyle).SaveViewState() : null,
				(this._titleTextStyle != null) ? ((IStateManager)this._titleTextStyle).SaveViewState() : null,
				(this._checkBoxStyle != null) ? ((IStateManager)this._checkBoxStyle).SaveViewState() : null,
				(this._failureTextStyle != null) ? ((IStateManager)this._failureTextStyle).SaveViewState() : null,
				(this._validatorTextStyle != null) ? ((IStateManager)this._validatorTextStyle).SaveViewState() : null
			};
			for (int i = 0; i < 10; i++)
			{
				if (array[i] != null)
				{
					return array;
				}
			}
			return null;
		}

		// Token: 0x060048ED RID: 18669 RVA: 0x00128A49 File Offset: 0x00127A49
		internal void SetChildProperties()
		{
			this.SetCommonChildProperties();
			if (this.LayoutTemplate == null)
			{
				this.SetDefaultTemplateChildProperties();
			}
		}

		// Token: 0x060048EE RID: 18670 RVA: 0x00128A60 File Offset: 0x00127A60
		private void SetCommonChildProperties()
		{
			Login.LoginContainer templateContainer = this.TemplateContainer;
			Util.CopyBaseAttributesToInnerControl(this, templateContainer);
			templateContainer.ApplyStyle(base.ControlStyle);
			ITextControl textControl = (ITextControl)templateContainer.FailureTextLabel;
			string failureText = this.FailureText;
			if (textControl != null && failureText.Length > 0 && this.RedirectedFromFailedLogin())
			{
				textControl.Text = failureText;
			}
		}

		// Token: 0x060048EF RID: 18671 RVA: 0x00128AB8 File Offset: 0x00127AB8
		private void SetDefaultTemplateChildProperties()
		{
			Login.LoginContainer templateContainer = this.TemplateContainer;
			templateContainer.BorderTable.CellPadding = this.BorderPadding;
			templateContainer.BorderTable.CellSpacing = 0;
			Literal title = templateContainer.Title;
			string titleText = this.TitleText;
			if (titleText.Length > 0)
			{
				title.Text = titleText;
				if (this._titleTextStyle != null)
				{
					LoginUtil.SetTableCellStyle(title, this.TitleTextStyle);
				}
				LoginUtil.SetTableCellVisible(title, true);
			}
			else
			{
				LoginUtil.SetTableCellVisible(title, false);
			}
			Literal instruction = templateContainer.Instruction;
			string instructionText = this.InstructionText;
			if (instructionText.Length > 0)
			{
				instruction.Text = instructionText;
				if (this._instructionTextStyle != null)
				{
					LoginUtil.SetTableCellStyle(instruction, this.InstructionTextStyle);
				}
				LoginUtil.SetTableCellVisible(instruction, true);
			}
			else
			{
				LoginUtil.SetTableCellVisible(instruction, false);
			}
			Control userNameLabel = templateContainer.UserNameLabel;
			string userNameLabelText = this.UserNameLabelText;
			if (userNameLabelText.Length > 0)
			{
				((ITextControl)userNameLabel).Text = userNameLabelText;
				if (this._labelStyle != null)
				{
					LoginUtil.SetTableCellStyle(userNameLabel, this.LabelStyle);
				}
				userNameLabel.Visible = true;
			}
			else
			{
				userNameLabel.Visible = false;
			}
			WebControl webControl = (WebControl)templateContainer.UserNameTextBox;
			if (this._textBoxStyle != null)
			{
				webControl.ApplyStyle(this.TextBoxStyle);
			}
			webControl.TabIndex = this.TabIndex;
			webControl.AccessKey = this.AccessKey;
			bool flag = true;
			RequiredFieldValidator userNameRequired = templateContainer.UserNameRequired;
			userNameRequired.ErrorMessage = this.UserNameRequiredErrorMessage;
			userNameRequired.ToolTip = this.UserNameRequiredErrorMessage;
			userNameRequired.Enabled = flag;
			userNameRequired.Visible = flag;
			if (this._validatorTextStyle != null)
			{
				userNameRequired.ApplyStyle(this._validatorTextStyle);
			}
			Control passwordLabel = templateContainer.PasswordLabel;
			string passwordLabelText = this.PasswordLabelText;
			if (passwordLabelText.Length > 0)
			{
				((ITextControl)passwordLabel).Text = passwordLabelText;
				if (this._labelStyle != null)
				{
					LoginUtil.SetTableCellStyle(passwordLabel, this.LabelStyle);
				}
				passwordLabel.Visible = true;
			}
			else
			{
				passwordLabel.Visible = false;
			}
			WebControl webControl2 = (WebControl)templateContainer.PasswordTextBox;
			if (this._textBoxStyle != null)
			{
				webControl2.ApplyStyle(this.TextBoxStyle);
			}
			webControl2.TabIndex = this.TabIndex;
			RequiredFieldValidator passwordRequired = templateContainer.PasswordRequired;
			passwordRequired.ErrorMessage = this.PasswordRequiredErrorMessage;
			passwordRequired.ToolTip = this.PasswordRequiredErrorMessage;
			passwordRequired.Enabled = flag;
			passwordRequired.Visible = flag;
			if (this._validatorTextStyle != null)
			{
				passwordRequired.ApplyStyle(this._validatorTextStyle);
			}
			CheckBox checkBox = (CheckBox)templateContainer.RememberMeCheckBox;
			if (this.DisplayRememberMe)
			{
				checkBox.Text = this.RememberMeText;
				if (this._checkBoxStyle != null)
				{
					LoginUtil.SetTableCellStyle(checkBox, this.CheckBoxStyle);
				}
				LoginUtil.SetTableCellVisible(checkBox, true);
			}
			else
			{
				LoginUtil.SetTableCellVisible(checkBox, false);
			}
			checkBox.TabIndex = this.TabIndex;
			LinkButton linkButton = templateContainer.LinkButton;
			ImageButton imageButton = templateContainer.ImageButton;
			Button pushButton = templateContainer.PushButton;
			WebControl webControl3 = null;
			switch (this.LoginButtonType)
			{
			case ButtonType.Button:
				pushButton.Text = this.LoginButtonText;
				webControl3 = pushButton;
				break;
			case ButtonType.Image:
				imageButton.ImageUrl = this.LoginButtonImageUrl;
				imageButton.AlternateText = this.LoginButtonText;
				webControl3 = imageButton;
				break;
			case ButtonType.Link:
				linkButton.Text = this.LoginButtonText;
				webControl3 = linkButton;
				break;
			}
			linkButton.Visible = false;
			imageButton.Visible = false;
			pushButton.Visible = false;
			webControl3.Visible = true;
			webControl3.TabIndex = this.TabIndex;
			if (this._loginButtonStyle != null)
			{
				webControl3.ApplyStyle(this.LoginButtonStyle);
			}
			Image createUserIcon = templateContainer.CreateUserIcon;
			HyperLink createUserLink = templateContainer.CreateUserLink;
			LiteralControl createUserLinkSeparator = templateContainer.CreateUserLinkSeparator;
			HyperLink passwordRecoveryLink = templateContainer.PasswordRecoveryLink;
			Image passwordRecoveryIcon = templateContainer.PasswordRecoveryIcon;
			HyperLink helpPageLink = templateContainer.HelpPageLink;
			Image helpPageIcon = templateContainer.HelpPageIcon;
			LiteralControl passwordRecoveryLinkSeparator = templateContainer.PasswordRecoveryLinkSeparator;
			string createUserText = this.CreateUserText;
			string createUserIconUrl = this.CreateUserIconUrl;
			string passwordRecoveryText = this.PasswordRecoveryText;
			string passwordRecoveryIconUrl = this.PasswordRecoveryIconUrl;
			string helpPageText = this.HelpPageText;
			string helpPageIconUrl = this.HelpPageIconUrl;
			bool flag2 = createUserText.Length > 0;
			bool flag3 = passwordRecoveryText.Length > 0;
			bool flag4 = helpPageText.Length > 0;
			bool flag5 = helpPageIconUrl.Length > 0;
			bool flag6 = createUserIconUrl.Length > 0;
			bool flag7 = passwordRecoveryIconUrl.Length > 0;
			bool flag8 = flag4 || flag5;
			bool flag9 = flag2 || flag6;
			bool flag10 = flag3 || flag7;
			helpPageLink.Visible = flag4;
			passwordRecoveryLinkSeparator.Visible = flag8 && (flag10 || flag9);
			if (flag4)
			{
				helpPageLink.Text = helpPageText;
				helpPageLink.NavigateUrl = this.HelpPageUrl;
				helpPageLink.TabIndex = this.TabIndex;
			}
			helpPageIcon.Visible = flag5;
			if (flag5)
			{
				helpPageIcon.ImageUrl = helpPageIconUrl;
				helpPageIcon.AlternateText = this.HelpPageText;
			}
			createUserLink.Visible = flag2;
			createUserLinkSeparator.Visible = flag9 && flag10;
			if (flag2)
			{
				createUserLink.Text = createUserText;
				createUserLink.NavigateUrl = this.CreateUserUrl;
				createUserLink.TabIndex = this.TabIndex;
			}
			createUserIcon.Visible = flag6;
			if (flag6)
			{
				createUserIcon.ImageUrl = createUserIconUrl;
				createUserIcon.AlternateText = this.CreateUserText;
			}
			passwordRecoveryLink.Visible = flag3;
			if (flag3)
			{
				passwordRecoveryLink.Text = passwordRecoveryText;
				passwordRecoveryLink.NavigateUrl = this.PasswordRecoveryUrl;
				passwordRecoveryLink.TabIndex = this.TabIndex;
			}
			passwordRecoveryIcon.Visible = flag7;
			if (flag7)
			{
				passwordRecoveryIcon.ImageUrl = passwordRecoveryIconUrl;
				passwordRecoveryIcon.AlternateText = this.PasswordRecoveryText;
			}
			if (flag9 || flag10 || flag8)
			{
				if (this._hyperLinkStyle != null)
				{
					TableItemStyle tableItemStyle = new TableItemStyle();
					tableItemStyle.CopyFrom(this.HyperLinkStyle);
					tableItemStyle.Font.Reset();
					LoginUtil.SetTableCellStyle(createUserLink, tableItemStyle);
					createUserLink.Font.CopyFrom(this.HyperLinkStyle.Font);
					createUserLink.ForeColor = this.HyperLinkStyle.ForeColor;
					passwordRecoveryLink.Font.CopyFrom(this.HyperLinkStyle.Font);
					passwordRecoveryLink.ForeColor = this.HyperLinkStyle.ForeColor;
					helpPageLink.Font.CopyFrom(this.HyperLinkStyle.Font);
					helpPageLink.ForeColor = this.HyperLinkStyle.ForeColor;
				}
				LoginUtil.SetTableCellVisible(helpPageLink, true);
			}
			else
			{
				LoginUtil.SetTableCellVisible(helpPageLink, false);
			}
			Control failureTextLabel = templateContainer.FailureTextLabel;
			if (((ITextControl)failureTextLabel).Text.Length > 0)
			{
				LoginUtil.SetTableCellStyle(failureTextLabel, this.FailureTextStyle);
				LoginUtil.SetTableCellVisible(failureTextLabel, true);
				return;
			}
			LoginUtil.SetTableCellVisible(failureTextLabel, false);
		}

		// Token: 0x060048F0 RID: 18672 RVA: 0x00129128 File Offset: 0x00128128
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		protected override void SetDesignModeState(IDictionary data)
		{
			if (data != null)
			{
				object obj = data["ConvertToTemplate"];
				if (obj != null)
				{
					this._convertingToTemplate = (bool)obj;
				}
				obj = data["RegionEditing"];
				if (obj != null)
				{
					this._renderDesignerRegion = (bool)obj;
				}
			}
		}

		// Token: 0x060048F1 RID: 18673 RVA: 0x00129170 File Offset: 0x00128170
		private void SetEditableChildProperties()
		{
			Login.LoginContainer templateContainer = this.TemplateContainer;
			string userNameInternal = this.UserNameInternal;
			if (!string.IsNullOrEmpty(userNameInternal))
			{
				ITextControl textControl = (ITextControl)templateContainer.UserNameTextBox;
				if (textControl != null)
				{
					textControl.Text = userNameInternal;
				}
			}
			ICheckBoxControl checkBoxControl = (ICheckBoxControl)templateContainer.RememberMeCheckBox;
			if (checkBoxControl != null)
			{
				if (this.LayoutTemplate == null)
				{
					LoginUtil.SetTableCellVisible(templateContainer.RememberMeCheckBox, this.DisplayRememberMe);
				}
				checkBoxControl.Checked = this.RememberMeSet;
			}
		}

		// Token: 0x060048F2 RID: 18674 RVA: 0x001291E0 File Offset: 0x001281E0
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this._loginButtonStyle != null)
			{
				((IStateManager)this._loginButtonStyle).TrackViewState();
			}
			if (this._labelStyle != null)
			{
				((IStateManager)this._labelStyle).TrackViewState();
			}
			if (this._textBoxStyle != null)
			{
				((IStateManager)this._textBoxStyle).TrackViewState();
			}
			if (this._hyperLinkStyle != null)
			{
				((IStateManager)this._hyperLinkStyle).TrackViewState();
			}
			if (this._instructionTextStyle != null)
			{
				((IStateManager)this._instructionTextStyle).TrackViewState();
			}
			if (this._titleTextStyle != null)
			{
				((IStateManager)this._titleTextStyle).TrackViewState();
			}
			if (this._checkBoxStyle != null)
			{
				((IStateManager)this._checkBoxStyle).TrackViewState();
			}
			if (this._failureTextStyle != null)
			{
				((IStateManager)this._failureTextStyle).TrackViewState();
			}
			if (this._validatorTextStyle != null)
			{
				((IStateManager)this._validatorTextStyle).TrackViewState();
			}
		}

		// Token: 0x060048F3 RID: 18675 RVA: 0x0012929E File Offset: 0x0012829E
		private void UserNameTextChanged(object source, EventArgs e)
		{
			this.UserName = ((ITextControl)source).Text;
		}

		// Token: 0x04002AE1 RID: 10977
		private const string _userNameID = "UserName";

		// Token: 0x04002AE2 RID: 10978
		private const string _passwordID = "Password";

		// Token: 0x04002AE3 RID: 10979
		private const string _rememberMeID = "RememberMe";

		// Token: 0x04002AE4 RID: 10980
		private const string _failureTextID = "FailureText";

		// Token: 0x04002AE5 RID: 10981
		private const string _userNameRequiredID = "UserNameRequired";

		// Token: 0x04002AE6 RID: 10982
		private const string _passwordRequiredID = "PasswordRequired";

		// Token: 0x04002AE7 RID: 10983
		private const string _pushButtonID = "LoginButton";

		// Token: 0x04002AE8 RID: 10984
		private const string _imageButtonID = "LoginImageButton";

		// Token: 0x04002AE9 RID: 10985
		private const string _linkButtonID = "LoginLinkButton";

		// Token: 0x04002AEA RID: 10986
		private const string _passwordRecoveryLinkID = "PasswordRecoveryLink";

		// Token: 0x04002AEB RID: 10987
		private const string _helpLinkID = "HelpLink";

		// Token: 0x04002AEC RID: 10988
		private const string _createUserLinkID = "CreateUserLink";

		// Token: 0x04002AED RID: 10989
		private const string _failureParameterName = "loginfailure";

		// Token: 0x04002AEE RID: 10990
		private const ValidatorDisplay _requiredFieldValidatorDisplay = ValidatorDisplay.Static;

		// Token: 0x04002AEF RID: 10991
		private const int _viewStateArrayLength = 10;

		// Token: 0x04002AF0 RID: 10992
		public static readonly string LoginButtonCommandName = "Login";

		// Token: 0x04002AF1 RID: 10993
		private ITemplate _loginTemplate;

		// Token: 0x04002AF2 RID: 10994
		private Login.LoginContainer _templateContainer;

		// Token: 0x04002AF3 RID: 10995
		private string _password;

		// Token: 0x04002AF4 RID: 10996
		private bool _convertingToTemplate;

		// Token: 0x04002AF5 RID: 10997
		private bool _renderDesignerRegion;

		// Token: 0x04002AF6 RID: 10998
		private Style _loginButtonStyle;

		// Token: 0x04002AF7 RID: 10999
		private TableItemStyle _labelStyle;

		// Token: 0x04002AF8 RID: 11000
		private Style _textBoxStyle;

		// Token: 0x04002AF9 RID: 11001
		private TableItemStyle _hyperLinkStyle;

		// Token: 0x04002AFA RID: 11002
		private TableItemStyle _instructionTextStyle;

		// Token: 0x04002AFB RID: 11003
		private TableItemStyle _titleTextStyle;

		// Token: 0x04002AFC RID: 11004
		private TableItemStyle _checkBoxStyle;

		// Token: 0x04002AFD RID: 11005
		private TableItemStyle _failureTextStyle;

		// Token: 0x04002AFE RID: 11006
		private Style _validatorTextStyle;

		// Token: 0x04002AFF RID: 11007
		private static readonly object EventLoggingIn = new object();

		// Token: 0x04002B00 RID: 11008
		private static readonly object EventAuthenticate = new object();

		// Token: 0x04002B01 RID: 11009
		private static readonly object EventLoggedIn = new object();

		// Token: 0x04002B02 RID: 11010
		private static readonly object EventLoginError = new object();

		// Token: 0x020005D2 RID: 1490
		private sealed class LoginTemplate : ITemplate
		{
			// Token: 0x060048F6 RID: 18678 RVA: 0x001292ED File Offset: 0x001282ED
			public LoginTemplate(Login owner)
			{
				this._owner = owner;
			}

			// Token: 0x060048F7 RID: 18679 RVA: 0x001292FC File Offset: 0x001282FC
			private void CreateControls(Login.LoginContainer loginContainer)
			{
				string uniqueID = this._owner.UniqueID;
				Literal literal = new Literal();
				loginContainer.Title = literal;
				Literal literal2 = new Literal();
				loginContainer.Instruction = literal2;
				TextBox textBox = new TextBox();
				textBox.ID = "UserName";
				loginContainer.UserNameTextBox = textBox;
				LabelLiteral labelLiteral = new LabelLiteral(textBox);
				loginContainer.UserNameLabel = labelLiteral;
				bool flag = true;
				loginContainer.UserNameRequired = new RequiredFieldValidator
				{
					ID = "UserNameRequired",
					ValidationGroup = uniqueID,
					ControlToValidate = textBox.ID,
					Display = ValidatorDisplay.Static,
					Text = SR.GetString("LoginControls_DefaultRequiredFieldValidatorText"),
					Enabled = flag,
					Visible = flag
				};
				TextBox textBox2 = new TextBox();
				textBox2.ID = "Password";
				textBox2.TextMode = TextBoxMode.Password;
				loginContainer.PasswordTextBox = textBox2;
				LabelLiteral labelLiteral2 = new LabelLiteral(textBox2);
				loginContainer.PasswordLabel = labelLiteral2;
				loginContainer.PasswordRequired = new RequiredFieldValidator
				{
					ID = "PasswordRequired",
					ValidationGroup = uniqueID,
					ControlToValidate = textBox2.ID,
					Display = ValidatorDisplay.Static,
					Text = SR.GetString("LoginControls_DefaultRequiredFieldValidatorText"),
					Enabled = flag,
					Visible = flag
				};
				loginContainer.RememberMeCheckBox = new CheckBox
				{
					ID = "RememberMe"
				};
				loginContainer.LinkButton = new LinkButton
				{
					ID = "LoginLinkButton",
					ValidationGroup = uniqueID,
					CommandName = Login.LoginButtonCommandName
				};
				loginContainer.ImageButton = new ImageButton
				{
					ID = "LoginImageButton",
					ValidationGroup = uniqueID,
					CommandName = Login.LoginButtonCommandName
				};
				loginContainer.PushButton = new Button
				{
					ID = "LoginButton",
					ValidationGroup = uniqueID,
					CommandName = Login.LoginButtonCommandName
				};
				HyperLink hyperLink = new HyperLink();
				loginContainer.PasswordRecoveryLink = hyperLink;
				LiteralControl literalControl = new LiteralControl();
				hyperLink.ID = "PasswordRecoveryLink";
				loginContainer.PasswordRecoveryLinkSeparator = literalControl;
				HyperLink hyperLink2 = new HyperLink();
				loginContainer.CreateUserLink = hyperLink2;
				hyperLink2.ID = "CreateUserLink";
				LiteralControl literalControl2 = new LiteralControl();
				loginContainer.CreateUserLinkSeparator = literalControl2;
				loginContainer.HelpPageLink = new HyperLink
				{
					ID = "HelpLink"
				};
				loginContainer.FailureTextLabel = new Literal
				{
					ID = "FailureText"
				};
				loginContainer.PasswordRecoveryIcon = new Image();
				loginContainer.HelpPageIcon = new Image();
				loginContainer.CreateUserIcon = new Image();
			}

			// Token: 0x060048F8 RID: 18680 RVA: 0x00129598 File Offset: 0x00128598
			private void LayoutControls(Login.LoginContainer loginContainer)
			{
				Orientation orientation = this._owner.Orientation;
				LoginTextLayout textLayout = this._owner.TextLayout;
				if (orientation == Orientation.Vertical && textLayout == LoginTextLayout.TextOnLeft)
				{
					this.LayoutVerticalTextOnLeft(loginContainer);
					return;
				}
				if (orientation == Orientation.Vertical && textLayout == LoginTextLayout.TextOnTop)
				{
					this.LayoutVerticalTextOnTop(loginContainer);
					return;
				}
				if (orientation == Orientation.Horizontal && textLayout == LoginTextLayout.TextOnLeft)
				{
					this.LayoutHorizontalTextOnLeft(loginContainer);
					return;
				}
				this.LayoutHorizontalTextOnTop(loginContainer);
			}

			// Token: 0x060048F9 RID: 18681 RVA: 0x001295F4 File Offset: 0x001285F4
			private void LayoutHorizontalTextOnLeft(Login.LoginContainer loginContainer)
			{
				Table table = new Table();
				table.CellPadding = 0;
				TableRow tableRow = new LoginUtil.DisappearingTableRow();
				TableCell tableCell = new TableCell();
				tableCell.ColumnSpan = 6;
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(loginContainer.Title);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.ColumnSpan = 6;
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(loginContainer.Instruction);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				if (this._owner.ConvertingToTemplate)
				{
					loginContainer.UserNameLabel.RenderAsLabel = true;
				}
				tableCell.Controls.Add(loginContainer.UserNameLabel);
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				tableCell.Controls.Add(loginContainer.UserNameTextBox);
				tableCell.Controls.Add(loginContainer.UserNameRequired);
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				if (this._owner.ConvertingToTemplate)
				{
					loginContainer.PasswordLabel.RenderAsLabel = true;
				}
				tableCell.Controls.Add(loginContainer.PasswordLabel);
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				tableCell.Controls.Add(loginContainer.PasswordTextBox);
				tableCell.Controls.Add(loginContainer.PasswordRequired);
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				tableCell.Controls.Add(loginContainer.RememberMeCheckBox);
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				tableCell.Controls.Add(loginContainer.LinkButton);
				tableCell.Controls.Add(loginContainer.ImageButton);
				tableCell.Controls.Add(loginContainer.PushButton);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.ColumnSpan = 6;
				tableCell.Controls.Add(loginContainer.FailureTextLabel);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.ColumnSpan = 6;
				tableCell.Controls.Add(loginContainer.CreateUserIcon);
				tableCell.Controls.Add(loginContainer.CreateUserLink);
				loginContainer.CreateUserLinkSeparator.Text = " ";
				tableCell.Controls.Add(loginContainer.CreateUserLinkSeparator);
				tableCell.Controls.Add(loginContainer.PasswordRecoveryIcon);
				tableCell.Controls.Add(loginContainer.PasswordRecoveryLink);
				loginContainer.PasswordRecoveryLinkSeparator.Text = " ";
				tableCell.Controls.Add(loginContainer.PasswordRecoveryLinkSeparator);
				tableCell.Controls.Add(loginContainer.HelpPageIcon);
				tableCell.Controls.Add(loginContainer.HelpPageLink);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				Table table2 = LoginUtil.CreateChildTable(this._owner.ConvertingToTemplate);
				tableRow = new TableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(table);
				tableRow.Cells.Add(tableCell);
				table2.Rows.Add(tableRow);
				loginContainer.LayoutTable = table;
				loginContainer.BorderTable = table2;
				loginContainer.Controls.Add(table2);
			}

			// Token: 0x060048FA RID: 18682 RVA: 0x0012996C File Offset: 0x0012896C
			private void LayoutHorizontalTextOnTop(Login.LoginContainer loginContainer)
			{
				Table table = new Table();
				table.CellPadding = 0;
				TableRow tableRow = new LoginUtil.DisappearingTableRow();
				TableCell tableCell = new TableCell();
				tableCell.ColumnSpan = 4;
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(loginContainer.Title);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.ColumnSpan = 4;
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(loginContainer.Instruction);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				if (this._owner.ConvertingToTemplate)
				{
					loginContainer.UserNameLabel.RenderAsLabel = true;
				}
				tableCell.Controls.Add(loginContainer.UserNameLabel);
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				if (this._owner.ConvertingToTemplate)
				{
					loginContainer.PasswordLabel.RenderAsLabel = true;
				}
				tableCell.Controls.Add(loginContainer.PasswordLabel);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(loginContainer.UserNameTextBox);
				tableCell.Controls.Add(loginContainer.UserNameRequired);
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				tableCell.Controls.Add(loginContainer.PasswordTextBox);
				tableCell.Controls.Add(loginContainer.PasswordRequired);
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				tableCell.Controls.Add(loginContainer.RememberMeCheckBox);
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Right;
				tableCell.Controls.Add(loginContainer.LinkButton);
				tableCell.Controls.Add(loginContainer.ImageButton);
				tableCell.Controls.Add(loginContainer.PushButton);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.ColumnSpan = 4;
				tableCell.Controls.Add(loginContainer.FailureTextLabel);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.ColumnSpan = 4;
				tableCell.Controls.Add(loginContainer.CreateUserIcon);
				tableCell.Controls.Add(loginContainer.CreateUserLink);
				loginContainer.CreateUserLinkSeparator.Text = " ";
				tableCell.Controls.Add(loginContainer.CreateUserLinkSeparator);
				tableCell.Controls.Add(loginContainer.PasswordRecoveryIcon);
				tableCell.Controls.Add(loginContainer.PasswordRecoveryLink);
				loginContainer.PasswordRecoveryLinkSeparator.Text = " ";
				tableCell.Controls.Add(loginContainer.PasswordRecoveryLinkSeparator);
				tableCell.Controls.Add(loginContainer.HelpPageIcon);
				tableCell.Controls.Add(loginContainer.HelpPageLink);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				Table table2 = LoginUtil.CreateChildTable(this._owner.ConvertingToTemplate);
				tableRow = new TableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(table);
				tableRow.Cells.Add(tableCell);
				table2.Rows.Add(tableRow);
				loginContainer.LayoutTable = table;
				loginContainer.BorderTable = table2;
				loginContainer.Controls.Add(table2);
			}

			// Token: 0x060048FB RID: 18683 RVA: 0x00129CFC File Offset: 0x00128CFC
			private void LayoutVerticalTextOnLeft(Login.LoginContainer loginContainer)
			{
				Table table = new Table();
				table.CellPadding = 0;
				TableRow tableRow = new LoginUtil.DisappearingTableRow();
				TableCell tableCell = new TableCell();
				tableCell.ColumnSpan = 2;
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(loginContainer.Title);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.ColumnSpan = 2;
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(loginContainer.Instruction);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Right;
				if (this._owner.ConvertingToTemplate)
				{
					loginContainer.UserNameLabel.RenderAsLabel = true;
				}
				tableCell.Controls.Add(loginContainer.UserNameLabel);
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				tableCell.Controls.Add(loginContainer.UserNameTextBox);
				tableCell.Controls.Add(loginContainer.UserNameRequired);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Right;
				if (this._owner.ConvertingToTemplate)
				{
					loginContainer.PasswordLabel.RenderAsLabel = true;
				}
				tableCell.Controls.Add(loginContainer.PasswordLabel);
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				tableCell.Controls.Add(loginContainer.PasswordTextBox);
				tableCell.Controls.Add(loginContainer.PasswordRequired);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.ColumnSpan = 2;
				tableCell.Controls.Add(loginContainer.RememberMeCheckBox);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.ColumnSpan = 2;
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(loginContainer.FailureTextLabel);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.ColumnSpan = 2;
				tableCell.HorizontalAlign = HorizontalAlign.Right;
				tableCell.Controls.Add(loginContainer.LinkButton);
				tableCell.Controls.Add(loginContainer.ImageButton);
				tableCell.Controls.Add(loginContainer.PushButton);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.ColumnSpan = 2;
				tableCell.Controls.Add(loginContainer.CreateUserIcon);
				tableCell.Controls.Add(loginContainer.CreateUserLink);
				tableCell.Controls.Add(loginContainer.CreateUserLinkSeparator);
				tableCell.Controls.Add(loginContainer.PasswordRecoveryIcon);
				tableCell.Controls.Add(loginContainer.PasswordRecoveryLink);
				loginContainer.PasswordRecoveryLinkSeparator.Text = "<br />";
				loginContainer.CreateUserLinkSeparator.Text = "<br />";
				tableCell.Controls.Add(loginContainer.PasswordRecoveryLinkSeparator);
				tableCell.Controls.Add(loginContainer.HelpPageIcon);
				tableCell.Controls.Add(loginContainer.HelpPageLink);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				Table table2 = LoginUtil.CreateChildTable(this._owner.ConvertingToTemplate);
				tableRow = new TableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(table);
				tableRow.Cells.Add(tableCell);
				table2.Rows.Add(tableRow);
				loginContainer.LayoutTable = table;
				loginContainer.BorderTable = table2;
				loginContainer.Controls.Add(table2);
			}

			// Token: 0x060048FC RID: 18684 RVA: 0x0012A0D4 File Offset: 0x001290D4
			private void LayoutVerticalTextOnTop(Login.LoginContainer loginContainer)
			{
				Table table = new Table();
				table.CellPadding = 0;
				TableRow tableRow = new LoginUtil.DisappearingTableRow();
				TableCell tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(loginContainer.Title);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(loginContainer.Instruction);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				if (this._owner.ConvertingToTemplate)
				{
					loginContainer.UserNameLabel.RenderAsLabel = true;
				}
				tableCell.Controls.Add(loginContainer.UserNameLabel);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(loginContainer.UserNameTextBox);
				tableCell.Controls.Add(loginContainer.UserNameRequired);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				if (this._owner.ConvertingToTemplate)
				{
					loginContainer.PasswordLabel.RenderAsLabel = true;
				}
				tableCell.Controls.Add(loginContainer.PasswordLabel);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(loginContainer.PasswordTextBox);
				tableCell.Controls.Add(loginContainer.PasswordRequired);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(loginContainer.RememberMeCheckBox);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(loginContainer.FailureTextLabel);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Right;
				tableCell.Controls.Add(loginContainer.LinkButton);
				tableCell.Controls.Add(loginContainer.ImageButton);
				tableCell.Controls.Add(loginContainer.PushButton);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(loginContainer.CreateUserIcon);
				tableCell.Controls.Add(loginContainer.CreateUserLink);
				loginContainer.CreateUserLinkSeparator.Text = "<br />";
				tableCell.Controls.Add(loginContainer.CreateUserLinkSeparator);
				tableCell.Controls.Add(loginContainer.PasswordRecoveryIcon);
				tableCell.Controls.Add(loginContainer.PasswordRecoveryLink);
				loginContainer.PasswordRecoveryLinkSeparator.Text = "<br />";
				tableCell.Controls.Add(loginContainer.PasswordRecoveryLinkSeparator);
				tableCell.Controls.Add(loginContainer.HelpPageIcon);
				tableCell.Controls.Add(loginContainer.HelpPageLink);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				Table table2 = LoginUtil.CreateChildTable(this._owner.ConvertingToTemplate);
				tableRow = new TableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(table);
				tableRow.Cells.Add(tableCell);
				table2.Rows.Add(tableRow);
				loginContainer.LayoutTable = table;
				loginContainer.BorderTable = table2;
				loginContainer.Controls.Add(table2);
			}

			// Token: 0x060048FD RID: 18685 RVA: 0x0012A49C File Offset: 0x0012949C
			void ITemplate.InstantiateIn(Control container)
			{
				Login.LoginContainer loginContainer = (Login.LoginContainer)container;
				this.CreateControls(loginContainer);
				this.LayoutControls(loginContainer);
			}

			// Token: 0x04002B03 RID: 11011
			private Login _owner;
		}

		// Token: 0x020005D3 RID: 1491
		internal sealed class LoginContainer : LoginUtil.GenericContainer<Login>
		{
			// Token: 0x060048FE RID: 18686 RVA: 0x0012A4BE File Offset: 0x001294BE
			public LoginContainer(Login owner)
				: base(owner)
			{
			}

			// Token: 0x1700120C RID: 4620
			// (get) Token: 0x060048FF RID: 18687 RVA: 0x0012A4C7 File Offset: 0x001294C7
			protected override bool ConvertingToTemplate
			{
				get
				{
					return base.Owner.ConvertingToTemplate;
				}
			}

			// Token: 0x1700120D RID: 4621
			// (get) Token: 0x06004900 RID: 18688 RVA: 0x0012A4D4 File Offset: 0x001294D4
			// (set) Token: 0x06004901 RID: 18689 RVA: 0x0012A4DC File Offset: 0x001294DC
			internal HyperLink CreateUserLink
			{
				get
				{
					return this._createUserLink;
				}
				set
				{
					this._createUserLink = value;
				}
			}

			// Token: 0x1700120E RID: 4622
			// (get) Token: 0x06004902 RID: 18690 RVA: 0x0012A4E5 File Offset: 0x001294E5
			// (set) Token: 0x06004903 RID: 18691 RVA: 0x0012A4ED File Offset: 0x001294ED
			internal LiteralControl CreateUserLinkSeparator
			{
				get
				{
					return this._createUserLinkSeparator;
				}
				set
				{
					this._createUserLinkSeparator = value;
				}
			}

			// Token: 0x1700120F RID: 4623
			// (get) Token: 0x06004904 RID: 18692 RVA: 0x0012A4F6 File Offset: 0x001294F6
			// (set) Token: 0x06004905 RID: 18693 RVA: 0x0012A4FE File Offset: 0x001294FE
			internal Image PasswordRecoveryIcon
			{
				get
				{
					return this._passwordRecoveryIcon;
				}
				set
				{
					this._passwordRecoveryIcon = value;
				}
			}

			// Token: 0x17001210 RID: 4624
			// (get) Token: 0x06004906 RID: 18694 RVA: 0x0012A507 File Offset: 0x00129507
			// (set) Token: 0x06004907 RID: 18695 RVA: 0x0012A50F File Offset: 0x0012950F
			internal Image HelpPageIcon
			{
				get
				{
					return this._helpPageIcon;
				}
				set
				{
					this._helpPageIcon = value;
				}
			}

			// Token: 0x17001211 RID: 4625
			// (get) Token: 0x06004908 RID: 18696 RVA: 0x0012A518 File Offset: 0x00129518
			// (set) Token: 0x06004909 RID: 18697 RVA: 0x0012A520 File Offset: 0x00129520
			internal Image CreateUserIcon
			{
				get
				{
					return this._createUserIcon;
				}
				set
				{
					this._createUserIcon = value;
				}
			}

			// Token: 0x17001212 RID: 4626
			// (get) Token: 0x0600490A RID: 18698 RVA: 0x0012A529 File Offset: 0x00129529
			// (set) Token: 0x0600490B RID: 18699 RVA: 0x0012A545 File Offset: 0x00129545
			internal Control FailureTextLabel
			{
				get
				{
					if (this._failureTextLabel != null)
					{
						return this._failureTextLabel;
					}
					return base.FindOptionalControl<ITextControl>("FailureText");
				}
				set
				{
					this._failureTextLabel = value;
				}
			}

			// Token: 0x17001213 RID: 4627
			// (get) Token: 0x0600490C RID: 18700 RVA: 0x0012A54E File Offset: 0x0012954E
			// (set) Token: 0x0600490D RID: 18701 RVA: 0x0012A556 File Offset: 0x00129556
			internal HyperLink HelpPageLink
			{
				get
				{
					return this._helpPageLink;
				}
				set
				{
					this._helpPageLink = value;
				}
			}

			// Token: 0x17001214 RID: 4628
			// (get) Token: 0x0600490E RID: 18702 RVA: 0x0012A55F File Offset: 0x0012955F
			// (set) Token: 0x0600490F RID: 18703 RVA: 0x0012A567 File Offset: 0x00129567
			internal ImageButton ImageButton
			{
				get
				{
					return this._imageButton;
				}
				set
				{
					this._imageButton = value;
				}
			}

			// Token: 0x17001215 RID: 4629
			// (get) Token: 0x06004910 RID: 18704 RVA: 0x0012A570 File Offset: 0x00129570
			// (set) Token: 0x06004911 RID: 18705 RVA: 0x0012A578 File Offset: 0x00129578
			internal Literal Instruction
			{
				get
				{
					return this._instruction;
				}
				set
				{
					this._instruction = value;
				}
			}

			// Token: 0x17001216 RID: 4630
			// (get) Token: 0x06004912 RID: 18706 RVA: 0x0012A581 File Offset: 0x00129581
			// (set) Token: 0x06004913 RID: 18707 RVA: 0x0012A589 File Offset: 0x00129589
			internal LinkButton LinkButton
			{
				get
				{
					return this._linkButton;
				}
				set
				{
					this._linkButton = value;
				}
			}

			// Token: 0x17001217 RID: 4631
			// (get) Token: 0x06004914 RID: 18708 RVA: 0x0012A592 File Offset: 0x00129592
			// (set) Token: 0x06004915 RID: 18709 RVA: 0x0012A59A File Offset: 0x0012959A
			internal LabelLiteral PasswordLabel
			{
				get
				{
					return this._passwordLabel;
				}
				set
				{
					this._passwordLabel = value;
				}
			}

			// Token: 0x17001218 RID: 4632
			// (get) Token: 0x06004916 RID: 18710 RVA: 0x0012A5A3 File Offset: 0x001295A3
			// (set) Token: 0x06004917 RID: 18711 RVA: 0x0012A5AB File Offset: 0x001295AB
			internal HyperLink PasswordRecoveryLink
			{
				get
				{
					return this._passwordRecoveryLink;
				}
				set
				{
					this._passwordRecoveryLink = value;
				}
			}

			// Token: 0x17001219 RID: 4633
			// (get) Token: 0x06004918 RID: 18712 RVA: 0x0012A5B4 File Offset: 0x001295B4
			// (set) Token: 0x06004919 RID: 18713 RVA: 0x0012A5BC File Offset: 0x001295BC
			internal LiteralControl PasswordRecoveryLinkSeparator
			{
				get
				{
					return this._passwordRecoveryLinkSeparator;
				}
				set
				{
					this._passwordRecoveryLinkSeparator = value;
				}
			}

			// Token: 0x1700121A RID: 4634
			// (get) Token: 0x0600491A RID: 18714 RVA: 0x0012A5C5 File Offset: 0x001295C5
			// (set) Token: 0x0600491B RID: 18715 RVA: 0x0012A5CD File Offset: 0x001295CD
			internal RequiredFieldValidator PasswordRequired
			{
				get
				{
					return this._passwordRequired;
				}
				set
				{
					this._passwordRequired = value;
				}
			}

			// Token: 0x1700121B RID: 4635
			// (get) Token: 0x0600491C RID: 18716 RVA: 0x0012A5D6 File Offset: 0x001295D6
			// (set) Token: 0x0600491D RID: 18717 RVA: 0x0012A5F7 File Offset: 0x001295F7
			internal Control PasswordTextBox
			{
				get
				{
					if (this._passwordTextBox != null)
					{
						return this._passwordTextBox;
					}
					return base.FindRequiredControl<IEditableTextControl>("Password", "Login_NoPasswordTextBox");
				}
				set
				{
					this._passwordTextBox = value;
				}
			}

			// Token: 0x1700121C RID: 4636
			// (get) Token: 0x0600491E RID: 18718 RVA: 0x0012A600 File Offset: 0x00129600
			// (set) Token: 0x0600491F RID: 18719 RVA: 0x0012A608 File Offset: 0x00129608
			internal Button PushButton
			{
				get
				{
					return this._pushButton;
				}
				set
				{
					this._pushButton = value;
				}
			}

			// Token: 0x1700121D RID: 4637
			// (get) Token: 0x06004920 RID: 18720 RVA: 0x0012A611 File Offset: 0x00129611
			// (set) Token: 0x06004921 RID: 18721 RVA: 0x0012A62D File Offset: 0x0012962D
			internal Control RememberMeCheckBox
			{
				get
				{
					if (this._rememberMeCheckBox != null)
					{
						return this._rememberMeCheckBox;
					}
					return base.FindOptionalControl<ICheckBoxControl>("RememberMe");
				}
				set
				{
					this._rememberMeCheckBox = value;
				}
			}

			// Token: 0x1700121E RID: 4638
			// (get) Token: 0x06004922 RID: 18722 RVA: 0x0012A636 File Offset: 0x00129636
			// (set) Token: 0x06004923 RID: 18723 RVA: 0x0012A63E File Offset: 0x0012963E
			internal Literal Title
			{
				get
				{
					return this._title;
				}
				set
				{
					this._title = value;
				}
			}

			// Token: 0x1700121F RID: 4639
			// (get) Token: 0x06004924 RID: 18724 RVA: 0x0012A647 File Offset: 0x00129647
			// (set) Token: 0x06004925 RID: 18725 RVA: 0x0012A64F File Offset: 0x0012964F
			internal LabelLiteral UserNameLabel
			{
				get
				{
					return this._userNameLabel;
				}
				set
				{
					this._userNameLabel = value;
				}
			}

			// Token: 0x17001220 RID: 4640
			// (get) Token: 0x06004926 RID: 18726 RVA: 0x0012A658 File Offset: 0x00129658
			// (set) Token: 0x06004927 RID: 18727 RVA: 0x0012A660 File Offset: 0x00129660
			internal RequiredFieldValidator UserNameRequired
			{
				get
				{
					return this._userNameRequired;
				}
				set
				{
					this._userNameRequired = value;
				}
			}

			// Token: 0x17001221 RID: 4641
			// (get) Token: 0x06004928 RID: 18728 RVA: 0x0012A669 File Offset: 0x00129669
			// (set) Token: 0x06004929 RID: 18729 RVA: 0x0012A68A File Offset: 0x0012968A
			internal Control UserNameTextBox
			{
				get
				{
					if (this._userNameTextBox != null)
					{
						return this._userNameTextBox;
					}
					return base.FindRequiredControl<IEditableTextControl>("UserName", "Login_NoUserNameTextBox");
				}
				set
				{
					this._userNameTextBox = value;
				}
			}

			// Token: 0x04002B04 RID: 11012
			private HyperLink _createUserLink;

			// Token: 0x04002B05 RID: 11013
			private LiteralControl _createUserLinkSeparator;

			// Token: 0x04002B06 RID: 11014
			private Control _failureTextLabel;

			// Token: 0x04002B07 RID: 11015
			private HyperLink _helpPageLink;

			// Token: 0x04002B08 RID: 11016
			private ImageButton _imageButton;

			// Token: 0x04002B09 RID: 11017
			private Literal _instruction;

			// Token: 0x04002B0A RID: 11018
			private LinkButton _linkButton;

			// Token: 0x04002B0B RID: 11019
			private LabelLiteral _passwordLabel;

			// Token: 0x04002B0C RID: 11020
			private HyperLink _passwordRecoveryLink;

			// Token: 0x04002B0D RID: 11021
			private LiteralControl _passwordRecoveryLinkSeparator;

			// Token: 0x04002B0E RID: 11022
			private RequiredFieldValidator _passwordRequired;

			// Token: 0x04002B0F RID: 11023
			private Control _passwordTextBox;

			// Token: 0x04002B10 RID: 11024
			private Button _pushButton;

			// Token: 0x04002B11 RID: 11025
			private Control _rememberMeCheckBox;

			// Token: 0x04002B12 RID: 11026
			private Literal _title;

			// Token: 0x04002B13 RID: 11027
			private LabelLiteral _userNameLabel;

			// Token: 0x04002B14 RID: 11028
			private RequiredFieldValidator _userNameRequired;

			// Token: 0x04002B15 RID: 11029
			private Control _userNameTextBox;

			// Token: 0x04002B16 RID: 11030
			private Image _createUserIcon;

			// Token: 0x04002B17 RID: 11031
			private Image _helpPageIcon;

			// Token: 0x04002B18 RID: 11032
			private Image _passwordRecoveryIcon;
		}
	}
}
