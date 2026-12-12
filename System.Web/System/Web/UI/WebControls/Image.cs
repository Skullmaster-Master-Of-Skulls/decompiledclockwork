using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Displays an image on a Web page.</summary>
	// Token: 0x02000440 RID: 1088
	[DefaultProperty("ImageUrl")]
	[Designer("System.Web.UI.Design.WebControls.PreviewControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class Image : WebControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Image" /> class.</summary>
		// Token: 0x06003491 RID: 13457 RVA: 0x000AAB5C File Offset: 0x000A8D5C
		public Image()
			: base(HtmlTextWriterTag.Img)
		{
		}

		/// <summary>Gets or sets the alternate text displayed in the <see cref="T:System.Web.UI.WebControls.Image" /> control when the image is unavailable. Browsers that support the ToolTips feature display this text as a ToolTip.</summary>
		/// <returns>The alternate text displayed in the <see cref="T:System.Web.UI.WebControls.Image" /> control when the image is unavailable.</returns>
		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06003492 RID: 13458 RVA: 0x000AAB68 File Offset: 0x000A8D68
		// (set) Token: 0x06003493 RID: 13459 RVA: 0x000AAB95 File Offset: 0x000A8D95
		[Localizable(true)]
		[Bindable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("Image_AlternateText")]
		public virtual string AlternateText
		{
			get
			{
				string text = (string)this.ViewState["AlternateText"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["AlternateText"] = value;
			}
		}

		/// <summary>Gets or sets the location to a detailed description for the image.</summary>
		/// <returns>The URL for the file that contains a detailed description for the image. The default is an empty string ("").</returns>
		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06003494 RID: 13460 RVA: 0x000AABA8 File Offset: 0x000A8DA8
		// (set) Token: 0x06003495 RID: 13461 RVA: 0x000AABD5 File Offset: 0x000A8DD5
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("Accessibility")]
		[WebSysDescription("Image_DescriptionUrl")]
		public virtual string DescriptionUrl
		{
			get
			{
				string text = (string)this.ViewState["DescriptionUrl"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["DescriptionUrl"] = value;
			}
		}

		/// <summary>Gets the font properties for the text associated with the control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.FontInfo" /> that contains the properties for the text associated with the control.</returns>
		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x06003496 RID: 13462 RVA: 0x00083119 File Offset: 0x00081319
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override FontInfo Font
		{
			get
			{
				return base.Font;
			}
		}

		/// <summary>Gets or sets a value indicating whether the control is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if the control is enabled; otherwise <see langword="false" />.</returns>
		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x06003497 RID: 13463 RVA: 0x00085C11 File Offset: 0x00083E11
		// (set) Token: 0x06003498 RID: 13464 RVA: 0x000AABE8 File Offset: 0x000A8DE8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		/// <summary>Gets or sets a value indicating whether the control generates an alternate text attribute for an empty string value.</summary>
		/// <returns>
		///     <see langword="true" /> if the control generates the alternate text attribute for an empty string value; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x06003499 RID: 13465 RVA: 0x000AABF4 File Offset: 0x000A8DF4
		// (set) Token: 0x0600349A RID: 13466 RVA: 0x000AAC1D File Offset: 0x000A8E1D
		[DefaultValue(false)]
		[WebCategory("Accessibility")]
		[WebSysDescription("Image_GenerateEmptyAlternateText")]
		public virtual bool GenerateEmptyAlternateText
		{
			get
			{
				object obj = this.ViewState["GenerateEmptyAlternateText"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["GenerateEmptyAlternateText"] = value;
			}
		}

		/// <summary>Gets or sets the alignment of the <see cref="T:System.Web.UI.WebControls.Image" /> control in relation to other elements on the Web page.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ImageAlign" /> values. The default is <see langword="NotSet" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified value is not one of the <see cref="T:System.Web.UI.WebControls.ImageAlign" /> values. </exception>
		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x0600349B RID: 13467 RVA: 0x000AAC38 File Offset: 0x000A8E38
		// (set) Token: 0x0600349C RID: 13468 RVA: 0x000AAC61 File Offset: 0x000A8E61
		[WebCategory("Layout")]
		[DefaultValue(ImageAlign.NotSet)]
		[WebSysDescription("Image_ImageAlign")]
		public virtual ImageAlign ImageAlign
		{
			get
			{
				object obj = this.ViewState["ImageAlign"];
				if (obj != null)
				{
					return (ImageAlign)obj;
				}
				return ImageAlign.NotSet;
			}
			set
			{
				if (value < ImageAlign.NotSet || value > ImageAlign.TextTop)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["ImageAlign"] = value;
			}
		}

		/// <summary>Gets or sets the URL that provides the path to an image to display in the <see cref="T:System.Web.UI.WebControls.Image" /> control.</summary>
		/// <returns>The URL that provides the path to an image to display in the <see cref="T:System.Web.UI.WebControls.Image" /> control.</returns>
		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x0600349D RID: 13469 RVA: 0x000AAC90 File Offset: 0x000A8E90
		// (set) Token: 0x0600349E RID: 13470 RVA: 0x000A99F5 File Offset: 0x000A7BF5
		[Bindable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("Image_ImageUrl")]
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

		/// <summary>Gets a value that indicates whether the control should set the <see langword="disabled" /> attribute of the rendered HTML element to "disabled" when the control's <see cref="P:System.Web.UI.WebControls.WebControl.IsEnabled" /> property is <see langword="false" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.UI.Control.RenderingCompatibility" /> property indicates an ASP.NET version lower than 4.0; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x0600349F RID: 13471 RVA: 0x00085070 File Offset: 0x00083270
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x060034A0 RID: 13472 RVA: 0x000AACBD File Offset: 0x000A8EBD
		// (set) Token: 0x060034A1 RID: 13473 RVA: 0x000AACC5 File Offset: 0x000A8EC5
		internal bool UrlResolved
		{
			get
			{
				return this._urlResolved;
			}
			set
			{
				this._urlResolved = value;
			}
		}

		/// <summary>Adds the attributes of an <see cref="T:System.Web.UI.WebControls.Image" /> to the output stream for rendering on the client.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream to render on the client browser. </param>
		// Token: 0x060034A2 RID: 13474 RVA: 0x000AACD0 File Offset: 0x000A8ED0
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			string text = this.ImageUrl;
			if (!this.UrlResolved)
			{
				text = base.ResolveClientUrl(text);
			}
			if (this.RenderingCompatibility >= VersionUtil.Framework45)
			{
				if (!string.IsNullOrEmpty(text) || base.DesignMode)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Src, text);
				}
			}
			else if (text.Length > 0 || !base.EnableLegacyRendering)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Src, text);
			}
			text = this.DescriptionUrl;
			if (text.Length != 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Longdesc, base.ResolveClientUrl(text));
			}
			text = this.AlternateText;
			if (text.Length > 0 || this.GenerateEmptyAlternateText)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Alt, text);
			}
			ImageAlign imageAlign = this.ImageAlign;
			if (imageAlign != ImageAlign.NotSet)
			{
				string text2;
				switch (imageAlign)
				{
				case ImageAlign.Left:
					text2 = "left";
					break;
				case ImageAlign.Right:
					text2 = "right";
					break;
				case ImageAlign.Baseline:
					text2 = "baseline";
					break;
				case ImageAlign.Top:
					text2 = "top";
					break;
				case ImageAlign.Middle:
					text2 = "middle";
					break;
				case ImageAlign.Bottom:
					text2 = "bottom";
					break;
				case ImageAlign.AbsBottom:
					text2 = "absbottom";
					break;
				case ImageAlign.AbsMiddle:
					text2 = "absmiddle";
					break;
				default:
					text2 = "texttop";
					break;
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Align, text2);
			}
			if (this.BorderWidth.IsEmpty && this.RenderingCompatibility < VersionUtil.Framework40)
			{
				if (base.EnableLegacyRendering)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Border, "0", false);
					return;
				}
				writer.AddStyleAttribute(HtmlTextWriterStyle.BorderWidth, "0px");
			}
		}

		/// <summary>Renders the image control contents to the specified writer.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x060034A3 RID: 13475 RVA: 0x00006164 File Offset: 0x00004364
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
		}

		// Token: 0x0400219A RID: 8602
		private bool _urlResolved;
	}
}
