using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	/// <summary>Displays a push button control on the Web page.</summary>
	// Token: 0x02000386 RID: 902
	[DataBindingHandler("System.Web.UI.Design.TextDataBindingHandler, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultEvent("Click")]
	[DefaultProperty("Text")]
	[Designer("System.Web.UI.Design.WebControls.ButtonDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxData("<{0}:Button runat=\"server\" Text=\"Button\"></{0}:Button>")]
	[SupportsEventValidation]
	public class Button : WebControl, IButtonControl, IPostBackEventHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Button" /> class.</summary>
		// Token: 0x060029ED RID: 10733 RVA: 0x000879A4 File Offset: 0x00085BA4
		public Button()
			: base(HtmlTextWriterTag.Input)
		{
		}

		/// <summary>Gets or sets a value indicating whether validation is performed when the <see cref="T:System.Web.UI.WebControls.Button" /> control is clicked.</summary>
		/// <returns>
		///     <see langword="true" /> if validation is performed when the <see cref="T:System.Web.UI.WebControls.Button" /> control is clicked; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x060029EE RID: 10734 RVA: 0x000879B0 File Offset: 0x00085BB0
		// (set) Token: 0x060029EF RID: 10735 RVA: 0x0007DEFD File Offset: 0x0007C0FD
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

		/// <summary>Gets or sets the command name associated with the <see cref="T:System.Web.UI.WebControls.Button" /> control that is passed to the <see cref="E:System.Web.UI.WebControls.Button.Command" /> event.</summary>
		/// <returns>The command name of the <see cref="T:System.Web.UI.WebControls.Button" /> control. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x060029F0 RID: 10736 RVA: 0x000879DC File Offset: 0x00085BDC
		// (set) Token: 0x060029F1 RID: 10737 RVA: 0x00087A09 File Offset: 0x00085C09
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

		/// <summary>Gets or sets an optional parameter passed to the <see cref="E:System.Web.UI.WebControls.Button.Command" /> event along with the associated <see cref="P:System.Web.UI.WebControls.Button.CommandName" />.</summary>
		/// <returns>An optional parameter passed to the <see cref="E:System.Web.UI.WebControls.Button.Command" /> event along with the associated <see cref="P:System.Web.UI.WebControls.Button.CommandName" />. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x060029F2 RID: 10738 RVA: 0x00087A1C File Offset: 0x00085C1C
		// (set) Token: 0x060029F3 RID: 10739 RVA: 0x00087A49 File Offset: 0x00085C49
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

		/// <summary>Gets or sets the client-side script that executes when a <see cref="T:System.Web.UI.WebControls.Button" /> control's <see cref="E:System.Web.UI.WebControls.Button.Click" /> event is raised.</summary>
		/// <returns>The client-side script that executes when a <see cref="T:System.Web.UI.WebControls.Button" /> control's <see cref="E:System.Web.UI.WebControls.Button.Click" /> event is raised.</returns>
		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x060029F4 RID: 10740 RVA: 0x00087A5C File Offset: 0x00085C5C
		// (set) Token: 0x060029F5 RID: 10741 RVA: 0x00087A89 File Offset: 0x00085C89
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

		/// <summary>Gets or sets the URL of the page to post to from the current page when the <see cref="T:System.Web.UI.WebControls.Button" /> control is clicked.</summary>
		/// <returns>The URL of the Web page to post to from the current page when the <see cref="T:System.Web.UI.WebControls.Button" /> control is clicked. The default value is an empty string (""), which causes the page to post back to itself.</returns>
		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x060029F6 RID: 10742 RVA: 0x00087A9C File Offset: 0x00085C9C
		// (set) Token: 0x060029F7 RID: 10743 RVA: 0x00087AC9 File Offset: 0x00085CC9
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

		/// <summary>Gets or sets the text caption displayed in the <see cref="T:System.Web.UI.WebControls.Button" /> control.</summary>
		/// <returns>The text caption displayed in the <see cref="T:System.Web.UI.WebControls.Button" /> control. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x060029F8 RID: 10744 RVA: 0x00087ADC File Offset: 0x00085CDC
		// (set) Token: 0x060029F9 RID: 10745 RVA: 0x00087B09 File Offset: 0x00085D09
		[Bindable(true)]
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("Button_Text")]
		public string Text
		{
			get
			{
				string text = (string)this.ViewState["Text"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["Text"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.WebControls.Button" /> control uses the client browser's submit mechanism or the ASP.NET postback mechanism.</summary>
		/// <returns>
		///     <see langword="true" /> if the control uses the client browser's submit mechanism; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x060029FA RID: 10746 RVA: 0x00087B1C File Offset: 0x00085D1C
		// (set) Token: 0x060029FB RID: 10747 RVA: 0x00087B45 File Offset: 0x00085D45
		[DefaultValue(true)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("Button_UseSubmitBehavior")]
		public virtual bool UseSubmitBehavior
		{
			get
			{
				object obj = this.ViewState["UseSubmitBehavior"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["UseSubmitBehavior"] = value;
			}
		}

		/// <summary>Gets or sets the group of controls for which the <see cref="T:System.Web.UI.WebControls.Button" /> control causes validation when it posts back to the server.</summary>
		/// <returns>The group of controls for which the <see cref="T:System.Web.UI.WebControls.Button" /> control causes validation when it posts back to the server. The default value is an empty string ("").</returns>
		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x060029FC RID: 10748 RVA: 0x00087B60 File Offset: 0x00085D60
		// (set) Token: 0x060029FD RID: 10749 RVA: 0x0007E02D File Offset: 0x0007C22D
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Behavior")]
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

		/// <summary>Occurs when the <see cref="T:System.Web.UI.WebControls.Button" /> control is clicked.</summary>
		// Token: 0x1400004E RID: 78
		// (add) Token: 0x060029FE RID: 10750 RVA: 0x00087B8D File Offset: 0x00085D8D
		// (remove) Token: 0x060029FF RID: 10751 RVA: 0x00087BA0 File Offset: 0x00085DA0
		[WebCategory("Action")]
		[WebSysDescription("Button_OnClick")]
		public event EventHandler Click
		{
			add
			{
				base.Events.AddHandler(Button.EventClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(Button.EventClick, value);
			}
		}

		/// <summary>Occurs when the <see cref="T:System.Web.UI.WebControls.Button" /> control is clicked.</summary>
		// Token: 0x1400004F RID: 79
		// (add) Token: 0x06002A00 RID: 10752 RVA: 0x00087BB3 File Offset: 0x00085DB3
		// (remove) Token: 0x06002A01 RID: 10753 RVA: 0x00087BC6 File Offset: 0x00085DC6
		[WebCategory("Action")]
		[WebSysDescription("Button_OnCommand")]
		public event CommandEventHandler Command
		{
			add
			{
				base.Events.AddHandler(Button.EventCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(Button.EventCommand, value);
			}
		}

		/// <summary>Adds the attributes of the <see cref="T:System.Web.UI.WebControls.Button" /> control to the output stream for rendering on the client.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream to render on the client. </param>
		// Token: 0x06002A02 RID: 10754 RVA: 0x00087BDC File Offset: 0x00085DDC
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			bool useSubmitBehavior = this.UseSubmitBehavior;
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			if (useSubmitBehavior)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Type, "submit");
			}
			else
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Type, "button");
			}
			PostBackOptions postBackOptions = this.GetPostBackOptions();
			string uniqueID = this.UniqueID;
			if (uniqueID != null && (postBackOptions == null || postBackOptions.TargetControl == this))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Name, uniqueID);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Value, this.Text);
			bool isEnabled = base.IsEnabled;
			string text = string.Empty;
			if (isEnabled)
			{
				text = Util.EnsureEndWithSemiColon(this.OnClientClick);
				if (base.HasAttributes)
				{
					string text2 = base.Attributes["onclick"];
					if (text2 != null)
					{
						text += Util.EnsureEndWithSemiColon(text2);
						base.Attributes.Remove("onclick");
					}
				}
				if (this.Page != null)
				{
					string postBackEventReference = this.Page.ClientScript.GetPostBackEventReference(postBackOptions, false);
					if (postBackEventReference != null)
					{
						text = Util.MergeScript(text, postBackEventReference);
					}
				}
			}
			if (this.Page != null)
			{
				this.Page.ClientScript.RegisterForEventValidation(postBackOptions);
			}
			if (text.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, text);
				if (base.EnableLegacyRendering)
				{
					writer.AddAttribute("language", "javascript", false);
				}
			}
			if (this.Enabled && !isEnabled && this.SupportsDisabledAttribute)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
			}
			base.AddAttributesToRender(writer);
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.PostBackOptions" /> object that represents the <see cref="T:System.Web.UI.WebControls.Button" /> control's postback behavior.</summary>
		/// <returns>A <see cref="T:System.Web.UI.PostBackOptions" /> that represents the <see cref="T:System.Web.UI.WebControls.Button" /> control's postback behavior.</returns>
		// Token: 0x06002A03 RID: 10755 RVA: 0x00087D4C File Offset: 0x00085F4C
		protected virtual PostBackOptions GetPostBackOptions()
		{
			PostBackOptions postBackOptions = new PostBackOptions(this, string.Empty);
			postBackOptions.ClientSubmit = false;
			if (this.Page != null)
			{
				if (this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0)
				{
					postBackOptions.PerformValidation = true;
					postBackOptions.ValidationGroup = this.ValidationGroup;
				}
				if (!string.IsNullOrEmpty(this.PostBackUrl))
				{
					postBackOptions.ActionUrl = HttpUtility.UrlPathEncode(base.ResolveClientUrl(this.PostBackUrl));
				}
				postBackOptions.ClientSubmit = !this.UseSubmitBehavior;
			}
			return postBackOptions;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Button.Click" /> event of the <see cref="T:System.Web.UI.WebControls.Button" /> control.</summary>
		/// <param name="e">The event data. </param>
		// Token: 0x06002A04 RID: 10756 RVA: 0x00087DDC File Offset: 0x00085FDC
		protected virtual void OnClick(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[Button.EventClick];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Button.Command" /> event of the <see cref="T:System.Web.UI.WebControls.Button" /> control.</summary>
		/// <param name="e">The event data. </param>
		// Token: 0x06002A05 RID: 10757 RVA: 0x00087E0C File Offset: 0x0008600C
		protected virtual void OnCommand(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = (CommandEventHandler)base.Events[Button.EventCommand];
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
			base.RaiseBubbleEvent(this, e);
		}

		/// <summary>Determines whether the button has been clicked prior to rendering on the client.</summary>
		/// <param name="e">The event data.</param>
		// Token: 0x06002A06 RID: 10758 RVA: 0x00087E44 File Offset: 0x00086044
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && base.IsEnabled)
			{
				if ((this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0) || !string.IsNullOrEmpty(this.PostBackUrl))
				{
					this.Page.RegisterWebFormsScript();
					return;
				}
				if (!this.UseSubmitBehavior)
				{
					this.Page.RegisterPostBackScript();
				}
			}
		}

		/// <summary>Renders the contents of the control to the specified writer.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> object that represents the output stream to render HTML content on the client.</param>
		// Token: 0x06002A07 RID: 10759 RVA: 0x00006164 File Offset: 0x00004364
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
		}

		/// <summary>Raises events for the <see cref="T:System.Web.UI.WebControls.Button" /> control when it posts back to the server.</summary>
		/// <param name="eventArgument">The argument for the event.</param>
		// Token: 0x06002A08 RID: 10760 RVA: 0x00087EB5 File Offset: 0x000860B5
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		/// <summary>Raises events for the <see cref="T:System.Web.UI.WebControls.Button" /> control when it posts back to the server.</summary>
		/// <param name="eventArgument">The argument for the event.</param>
		// Token: 0x06002A09 RID: 10761 RVA: 0x00087EC0 File Offset: 0x000860C0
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

		// Token: 0x04001E8F RID: 7823
		private static readonly object EventClick = new object();

		// Token: 0x04001E90 RID: 7824
		private static readonly object EventCommand = new object();
	}
}
