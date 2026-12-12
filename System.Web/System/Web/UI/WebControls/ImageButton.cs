using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	/// <summary>A control that displays an image and responds to mouse clicks on the image.</summary>
	// Token: 0x02000442 RID: 1090
	[DefaultEvent("Click")]
	[Designer("System.Web.UI.Design.WebControls.PreviewControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SupportsEventValidation]
	public class ImageButton : Image, IPostBackDataHandler, IPostBackEventHandler, IButtonControl
	{
		/// <summary>Gets or sets the command name associated with the <see cref="T:System.Web.UI.WebControls.ImageButton" /> control.</summary>
		/// <returns>The command name associated with the <see cref="T:System.Web.UI.WebControls.ImageButton" /> control. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x060034A5 RID: 13477 RVA: 0x000AAE50 File Offset: 0x000A9050
		// (set) Token: 0x060034A6 RID: 13478 RVA: 0x000AAE7D File Offset: 0x000A907D
		[DefaultValue("")]
		[WebCategory("Behavior")]
		[WebSysDescription("WebControl_CommandName")]
		[Themeable(false)]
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

		/// <summary>Gets or sets an optional argument that provides additional information about the <see cref="P:System.Web.UI.WebControls.ImageButton.CommandName" /> property.</summary>
		/// <returns>An optional argument that supplements the <see cref="P:System.Web.UI.WebControls.ImageButton.CommandName" /> property.</returns>
		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x060034A7 RID: 13479 RVA: 0x000AAE90 File Offset: 0x000A9090
		// (set) Token: 0x060034A8 RID: 13480 RVA: 0x00087A49 File Offset: 0x00085C49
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

		/// <summary>Gets or sets a value indicating whether validation is performed when the <see cref="T:System.Web.UI.WebControls.ImageButton" /> control is clicked.</summary>
		/// <returns>
		///     <see langword="true" /> if validation is performed when the <see cref="T:System.Web.UI.WebControls.ImageButton" /> control is clicked; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x060034A9 RID: 13481 RVA: 0x000AAEC0 File Offset: 0x000A90C0
		// (set) Token: 0x060034AA RID: 13482 RVA: 0x0007DEFD File Offset: 0x0007C0FD
		[Themeable(false)]
		[DefaultValue(true)]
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

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.WebControls.ImageButton" /> can be clicked to perform a post back to the server.</summary>
		/// <returns>
		///     <see langword="true" /> if the control is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x060034AB RID: 13483 RVA: 0x000AAEE9 File Offset: 0x000A90E9
		// (set) Token: 0x060034AC RID: 13484 RVA: 0x000AAEF1 File Offset: 0x000A90F1
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[Bindable(true)]
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("WebControl_Enabled")]
		public override bool Enabled
		{
			get
			{
				return base.Enabled;
			}
			set
			{
				base.Enabled = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the control generates an alternate-text attribute for an empty string value. </summary>
		/// <returns>
		///     <see langword="false" />, indicating that the <see cref="T:System.Web.UI.WebControls.ImageButton" /> control does not generate an alternate-text attribute when the <see cref="P:System.Web.UI.WebControls.Image.AlternateText" /> property is empty.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt was made to set this property.</exception>
		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x060034AD RID: 13485 RVA: 0x000AAEFA File Offset: 0x000A90FA
		// (set) Token: 0x060034AE RID: 13486 RVA: 0x000AAF02 File Offset: 0x000A9102
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override bool GenerateEmptyAlternateText
		{
			get
			{
				return base.GenerateEmptyAlternateText;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("Property_Set_Not_Supported", new object[]
				{
					"GenerateEmptyAlternateText",
					base.GetType().ToString()
				}));
			}
		}

		/// <summary>Gets or sets the client-side script that executes when an <see cref="T:System.Web.UI.WebControls.ImageButton" /> control's <see cref="E:System.Web.UI.WebControls.ImageButton.Click" /> event is raised.</summary>
		/// <returns>The client-side script that executes when an <see cref="T:System.Web.UI.WebControls.ImageButton" /> control's <see cref="E:System.Web.UI.WebControls.ImageButton.Click" /> event is raised.</returns>
		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x060034AF RID: 13487 RVA: 0x000AAF30 File Offset: 0x000A9130
		// (set) Token: 0x060034B0 RID: 13488 RVA: 0x00087A89 File Offset: 0x00085C89
		[DefaultValue("")]
		[WebCategory("Behavior")]
		[WebSysDescription("Button_OnClientClick")]
		[Themeable(false)]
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

		/// <summary>Gets or sets the URL of the page to post to from the current page when the <see cref="T:System.Web.UI.WebControls.ImageButton" /> control is clicked.</summary>
		/// <returns>The URL of the Web page to post to from the current page when the <see cref="T:System.Web.UI.WebControls.ImageButton" /> control is clicked. The default value is an empty string (""), which causes the page to post back to itself.</returns>
		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x060034B1 RID: 13489 RVA: 0x000AAF60 File Offset: 0x000A9160
		// (set) Token: 0x060034B2 RID: 13490 RVA: 0x00087AC9 File Offset: 0x00085CC9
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

		/// <summary>Gets a value that indicates whether the control should set the <see langword="disabled" /> attribute of the rendered HTML element to "disabled" when the control's <see cref="P:System.Web.UI.WebControls.WebControl.IsEnabled" /> property is <see langword="false" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.UI.Control.RenderingCompatibility" /> property indicates an ASP.NET version lower than 4.0; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x060034B3 RID: 13491 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.HtmlTextWriterTag" /> value that corresponds to the <see cref="T:System.Web.UI.WebControls.ImageButton" /> control.</summary>
		/// <returns>An <see cref="T:System.Web.UI.HtmlTextWriterTag" /> enumeration value.</returns>
		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x060034B4 RID: 13492 RVA: 0x000AAF8D File Offset: 0x000A918D
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.Input;
			}
		}

		/// <summary>Gets or sets the group of controls for which the <see cref="T:System.Web.UI.WebControls.ImageButton" /> control causes validation when it posts back to the server.</summary>
		/// <returns>The group of controls for which the <see cref="T:System.Web.UI.WebControls.ImageButton" /> control causes validation when it posts back to the server. The default value is an empty string ("").</returns>
		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x060034B5 RID: 13493 RVA: 0x000AAF94 File Offset: 0x000A9194
		// (set) Token: 0x060034B6 RID: 13494 RVA: 0x0007E02D File Offset: 0x0007C22D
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

		/// <summary>Occurs when the <see cref="T:System.Web.UI.WebControls.ImageButton" /> is clicked.</summary>
		// Token: 0x140000A8 RID: 168
		// (add) Token: 0x060034B7 RID: 13495 RVA: 0x000AAFC1 File Offset: 0x000A91C1
		// (remove) Token: 0x060034B8 RID: 13496 RVA: 0x000AAFD4 File Offset: 0x000A91D4
		[WebCategory("Action")]
		[WebSysDescription("ImageButton_OnClick")]
		public event ImageClickEventHandler Click
		{
			add
			{
				base.Events.AddHandler(ImageButton.EventClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(ImageButton.EventClick, value);
			}
		}

		/// <summary>For a description of this member, see the <see cref="E:System.Web.UI.WebControls.IButtonControl.Click" /> event.</summary>
		// Token: 0x140000A9 RID: 169
		// (add) Token: 0x060034B9 RID: 13497 RVA: 0x000AAFE7 File Offset: 0x000A91E7
		// (remove) Token: 0x060034BA RID: 13498 RVA: 0x000AAFFA File Offset: 0x000A91FA
		event EventHandler IButtonControl.Click
		{
			add
			{
				base.Events.AddHandler(ImageButton.EventButtonClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(ImageButton.EventButtonClick, value);
			}
		}

		/// <summary>Occurs when the <see cref="T:System.Web.UI.WebControls.ImageButton" /> is clicked.</summary>
		// Token: 0x140000AA RID: 170
		// (add) Token: 0x060034BB RID: 13499 RVA: 0x000AB00D File Offset: 0x000A920D
		// (remove) Token: 0x060034BC RID: 13500 RVA: 0x000AB020 File Offset: 0x000A9220
		[WebCategory("Action")]
		[WebSysDescription("ImageButton_OnCommand")]
		public event CommandEventHandler Command
		{
			add
			{
				base.Events.AddHandler(ImageButton.EventCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(ImageButton.EventCommand, value);
			}
		}

		/// <summary>Adds the attributes of an <see cref="T:System.Web.UI.WebControls.ImageButton" /> to the output stream for rendering on the client.</summary>
		/// <param name="writer">The output stream to render on the client. </param>
		// Token: 0x060034BD RID: 13501 RVA: 0x000AB034 File Offset: 0x000A9234
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			Page page = this.Page;
			if (page != null)
			{
				page.VerifyRenderingInServerForm(this);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "image");
			string uniqueID = this.UniqueID;
			PostBackOptions postBackOptions = this.GetPostBackOptions();
			if (uniqueID != null && (postBackOptions == null || postBackOptions.TargetControl == this))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Name, uniqueID);
			}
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
			}
			if (this.Enabled && !isEnabled && this.SupportsDisabledAttribute)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
			}
			base.AddAttributesToRender(writer);
			if (page != null && postBackOptions != null)
			{
				page.ClientScript.RegisterForEventValidation(postBackOptions);
				if (isEnabled)
				{
					string postBackEventReference = page.ClientScript.GetPostBackEventReference(postBackOptions, false);
					if (!string.IsNullOrEmpty(postBackEventReference))
					{
						text = Util.MergeScript(text, postBackEventReference);
						if (postBackOptions.ClientSubmit)
						{
							text = Util.EnsureEndWithSemiColon(text) + "return false;";
						}
					}
				}
			}
			if (text.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, text);
				if (base.EnableLegacyRendering)
				{
					writer.AddAttribute("language", "javascript", false);
				}
			}
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.PostBackOptions" /> object that represents the <see cref="T:System.Web.UI.WebControls.ImageButton" /> control's postback behavior.</summary>
		/// <returns>A <see cref="T:System.Web.UI.PostBackOptions" /> that represents the <see cref="T:System.Web.UI.WebControls.ImageButton" /> control's postback behavior.</returns>
		// Token: 0x060034BE RID: 13502 RVA: 0x000AB188 File Offset: 0x000A9388
		protected virtual PostBackOptions GetPostBackOptions()
		{
			PostBackOptions postBackOptions = new PostBackOptions(this, string.Empty);
			postBackOptions.ClientSubmit = false;
			if (!string.IsNullOrEmpty(this.PostBackUrl))
			{
				postBackOptions.ActionUrl = HttpUtility.UrlPathEncode(base.ResolveClientUrl(this.PostBackUrl));
			}
			if (this.CausesValidation && this.Page != null && this.Page.GetValidators(this.ValidationGroup).Count > 0)
			{
				postBackOptions.PerformValidation = true;
				postBackOptions.ValidationGroup = this.ValidationGroup;
			}
			return postBackOptions;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IPostBackDataHandler.LoadPostData(System.String,System.Collections.Specialized.NameValueCollection)" />.</summary>
		/// <param name="postDataKey">The key identifier for the control, used to index the <paramref name="postCollection" />.</param>
		/// <param name="postCollection">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> collection that contains value information indexed by control identifiers. </param>
		/// <returns>
		///     <see langword="true" /> if the server control's state changes as a result of the postback; otherwise, <see langword="false" />.</returns>
		// Token: 0x060034BF RID: 13503 RVA: 0x000AB209 File Offset: 0x000A9409
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		/// <summary>Processes posted data for the <see cref="T:System.Web.UI.WebControls.ImageButton" /> control.</summary>
		/// <param name="postDataKey">The key value used to index an entry in the collection. </param>
		/// <param name="postCollection">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> that contains post information.</param>
		/// <returns>Returns <see langword="false" /> for all cases.</returns>
		// Token: 0x060034C0 RID: 13504 RVA: 0x000AB214 File Offset: 0x000A9414
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string uniqueID = this.UniqueID;
			string text = postCollection[uniqueID + ".x"];
			string text2 = postCollection[uniqueID + ".y"];
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				this.xRaw = ImageButton.ReadPositionFromPost(text);
				this.yRaw = ImageButton.ReadPositionFromPost(text2);
				this.x = (int)this.xRaw;
				this.y = (int)this.yRaw;
				if (this.Page != null)
				{
					this.Page.RegisterRequiresRaiseEvent(this);
				}
			}
			return false;
		}

		// Token: 0x060034C1 RID: 13505 RVA: 0x000AB2A4 File Offset: 0x000A94A4
		internal static double ReadPositionFromPost(string requestValue)
		{
			double num;
			if (HttpUtility.TryParseCoordinates(requestValue, out num))
			{
				return num;
			}
			return 0.0;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.ImageButton.Click" /> event and allows you to handle the <see cref="E:System.Web.UI.WebControls.ImageButton.Click" /> event directly.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.ImageClickEventArgs" /> that contains the event data. </param>
		// Token: 0x060034C2 RID: 13506 RVA: 0x000AB2C8 File Offset: 0x000A94C8
		protected virtual void OnClick(ImageClickEventArgs e)
		{
			ImageClickEventHandler imageClickEventHandler = (ImageClickEventHandler)base.Events[ImageButton.EventClick];
			if (imageClickEventHandler != null)
			{
				imageClickEventHandler(this, e);
			}
			EventHandler eventHandler = (EventHandler)base.Events[ImageButton.EventButtonClick];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.ImageButton.Command" /> event and allows you to handle the <see cref="E:System.Web.UI.WebControls.ImageButton.Command" /> event directly.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.CommandEventArgs" /> that contains the event data. </param>
		// Token: 0x060034C3 RID: 13507 RVA: 0x000AB318 File Offset: 0x000A9518
		protected virtual void OnCommand(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = (CommandEventHandler)base.Events[ImageButton.EventCommand];
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
			base.RaiseBubbleEvent(this, e);
		}

		/// <summary>Determines whether the image has been clicked prior to rendering on the client.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		// Token: 0x060034C4 RID: 13508 RVA: 0x000AB350 File Offset: 0x000A9550
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null)
			{
				this.Page.RegisterRequiresPostBack(this);
				if (base.IsEnabled && ((this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0) || !string.IsNullOrEmpty(this.PostBackUrl)))
				{
					this.Page.RegisterWebFormsScript();
				}
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IPostBackEventHandler.RaisePostBackEvent(System.String)" />.</summary>
		/// <param name="eventArgument">The argument for the event</param>
		// Token: 0x060034C5 RID: 13509 RVA: 0x000AB3B9 File Offset: 0x000A95B9
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		/// <summary>Raises events for the <see cref="T:System.Web.UI.WebControls.ImageButton" /> control when it posts back to the server.</summary>
		/// <param name="eventArgument">The argument for the event.</param>
		// Token: 0x060034C6 RID: 13510 RVA: 0x000AB3C4 File Offset: 0x000A95C4
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			base.ValidateEvent(this.UniqueID, eventArgument);
			if (this.CausesValidation)
			{
				this.Page.Validate(this.ValidationGroup);
			}
			this.OnClick(new ImageClickEventArgs(this.x, this.y, this.xRaw, this.yRaw));
			this.OnCommand(new CommandEventArgs(this.CommandName, this.CommandArgument));
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IPostBackDataHandler.RaisePostDataChangedEvent" />.</summary>
		// Token: 0x060034C7 RID: 13511 RVA: 0x000AB431 File Offset: 0x000A9631
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		/// <summary>Notifies the ASP.NET application that the state of the <see cref="T:System.Web.UI.WebControls.ImageButton" /> control has changed.</summary>
		// Token: 0x060034C8 RID: 13512 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void RaisePostDataChangedEvent()
		{
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.WebControls.IButtonControl.Text" />.</summary>
		/// <returns>The text caption that is displayed for the button.</returns>
		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x060034C9 RID: 13513 RVA: 0x000AB439 File Offset: 0x000A9639
		// (set) Token: 0x060034CA RID: 13514 RVA: 0x000AB441 File Offset: 0x000A9641
		string IButtonControl.Text
		{
			get
			{
				return this.Text;
			}
			set
			{
				this.Text = value;
			}
		}

		/// <summary>Gets or sets the value of the <see cref="T:System.Web.UI.WebControls.ImageButton" /> control's <see cref="P:System.Web.UI.WebControls.Image.AlternateText" /> property.</summary>
		/// <returns>The value of the <see cref="T:System.Web.UI.WebControls.ImageButton" /> control's <see cref="P:System.Web.UI.WebControls.Image.AlternateText" /> property.</returns>
		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x060034CB RID: 13515 RVA: 0x000AB44A File Offset: 0x000A964A
		// (set) Token: 0x060034CC RID: 13516 RVA: 0x000AB452 File Offset: 0x000A9652
		protected virtual string Text
		{
			get
			{
				return this.AlternateText;
			}
			set
			{
				this.AlternateText = value;
			}
		}

		// Token: 0x040021A6 RID: 8614
		private static readonly object EventClick = new object();

		// Token: 0x040021A7 RID: 8615
		private static readonly object EventButtonClick = new object();

		// Token: 0x040021A8 RID: 8616
		private static readonly object EventCommand = new object();

		// Token: 0x040021A9 RID: 8617
		private int x;

		// Token: 0x040021AA RID: 8618
		private int y;

		// Token: 0x040021AB RID: 8619
		private double xRaw;

		// Token: 0x040021AC RID: 8620
		private double yRaw;
	}
}
