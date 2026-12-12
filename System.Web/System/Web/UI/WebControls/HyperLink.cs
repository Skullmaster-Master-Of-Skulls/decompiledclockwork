using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>A control that displays a link to another Web page.</summary>
	// Token: 0x02000435 RID: 1077
	[ControlBuilder(typeof(HyperLinkControlBuilder))]
	[DataBindingHandler("System.Web.UI.Design.HyperLinkDataBindingHandler, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultProperty("Text")]
	[Designer("System.Web.UI.Design.WebControls.HyperLinkDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxData("<{0}:HyperLink runat=\"server\">HyperLink</{0}:HyperLink>")]
	[ParseChildren(false)]
	public class HyperLink : WebControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.HyperLink" /> class.</summary>
		// Token: 0x06003425 RID: 13349 RVA: 0x000A99BE File Offset: 0x000A7BBE
		public HyperLink()
			: base(HtmlTextWriterTag.A)
		{
		}

		/// <summary>Gets or sets the path to an image to display for the <see cref="T:System.Web.UI.WebControls.HyperLink" /> control.</summary>
		/// <returns>The path to the image to display for the <see cref="T:System.Web.UI.WebControls.HyperLink" /> control. The default value is an empty string ("").</returns>
		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x06003426 RID: 13350 RVA: 0x000A99C8 File Offset: 0x000A7BC8
		// (set) Token: 0x06003427 RID: 13351 RVA: 0x000A99F5 File Offset: 0x000A7BF5
		[Bindable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("HyperLink_ImageUrl")]
		public virtual string ImageUrl
		{
			get
			{
				string text = (string)this.ViewState["ImageUrl"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ImageUrl"] = value;
			}
		}

		/// <summary>Gets or sets the height of the hyperlink when the hyperlink is an image.</summary>
		/// <returns>The height of the hyperlink image.</returns>
		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x06003428 RID: 13352 RVA: 0x000A9A08 File Offset: 0x000A7C08
		// (set) Token: 0x06003429 RID: 13353 RVA: 0x000A9A35 File Offset: 0x000A7C35
		[WebCategory("Appearance")]
		[DefaultValue(typeof(Unit), "")]
		[WebSysDescription("HyperLink_ImageHeight")]
		public virtual Unit ImageHeight
		{
			get
			{
				object obj = this.ViewState["ImageHeight"];
				if (obj != null)
				{
					return (Unit)obj;
				}
				return Unit.Empty;
			}
			set
			{
				this.ViewState["ImageHeight"] = value;
			}
		}

		/// <summary>Gets or sets the width of the hyperlink when the hyperlink is an image.</summary>
		/// <returns>The width of the hyperlink image.</returns>
		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x0600342A RID: 13354 RVA: 0x000A9A50 File Offset: 0x000A7C50
		// (set) Token: 0x0600342B RID: 13355 RVA: 0x000A9A7D File Offset: 0x000A7C7D
		[WebCategory("Appearance")]
		[DefaultValue(typeof(Unit), "")]
		[WebSysDescription("HyperLink_ImageWidth")]
		public virtual Unit ImageWidth
		{
			get
			{
				object obj = this.ViewState["ImageWidth"];
				if (obj != null)
				{
					return (Unit)obj;
				}
				return Unit.Empty;
			}
			set
			{
				this.ViewState["ImageWidth"] = value;
			}
		}

		/// <summary>Gets or sets the URL to link to when the <see cref="T:System.Web.UI.WebControls.HyperLink" /> control is clicked.</summary>
		/// <returns>The URL to link to when the <see cref="T:System.Web.UI.WebControls.HyperLink" /> control is clicked. The default value is an empty string ('').</returns>
		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x0600342C RID: 13356 RVA: 0x000A9A98 File Offset: 0x000A7C98
		// (set) Token: 0x0600342D RID: 13357 RVA: 0x000A9AC5 File Offset: 0x000A7CC5
		[Bindable(true)]
		[WebCategory("Navigation")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("HyperLink_NavigateUrl")]
		public string NavigateUrl
		{
			get
			{
				string text = (string)this.ViewState["NavigateUrl"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["NavigateUrl"] = value;
			}
		}

		/// <summary>Gets a value that indicates whether the control should set the <see langword="disabled" /> attribute of the rendered HTML element to "disabled" when the control's <see cref="P:System.Web.UI.WebControls.WebControl.IsEnabled" /> property is <see langword="false" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.UI.Control.RenderingCompatibility" /> property indicates an ASP.NET version lower than 4.0; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x0600342E RID: 13358 RVA: 0x00085070 File Offset: 0x00083270
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x0600342F RID: 13359 RVA: 0x000097B7 File Offset: 0x000079B7
		internal override bool RequiresLegacyRendering
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets or sets the target window or frame in which to display the Web page content linked to when the <see cref="T:System.Web.UI.WebControls.HyperLink" /> control is clicked.</summary>
		/// <returns>The target window or frame to load the Web page linked to when the <see cref="T:System.Web.UI.WebControls.HyperLink" /> control is clicked. Values must begin with a letter in the range of a through z (case-insensitive), except for the special values listed in the following table, which begin with an underscore.
		///             <see langword="_blank " />
		///           Renders the content in a new window without frames. 
		///             <see langword="_parent " />
		///           Renders the content in the immediate frameset parent. 
		///             <see langword="_search" />
		///           Renders the content in the search pane.
		///             <see langword="_self " />
		///           Renders the content in the frame with focus. 
		///             <see langword="_top " />
		///           Renders the content in the full window without frames. Check your browser documentation to determine if the <see langword="_search" /> value is supported.  For example, Microsoft Internet Explorer 5.0 and later support the <see langword="_search" /> target value.The default value is an empty string ("").</returns>
		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x06003430 RID: 13360 RVA: 0x000A9AD8 File Offset: 0x000A7CD8
		// (set) Token: 0x06003431 RID: 13361 RVA: 0x0008326D File Offset: 0x0008146D
		[WebCategory("Navigation")]
		[DefaultValue("")]
		[WebSysDescription("HyperLink_Target")]
		[TypeConverter(typeof(TargetConverter))]
		public string Target
		{
			get
			{
				string text = (string)this.ViewState["Target"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["Target"] = value;
			}
		}

		/// <summary>Gets or sets the text caption for the <see cref="T:System.Web.UI.WebControls.HyperLink" /> control.</summary>
		/// <returns>The text caption for the <see cref="T:System.Web.UI.WebControls.HyperLink" /> control. The default value is an empty string ("").</returns>
		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x06003432 RID: 13362 RVA: 0x000A9B08 File Offset: 0x000A7D08
		// (set) Token: 0x06003433 RID: 13363 RVA: 0x000A9B35 File Offset: 0x000A7D35
		[Localizable(true)]
		[Bindable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("HyperLink_Text")]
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

		/// <summary>Adds the attributes of a <see cref="T:System.Web.UI.WebControls.HyperLink" /> control to the output stream for rendering.</summary>
		/// <param name="writer">The output stream to render on the client. </param>
		// Token: 0x06003434 RID: 13364 RVA: 0x000A9B5C File Offset: 0x000A7D5C
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			if (this.Enabled && !base.IsEnabled && this.SupportsDisabledAttribute)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
			}
			base.AddAttributesToRender(writer);
			string text = this.NavigateUrl;
			if (text.Length > 0 && base.IsEnabled)
			{
				string text2 = base.ResolveClientUrl(text);
				writer.AddAttribute(HtmlTextWriterAttribute.Href, text2);
			}
			text = this.Target;
			if (text.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Target, text);
			}
		}

		/// <summary>Notifies the control that an element was parsed, and adds the element to the <see cref="T:System.Web.UI.WebControls.HyperLink" /> control. </summary>
		/// <param name="obj">An <see cref="T:System.Object" /> that represents the parsed element.</param>
		// Token: 0x06003435 RID: 13365 RVA: 0x000A9BD8 File Offset: 0x000A7DD8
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
				this.Text = null;
				base.AddParsedSubObject(new LiteralControl(text));
			}
			base.AddParsedSubObject(obj);
		}

		/// <summary>Restores view-state information from a previous request that was saved with the <see cref="M:System.Web.UI.WebControls.WebControl.SaveViewState" /> method.</summary>
		/// <param name="savedState">An object that contains the previously saved state.</param>
		// Token: 0x06003436 RID: 13366 RVA: 0x000A9C68 File Offset: 0x000A7E68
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

		/// <summary>Displays the <see cref="T:System.Web.UI.WebControls.HyperLink" /> control on a page.</summary>
		/// <param name="writer">The output stream to render on the client. </param>
		// Token: 0x06003437 RID: 13367 RVA: 0x000A9CAC File Offset: 0x000A7EAC
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			string text = this.ImageUrl;
			if (text.Length > 0)
			{
				Image image = new Image();
				image.ImageUrl = base.ResolveClientUrl(text);
				image.UrlResolved = true;
				image.GenerateEmptyAlternateText = true;
				if (this.ImageHeight != Unit.Empty)
				{
					image.Height = this.ImageHeight;
				}
				if (this.ImageWidth != Unit.Empty)
				{
					image.Width = this.ImageWidth;
				}
				text = this.ToolTip;
				if (text.Length != 0)
				{
					image.ToolTip = text;
				}
				text = this.Text;
				if (text.Length != 0)
				{
					image.AlternateText = text;
				}
				image.RenderControl(writer);
				return;
			}
			if (base.HasRenderingData())
			{
				base.RenderContents(writer);
				return;
			}
			writer.Write(this.Text);
		}

		// Token: 0x04002193 RID: 8595
		private bool _textSetByAddParsedSubObject;
	}
}
