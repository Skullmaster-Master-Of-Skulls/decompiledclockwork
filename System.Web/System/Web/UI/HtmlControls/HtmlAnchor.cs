using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Allows programmatic access to the HTML <see langword="&lt;a&gt;" /> element on the server.</summary>
	// Token: 0x02000341 RID: 833
	[DefaultEvent("ServerClick")]
	[SupportsEventValidation]
	public class HtmlAnchor : HtmlContainerControl, IPostBackEventHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlAnchor" /> class.</summary>
		// Token: 0x06002659 RID: 9817 RVA: 0x0007DEC5 File Offset: 0x0007C0C5
		public HtmlAnchor()
			: base("a")
		{
		}

		/// <summary>Gets or sets a value indicating whether validation is performed when the <see cref="T:System.Web.UI.HtmlControls.HtmlAnchor" /> control is clicked. </summary>
		/// <returns>
		///     <see langword="true" /> if validation is performed when the <see cref="T:System.Web.UI.HtmlControls.HtmlAnchor" /> is clicked; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x0600265A RID: 9818 RVA: 0x0007DED4 File Offset: 0x0007C0D4
		// (set) Token: 0x0600265B RID: 9819 RVA: 0x0007DEFD File Offset: 0x0007C0FD
		[WebCategory("Behavior")]
		[DefaultValue(true)]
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

		/// <summary>Gets or sets the URL target of the link specified in the <see cref="T:System.Web.UI.HtmlControls.HtmlAnchor" /> server control.</summary>
		/// <returns>The URL target of the link.</returns>
		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x0600265C RID: 9820 RVA: 0x0007DF18 File Offset: 0x0007C118
		// (set) Token: 0x0600265D RID: 9821 RVA: 0x0007DB9C File Offset: 0x0007BD9C
		[WebCategory("Navigation")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
		public string HRef
		{
			get
			{
				string text = base.Attributes["href"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["href"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the bookmark name defined in the <see cref="T:System.Web.UI.HtmlControls.HtmlAnchor" /> server control.</summary>
		/// <returns>The bookmark name.</returns>
		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x0600265E RID: 9822 RVA: 0x0007DF40 File Offset: 0x0007C140
		// (set) Token: 0x0600265F RID: 9823 RVA: 0x0007DF68 File Offset: 0x0007C168
		[WebCategory("Navigation")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Name
		{
			get
			{
				string text = base.Attributes["name"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["name"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the name of the browser window or frame that displays the contents of the Web page that is linked to when the <see cref="T:System.Web.UI.HtmlControls.HtmlAnchor" /> control is clicked. </summary>
		/// <returns>The browser window or frame that displays the contents of the Web page linked to when the <see cref="T:System.Web.UI.HtmlControls.HtmlAnchor" /> is clicked. The default is an empty string ("").</returns>
		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06002660 RID: 9824 RVA: 0x0007DF80 File Offset: 0x0007C180
		// (set) Token: 0x06002661 RID: 9825 RVA: 0x0007DFA8 File Offset: 0x0007C1A8
		[WebCategory("Navigation")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Target
		{
			get
			{
				string text = base.Attributes["target"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["target"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the ToolTip text displayed when the mouse pointer is placed over the <see cref="T:System.Web.UI.HtmlControls.HtmlAnchor" /> control.</summary>
		/// <returns>The text displayed when the mouse pointer is placed over the <see cref="T:System.Web.UI.HtmlControls.HtmlAnchor" />.</returns>
		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06002662 RID: 9826 RVA: 0x0007DFC0 File Offset: 0x0007C1C0
		// (set) Token: 0x06002663 RID: 9827 RVA: 0x0007DFE8 File Offset: 0x0007C1E8
		[WebCategory("Appearance")]
		[Localizable(true)]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Title
		{
			get
			{
				string text = base.Attributes["title"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["title"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the group of controls for which the <see cref="T:System.Web.UI.HtmlControls.HtmlAnchor" /> control causes validation when it posts back to the server.</summary>
		/// <returns>The group of controls for which the <see cref="T:System.Web.UI.HtmlControls.HtmlAnchor" /> causes validation when it posts back to the server. The default is an empty string ("").</returns>
		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x06002664 RID: 9828 RVA: 0x0007E000 File Offset: 0x0007C200
		// (set) Token: 0x06002665 RID: 9829 RVA: 0x0007E02D File Offset: 0x0007C22D
		[WebCategory("Behavior")]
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

		/// <summary>Occurs when the <see cref="T:System.Web.UI.HtmlControls.HtmlAnchor" /> control is clicked.</summary>
		// Token: 0x1400003F RID: 63
		// (add) Token: 0x06002666 RID: 9830 RVA: 0x0007E040 File Offset: 0x0007C240
		// (remove) Token: 0x06002667 RID: 9831 RVA: 0x0007E053 File Offset: 0x0007C253
		[WebCategory("Action")]
		[WebSysDescription("HtmlControl_OnServerClick")]
		public event EventHandler ServerClick
		{
			add
			{
				base.Events.AddHandler(HtmlAnchor.EventServerClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlAnchor.EventServerClick, value);
			}
		}

		// Token: 0x06002668 RID: 9832 RVA: 0x0007E068 File Offset: 0x0007C268
		private PostBackOptions GetPostBackOptions()
		{
			PostBackOptions postBackOptions = new PostBackOptions(this, string.Empty);
			postBackOptions.RequiresJavaScriptProtocol = true;
			if (this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0)
			{
				postBackOptions.PerformValidation = true;
				postBackOptions.ValidationGroup = this.ValidationGroup;
			}
			return postBackOptions;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event and registers client script for generating a postback.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06002669 RID: 9833 RVA: 0x0007E0C0 File Offset: 0x0007C2C0
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && base.Events[HtmlAnchor.EventServerClick] != null)
			{
				this.Page.RegisterPostBackScript();
				if (this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0)
				{
					this.Page.RegisterWebFormsScript();
				}
			}
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlAnchor" /> control's attributes to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream to render on the client.</param>
		/// <exception cref="T:System.Web.HttpException">The <see cref="P:System.Web.UI.HtmlControls.HtmlAnchor.HRef" /> contains a malformed URL.</exception>
		// Token: 0x0600266A RID: 9834 RVA: 0x0007E128 File Offset: 0x0007C328
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			if (base.Events[HtmlAnchor.EventServerClick] != null)
			{
				base.Attributes.Remove("href");
				base.RenderAttributes(writer);
				PostBackOptions postBackOptions = this.GetPostBackOptions();
				string postBackEventReference = this.Page.ClientScript.GetPostBackEventReference(postBackOptions, true);
				writer.WriteAttribute("href", postBackEventReference, true);
				return;
			}
			base.PreProcessRelativeReferenceAttribute(writer, "href");
			base.RenderAttributes(writer);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.HtmlControls.HtmlAnchor.ServerClick" /> event. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains event data. </param>
		// Token: 0x0600266B RID: 9835 RVA: 0x0007E19C File Offset: 0x0007C39C
		protected virtual void OnServerClick(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HtmlAnchor.EventServerClick];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.Page.RaisePostBackEvent(System.Web.UI.IPostBackEventHandler,System.String)" />.</summary>
		/// <param name="eventArgument">The event arguments.</param>
		// Token: 0x0600266C RID: 9836 RVA: 0x0007E1CA File Offset: 0x0007C3CA
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		/// <summary>Raises events for the <see cref="T:System.Web.UI.HtmlControls.HtmlAnchor" /> control when it posts back to the server. </summary>
		/// <param name="eventArgument">The argument for the event.</param>
		// Token: 0x0600266D RID: 9837 RVA: 0x0007E1D3 File Offset: 0x0007C3D3
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			base.ValidateEvent(this.UniqueID, eventArgument);
			if (this.CausesValidation)
			{
				this.Page.Validate(this.ValidationGroup);
			}
			this.OnServerClick(EventArgs.Empty);
		}

		// Token: 0x04001DB4 RID: 7604
		private static readonly object EventServerClick = new object();
	}
}
