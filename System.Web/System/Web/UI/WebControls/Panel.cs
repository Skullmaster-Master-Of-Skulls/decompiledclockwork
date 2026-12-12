using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a control that acts as a container for other controls.</summary>
	// Token: 0x02000499 RID: 1177
	[Designer("System.Web.UI.Design.WebControls.PanelContainerDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ParseChildren(false)]
	[PersistChildren(true)]
	public class Panel : WebControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Panel" /> class.</summary>
		// Token: 0x06003A79 RID: 14969 RVA: 0x000BD84E File Offset: 0x000BBA4E
		public Panel()
			: base(HtmlTextWriterTag.Div)
		{
		}

		/// <summary>Gets or sets the URL of the background image for the panel control.</summary>
		/// <returns>The URL of the background image for the panel control. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17001112 RID: 4370
		// (get) Token: 0x06003A7A RID: 14970 RVA: 0x000BD858 File Offset: 0x000BBA58
		// (set) Token: 0x06003A7B RID: 14971 RVA: 0x000BD8AC File Offset: 0x000BBAAC
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("Panel_BackImageUrl")]
		public virtual string BackImageUrl
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return string.Empty;
				}
				PanelStyle panelStyle = base.ControlStyle as PanelStyle;
				if (panelStyle != null)
				{
					return panelStyle.BackImageUrl;
				}
				string text = (string)this.ViewState["BackImageUrl"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				PanelStyle panelStyle = base.ControlStyle as PanelStyle;
				if (panelStyle != null)
				{
					panelStyle.BackImageUrl = value;
					return;
				}
				this.ViewState["BackImageUrl"] = value;
			}
		}

		/// <summary>Gets or sets the identifier for the default button that is contained in the <see cref="T:System.Web.UI.WebControls.Panel" /> control.</summary>
		/// <returns>A string value corresponding to the <see cref="P:System.Web.UI.Control.ID" /> for a button control contained in the <see cref="T:System.Web.UI.WebControls.Panel" />. The default is an empty string, indicating that the <see cref="T:System.Web.UI.WebControls.Panel" /> does not have a default button.</returns>
		// Token: 0x17001113 RID: 4371
		// (get) Token: 0x06003A7C RID: 14972 RVA: 0x000BD8E1 File Offset: 0x000BBAE1
		// (set) Token: 0x06003A7D RID: 14973 RVA: 0x000BD8F7 File Offset: 0x000BBAF7
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("Panel_DefaultButton")]
		public virtual string DefaultButton
		{
			get
			{
				if (this._defaultButton == null)
				{
					return string.Empty;
				}
				return this._defaultButton;
			}
			set
			{
				this._defaultButton = value;
			}
		}

		/// <summary>Gets or sets the direction in which to display controls that include text in a <see cref="T:System.Web.UI.WebControls.Panel" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ContentDirection" /> enumeration values. The default is <see langword="NotSet" />.</returns>
		// Token: 0x17001114 RID: 4372
		// (get) Token: 0x06003A7E RID: 14974 RVA: 0x000BD900 File Offset: 0x000BBB00
		// (set) Token: 0x06003A7F RID: 14975 RVA: 0x000BD94C File Offset: 0x000BBB4C
		[DefaultValue(ContentDirection.NotSet)]
		[WebCategory("Layout")]
		[WebSysDescription("Panel_Direction")]
		public virtual ContentDirection Direction
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return ContentDirection.NotSet;
				}
				PanelStyle panelStyle = base.ControlStyle as PanelStyle;
				if (panelStyle != null)
				{
					return panelStyle.Direction;
				}
				object obj = this.ViewState["Direction"];
				if (obj != null)
				{
					return (ContentDirection)obj;
				}
				return ContentDirection.NotSet;
			}
			set
			{
				PanelStyle panelStyle = base.ControlStyle as PanelStyle;
				if (panelStyle != null)
				{
					panelStyle.Direction = value;
					return;
				}
				this.ViewState["Direction"] = value;
			}
		}

		/// <summary>Gets or sets the caption for the group of controls that is contained in the panel control.</summary>
		/// <returns>The caption text for the child controls contained in the panel control. The default is an empty string ("").</returns>
		// Token: 0x17001115 RID: 4373
		// (get) Token: 0x06003A80 RID: 14976 RVA: 0x000BD988 File Offset: 0x000BBB88
		// (set) Token: 0x06003A81 RID: 14977 RVA: 0x000BD9B5 File Offset: 0x000BBBB5
		[Localizable(true)]
		[DefaultValue("")]
		[WebCategory("Appearance")]
		[WebSysDescription("Panel_GroupingText")]
		public virtual string GroupingText
		{
			get
			{
				string text = (string)this.ViewState["GroupingText"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["GroupingText"] = value;
			}
		}

		/// <summary>Gets or sets the horizontal alignment of the contents within the panel.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.HorizontalAlign" /> values. The default is <see langword="NotSet" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The horizontal alignment is not one of the <see cref="T:System.Web.UI.WebControls.HorizontalAlign" /> values. </exception>
		// Token: 0x17001116 RID: 4374
		// (get) Token: 0x06003A82 RID: 14978 RVA: 0x000BD9C8 File Offset: 0x000BBBC8
		// (set) Token: 0x06003A83 RID: 14979 RVA: 0x000BDA14 File Offset: 0x000BBC14
		[WebCategory("Layout")]
		[DefaultValue(HorizontalAlign.NotSet)]
		[WebSysDescription("Panel_HorizontalAlign")]
		public virtual HorizontalAlign HorizontalAlign
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return HorizontalAlign.NotSet;
				}
				PanelStyle panelStyle = base.ControlStyle as PanelStyle;
				if (panelStyle != null)
				{
					return panelStyle.HorizontalAlign;
				}
				object obj = this.ViewState["HorizontalAlign"];
				if (obj != null)
				{
					return (HorizontalAlign)obj;
				}
				return HorizontalAlign.NotSet;
			}
			set
			{
				PanelStyle panelStyle = base.ControlStyle as PanelStyle;
				if (panelStyle != null)
				{
					panelStyle.HorizontalAlign = value;
					return;
				}
				if (value < HorizontalAlign.NotSet || value > HorizontalAlign.Justify)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["HorizontalAlign"] = value;
			}
		}

		/// <summary>Gets a value that indicates whether the control should set the <see langword="disabled" /> attribute of the rendered HTML element to "disabled" when the control's <see cref="P:System.Web.UI.WebControls.WebControl.IsEnabled" /> property is <see langword="false" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.UI.Control.RenderingCompatibility" /> property indicates an ASP.NET version lower than 4.0; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001117 RID: 4375
		// (get) Token: 0x06003A84 RID: 14980 RVA: 0x00085070 File Offset: 0x00083270
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		/// <summary>Gets or sets the visibility and position of scroll bars in a <see cref="T:System.Web.UI.WebControls.Panel" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ScrollBars" /> enumeration values. The default is <see langword="None" />.</returns>
		// Token: 0x17001118 RID: 4376
		// (get) Token: 0x06003A85 RID: 14981 RVA: 0x000BDA64 File Offset: 0x000BBC64
		// (set) Token: 0x06003A86 RID: 14982 RVA: 0x000BDAB0 File Offset: 0x000BBCB0
		[DefaultValue(ScrollBars.None)]
		[WebCategory("Layout")]
		[WebSysDescription("Panel_ScrollBars")]
		public virtual ScrollBars ScrollBars
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return ScrollBars.None;
				}
				PanelStyle panelStyle = base.ControlStyle as PanelStyle;
				if (panelStyle != null)
				{
					return panelStyle.ScrollBars;
				}
				object obj = this.ViewState["ScrollBars"];
				if (obj != null)
				{
					return (ScrollBars)obj;
				}
				return ScrollBars.None;
			}
			set
			{
				PanelStyle panelStyle = base.ControlStyle as PanelStyle;
				if (panelStyle != null)
				{
					panelStyle.ScrollBars = value;
					return;
				}
				this.ViewState["ScrollBars"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the content wraps within the panel.</summary>
		/// <returns>
		///     <see langword="true" /> if the content wraps within the panel; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001119 RID: 4377
		// (get) Token: 0x06003A87 RID: 14983 RVA: 0x000BDAEC File Offset: 0x000BBCEC
		// (set) Token: 0x06003A88 RID: 14984 RVA: 0x000BDB38 File Offset: 0x000BBD38
		[WebCategory("Layout")]
		[DefaultValue(true)]
		[WebSysDescription("Panel_Wrap")]
		public virtual bool Wrap
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return true;
				}
				PanelStyle panelStyle = base.ControlStyle as PanelStyle;
				if (panelStyle != null)
				{
					return panelStyle.Wrap;
				}
				object obj = this.ViewState["Wrap"];
				return obj == null || (bool)obj;
			}
			set
			{
				PanelStyle panelStyle = base.ControlStyle as PanelStyle;
				if (panelStyle != null)
				{
					panelStyle.Wrap = value;
					return;
				}
				this.ViewState["Wrap"] = value;
			}
		}

		/// <summary>Adds information about the background image, alignment, wrap, and direction to the list of attributes to render.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.UI.WebControls.Panel.DefaultButton" /> property of the <see cref="T:System.Web.UI.WebControls.Panel" /> control must be the ID of a control of type <see cref="T:System.Web.UI.WebControls.IButtonControl" />.</exception>
		// Token: 0x06003A89 RID: 14985 RVA: 0x000BDB74 File Offset: 0x000BBD74
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			string backImageUrl = this.BackImageUrl;
			if (backImageUrl.Trim().Length > 0)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundImage, "url(" + base.ResolveClientUrl(backImageUrl) + ")");
			}
			this.AddScrollingAttribute(this.ScrollBars, writer);
			HorizontalAlign horizontalAlign = this.HorizontalAlign;
			if (horizontalAlign != HorizontalAlign.NotSet)
			{
				TypeConverter converter = TypeDescriptor.GetConverter(typeof(HorizontalAlign));
				writer.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, converter.ConvertToInvariantString(horizontalAlign).ToLowerInvariant());
			}
			if (!this.Wrap)
			{
				if (base.EnableLegacyRendering)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, "nowrap", false);
				}
				else
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.WhiteSpace, "nowrap");
				}
			}
			if (this.Direction == ContentDirection.LeftToRight)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Dir, "ltr");
			}
			else if (this.Direction == ContentDirection.RightToLeft)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Dir, "rtl");
			}
			if (base.DesignMode || this.Page == null || this.Page.RequestInternal == null || this.Page.Request.Browser.EcmaScriptVersion.Major <= 0 || this.Page.Request.Browser.W3CDomVersion.Major <= 0 || this.DefaultButton.Length <= 0)
			{
				return;
			}
			Control control = base.FindControlFromPageIfNecessary(this.DefaultButton);
			if (control is IButtonControl)
			{
				this.Page.ClientScript.RegisterDefaultButtonScript(control, writer, true);
				return;
			}
			throw new InvalidOperationException(SR.GetString("HtmlForm_OnlyIButtonControlCanBeDefaultButton", new object[] { this.ID }));
		}

		// Token: 0x06003A8A RID: 14986 RVA: 0x000BDD0C File Offset: 0x000BBF0C
		private void AddScrollingAttribute(ScrollBars scrollBars, HtmlTextWriter writer)
		{
			switch (scrollBars)
			{
			case ScrollBars.Horizontal:
				writer.AddStyleAttribute(HtmlTextWriterStyle.OverflowX, "scroll");
				return;
			case ScrollBars.Vertical:
				writer.AddStyleAttribute(HtmlTextWriterStyle.OverflowY, "scroll");
				return;
			case ScrollBars.Both:
				writer.AddStyleAttribute(HtmlTextWriterStyle.Overflow, "scroll");
				return;
			case ScrollBars.Auto:
				writer.AddStyleAttribute(HtmlTextWriterStyle.Overflow, "auto");
				return;
			default:
				return;
			}
		}

		/// <summary>Creates a style object that is used internally by the <see cref="T:System.Web.UI.WebControls.Panel" /> control to implement all style related properties.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.PanelStyle" /> that contains the style properties of the control.</returns>
		// Token: 0x06003A8B RID: 14987 RVA: 0x000BDD69 File Offset: 0x000BBF69
		protected override Style CreateControlStyle()
		{
			return new PanelStyle(this.ViewState);
		}

		/// <summary>Renders the HTML opening tag of the <see cref="T:System.Web.UI.WebControls.Panel" /> control to the specified writer.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x06003A8C RID: 14988 RVA: 0x000BDD78 File Offset: 0x000BBF78
		public override void RenderBeginTag(HtmlTextWriter writer)
		{
			this.AddAttributesToRender(writer);
			HtmlTextWriterTag tagKey = this.TagKey;
			if (tagKey != HtmlTextWriterTag.Unknown)
			{
				writer.RenderBeginTag(tagKey);
			}
			else
			{
				writer.RenderBeginTag(this.TagName);
			}
			string groupingText = this.GroupingText;
			bool flag = groupingText.Length != 0 && !(writer is Html32TextWriter);
			if (flag)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Fieldset);
				this._renderedFieldSet = true;
				writer.RenderBeginTag(HtmlTextWriterTag.Legend);
				writer.Write(groupingText);
				writer.RenderEndTag();
			}
		}

		/// <summary>Renders the HTML closing tag of the <see cref="T:System.Web.UI.WebControls.Panel" /> control into the specified writer.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client. </param>
		// Token: 0x06003A8D RID: 14989 RVA: 0x000BDDF1 File Offset: 0x000BBFF1
		public override void RenderEndTag(HtmlTextWriter writer)
		{
			if (this._renderedFieldSet)
			{
				writer.RenderEndTag();
			}
			base.RenderEndTag(writer);
		}

		// Token: 0x040022FD RID: 8957
		private string _defaultButton;

		// Token: 0x040022FE RID: 8958
		private bool _renderedFieldSet;
	}
}
