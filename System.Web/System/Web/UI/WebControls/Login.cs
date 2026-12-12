using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Security.Permissions;
using System.Web.Configuration;
using System.Web.Security;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides user interface (UI) elements for logging in to a Web site.</summary>
	// Token: 0x0200045D RID: 1117
	[Bindable(false)]
	[DefaultEvent("Authenticate")]
	[Designer("System.Web.UI.Design.WebControls.LoginDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class Login : CompositeControl, IBorderPaddingControl, IRenderOuterTableControl
	{
		/// <summary>Gets or sets the amount of padding inside the borders of the <see cref="T:System.Web.UI.WebControls.Login" /> control.</summary>
		/// <returns>The amount of space (in pixels) between the contents of a <see cref="T:System.Web.UI.WebControls.Login" /> control and the <see cref="T:System.Web.UI.WebControls.Login" /> control's border. The default value is <see langword="1" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.WebControls.Login.BorderPadding" /> property is set to a value less than -1.</exception>
		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x060035FC RID: 13820 RVA: 0x000AE878 File Offset: 0x000ACA78
		// (set) Token: 0x060035FD RID: 13821 RVA: 0x000AE8A1 File Offset: 0x000ACAA1
		[WebCategory("Appearance")]
		[DefaultValue(1)]
		[WebSysDescription("Login_BorderPadding")]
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

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.Style" /> object that defines the settings for the Remember Me check box.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.Style" /> that defines the style settings for the <see cref="T:System.Web.UI.WebControls.Login" /> control's Remember Me check box.</returns>
		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x060035FE RID: 13822 RVA: 0x000AE8D2 File Offset: 0x000ACAD2
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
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

		/// <summary>Gets or sets the text of a link to a registration page for new users.</summary>
		/// <returns>The text of the link to the new-user registration page. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x060035FF RID: 13823 RVA: 0x000AE900 File Offset: 0x000ACB00
		// (set) Token: 0x06003600 RID: 13824 RVA: 0x0008B1A9 File Offset: 0x000893A9
		[Localizable(true)]
		[WebCategory("Links")]
		[DefaultValue("")]
		[WebSysDescription("ChangePassword_CreateUserText")]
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

		// Token: 0x17000FAD RID: 4013
		// (get) Token: 0x06003601 RID: 13825 RVA: 0x000AE92D File Offset: 0x000ACB2D
		private bool ConvertingToTemplate
		{
			get
			{
				return base.DesignMode && this._convertingToTemplate;
			}
		}

		/// <summary>Gets or sets the URL of the new-user registration page.</summary>
		/// <returns>The URL of the new-user registration page. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FAE RID: 4014
		// (get) Token: 0x06003602 RID: 13826 RVA: 0x000AE940 File Offset: 0x000ACB40
		// (set) Token: 0x06003603 RID: 13827 RVA: 0x0008B1E9 File Offset: 0x000893E9
		[WebCategory("Links")]
		[DefaultValue("")]
		[WebSysDescription("Login_CreateUserUrl")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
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

		/// <summary>Gets or sets the URL of the page displayed to the user when a login attempt is successful.</summary>
		/// <returns>The URL of the page the user is redirected to when a login attempt is successful. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x06003604 RID: 13828 RVA: 0x000AE970 File Offset: 0x000ACB70
		// (set) Token: 0x06003605 RID: 13829 RVA: 0x000AE99D File Offset: 0x000ACB9D
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("Login_DestinationPageUrl")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Themeable(false)]
		[UrlProperty]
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

		/// <summary>Gets or sets a value indicating whether to display a check box to enable the user to control whether a persistent cookie is sent to their browser.</summary>
		/// <returns>
		///     <see langword="true" /> to display the check box; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x06003606 RID: 13830 RVA: 0x000AE9B0 File Offset: 0x000ACBB0
		// (set) Token: 0x06003607 RID: 13831 RVA: 0x000AE9D9 File Offset: 0x000ACBD9
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[Themeable(false)]
		[WebSysDescription("Login_DisplayRememberMe")]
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

		/// <summary>Gets or sets the text of a link to the login Help page.</summary>
		/// <returns>The text of the link to the login Help page. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x06003608 RID: 13832 RVA: 0x000AE9F4 File Offset: 0x000ACBF4
		// (set) Token: 0x06003609 RID: 13833 RVA: 0x0008B431 File Offset: 0x00089631
		[Localizable(true)]
		[WebCategory("Links")]
		[DefaultValue("")]
		[WebSysDescription("ChangePassword_HelpPageText")]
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

		/// <summary>Gets or sets the URL of the login Help page.</summary>
		/// <returns>The URL of the login Help page. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FB2 RID: 4018
		// (get) Token: 0x0600360A RID: 13834 RVA: 0x000AEA24 File Offset: 0x000ACC24
		// (set) Token: 0x0600360B RID: 13835 RVA: 0x0008B471 File Offset: 0x00089671
		[WebCategory("Links")]
		[DefaultValue("")]
		[WebSysDescription("LoginControls_HelpPageUrl")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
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

		/// <summary>Gets the location of an image to display next to the link to a registration page for new users.</summary>
		/// <returns>The URL of the image to display. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x0600360C RID: 13836 RVA: 0x000AEA54 File Offset: 0x000ACC54
		// (set) Token: 0x0600360D RID: 13837 RVA: 0x0008B169 File Offset: 0x00089369
		[WebCategory("Links")]
		[DefaultValue("")]
		[WebSysDescription("Login_CreateUserIconUrl")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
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

		/// <summary>Gets the location of an image to display next to the link to the login Help page.</summary>
		/// <returns>The URL of the image to display. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x0600360E RID: 13838 RVA: 0x000AEA84 File Offset: 0x000ACC84
		// (set) Token: 0x0600360F RID: 13839 RVA: 0x0008B3F1 File Offset: 0x000895F1
		[WebCategory("Links")]
		[DefaultValue("")]
		[WebSysDescription("Login_HelpPageIconUrl")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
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

		/// <summary>Gets a reference to a collection of properties that define the appearance of hyperlinks in the <see cref="T:System.Web.UI.WebControls.Login" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains properties that define the appearance of hyperlinks.</returns>
		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x06003610 RID: 13840 RVA: 0x000AEAB1 File Offset: 0x000ACCB1
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("WebControl_HyperLinkStyle")]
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

		/// <summary>Gets or sets login instruction text for the user.</summary>
		/// <returns>The login instruction text to display to the user. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x06003611 RID: 13841 RVA: 0x000AEAE0 File Offset: 0x000ACCE0
		// (set) Token: 0x06003612 RID: 13842 RVA: 0x0008B4E1 File Offset: 0x000896E1
		[Localizable(true)]
		[WebCategory("Appearance")]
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

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that defines the settings for instruction text in the <see cref="T:System.Web.UI.WebControls.Login" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains the style settings of the <see cref="T:System.Web.UI.WebControls.Login" /> control instruction text.</returns>
		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x06003613 RID: 13843 RVA: 0x000AEB0D File Offset: 0x000ACD0D
		[WebCategory("Styles")]
		[DefaultValue(null)]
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

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that defines the settings for <see cref="T:System.Web.UI.WebControls.Login" /> control labels.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that defines the style settings of the <see cref="T:System.Web.UI.WebControls.Login" /> control labels.</returns>
		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x06003614 RID: 13844 RVA: 0x000AEB3B File Offset: 0x000ACD3B
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("LoginControls_LabelStyle")]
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

		/// <summary>Gets or sets the template used to display the <see cref="T:System.Web.UI.WebControls.Login" /> control.</summary>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> that contains the template for displaying the <see cref="T:System.Web.UI.WebControls.Login" /> control. The default value is <see langword="null" />.</returns>
		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x06003615 RID: 13845 RVA: 0x000AEB69 File Offset: 0x000ACD69
		// (set) Token: 0x06003616 RID: 13846 RVA: 0x000AEB71 File Offset: 0x000ACD71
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

		/// <summary>Gets or sets the action that occurs when a login attempt fails.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.LoginFailureAction" /> enumeration values. The default is <see cref="F:System.Web.UI.WebControls.LoginFailureAction.Refresh" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is not one of the <see cref="T:System.Web.UI.WebControls.LoginFailureAction" /> enumeration values.</exception>
		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x06003617 RID: 13847 RVA: 0x000AEB84 File Offset: 0x000ACD84
		// (set) Token: 0x06003618 RID: 13848 RVA: 0x000AEBAD File Offset: 0x000ACDAD
		[WebCategory("Behavior")]
		[DefaultValue(LoginFailureAction.Refresh)]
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

		/// <summary>Gets or sets the text displayed when a login attempt fails.</summary>
		/// <returns>The text to display to the user when a login attempt fails. The default is "Your login attempt has failed. Please try again." </returns>
		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x06003619 RID: 13849 RVA: 0x000AEBD8 File Offset: 0x000ACDD8
		// (set) Token: 0x0600361A RID: 13850 RVA: 0x000AEC0A File Offset: 0x000ACE0A
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("Login_DefaultFailureText")]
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

		/// <summary>Gets a reference to a collection of properties that define the appearance of error text in the <see cref="T:System.Web.UI.WebControls.Login" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains properties that define the appearance of error text.</returns>
		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x0600361B RID: 13851 RVA: 0x000AEC1D File Offset: 0x000ACE1D
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("WebControl_FailureTextStyle")]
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

		/// <summary>Gets or sets the URL of an image to use for the login button.</summary>
		/// <returns>The URL of the image used for the login button. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FBD RID: 4029
		// (get) Token: 0x0600361C RID: 13852 RVA: 0x000AEC4C File Offset: 0x000ACE4C
		// (set) Token: 0x0600361D RID: 13853 RVA: 0x000AEC79 File Offset: 0x000ACE79
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("Login_LoginButtonImageUrl")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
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

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.Style" /> object that allows you to set the appearance of the login button in the <see cref="T:System.Web.UI.WebControls.Login" /> control.</summary>
		/// <returns>A reference to a <see cref="T:System.Web.UI.WebControls.Style" /> that represents the style of the login button.</returns>
		// Token: 0x17000FBE RID: 4030
		// (get) Token: 0x0600361E RID: 13854 RVA: 0x000AEC8C File Offset: 0x000ACE8C
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("Login_LoginButtonStyle")]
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

		/// <summary>Gets or sets the text for the <see cref="T:System.Web.UI.WebControls.Login" /> control's login button.</summary>
		/// <returns>The text used for the <see cref="T:System.Web.UI.WebControls.Login" /> control's login button. The default is "Login".</returns>
		// Token: 0x17000FBF RID: 4031
		// (get) Token: 0x0600361F RID: 13855 RVA: 0x000AECBC File Offset: 0x000ACEBC
		// (set) Token: 0x06003620 RID: 13856 RVA: 0x000AECEE File Offset: 0x000ACEEE
		[Localizable(true)]
		[WebCategory("Appearance")]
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

		/// <summary>Gets or sets the type of button to use when rendering the <see cref="T:System.Web.UI.WebControls.Login" /> button.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ButtonType" /> enumeration values. The default is <see cref="F:System.Web.UI.WebControls.ButtonType.Button" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.WebControls.Login.LoginButtonType" /> property is not set to a valid <see cref="T:System.Web.UI.WebControls.ButtonType" /> enumeration value. </exception>
		// Token: 0x17000FC0 RID: 4032
		// (get) Token: 0x06003621 RID: 13857 RVA: 0x000AED04 File Offset: 0x000ACF04
		// (set) Token: 0x06003622 RID: 13858 RVA: 0x000AED2D File Offset: 0x000ACF2D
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

		/// <summary>Gets or sets a value that specifies the position of the elements of the <see cref="T:System.Web.UI.WebControls.Login" /> control on the page.</summary>
		/// <returns>One the <see cref="T:System.Web.UI.WebControls.Orientation" /> enumeration values. The default is <see cref="F:System.Web.UI.WebControls.Orientation.Vertical" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.WebControls.Login.Orientation" /> property is not set to a valid <see cref="T:System.Web.UI.WebControls.Orientation" /> enumeration value. </exception>
		// Token: 0x17000FC1 RID: 4033
		// (get) Token: 0x06003623 RID: 13859 RVA: 0x000AED58 File Offset: 0x000ACF58
		// (set) Token: 0x06003624 RID: 13860 RVA: 0x000AED81 File Offset: 0x000ACF81
		[DefaultValue(Orientation.Vertical)]
		[WebCategory("Layout")]
		[WebSysDescription("Login_Orientation")]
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

		/// <summary>Gets or sets the name of the membership data provider used by the control.</summary>
		/// <returns>The name of the membership data provider used by the control. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FC2 RID: 4034
		// (get) Token: 0x06003625 RID: 13861 RVA: 0x000AEDB4 File Offset: 0x000ACFB4
		// (set) Token: 0x06003626 RID: 13862 RVA: 0x0008B57D File Offset: 0x0008977D
		[WebCategory("Data")]
		[DefaultValue("")]
		[Themeable(false)]
		[WebSysDescription("MembershipProvider_Name")]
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

		/// <summary>Gets the password entered by the user.</summary>
		/// <returns>The password entered by the user. The default is <see langword="null" />.</returns>
		// Token: 0x17000FC3 RID: 4035
		// (get) Token: 0x06003627 RID: 13863 RVA: 0x000AEDE1 File Offset: 0x000ACFE1
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		// Token: 0x17000FC4 RID: 4036
		// (get) Token: 0x06003628 RID: 13864 RVA: 0x000AEDF8 File Offset: 0x000ACFF8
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

		/// <summary>Gets or sets the text of the label for the <see cref="P:System.Web.UI.WebControls.Login.Password" /> text box.</summary>
		/// <returns>The text of the label for the <see cref="P:System.Web.UI.WebControls.Login.Password" /> text box. The default is "Password:".</returns>
		// Token: 0x17000FC5 RID: 4037
		// (get) Token: 0x06003629 RID: 13865 RVA: 0x000AEE40 File Offset: 0x000AD040
		// (set) Token: 0x0600362A RID: 13866 RVA: 0x0008B7B2 File Offset: 0x000899B2
		[Localizable(true)]
		[WebCategory("Appearance")]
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

		/// <summary>Gets or sets the text of a link to the password recovery page.</summary>
		/// <returns>The text of the link to the password recovery page. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FC6 RID: 4038
		// (get) Token: 0x0600362B RID: 13867 RVA: 0x000AEE74 File Offset: 0x000AD074
		// (set) Token: 0x0600362C RID: 13868 RVA: 0x0008B835 File Offset: 0x00089A35
		[Localizable(true)]
		[WebCategory("Links")]
		[DefaultValue("")]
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

		/// <summary>Gets or sets the URL of the password recovery page.</summary>
		/// <returns>The URL of the password recovery page. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FC7 RID: 4039
		// (get) Token: 0x0600362D RID: 13869 RVA: 0x000AEEA4 File Offset: 0x000AD0A4
		// (set) Token: 0x0600362E RID: 13870 RVA: 0x0008B875 File Offset: 0x00089A75
		[WebCategory("Links")]
		[DefaultValue("")]
		[WebSysDescription("Login_PasswordRecoveryUrl")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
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

		/// <summary>Gets the location of an image to display next to the link to the password recovery page.</summary>
		/// <returns>The URL of the image to display. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FC8 RID: 4040
		// (get) Token: 0x0600362F RID: 13871 RVA: 0x000AEED4 File Offset: 0x000AD0D4
		// (set) Token: 0x06003630 RID: 13872 RVA: 0x0008B7F5 File Offset: 0x000899F5
		[WebCategory("Links")]
		[DefaultValue("")]
		[WebSysDescription("Login_PasswordRecoveryIconUrl")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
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

		/// <summary>Gets or sets the error message to display in a <see cref="T:System.Web.UI.WebControls.ValidationSummary" /> control when the password field is left blank.</summary>
		/// <returns>The error message to display in a <see cref="T:System.Web.UI.WebControls.ValidationSummary" /> control when the password field is left blank. The default is "Password." </returns>
		// Token: 0x17000FC9 RID: 4041
		// (get) Token: 0x06003631 RID: 13873 RVA: 0x000AEF04 File Offset: 0x000AD104
		// (set) Token: 0x06003632 RID: 13874 RVA: 0x0008B8BA File Offset: 0x00089ABA
		[Localizable(true)]
		[WebCategory("Validation")]
		[WebSysDefaultValue("Login_DefaultPasswordRequiredErrorMessage")]
		[WebSysDescription("Login_PasswordRequiredErrorMessage")]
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

		/// <summary>Gets or sets a value indicating whether to send a persistent authentication cookie to the user's browser.</summary>
		/// <returns>
		///     <see langword="true" /> to send a persistent authentication cookie; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000FCA RID: 4042
		// (get) Token: 0x06003633 RID: 13875 RVA: 0x000AEF38 File Offset: 0x000AD138
		// (set) Token: 0x06003634 RID: 13876 RVA: 0x000AEF61 File Offset: 0x000AD161
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[Themeable(false)]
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

		/// <summary>Gets or sets the text of the label for the Remember Me check box.</summary>
		/// <returns>The text of the label for the Remember Me check box. The default is "Remember me next time." </returns>
		// Token: 0x17000FCB RID: 4043
		// (get) Token: 0x06003635 RID: 13877 RVA: 0x000AEF7C File Offset: 0x000AD17C
		// (set) Token: 0x06003636 RID: 13878 RVA: 0x000AEFAE File Offset: 0x000AD1AE
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("Login_DefaultRememberMeText")]
		[WebSysDescription("Login_RememberMeText")]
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

		/// <summary>Gets or sets a value that indicates whether the control encloses rendered HTML in a <see langword="table" /> element in order to apply inline styles.</summary>
		/// <returns>
		///     <see langword="true" /> if the control encloses rendered HTML in a <see langword="table" /> element; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000FCC RID: 4044
		// (get) Token: 0x06003637 RID: 13879 RVA: 0x000AEFC4 File Offset: 0x000AD1C4
		// (set) Token: 0x06003638 RID: 13880 RVA: 0x0008B935 File Offset: 0x00089B35
		[WebCategory("Layout")]
		[DefaultValue(true)]
		[WebSysDescription("LoginControls_RenderOuterTable")]
		public virtual bool RenderOuterTable
		{
			get
			{
				object obj = this.ViewState["RenderOuterTable"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["RenderOuterTable"] = value;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.HtmlTextWriterTag" /> value that corresponds to a <see cref="T:System.Web.UI.WebControls.Login" /> control. This property is used primarily by control developers.</summary>
		/// <returns>Always returns <see cref="F:System.Web.UI.HtmlTextWriterTag.Table" />.</returns>
		// Token: 0x17000FCD RID: 4045
		// (get) Token: 0x06003639 RID: 13881 RVA: 0x0008BA71 File Offset: 0x00089C71
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.Table;
			}
		}

		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x0600363A RID: 13882 RVA: 0x000AEFED File Offset: 0x000AD1ED
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		private Login.LoginContainer TemplateContainer
		{
			get
			{
				this.EnsureChildControls();
				return this._templateContainer;
			}
		}

		/// <summary>Gets a reference to a collection of properties that define the appearance of text boxes in the <see cref="T:System.Web.UI.WebControls.Login" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.Style" /> that contains properties that define the appearance of text boxes.</returns>
		// Token: 0x17000FCF RID: 4047
		// (get) Token: 0x0600363B RID: 13883 RVA: 0x000AEFFB File Offset: 0x000AD1FB
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("LoginControls_TextBoxStyle")]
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

		/// <summary>Specifies the position of each label relative to its associated text box for the <see cref="T:System.Web.UI.WebControls.Login" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.LoginTextLayout" /> enumeration values. The default is <see cref="F:System.Web.UI.WebControls.LoginTextLayout.TextOnLeft" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is not one of the <see cref="T:System.Web.UI.WebControls.LoginTextLayout" /> enumeration values.</exception>
		// Token: 0x17000FD0 RID: 4048
		// (get) Token: 0x0600363C RID: 13884 RVA: 0x000AF02C File Offset: 0x000AD22C
		// (set) Token: 0x0600363D RID: 13885 RVA: 0x000AF055 File Offset: 0x000AD255
		[WebCategory("Layout")]
		[DefaultValue(LoginTextLayout.TextOnLeft)]
		[WebSysDescription("LoginControls_TextLayout")]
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

		/// <summary>Gets or sets the title of the <see cref="T:System.Web.UI.WebControls.Login" /> control.</summary>
		/// <returns>The title of the <see cref="T:System.Web.UI.WebControls.Login" /> control. The default is "Login". </returns>
		// Token: 0x17000FD1 RID: 4049
		// (get) Token: 0x0600363E RID: 13886 RVA: 0x000AF088 File Offset: 0x000AD288
		// (set) Token: 0x0600363F RID: 13887 RVA: 0x000AF0BA File Offset: 0x000AD2BA
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("Login_DefaultTitleText")]
		[WebSysDescription("LoginControls_TitleText")]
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

		/// <summary>Gets a reference to a collection of properties that define the appearance of the title text in the <see cref="T:System.Web.UI.WebControls.Login" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains properties that define the appearance of title text.</returns>
		// Token: 0x17000FD2 RID: 4050
		// (get) Token: 0x06003640 RID: 13888 RVA: 0x000AF0CD File Offset: 0x000AD2CD
		[WebCategory("Styles")]
		[DefaultValue(null)]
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

		/// <summary>Gets the user name entered by the user.</summary>
		/// <returns>The user name entered by the user. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FD3 RID: 4051
		// (get) Token: 0x06003641 RID: 13889 RVA: 0x000AF0FC File Offset: 0x000AD2FC
		// (set) Token: 0x06003642 RID: 13890 RVA: 0x00091E55 File Offset: 0x00090055
		[WebCategory("Appearance")]
		[DefaultValue("")]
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

		// Token: 0x17000FD4 RID: 4052
		// (get) Token: 0x06003643 RID: 13891 RVA: 0x000AF12C File Offset: 0x000AD32C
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

		/// <summary>Gets or sets the text of the label for the <see cref="P:System.Web.UI.WebControls.Login.UserName" /> text box.</summary>
		/// <returns>The text of the label for the <see cref="P:System.Web.UI.WebControls.Login.UserName" /> text box. The default is "User Name:".</returns>
		// Token: 0x17000FD5 RID: 4053
		// (get) Token: 0x06003644 RID: 13892 RVA: 0x000AF174 File Offset: 0x000AD374
		// (set) Token: 0x06003645 RID: 13893 RVA: 0x0008BB6A File Offset: 0x00089D6A
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("Login_DefaultUserNameLabelText")]
		[WebSysDescription("LoginControls_UserNameLabelText")]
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

		/// <summary>Gets or sets the error message to display in a <see cref="T:System.Web.UI.WebControls.ValidationSummary" /> control when the user name field is left blank.</summary>
		/// <returns>The error message to display in a <see cref="T:System.Web.UI.WebControls.ValidationSummary" /> control when the user name field is left blank. The default is "User Name." </returns>
		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x06003646 RID: 13894 RVA: 0x000AF1A8 File Offset: 0x000AD3A8
		// (set) Token: 0x06003647 RID: 13895 RVA: 0x0008BBB2 File Offset: 0x00089DB2
		[Localizable(true)]
		[WebCategory("Validation")]
		[WebSysDefaultValue("Login_DefaultUserNameRequiredErrorMessage")]
		[WebSysDescription("ChangePassword_UserNameRequiredErrorMessage")]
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

		/// <summary>Gets a reference to a collection of <see cref="T:System.Web.UI.WebControls.Style" /> properties that define the appearance of error messages associated with validators used by the <see cref="T:System.Web.UI.WebControls.Login" /> control. </summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> containing the style settings.</returns>
		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x06003648 RID: 13896 RVA: 0x000AF1DA File Offset: 0x000AD3DA
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("Login_ValidatorTextStyle")]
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

		/// <summary>Gets or sets a value indicating whether to show the <see cref="T:System.Web.UI.WebControls.Login" /> control after the user is authenticated.</summary>
		/// <returns>
		///     <see langword="false" /> if the <see cref="T:System.Web.UI.WebControls.Login" /> control should be hidden when the user is authenticated; otherwise, <see langword="true" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x06003649 RID: 13897 RVA: 0x000AF208 File Offset: 0x000AD408
		// (set) Token: 0x0600364A RID: 13898 RVA: 0x000AF231 File Offset: 0x000AD431
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[Themeable(false)]
		[WebSysDescription("Login_VisibleWhenLoggedIn")]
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

		/// <summary>Occurs when the user logs in to the Web site and has been authenticated.</summary>
		// Token: 0x140000B2 RID: 178
		// (add) Token: 0x0600364B RID: 13899 RVA: 0x000AF249 File Offset: 0x000AD449
		// (remove) Token: 0x0600364C RID: 13900 RVA: 0x000AF25C File Offset: 0x000AD45C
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

		/// <summary>Occurs when a user is authenticated.</summary>
		// Token: 0x140000B3 RID: 179
		// (add) Token: 0x0600364D RID: 13901 RVA: 0x000AF26F File Offset: 0x000AD46F
		// (remove) Token: 0x0600364E RID: 13902 RVA: 0x000AF282 File Offset: 0x000AD482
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

		/// <summary>Occurs when a user submits login information, before authentication takes place.</summary>
		// Token: 0x140000B4 RID: 180
		// (add) Token: 0x0600364F RID: 13903 RVA: 0x000AF295 File Offset: 0x000AD495
		// (remove) Token: 0x06003650 RID: 13904 RVA: 0x000AF2A8 File Offset: 0x000AD4A8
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

		/// <summary>Occurs when a login error is detected.</summary>
		// Token: 0x140000B5 RID: 181
		// (add) Token: 0x06003651 RID: 13905 RVA: 0x000AF2BB File Offset: 0x000AD4BB
		// (remove) Token: 0x06003652 RID: 13906 RVA: 0x000AF2CE File Offset: 0x000AD4CE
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

		// Token: 0x06003653 RID: 13907 RVA: 0x000AF2E4 File Offset: 0x000AD4E4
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

		// Token: 0x06003654 RID: 13908 RVA: 0x000AF3A4 File Offset: 0x000AD5A4
		private void AuthenticateUsingMembershipProvider(AuthenticateEventArgs e)
		{
			MembershipProvider provider = LoginUtil.GetProvider(this.MembershipProvider);
			e.Authenticated = provider.ValidateUser(this.UserNameInternal, this.PasswordInternal);
		}

		/// <summary>Creates the individual controls that make up the <see cref="T:System.Web.UI.WebControls.Login" /> control and associates event handlers with their events.</summary>
		// Token: 0x06003655 RID: 13909 RVA: 0x000AF3D8 File Offset: 0x000AD5D8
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

		// Token: 0x06003656 RID: 13910 RVA: 0x000AF4D8 File Offset: 0x000AD6D8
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
					return this.Page.Request.ClientFilePath.VirtualPathString;
				}
				return this.Page.Request.RawUrl;
			}
		}

		/// <summary>Restores view-state information from a previous request that was saved with the <see cref="M:System.Web.UI.WebControls.WebControl.SaveViewState" /> method.</summary>
		/// <param name="savedState">An object that represents the control state to restore.</param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="savedState" /> is not a valid <see cref="P:System.Web.UI.PageStatePersister.ViewState" />.</exception>
		// Token: 0x06003657 RID: 13911 RVA: 0x000AF584 File Offset: 0x000AD784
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

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Login.LoggedIn" /> event after the user logs in to the Web site and has been authenticated.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06003658 RID: 13912 RVA: 0x000AF670 File Offset: 0x000AD870
		protected virtual void OnLoggedIn(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[Login.EventLoggedIn];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Login.Authenticate" /> event to authenticate the user.</summary>
		/// <param name="e">An <see cref="T:System.Web.UI.WebControls.AuthenticateEventArgs" /> that contains the event data. </param>
		// Token: 0x06003659 RID: 13913 RVA: 0x000AF6A0 File Offset: 0x000AD8A0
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

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Login.LoggingIn" /> event when a user submits login information but before the authentication takes place.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.LoginCancelEventArgs" /> containing the event data.</param>
		// Token: 0x0600365A RID: 13914 RVA: 0x000AF6D8 File Offset: 0x000AD8D8
		protected virtual void OnLoggingIn(LoginCancelEventArgs e)
		{
			LoginCancelEventHandler loginCancelEventHandler = (LoginCancelEventHandler)base.Events[Login.EventLoggingIn];
			if (loginCancelEventHandler != null)
			{
				loginCancelEventHandler(this, e);
			}
		}

		/// <summary>Determines whether to pass an event up the page's user interface (UI) server control hierarchy.</summary>
		/// <param name="source">The source of the event. </param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> containing the data for the event. </param>
		/// <returns>
		///     <see langword="true" /> if the event has been canceled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x0600365B RID: 13915 RVA: 0x000AF708 File Offset: 0x000AD908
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

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Login.LoginError" /> event when a login attempt fails.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x0600365C RID: 13916 RVA: 0x000AF744 File Offset: 0x000AD944
		protected virtual void OnLoginError(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[Login.EventLoginError];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600365D RID: 13917 RVA: 0x000AF772 File Offset: 0x000AD972
		private bool OnLoginPage()
		{
			return AuthenticationConfig.AccessingLoginPage(this.Context, FormsAuthentication.LoginUrl);
		}

		/// <summary>Implements the base <see cref="M:System.Web.UI.Control.OnPreRender(System.EventArgs)" /> method.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains event data.</param>
		// Token: 0x0600365E RID: 13918 RVA: 0x000AF784 File Offset: 0x000AD984
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.SetEditableChildProperties();
			this.TemplateContainer.Visible = this.VisibleWhenLoggedIn || !this.Page.Request.IsAuthenticated || this.OnLoginPage();
		}

		// Token: 0x0600365F RID: 13919 RVA: 0x000AF7C1 File Offset: 0x000AD9C1
		private void PasswordTextChanged(object source, EventArgs e)
		{
			this._password = ((ITextControl)source).Text;
		}

		// Token: 0x06003660 RID: 13920 RVA: 0x000AF7D4 File Offset: 0x000AD9D4
		private bool RedirectedFromFailedLogin()
		{
			return !base.DesignMode && this.Page != null && !this.Page.IsPostBack && this.Page.Request.QueryString["loginfailure"] != null;
		}

		// Token: 0x06003661 RID: 13921 RVA: 0x000AF824 File Offset: 0x000ADA24
		private void RememberMeCheckedChanged(object source, EventArgs e)
		{
			this.RememberMeSet = ((ICheckBoxControl)source).Checked;
		}

		/// <summary>Renders the login form using the specified HTML writer.</summary>
		/// <param name="writer">The HMTL writer.</param>
		// Token: 0x06003662 RID: 13922 RVA: 0x000AF838 File Offset: 0x000ADA38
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

		/// <summary>Saves any state that was modified after the <see cref="M:System.Web.UI.WebControls.Style.TrackViewState" /> method was invoked.</summary>
		/// <returns>An object that contains the current view state of the control; otherwise, if there is no view state associated with the control, <see langword="null" />.
		/// </returns>
		// Token: 0x06003663 RID: 13923 RVA: 0x000AF888 File Offset: 0x000ADA88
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

		// Token: 0x06003664 RID: 13924 RVA: 0x000AF99D File Offset: 0x000ADB9D
		internal void SetChildProperties()
		{
			this.SetCommonChildProperties();
			if (this.LayoutTemplate == null)
			{
				this.SetDefaultTemplateChildProperties();
			}
		}

		// Token: 0x06003665 RID: 13925 RVA: 0x000AF9B4 File Offset: 0x000ADBB4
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

		// Token: 0x06003666 RID: 13926 RVA: 0x000AFA0C File Offset: 0x000ADC0C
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

		/// <summary>Sets design-time data for a control.</summary>
		/// <param name="data">An <see cref="T:System.Collections.IDictionary" /> containing the design-time data for the control.</param>
		// Token: 0x06003667 RID: 13927 RVA: 0x000B0064 File Offset: 0x000AE264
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

		// Token: 0x06003668 RID: 13928 RVA: 0x000B00AC File Offset: 0x000AE2AC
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

		/// <summary>Overrides the base <see cref="M:System.Web.UI.Control.TrackViewState" /> method.</summary>
		// Token: 0x06003669 RID: 13929 RVA: 0x000B011C File Offset: 0x000AE31C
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

		// Token: 0x0600366A RID: 13930 RVA: 0x000B01DA File Offset: 0x000AE3DA
		private void UserNameTextChanged(object source, EventArgs e)
		{
			this.UserName = ((ITextControl)source).Text;
		}

		/// <summary>Represents the command name associated with the login button.</summary>
		// Token: 0x040021E0 RID: 8672
		public static readonly string LoginButtonCommandName = "Login";

		// Token: 0x040021E1 RID: 8673
		private ITemplate _loginTemplate;

		// Token: 0x040021E2 RID: 8674
		private Login.LoginContainer _templateContainer;

		// Token: 0x040021E3 RID: 8675
		private string _password;

		// Token: 0x040021E4 RID: 8676
		private bool _convertingToTemplate;

		// Token: 0x040021E5 RID: 8677
		private bool _renderDesignerRegion;

		// Token: 0x040021E6 RID: 8678
		private const string _userNameID = "UserName";

		// Token: 0x040021E7 RID: 8679
		private const string _passwordID = "Password";

		// Token: 0x040021E8 RID: 8680
		private const string _rememberMeID = "RememberMe";

		// Token: 0x040021E9 RID: 8681
		private const string _failureTextID = "FailureText";

		// Token: 0x040021EA RID: 8682
		private const string _userNameRequiredID = "UserNameRequired";

		// Token: 0x040021EB RID: 8683
		private const string _passwordRequiredID = "PasswordRequired";

		// Token: 0x040021EC RID: 8684
		private const string _pushButtonID = "LoginButton";

		// Token: 0x040021ED RID: 8685
		private const string _imageButtonID = "LoginImageButton";

		// Token: 0x040021EE RID: 8686
		private const string _linkButtonID = "LoginLinkButton";

		// Token: 0x040021EF RID: 8687
		private const string _passwordRecoveryLinkID = "PasswordRecoveryLink";

		// Token: 0x040021F0 RID: 8688
		private const string _helpLinkID = "HelpLink";

		// Token: 0x040021F1 RID: 8689
		private const string _createUserLinkID = "CreateUserLink";

		// Token: 0x040021F2 RID: 8690
		private const string _failureParameterName = "loginfailure";

		// Token: 0x040021F3 RID: 8691
		private const ValidatorDisplay _requiredFieldValidatorDisplay = ValidatorDisplay.Static;

		// Token: 0x040021F4 RID: 8692
		private const int _viewStateArrayLength = 10;

		// Token: 0x040021F5 RID: 8693
		private Style _loginButtonStyle;

		// Token: 0x040021F6 RID: 8694
		private TableItemStyle _labelStyle;

		// Token: 0x040021F7 RID: 8695
		private Style _textBoxStyle;

		// Token: 0x040021F8 RID: 8696
		private TableItemStyle _hyperLinkStyle;

		// Token: 0x040021F9 RID: 8697
		private TableItemStyle _instructionTextStyle;

		// Token: 0x040021FA RID: 8698
		private TableItemStyle _titleTextStyle;

		// Token: 0x040021FB RID: 8699
		private TableItemStyle _checkBoxStyle;

		// Token: 0x040021FC RID: 8700
		private TableItemStyle _failureTextStyle;

		// Token: 0x040021FD RID: 8701
		private Style _validatorTextStyle;

		// Token: 0x040021FE RID: 8702
		private static readonly object EventLoggingIn = new object();

		// Token: 0x040021FF RID: 8703
		private static readonly object EventAuthenticate = new object();

		// Token: 0x04002200 RID: 8704
		private static readonly object EventLoggedIn = new object();

		// Token: 0x04002201 RID: 8705
		private static readonly object EventLoginError = new object();

		// Token: 0x020009A2 RID: 2466
		private sealed class LoginTemplate : ITemplate
		{
			// Token: 0x06006B52 RID: 27474 RVA: 0x0017E2B5 File Offset: 0x0017C4B5
			public LoginTemplate(Login owner)
			{
				this._owner = owner;
			}

			// Token: 0x06006B53 RID: 27475 RVA: 0x0017E2C4 File Offset: 0x0017C4C4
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

			// Token: 0x06006B54 RID: 27476 RVA: 0x0017E560 File Offset: 0x0017C760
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

			// Token: 0x06006B55 RID: 27477 RVA: 0x0017E5BC File Offset: 0x0017C7BC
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

			// Token: 0x06006B56 RID: 27478 RVA: 0x0017E934 File Offset: 0x0017CB34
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

			// Token: 0x06006B57 RID: 27479 RVA: 0x0017ECC4 File Offset: 0x0017CEC4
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

			// Token: 0x06006B58 RID: 27480 RVA: 0x0017F09C File Offset: 0x0017D29C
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

			// Token: 0x06006B59 RID: 27481 RVA: 0x0017F464 File Offset: 0x0017D664
			void ITemplate.InstantiateIn(Control container)
			{
				Login.LoginContainer loginContainer = (Login.LoginContainer)container;
				this.CreateControls(loginContainer);
				this.LayoutControls(loginContainer);
			}

			// Token: 0x0400392F RID: 14639
			private Login _owner;
		}

		// Token: 0x020009A3 RID: 2467
		internal sealed class LoginContainer : LoginUtil.GenericContainer<Login>
		{
			// Token: 0x06006B5A RID: 27482 RVA: 0x0017F486 File Offset: 0x0017D686
			public LoginContainer(Login owner)
				: base(owner)
			{
			}

			// Token: 0x17001D98 RID: 7576
			// (get) Token: 0x06006B5B RID: 27483 RVA: 0x0017F48F File Offset: 0x0017D68F
			protected override bool ConvertingToTemplate
			{
				get
				{
					return base.Owner.ConvertingToTemplate;
				}
			}

			// Token: 0x17001D99 RID: 7577
			// (get) Token: 0x06006B5C RID: 27484 RVA: 0x0017F49C File Offset: 0x0017D69C
			// (set) Token: 0x06006B5D RID: 27485 RVA: 0x0017F4A4 File Offset: 0x0017D6A4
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

			// Token: 0x17001D9A RID: 7578
			// (get) Token: 0x06006B5E RID: 27486 RVA: 0x0017F4AD File Offset: 0x0017D6AD
			// (set) Token: 0x06006B5F RID: 27487 RVA: 0x0017F4B5 File Offset: 0x0017D6B5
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

			// Token: 0x17001D9B RID: 7579
			// (get) Token: 0x06006B60 RID: 27488 RVA: 0x0017F4BE File Offset: 0x0017D6BE
			// (set) Token: 0x06006B61 RID: 27489 RVA: 0x0017F4C6 File Offset: 0x0017D6C6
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

			// Token: 0x17001D9C RID: 7580
			// (get) Token: 0x06006B62 RID: 27490 RVA: 0x0017F4CF File Offset: 0x0017D6CF
			// (set) Token: 0x06006B63 RID: 27491 RVA: 0x0017F4D7 File Offset: 0x0017D6D7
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

			// Token: 0x17001D9D RID: 7581
			// (get) Token: 0x06006B64 RID: 27492 RVA: 0x0017F4E0 File Offset: 0x0017D6E0
			// (set) Token: 0x06006B65 RID: 27493 RVA: 0x0017F4E8 File Offset: 0x0017D6E8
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

			// Token: 0x17001D9E RID: 7582
			// (get) Token: 0x06006B66 RID: 27494 RVA: 0x0017F4F1 File Offset: 0x0017D6F1
			// (set) Token: 0x06006B67 RID: 27495 RVA: 0x0017F50D File Offset: 0x0017D70D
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

			// Token: 0x17001D9F RID: 7583
			// (get) Token: 0x06006B68 RID: 27496 RVA: 0x0017F516 File Offset: 0x0017D716
			// (set) Token: 0x06006B69 RID: 27497 RVA: 0x0017F51E File Offset: 0x0017D71E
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

			// Token: 0x17001DA0 RID: 7584
			// (get) Token: 0x06006B6A RID: 27498 RVA: 0x0017F527 File Offset: 0x0017D727
			// (set) Token: 0x06006B6B RID: 27499 RVA: 0x0017F52F File Offset: 0x0017D72F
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

			// Token: 0x17001DA1 RID: 7585
			// (get) Token: 0x06006B6C RID: 27500 RVA: 0x0017F538 File Offset: 0x0017D738
			// (set) Token: 0x06006B6D RID: 27501 RVA: 0x0017F540 File Offset: 0x0017D740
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

			// Token: 0x17001DA2 RID: 7586
			// (get) Token: 0x06006B6E RID: 27502 RVA: 0x0017F549 File Offset: 0x0017D749
			// (set) Token: 0x06006B6F RID: 27503 RVA: 0x0017F551 File Offset: 0x0017D751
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

			// Token: 0x17001DA3 RID: 7587
			// (get) Token: 0x06006B70 RID: 27504 RVA: 0x0017F55A File Offset: 0x0017D75A
			// (set) Token: 0x06006B71 RID: 27505 RVA: 0x0017F562 File Offset: 0x0017D762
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

			// Token: 0x17001DA4 RID: 7588
			// (get) Token: 0x06006B72 RID: 27506 RVA: 0x0017F56B File Offset: 0x0017D76B
			// (set) Token: 0x06006B73 RID: 27507 RVA: 0x0017F573 File Offset: 0x0017D773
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

			// Token: 0x17001DA5 RID: 7589
			// (get) Token: 0x06006B74 RID: 27508 RVA: 0x0017F57C File Offset: 0x0017D77C
			// (set) Token: 0x06006B75 RID: 27509 RVA: 0x0017F584 File Offset: 0x0017D784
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

			// Token: 0x17001DA6 RID: 7590
			// (get) Token: 0x06006B76 RID: 27510 RVA: 0x0017F58D File Offset: 0x0017D78D
			// (set) Token: 0x06006B77 RID: 27511 RVA: 0x0017F595 File Offset: 0x0017D795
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

			// Token: 0x17001DA7 RID: 7591
			// (get) Token: 0x06006B78 RID: 27512 RVA: 0x0017F59E File Offset: 0x0017D79E
			// (set) Token: 0x06006B79 RID: 27513 RVA: 0x0017F5BF File Offset: 0x0017D7BF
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

			// Token: 0x17001DA8 RID: 7592
			// (get) Token: 0x06006B7A RID: 27514 RVA: 0x0017F5C8 File Offset: 0x0017D7C8
			// (set) Token: 0x06006B7B RID: 27515 RVA: 0x0017F5D0 File Offset: 0x0017D7D0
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

			// Token: 0x17001DA9 RID: 7593
			// (get) Token: 0x06006B7C RID: 27516 RVA: 0x0017F5D9 File Offset: 0x0017D7D9
			// (set) Token: 0x06006B7D RID: 27517 RVA: 0x0017F5F5 File Offset: 0x0017D7F5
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

			// Token: 0x17001DAA RID: 7594
			// (get) Token: 0x06006B7E RID: 27518 RVA: 0x0017F5FE File Offset: 0x0017D7FE
			// (set) Token: 0x06006B7F RID: 27519 RVA: 0x0017F606 File Offset: 0x0017D806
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

			// Token: 0x17001DAB RID: 7595
			// (get) Token: 0x06006B80 RID: 27520 RVA: 0x0017F60F File Offset: 0x0017D80F
			// (set) Token: 0x06006B81 RID: 27521 RVA: 0x0017F617 File Offset: 0x0017D817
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

			// Token: 0x17001DAC RID: 7596
			// (get) Token: 0x06006B82 RID: 27522 RVA: 0x0017F620 File Offset: 0x0017D820
			// (set) Token: 0x06006B83 RID: 27523 RVA: 0x0017F628 File Offset: 0x0017D828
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

			// Token: 0x17001DAD RID: 7597
			// (get) Token: 0x06006B84 RID: 27524 RVA: 0x0017F631 File Offset: 0x0017D831
			// (set) Token: 0x06006B85 RID: 27525 RVA: 0x0017F652 File Offset: 0x0017D852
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

			// Token: 0x04003930 RID: 14640
			private HyperLink _createUserLink;

			// Token: 0x04003931 RID: 14641
			private LiteralControl _createUserLinkSeparator;

			// Token: 0x04003932 RID: 14642
			private Control _failureTextLabel;

			// Token: 0x04003933 RID: 14643
			private HyperLink _helpPageLink;

			// Token: 0x04003934 RID: 14644
			private ImageButton _imageButton;

			// Token: 0x04003935 RID: 14645
			private Literal _instruction;

			// Token: 0x04003936 RID: 14646
			private LinkButton _linkButton;

			// Token: 0x04003937 RID: 14647
			private LabelLiteral _passwordLabel;

			// Token: 0x04003938 RID: 14648
			private HyperLink _passwordRecoveryLink;

			// Token: 0x04003939 RID: 14649
			private LiteralControl _passwordRecoveryLinkSeparator;

			// Token: 0x0400393A RID: 14650
			private RequiredFieldValidator _passwordRequired;

			// Token: 0x0400393B RID: 14651
			private Control _passwordTextBox;

			// Token: 0x0400393C RID: 14652
			private Button _pushButton;

			// Token: 0x0400393D RID: 14653
			private Control _rememberMeCheckBox;

			// Token: 0x0400393E RID: 14654
			private Literal _title;

			// Token: 0x0400393F RID: 14655
			private LabelLiteral _userNameLabel;

			// Token: 0x04003940 RID: 14656
			private RequiredFieldValidator _userNameRequired;

			// Token: 0x04003941 RID: 14657
			private Control _userNameTextBox;

			// Token: 0x04003942 RID: 14658
			private Image _createUserIcon;

			// Token: 0x04003943 RID: 14659
			private Image _helpPageIcon;

			// Token: 0x04003944 RID: 14660
			private Image _passwordRecoveryIcon;
		}
	}
}
