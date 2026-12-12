using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Displays a hyperlink-style button control on a Web page.</summary>
	// Token: 0x02000451 RID: 1105
	[ControlBuilder(typeof(LinkButtonControlBuilder))]
	[DataBindingHandler("System.Web.UI.Design.TextDataBindingHandler, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultEvent("Click")]
	[DefaultProperty("Text")]
	[ToolboxData("<{0}:LinkButton runat=\"server\">LinkButton</{0}:LinkButton>")]
	[Designer("System.Web.UI.Design.WebControls.LinkButtonDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ParseChildren(false)]
	[SupportsEventValidation]
	public class LinkButton : WebControl, IButtonControl, IPostBackEventHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.LinkButton" /> class.</summary>
		// Token: 0x06003538 RID: 13624 RVA: 0x000A99BE File Offset: 0x000A7BBE
		public LinkButton()
			: base(HtmlTextWriterTag.A)
		{
		}

		/// <summary>Gets or sets the command name associated with the <see cref="T:System.Web.UI.WebControls.LinkButton" /> control. This value is passed to the <see cref="E:System.Web.UI.WebControls.LinkButton.Command" /> event handler along with the <see cref="P:System.Web.UI.WebControls.LinkButton.CommandArgument" /> property.</summary>
		/// <returns>The command name of the <see cref="T:System.Web.UI.WebControls.LinkButton" /> control. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x06003539 RID: 13625 RVA: 0x000AC698 File Offset: 0x000AA898
		// (set) Token: 0x0600353A RID: 13626 RVA: 0x00087A09 File Offset: 0x00085C09
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("WebControl_CommandName")]
		public string CommandName
		{
			get
			{
				string text = (string)this.ViewState["CommandName"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["CommandName"] = value;
			}
		}

		/// <summary>Gets or sets an optional argument passed to the <see cref="E:System.Web.UI.WebControls.LinkButton.Command" /> event handler along with the associated <see cref="P:System.Web.UI.WebControls.LinkButton.CommandName" /> property.</summary>
		/// <returns>An optional argument passed to the <see cref="E:System.Web.UI.WebControls.LinkButton.Command" /> event handler along with the associated <see cref="P:System.Web.UI.WebControls.LinkButton.CommandName" /> property. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x0600353B RID: 13627 RVA: 0x000AC6C8 File Offset: 0x000AA8C8
		// (set) Token: 0x0600353C RID: 13628 RVA: 0x00087A49 File Offset: 0x00085C49
		[Bindable(true)]
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("WebControl_CommandArgument")]
		public string CommandArgument
		{
			get
			{
				string text = (string)this.ViewState["CommandArgument"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["CommandArgument"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether validation is performed when the <see cref="T:System.Web.UI.WebControls.LinkButton" /> control is clicked.</summary>
		/// <returns>
		///     <see langword="true" /> if validation is performed when the <see cref="T:System.Web.UI.WebControls.LinkButton" /> control is clicked; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x0600353D RID: 13629 RVA: 0x000AC6F8 File Offset: 0x000AA8F8
		// (set) Token: 0x0600353E RID: 13630 RVA: 0x0007DEFD File Offset: 0x0007C0FD
		[DefaultValue(true)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("Button_CausesValidation")]
		public virtual bool CausesValidation
		{
			get
			{
				object obj = this.ViewState["CausesValidation"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["CausesValidation"] = value;
			}
		}

		/// <summary>Gets or sets the client-side script that executes when a <see cref="T:System.Web.UI.WebControls.LinkButton" /> control's <see cref="E:System.Web.UI.WebControls.LinkButton.Click" /> event is raised</summary>
		/// <returns>The client-side script that executes when a <see cref="T:System.Web.UI.WebControls.LinkButton" /> control's <see cref="E:System.Web.UI.WebControls.LinkButton.Click" /> event is raised.</returns>
		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x0600353F RID: 13631 RVA: 0x000AC724 File Offset: 0x000AA924
		// (set) Token: 0x06003540 RID: 13632 RVA: 0x00087A89 File Offset: 0x00085C89
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("Button_OnClientClick")]
		public virtual string OnClientClick
		{
			get
			{
				string text = (string)this.ViewState["OnClientClick"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["OnClientClick"] = value;
			}
		}

		/// <summary>Gets a value that indicates whether the control should set the <see langword="disabled" /> attribute of the rendered HTML element to "disabled" when the control's <see cref="P:System.Web.UI.WebControls.WebControl.IsEnabled" /> property is <see langword="false" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.UI.Control.RenderingCompatibility" /> property indicates an ASP.NET version lower than 4.0; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x06003541 RID: 13633 RVA: 0x00085070 File Offset: 0x00083270
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x06003542 RID: 13634 RVA: 0x000097B7 File Offset: 0x000079B7
		internal override bool RequiresLegacyRendering
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets or sets the text caption displayed on the <see cref="T:System.Web.UI.WebControls.LinkButton" /> control.</summary>
		/// <returns>The text caption displayed on the <see cref="T:System.Web.UI.WebControls.LinkButton" /> control. The default value is an empty string ("").</returns>
		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x06003543 RID: 13635 RVA: 0x000AC754 File Offset: 0x000AA954
		// (set) Token: 0x06003544 RID: 13636 RVA: 0x000A9B35 File Offset: 0x000A7D35
		[Localizable(true)]
		[Bindable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("LinkButton_Text")]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public virtual string Text
		{
			get
			{
				object obj = this.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (this.HasControls())
				{
					this.Controls.Clear();
				}
				this.ViewState["Text"] = value;
			}
		}

		/// <summary>Gets or sets the URL of the page to post to from the current page when the <see cref="T:System.Web.UI.WebControls.LinkButton" /> control is clicked.</summary>
		/// <returns>The URL of the Web page to post to from the current page when the <see cref="T:System.Web.UI.WebControls.LinkButton" /> control is clicked. The default value is an empty string (""), which causes the page to post back to itself.</returns>
		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x06003545 RID: 13637 RVA: 0x000AC784 File Offset: 0x000AA984
		// (set) Token: 0x06003546 RID: 13638 RVA: 0x00087AC9 File Offset: 0x00085CC9
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Themeable(false)]
		[UrlProperty("*.aspx")]
		[WebCategory("Behavior")]
		[WebSysDescription("Button_PostBackUrl")]
		public virtual string PostBackUrl
		{
			get
			{
				string text = (string)this.ViewState["PostBackUrl"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["PostBackUrl"] = value;
			}
		}

		/// <summary>Gets or sets the group of controls for which the <see cref="T:System.Web.UI.WebControls.LinkButton" /> control causes validation when it posts back to the server.</summary>
		/// <returns>The group of controls for which the <see cref="T:System.Web.UI.WebControls.LinkButton" /> control causes validation when it posts back to the server. The default value is an empty string ("").</returns>
		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x06003547 RID: 13639 RVA: 0x000AC7B4 File Offset: 0x000AA9B4
		// (set) Token: 0x06003548 RID: 13640 RVA: 0x0007E02D File Offset: 0x0007C22D
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[WebSysDescription("PostBackControl_ValidationGroup")]
		public virtual string ValidationGroup
		{
			get
			{
				string text = (string)this.ViewState["ValidationGroup"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ValidationGroup"] = value;
			}
		}

		/// <summary>Occurs when the <see cref="T:System.Web.UI.WebControls.LinkButton" /> control is clicked.</summary>
		// Token: 0x140000AE RID: 174
		// (add) Token: 0x06003549 RID: 13641 RVA: 0x000AC7E1 File Offset: 0x000AA9E1
		// (remove) Token: 0x0600354A RID: 13642 RVA: 0x000AC7F4 File Offset: 0x000AA9F4
		[WebCategory("Action")]
		[WebSysDescription("LinkButton_OnClick")]
		public event EventHandler Click
		{
			add
			{
				base.Events.AddHandler(LinkButton.EventClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(LinkButton.EventClick, value);
			}
		}

		/// <summary>Occurs when the <see cref="T:System.Web.UI.WebControls.LinkButton" /> control is clicked.</summary>
		// Token: 0x140000AF RID: 175
		// (add) Token: 0x0600354B RID: 13643 RVA: 0x000AC807 File Offset: 0x000AAA07
		// (remove) Token: 0x0600354C RID: 13644 RVA: 0x000AC81A File Offset: 0x000AAA1A
		[WebCategory("Action")]
		[WebSysDescription("Button_OnCommand")]
		public event CommandEventHandler Command
		{
			add
			{
				base.Events.AddHandler(LinkButton.EventCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(LinkButton.EventCommand, value);
			}
		}

		/// <summary>Adds the attributes of the <see cref="T:System.Web.UI.WebControls.LinkButton" /> control to the output stream for rendering on the client.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream to render on the client.</param>
		// Token: 0x0600354D RID: 13645 RVA: 0x000AC830 File Offset: 0x000AAA30
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			string text = Util.EnsureEndWithSemiColon(this.OnClientClick);
			if (base.HasAttributes)
			{
				string text2 = base.Attributes["onclick"];
				if (text2 != null)
				{
					text += Util.EnsureEndWithSemiColon(text2);
					base.Attributes.Remove("onclick");
				}
			}
			if (text.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, text);
			}
			bool isEnabled = base.IsEnabled;
			if (this.Enabled && !isEnabled && this.SupportsDisabledAttribute)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
			}
			base.AddAttributesToRender(writer);
			if (isEnabled && this.Page != null)
			{
				PostBackOptions postBackOptions = this.GetPostBackOptions();
				string text3 = null;
				if (postBackOptions != null)
				{
					text3 = this.Page.ClientScript.GetPostBackEventReference(postBackOptions, true);
				}
				if (string.IsNullOrEmpty(text3))
				{
					text3 = "javascript:void(0)";
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Href, text3);
			}
		}

		/// <summary>Notifies the control that an element, either XML or HTML, was parsed, and adds the element to the control's <see cref="T:System.Web.UI.ControlCollection" /> object.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> that represents the parsed element.</param>
		// Token: 0x0600354E RID: 13646 RVA: 0x000AC91C File Offset: 0x000AAB1C
		protected override void AddParsedSubObject(object obj)
		{
			if (this.HasControls())
			{
				base.AddParsedSubObject(obj);
				return;
			}
			if (obj is LiteralControl)
			{
				if (this._textSetByAddParsedSubObject)
				{
					this.Text += ((LiteralControl)obj).Text;
				}
				else
				{
					this.Text = ((LiteralControl)obj).Text;
				}
				this._textSetByAddParsedSubObject = true;
				return;
			}
			string text = this.Text;
			if (text.Length != 0)
			{
				this.Text = string.Empty;
				base.AddParsedSubObject(new LiteralControl(text));
			}
			base.AddParsedSubObject(obj);
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.PostBackOptions" /> object that represents the <see cref="T:System.Web.UI.WebControls.LinkButton" /> control's postback behavior.</summary>
		/// <returns>A <see cref="T:System.Web.UI.PostBackOptions" /> that represents the <see cref="T:System.Web.UI.WebControls.LinkButton" /> control's postback behavior.</returns>
		// Token: 0x0600354F RID: 13647 RVA: 0x000AC9B0 File Offset: 0x000AABB0
		protected virtual PostBackOptions GetPostBackOptions()
		{
			PostBackOptions postBackOptions = new PostBackOptions(this, string.Empty);
			postBackOptions.RequiresJavaScriptProtocol = true;
			if (!string.IsNullOrEmpty(this.PostBackUrl))
			{
				postBackOptions.ActionUrl = HttpUtility.UrlPathEncode(base.ResolveClientUrl(this.PostBackUrl));
				if (!base.DesignMode && this.Page != null && string.Equals(this.Page.Request.Browser.Browser, "IE", StringComparison.OrdinalIgnoreCase))
				{
					postBackOptions.ActionUrl = Util.QuoteJScriptString(postBackOptions.ActionUrl, true);
				}
			}
			if (this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0)
			{
				postBackOptions.PerformValidation = true;
				postBackOptions.ValidationGroup = this.ValidationGroup;
			}
			return postBackOptions;
		}

		/// <summary>Restores view-state information from a previous request that was saved with the <see cref="M:System.Web.UI.WebControls.WebControl.SaveViewState" /> method.</summary>
		/// <param name="savedState">An object that represents the control state to restore.</param>
		// Token: 0x06003550 RID: 13648 RVA: 0x000ACA70 File Offset: 0x000AAC70
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				base.LoadViewState(savedState);
				string text = (string)this.ViewState["Text"];
				if (text != null && this.HasControls())
				{
					this.Controls.Clear();
				}
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.LinkButton.Click" /> event of the <see cref="T:System.Web.UI.WebControls.LinkButton" /> control.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06003551 RID: 13649 RVA: 0x000ACAB4 File Offset: 0x000AACB4
		protected virtual void OnClick(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[LinkButton.EventClick];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.LinkButton.Command" /> event of the <see cref="T:System.Web.UI.WebControls.LinkButton" /> control.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.CommandEventArgs" /> that contains the event data. </param>
		// Token: 0x06003552 RID: 13650 RVA: 0x000ACAE4 File Offset: 0x000AACE4
		protected virtual void OnCommand(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = (CommandEventHandler)base.Events[LinkButton.EventCommand];
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
			base.RaiseBubbleEvent(this, e);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IPostBackEventHandler.RaisePostBackEvent(System.String)" />. </summary>
		/// <param name="eventArgument">The argument for the event.</param>
		// Token: 0x06003553 RID: 13651 RVA: 0x000ACB1A File Offset: 0x000AAD1A
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		/// <summary>Raises events for the <see cref="T:System.Web.UI.WebControls.LinkButton" /> control when it posts back to the server.</summary>
		/// <param name="eventArgument">The argument for the event.</param>
		// Token: 0x06003554 RID: 13652 RVA: 0x000ACB24 File Offset: 0x000AAD24
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			base.ValidateEvent(this.UniqueID, eventArgument);
			if (this.CausesValidation)
			{
				this.Page.Validate(this.ValidationGroup);
			}
			this.OnClick(EventArgs.Empty);
			this.OnCommand(new CommandEventArgs(this.CommandName, this.CommandArgument));
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		// Token: 0x06003555 RID: 13653 RVA: 0x000ACB7C File Offset: 0x000AAD7C
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && this.Enabled)
			{
				this.Page.RegisterPostBackScript();
				if ((this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0) || !string.IsNullOrEmpty(this.PostBackUrl))
				{
					this.Page.RegisterWebFormsScript();
				}
			}
		}

		/// <summary>Renders the contents of the control to the specified writer.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x06003556 RID: 13654 RVA: 0x000ACBE4 File Offset: 0x000AADE4
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			if (base.HasRenderingData())
			{
				base.RenderContents(writer);
				return;
			}
			writer.Write(this.Text);
		}

		// Token: 0x040021B8 RID: 8632
		private bool _textSetByAddParsedSubObject;

		// Token: 0x040021B9 RID: 8633
		private static readonly object EventClick = new object();

		// Token: 0x040021BA RID: 8634
		private static readonly object EventCommand = new object();
	}
}
