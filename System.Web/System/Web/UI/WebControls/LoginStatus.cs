using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Security.Permissions;
using System.Web.Security;

namespace System.Web.UI.WebControls
{
	/// <summary>Detects the user's authentication state and toggles the state of a link to log in to or log out of a Web site.</summary>
	// Token: 0x02000462 RID: 1122
	[Bindable(false)]
	[DefaultEvent("LoggingOut")]
	[Designer("System.Web.UI.Design.WebControls.LoginStatusDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class LoginStatus : CompositeControl
	{
		// Token: 0x17000FDD RID: 4061
		// (get) Token: 0x0600367E RID: 13950 RVA: 0x000B0368 File Offset: 0x000AE568
		// (set) Token: 0x0600367F RID: 13951 RVA: 0x000B0370 File Offset: 0x000AE570
		private bool LoggedIn
		{
			get
			{
				return this._loggedIn;
			}
			set
			{
				this._loggedIn = value;
			}
		}

		/// <summary>Gets or sets the URL of the image used for the login link.</summary>
		/// <returns>A string containing the URL of the image used for the login link. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FDE RID: 4062
		// (get) Token: 0x06003680 RID: 13952 RVA: 0x000B037C File Offset: 0x000AE57C
		// (set) Token: 0x06003681 RID: 13953 RVA: 0x000B03A9 File Offset: 0x000AE5A9
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("LoginStatus_LoginImageUrl")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		public virtual string LoginImageUrl
		{
			get
			{
				object obj = this.ViewState["LoginImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["LoginImageUrl"] = value;
			}
		}

		/// <summary>Gets or sets the text used for the login link.</summary>
		/// <returns>A string displayed as the login link. The default is "Login".</returns>
		// Token: 0x17000FDF RID: 4063
		// (get) Token: 0x06003682 RID: 13954 RVA: 0x000B03BC File Offset: 0x000AE5BC
		// (set) Token: 0x06003683 RID: 13955 RVA: 0x000B03EE File Offset: 0x000AE5EE
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("LoginStatus_DefaultLoginText")]
		[WebSysDescription("LoginStatus_LoginText")]
		public virtual string LoginText
		{
			get
			{
				object obj = this.ViewState["LoginText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("LoginStatus_DefaultLoginText");
			}
			set
			{
				this.ViewState["LoginText"] = value;
			}
		}

		/// <summary>Gets or sets a value that determines the action taken when a user logs out of a Web site with the <see cref="T:System.Web.UI.WebControls.LoginStatus" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.LogoutAction" /> values. The default is <see cref="F:System.Web.UI.WebControls.LogoutAction.Refresh" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The property is set to an invalid <see cref="T:System.Web.UI.WebControls.LogoutAction" /> value. </exception>
		// Token: 0x17000FE0 RID: 4064
		// (get) Token: 0x06003684 RID: 13956 RVA: 0x000B0404 File Offset: 0x000AE604
		// (set) Token: 0x06003685 RID: 13957 RVA: 0x000B042D File Offset: 0x000AE62D
		[WebCategory("Behavior")]
		[DefaultValue(LogoutAction.Refresh)]
		[Themeable(false)]
		[WebSysDescription("LoginStatus_LogoutAction")]
		public virtual LogoutAction LogoutAction
		{
			get
			{
				object obj = this.ViewState["LogoutAction"];
				if (obj != null)
				{
					return (LogoutAction)obj;
				}
				return LogoutAction.Refresh;
			}
			set
			{
				if (value < LogoutAction.Refresh || value > LogoutAction.RedirectToLoginPage)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["LogoutAction"] = value;
			}
		}

		/// <summary>Gets or sets the URL of the image used for the logout button.</summary>
		/// <returns>A string containing the URL of the image used for the logout link. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FE1 RID: 4065
		// (get) Token: 0x06003686 RID: 13958 RVA: 0x000B0458 File Offset: 0x000AE658
		// (set) Token: 0x06003687 RID: 13959 RVA: 0x000B0485 File Offset: 0x000AE685
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("LoginStatus_LogoutImageUrl")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		public virtual string LogoutImageUrl
		{
			get
			{
				object obj = this.ViewState["LogoutImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["LogoutImageUrl"] = value;
			}
		}

		/// <summary>Gets or sets the URL of the logout page.</summary>
		/// <returns>A string containing the URL of the logout page. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000FE2 RID: 4066
		// (get) Token: 0x06003688 RID: 13960 RVA: 0x000B0498 File Offset: 0x000AE698
		// (set) Token: 0x06003689 RID: 13961 RVA: 0x000B04C5 File Offset: 0x000AE6C5
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("LoginStatus_LogoutPageUrl")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Themeable(false)]
		[UrlProperty]
		public virtual string LogoutPageUrl
		{
			get
			{
				object obj = this.ViewState["LogoutPageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["LogoutPageUrl"] = value;
			}
		}

		/// <summary>Gets or sets the text used for the logout link.</summary>
		/// <returns>A string displayed as the logout link. The default is "Logout".</returns>
		// Token: 0x17000FE3 RID: 4067
		// (get) Token: 0x0600368A RID: 13962 RVA: 0x000B04D8 File Offset: 0x000AE6D8
		// (set) Token: 0x0600368B RID: 13963 RVA: 0x000B050A File Offset: 0x000AE70A
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("LoginStatus_DefaultLogoutText")]
		[WebSysDescription("LoginStatus_LogoutText")]
		public virtual string LogoutText
		{
			get
			{
				object obj = this.ViewState["LogoutText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("LoginStatus_DefaultLogoutText");
			}
			set
			{
				this.ViewState["LogoutText"] = value;
			}
		}

		// Token: 0x17000FE4 RID: 4068
		// (get) Token: 0x0600368C RID: 13964 RVA: 0x000B051D File Offset: 0x000AE71D
		private string NavigateUrl
		{
			get
			{
				if (!base.DesignMode)
				{
					return FormsAuthentication.GetLoginPage(null, true);
				}
				return "url";
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.HtmlTextWriterTag" /> value for the <see cref="T:System.Web.UI.WebControls.LoginStatus" /> control.</summary>
		/// <returns>Always returns <see cref="F:System.Web.UI.HtmlTextWriterTag.A" />.</returns>
		// Token: 0x17000FE5 RID: 4069
		// (get) Token: 0x0600368D RID: 13965 RVA: 0x000097B7 File Offset: 0x000079B7
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.A;
			}
		}

		/// <summary>Raised after the user clicks the logout link and the logout process is complete.</summary>
		// Token: 0x140000B6 RID: 182
		// (add) Token: 0x0600368E RID: 13966 RVA: 0x000B0534 File Offset: 0x000AE734
		// (remove) Token: 0x0600368F RID: 13967 RVA: 0x000B0547 File Offset: 0x000AE747
		[WebCategory("Action")]
		[WebSysDescription("LoginStatus_LoggedOut")]
		public event EventHandler LoggedOut
		{
			add
			{
				base.Events.AddHandler(LoginStatus.EventLoggedOut, value);
			}
			remove
			{
				base.Events.RemoveHandler(LoginStatus.EventLoggedOut, value);
			}
		}

		/// <summary>Raised when the user clicks the logout button.</summary>
		// Token: 0x140000B7 RID: 183
		// (add) Token: 0x06003690 RID: 13968 RVA: 0x000B055A File Offset: 0x000AE75A
		// (remove) Token: 0x06003691 RID: 13969 RVA: 0x000B056D File Offset: 0x000AE76D
		[WebCategory("Action")]
		[WebSysDescription("LoginStatus_LoggingOut")]
		public event LoginCancelEventHandler LoggingOut
		{
			add
			{
				base.Events.AddHandler(LoginStatus.EventLoggingOut, value);
			}
			remove
			{
				base.Events.RemoveHandler(LoginStatus.EventLoggingOut, value);
			}
		}

		/// <summary>Creates the child controls that make up the <see cref="T:System.Web.UI.WebControls.LoginStatus" /> control.</summary>
		// Token: 0x06003692 RID: 13970 RVA: 0x000B0580 File Offset: 0x000AE780
		protected internal override void CreateChildControls()
		{
			this.Controls.Clear();
			this._logInLinkButton = new LinkButton();
			this._logInImageButton = new ImageButton();
			this._logOutLinkButton = new LinkButton();
			this._logOutImageButton = new ImageButton();
			this._logInLinkButton.EnableViewState = false;
			this._logInImageButton.EnableViewState = false;
			this._logOutLinkButton.EnableViewState = false;
			this._logOutImageButton.EnableViewState = false;
			this._logInLinkButton.EnableTheming = false;
			this._logInImageButton.EnableTheming = false;
			this._logInLinkButton.CausesValidation = false;
			this._logInImageButton.CausesValidation = false;
			this._logOutLinkButton.EnableTheming = false;
			this._logOutImageButton.EnableTheming = false;
			this._logOutLinkButton.CausesValidation = false;
			this._logOutImageButton.CausesValidation = false;
			CommandEventHandler commandEventHandler = new CommandEventHandler(this.LogoutClicked);
			this._logOutLinkButton.Command += commandEventHandler;
			this._logOutImageButton.Command += commandEventHandler;
			commandEventHandler = new CommandEventHandler(this.LoginClicked);
			this._logInLinkButton.Command += commandEventHandler;
			this._logInImageButton.Command += commandEventHandler;
			this.Controls.Add(this._logOutLinkButton);
			this.Controls.Add(this._logOutImageButton);
			this.Controls.Add(this._logInLinkButton);
			this.Controls.Add(this._logInImageButton);
		}

		// Token: 0x06003693 RID: 13971 RVA: 0x000B06E4 File Offset: 0x000AE8E4
		private void LogoutClicked(object Source, CommandEventArgs e)
		{
			LoginCancelEventArgs e2 = new LoginCancelEventArgs();
			this.OnLoggingOut(e2);
			if (e2.Cancel)
			{
				return;
			}
			FormsAuthentication.SignOut();
			this.Page.Response.Clear();
			this.Page.Response.StatusCode = 200;
			this.OnLoggedOut(EventArgs.Empty);
			switch (this.LogoutAction)
			{
			case LogoutAction.Refresh:
				if (this.Page.Form != null && string.Equals(this.Page.Form.Method, "get", StringComparison.OrdinalIgnoreCase))
				{
					this.Page.Response.Redirect(this.Page.Request.ClientFilePath.VirtualPathString, false);
					return;
				}
				this.Page.Response.Redirect(this.Page.Request.RawUrl, false);
				return;
			case LogoutAction.Redirect:
			{
				string text = this.LogoutPageUrl;
				if (!string.IsNullOrEmpty(text))
				{
					text = base.ResolveClientUrl(text);
				}
				else
				{
					text = FormsAuthentication.LoginUrl;
				}
				this.Page.Response.Redirect(text, false);
				return;
			}
			case LogoutAction.RedirectToLoginPage:
				this.Page.Response.Redirect(FormsAuthentication.LoginUrl, false);
				return;
			default:
				return;
			}
		}

		// Token: 0x06003694 RID: 13972 RVA: 0x000B0811 File Offset: 0x000AEA11
		private void LoginClicked(object Source, CommandEventArgs e)
		{
			this.Page.Response.Redirect(base.ResolveClientUrl(this.NavigateUrl), false);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.LoginStatus.LoggedOut" /> event after the user clicks the logout link and logout processing is complete.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06003695 RID: 13973 RVA: 0x000B0830 File Offset: 0x000AEA30
		protected virtual void OnLoggedOut(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[LoginStatus.EventLoggedOut];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.LoginStatus.LoggingOut" /> event when a user clicks the logout link on the <see cref="T:System.Web.UI.WebControls.LoginStatus" /> control.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.LoginCancelEventArgs" /> that contains event data.</param>
		// Token: 0x06003696 RID: 13974 RVA: 0x000B0860 File Offset: 0x000AEA60
		protected virtual void OnLoggingOut(LoginCancelEventArgs e)
		{
			LoginCancelEventHandler loginCancelEventHandler = (LoginCancelEventHandler)base.Events[LoginStatus.EventLoggingOut];
			if (loginCancelEventHandler != null)
			{
				loginCancelEventHandler(this, e);
			}
		}

		/// <summary>Determines whether a user is logged in, and gets the URL of the login page.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> containing the event data. </param>
		// Token: 0x06003697 RID: 13975 RVA: 0x000B088E File Offset: 0x000AEA8E
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.LoggedIn = this.Page.Request.IsAuthenticated;
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.WebControls.LoginName" /> control to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> control.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> object that represents the output stream that renders HTML content to the client.</param>
		// Token: 0x06003698 RID: 13976 RVA: 0x000B08AD File Offset: 0x000AEAAD
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.RenderContents(writer);
		}

		/// <summary>Renders the contents of the control to the specified writer. This method is used primarily by control developers.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> object that represents the output stream that renders HTML content to the client.</param>
		// Token: 0x06003699 RID: 13977 RVA: 0x000B08B8 File Offset: 0x000AEAB8
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			this.SetChildProperties();
			if (this.ID != null && this.ID.Length != 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID);
			}
			base.RenderContents(writer);
		}

		// Token: 0x0600369A RID: 13978 RVA: 0x000B090C File Offset: 0x000AEB0C
		private void SetChildProperties()
		{
			this.EnsureChildControls();
			this._logInLinkButton.Visible = false;
			this._logInImageButton.Visible = false;
			this._logOutLinkButton.Visible = false;
			this._logOutImageButton.Visible = false;
			bool loggedIn = this.LoggedIn;
			WebControl webControl;
			if (loggedIn)
			{
				string logoutImageUrl = this.LogoutImageUrl;
				if (logoutImageUrl.Length > 0)
				{
					this._logOutImageButton.AlternateText = this.LogoutText;
					this._logOutImageButton.ImageUrl = logoutImageUrl;
					webControl = this._logOutImageButton;
				}
				else
				{
					this._logOutLinkButton.Text = this.LogoutText;
					webControl = this._logOutLinkButton;
				}
			}
			else
			{
				string loginImageUrl = this.LoginImageUrl;
				if (loginImageUrl.Length > 0)
				{
					this._logInImageButton.AlternateText = this.LoginText;
					this._logInImageButton.ImageUrl = loginImageUrl;
					webControl = this._logInImageButton;
				}
				else
				{
					this._logInLinkButton.Text = this.LoginText;
					webControl = this._logInLinkButton;
				}
			}
			webControl.CopyBaseAttributes(this);
			webControl.ApplyStyle(base.ControlStyle);
			webControl.Visible = true;
		}

		/// <summary>Overrides the base <see cref="M:System.Web.UI.Control.SetDesignModeState(System.Collections.IDictionary)" /> method. </summary>
		/// <param name="data">An <see cref="T:System.Collections.IDictionary" /> containing the state of the <see cref="T:System.Web.UI.WebControls.LoginStatus" /> control.</param>
		// Token: 0x0600369B RID: 13979 RVA: 0x000B0A14 File Offset: 0x000AEC14
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		protected override void SetDesignModeState(IDictionary data)
		{
			if (data != null)
			{
				object obj = data["LoggedIn"];
				if (obj != null)
				{
					this.LoggedIn = (bool)obj;
				}
			}
		}

		// Token: 0x04002207 RID: 8711
		private static readonly object EventLoggingOut = new object();

		// Token: 0x04002208 RID: 8712
		private static readonly object EventLoggedOut = new object();

		// Token: 0x04002209 RID: 8713
		private LinkButton _logInLinkButton;

		// Token: 0x0400220A RID: 8714
		private ImageButton _logInImageButton;

		// Token: 0x0400220B RID: 8715
		private LinkButton _logOutLinkButton;

		// Token: 0x0400220C RID: 8716
		private ImageButton _logOutImageButton;

		// Token: 0x0400220D RID: 8717
		private bool _loggedIn;
	}
}
