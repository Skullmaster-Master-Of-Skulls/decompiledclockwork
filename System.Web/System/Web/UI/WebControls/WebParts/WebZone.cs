using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Serves as the base class for all controls that act as containers for server controls (including Web Parts <see cref="T:System.Web.UI.WebControls.WebParts.Part" /> controls, server controls, and user controls) in Web Parts applications. </summary>
	// Token: 0x020005BA RID: 1466
	[Designer("System.Web.UI.Design.WebControls.WebParts.WebZoneDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[Bindable(false)]
	public abstract class WebZone : CompositeControl
	{
		// Token: 0x06004A5F RID: 19039 RVA: 0x0008D488 File Offset: 0x0008B688
		internal WebZone()
		{
		}

		/// <summary>Gets or sets the URL to a background image for a zone.</summary>
		/// <returns>A string that represents the URL to an image used as a background image for the zone. The default value is an empty string ("").</returns>
		// Token: 0x170015E7 RID: 5607
		// (get) Token: 0x06004A60 RID: 19040 RVA: 0x000F7100 File Offset: 0x000F5300
		// (set) Token: 0x06004A61 RID: 19041 RVA: 0x000F712D File Offset: 0x000F532D
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("Appearance")]
		[WebSysDescription("WebControl_BackImageUrl")]
		public virtual string BackImageUrl
		{
			get
			{
				string text = (string)this.ViewState["BackImageUrl"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["BackImageUrl"] = value;
			}
		}

		/// <summary>Gets or sets a message that appears when a zone contains no controls.</summary>
		/// <returns>A string containing the message that appears in an empty zone. A default culture-specific string is supplied by the .NET Framework.</returns>
		// Token: 0x170015E8 RID: 5608
		// (get) Token: 0x06004A62 RID: 19042 RVA: 0x000F7140 File Offset: 0x000F5340
		// (set) Token: 0x06004A63 RID: 19043 RVA: 0x000DCF9E File Offset: 0x000DB19E
		[Localizable(true)]
		[WebSysDefaultValue("")]
		[WebCategory("Behavior")]
		[WebSysDescription("Zone_EmptyZoneText")]
		public virtual string EmptyZoneText
		{
			get
			{
				string text = (string)this.ViewState["EmptyZoneText"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["EmptyZoneText"] = value;
			}
		}

		/// <summary>Gets the style attributes for the placeholder text in an empty zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style attributes for the text assigned to a zone's <see cref="P:System.Web.UI.WebControls.WebParts.WebZone.EmptyZoneText" /> property.</returns>
		// Token: 0x170015E9 RID: 5609
		// (get) Token: 0x06004A64 RID: 19044 RVA: 0x000F716D File Offset: 0x000F536D
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("Zone_EmptyZoneTextStyle")]
		public Style EmptyZoneTextStyle
		{
			get
			{
				if (this._emptyZoneTextStyle == null)
				{
					this._emptyZoneTextStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._emptyZoneTextStyle).TrackViewState();
					}
				}
				return this._emptyZoneTextStyle;
			}
		}

		/// <summary>Gets the style attributes for rendering the error message that is displayed if a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control cannot be loaded or created.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style attributes for the error message.</returns>
		// Token: 0x170015EA RID: 5610
		// (get) Token: 0x06004A65 RID: 19045 RVA: 0x000F719B File Offset: 0x000F539B
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("Zone_ErrorStyle")]
		public Style ErrorStyle
		{
			get
			{
				if (this._errorStyle == null)
				{
					this._errorStyle = new ErrorStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._errorStyle).TrackViewState();
					}
				}
				return this._errorStyle;
			}
		}

		/// <summary>Gets the style attributes for the contents of a zone's footer area.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.TitleStyle" /> that contains style attributes for the contents of a zone's footer area.</returns>
		// Token: 0x170015EB RID: 5611
		// (get) Token: 0x06004A66 RID: 19046 RVA: 0x000F71C9 File Offset: 0x000F53C9
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("Zone_FooterStyle")]
		public TitleStyle FooterStyle
		{
			get
			{
				if (this._footerStyle == null)
				{
					this._footerStyle = new TitleStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._footerStyle).TrackViewState();
					}
				}
				return this._footerStyle;
			}
		}

		/// <summary>Gets a value indicating whether a zone has a footer area.</summary>
		/// <returns>
		///     <see langword="true" /> if the zone has a footer area; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x170015EC RID: 5612
		// (get) Token: 0x06004A67 RID: 19047 RVA: 0x000097B7 File Offset: 0x000079B7
		protected virtual bool HasFooter
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets a value indicating whether a zone has a header area.</summary>
		/// <returns>
		///     <see langword="true" /> if the zone has a header area; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x170015ED RID: 5613
		// (get) Token: 0x06004A68 RID: 19048 RVA: 0x000097B7 File Offset: 0x000079B7
		protected virtual bool HasHeader
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets or sets the text for the header area of a zone.</summary>
		/// <returns>A string that contains the header text for the zone. The default is an empty string ("").</returns>
		// Token: 0x170015EE RID: 5614
		// (get) Token: 0x06004A69 RID: 19049 RVA: 0x000F71F8 File Offset: 0x000F53F8
		// (set) Token: 0x06004A6A RID: 19050 RVA: 0x0009A82D File Offset: 0x00098A2D
		[Localizable(true)]
		[WebSysDefaultValue("")]
		[WebCategory("Appearance")]
		[WebSysDescription("Zone_HeaderText")]
		public virtual string HeaderText
		{
			get
			{
				string text = (string)this.ViewState["HeaderText"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["HeaderText"] = value;
			}
		}

		/// <summary>Gets the style attributes for the contents of a zone's header area.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.TitleStyle" /> that contains style attributes for the contents of a zone's header area.</returns>
		// Token: 0x170015EF RID: 5615
		// (get) Token: 0x06004A6B RID: 19051 RVA: 0x000F7225 File Offset: 0x000F5425
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("Zone_HeaderStyle")]
		public TitleStyle HeaderStyle
		{
			get
			{
				if (this._headerStyle == null)
				{
					this._headerStyle = new TitleStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._headerStyle).TrackViewState();
					}
				}
				return this._headerStyle;
			}
		}

		/// <summary>Gets or sets the distance between the contents of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control and the border of the control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> object that indicates the type of measurement and the amount of padding. The default padding for a zone is 5 pixels.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value assigned to the property is a negative number.</exception>
		// Token: 0x170015F0 RID: 5616
		// (get) Token: 0x06004A6C RID: 19052 RVA: 0x000F7254 File Offset: 0x000F5454
		// (set) Token: 0x06004A6D RID: 19053 RVA: 0x000F7282 File Offset: 0x000F5482
		[DefaultValue(typeof(Unit), "5px")]
		[WebCategory("WebPart")]
		[WebSysDescription("Zone_PartChromePadding")]
		public Unit PartChromePadding
		{
			get
			{
				object obj = this.ViewState["PartChromePadding"];
				if (obj != null)
				{
					return (Unit)obj;
				}
				return Unit.Pixel(5);
			}
			set
			{
				if (value.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["PartChromePadding"] = value;
			}
		}

		/// <summary>Gets style characteristics that apply to the borders of Web Parts controls contained by a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style attributes for the borders that surround Web Parts controls contained by a zone.</returns>
		// Token: 0x170015F1 RID: 5617
		// (get) Token: 0x06004A6E RID: 19054 RVA: 0x000F72B7 File Offset: 0x000F54B7
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("WebPart")]
		[WebSysDescription("Zone_PartChromeStyle")]
		public Style PartChromeStyle
		{
			get
			{
				if (this._partChromeStyle == null)
				{
					this._partChromeStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._partChromeStyle).TrackViewState();
					}
				}
				return this._partChromeStyle;
			}
		}

		/// <summary>Gets or sets the type of border that frames Web Parts controls contained by a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeType" /> that determines the type of border that frames Web Parts controls contained by a zone. </returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value is not one of the <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeType" /> values. </exception>
		// Token: 0x170015F2 RID: 5618
		// (get) Token: 0x06004A6F RID: 19055 RVA: 0x000F72E8 File Offset: 0x000F54E8
		// (set) Token: 0x06004A70 RID: 19056 RVA: 0x000F7311 File Offset: 0x000F5511
		[DefaultValue(PartChromeType.Default)]
		[WebCategory("WebPart")]
		[WebSysDescription("Zone_PartChromeType")]
		public virtual PartChromeType PartChromeType
		{
			get
			{
				object obj = this.ViewState["PartChromeType"];
				if (obj == null)
				{
					return PartChromeType.Default;
				}
				return (PartChromeType)((int)obj);
			}
			set
			{
				if (value < PartChromeType.Default || value > PartChromeType.BorderOnly)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["PartChromeType"] = (int)value;
			}
		}

		/// <summary>Gets style characteristics that apply to the border and contents of each Web Parts control contained by a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableStyle" /> that contains style attributes for the Web Parts controls in the zone.</returns>
		// Token: 0x170015F3 RID: 5619
		// (get) Token: 0x06004A71 RID: 19057 RVA: 0x000F733C File Offset: 0x000F553C
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("WebPart")]
		[WebSysDescription("Zone_PartStyle")]
		public TableStyle PartStyle
		{
			get
			{
				if (this._partStyle == null)
				{
					this._partStyle = new TableStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._partStyle).TrackViewState();
					}
				}
				return this._partStyle;
			}
		}

		/// <summary>Gets style attributes for the title bar content for each Web Parts control contained by a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.TitleStyle" /> that contains style attributes for the title bar content for each Web Parts control in the zone.</returns>
		// Token: 0x170015F4 RID: 5620
		// (get) Token: 0x06004A72 RID: 19058 RVA: 0x000F736A File Offset: 0x000F556A
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("WebPart")]
		[WebSysDescription("Zone_PartTitleStyle")]
		public TitleStyle PartTitleStyle
		{
			get
			{
				if (this._partTitleStyle == null)
				{
					this._partTitleStyle = new TitleStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._partTitleStyle).TrackViewState();
					}
				}
				return this._partTitleStyle;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.HtmlTextWriterTag" /> value that corresponds to this Web server control. This property is used primarily by control developers.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.HtmlTextWriterTag" /> enumeration values.</returns>
		// Token: 0x170015F5 RID: 5621
		// (get) Token: 0x06004A73 RID: 19059 RVA: 0x0008BA71 File Offset: 0x00089C71
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.Table;
			}
		}

		/// <summary>Gets or sets the cell padding attributes on the table that contains the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in a zone.</summary>
		/// <returns>The number of pixels for the padding between items and their cell boundaries in the table rendered for a zone. The default is 2.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The property is set to a value less than -1.</exception>
		// Token: 0x170015F6 RID: 5622
		// (get) Token: 0x06004A74 RID: 19060 RVA: 0x000F7398 File Offset: 0x000F5598
		// (set) Token: 0x06004A75 RID: 19061 RVA: 0x000F73C1 File Offset: 0x000F55C1
		[DefaultValue(2)]
		[WebCategory("Layout")]
		[WebSysDescription("Zone_Padding")]
		public virtual int Padding
		{
			get
			{
				object obj = this.ViewState["Padding"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 2;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["Padding"] = value;
			}
		}

		// Token: 0x06004A76 RID: 19062 RVA: 0x000F73E8 File Offset: 0x000F55E8
		internal void RenderBodyTableBeginTag(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			int padding = this.Padding;
			if (padding >= 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, padding.ToString(CultureInfo.InvariantCulture));
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			string backImageUrl = this.BackImageUrl;
			if (backImageUrl.Trim().Length > 0)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundImage, "url(" + base.ResolveClientUrl(backImageUrl) + ")");
			}
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "100%");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
		}

		// Token: 0x06004A77 RID: 19063 RVA: 0x000F747F File Offset: 0x000F567F
		internal static void RenderBodyTableEndTag(HtmlTextWriter writer)
		{
			writer.RenderEndTag();
		}

		// Token: 0x06004A78 RID: 19064 RVA: 0x000F7488 File Offset: 0x000F5688
		internal void RenderDesignerRegionBeginTag(HtmlTextWriter writer, Orientation orientation)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			if (orientation == Orientation.Horizontal)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.WhiteSpace, "nowrap");
			}
			writer.AddAttribute(HtmlTextWriterAttribute.DesignerRegion, "0");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, this.Padding.ToString(CultureInfo.InvariantCulture));
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			if (orientation == Orientation.Vertical)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			}
			else
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "100%");
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
		}

		// Token: 0x06004A79 RID: 19065 RVA: 0x000F7529 File Offset: 0x000F5729
		internal static void RenderDesignerRegionEndTag(HtmlTextWriter writer)
		{
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		/// <summary>Gets a value that indicates whether to render client script on a Web Parts page.</summary>
		/// <returns>
		///     <see langword="true" /> if the zone renders client script when the page is in a given display mode; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x170015F7 RID: 5623
		// (get) Token: 0x06004A7A RID: 19066 RVA: 0x000F7540 File Offset: 0x000F5740
		protected internal bool RenderClientScript
		{
			get
			{
				bool flag = false;
				if (base.DesignMode)
				{
					flag = true;
				}
				else if (this.WebPartManager != null)
				{
					flag = this.WebPartManager.RenderClientScript;
				}
				return flag;
			}
		}

		/// <summary>Gets or sets what kind of button is used to represent verbs in a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ButtonType" /> that indicates what kind of button will be visible to represent verbs in the user interface (UI). The default is <see cref="F:System.Web.UI.WebControls.ButtonType.Link" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The property is not set to a <see cref="T:System.Web.UI.WebControls.ButtonType" /> value.</exception>
		// Token: 0x170015F8 RID: 5624
		// (get) Token: 0x06004A7B RID: 19067 RVA: 0x000F7570 File Offset: 0x000F5770
		// (set) Token: 0x06004A7C RID: 19068 RVA: 0x000F7599 File Offset: 0x000F5799
		[DefaultValue(ButtonType.Button)]
		[WebCategory("Appearance")]
		[WebSysDescription("Zone_VerbButtonType")]
		public virtual ButtonType VerbButtonType
		{
			get
			{
				object obj = this.ViewState["VerbButtonType"];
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
				this.ViewState["VerbButtonType"] = value;
			}
		}

		/// <summary>Gets the style attributes for the user interface (UI) verbs associated with Web Parts controls in a zone.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style attributes for the verbs associated with Web Parts controls contained by a zone.</returns>
		// Token: 0x170015F9 RID: 5625
		// (get) Token: 0x06004A7D RID: 19069 RVA: 0x000F75C4 File Offset: 0x000F57C4
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("Zone_VerbStyle")]
		public Style VerbStyle
		{
			get
			{
				if (this._verbStyle == null)
				{
					this._verbStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._verbStyle).TrackViewState();
					}
				}
				return this._verbStyle;
			}
		}

		/// <summary>Returns the actual or effective current <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeType" /> value of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control, given the <see cref="P:System.Web.UI.WebControls.WebParts.WebZone.PartChromeType" /> property of the zone and the current display mode of the Web Parts page.</summary>
		/// <param name="part">A part control within the current zone.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeType" /> value that contains the kind of border that currently frames Web Parts controls contained by a zone. </returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="part" /> is <see langword="null" />.</exception>
		// Token: 0x06004A7E RID: 19070 RVA: 0x000F75F4 File Offset: 0x000F57F4
		public virtual PartChromeType GetEffectiveChromeType(Part part)
		{
			if (part == null)
			{
				throw new ArgumentNullException("part");
			}
			PartChromeType partChromeType = part.ChromeType;
			if (partChromeType == PartChromeType.Default)
			{
				PartChromeType partChromeType2 = this.PartChromeType;
				if (partChromeType2 == PartChromeType.Default)
				{
					partChromeType = PartChromeType.TitleAndBorder;
				}
				else
				{
					partChromeType = partChromeType2;
				}
			}
			return partChromeType;
		}

		/// <summary>Loads previously saved state information for a zone. </summary>
		/// <param name="savedState">The previously saved state.</param>
		/// <exception cref="T:System.ArgumentException">The size of the <paramref name="savedState" /> object does not equal the size of the current view-state object. </exception>
		// Token: 0x06004A7F RID: 19071 RVA: 0x000F762C File Offset: 0x000F582C
		protected override void LoadViewState(object savedState)
		{
			if (savedState == null)
			{
				base.LoadViewState(null);
				return;
			}
			object[] array = (object[])savedState;
			if (array.Length != 9)
			{
				throw new ArgumentException(SR.GetString("ViewState_InvalidViewState"));
			}
			base.LoadViewState(array[0]);
			if (array[1] != null)
			{
				((IStateManager)this.EmptyZoneTextStyle).LoadViewState(array[1]);
			}
			if (array[2] != null)
			{
				((IStateManager)this.FooterStyle).LoadViewState(array[2]);
			}
			if (array[3] != null)
			{
				((IStateManager)this.PartStyle).LoadViewState(array[3]);
			}
			if (array[4] != null)
			{
				((IStateManager)this.PartChromeStyle).LoadViewState(array[4]);
			}
			if (array[5] != null)
			{
				((IStateManager)this.PartTitleStyle).LoadViewState(array[5]);
			}
			if (array[6] != null)
			{
				((IStateManager)this.HeaderStyle).LoadViewState(array[6]);
			}
			if (array[7] != null)
			{
				((IStateManager)this.VerbStyle).LoadViewState(array[7]);
			}
			if (array[8] != null)
			{
				((IStateManager)this.ErrorStyle).LoadViewState(array[8]);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Init" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		/// <exception cref="T:System.InvalidOperationException">The zone control was added at too late of a stage in the page life cycle, or the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" />  is <see langword="null" />.</exception>
		// Token: 0x06004A80 RID: 19072 RVA: 0x000F7704 File Offset: 0x000F5904
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			Page page = this.Page;
			if (page != null)
			{
				if (page.ControlState >= ControlState.Initialized && !base.DesignMode)
				{
					throw new InvalidOperationException(SR.GetString("Zone_AddedTooLate"));
				}
				if (!base.DesignMode)
				{
					this._webPartManager = WebPartManager.GetCurrentWebPartManager(page);
					if (this._webPartManager == null)
					{
						throw new InvalidOperationException(SR.GetString("WebPartManagerRequired"));
					}
					this._webPartManager.RegisterZone(this);
				}
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		/// <exception cref="T:System.InvalidOperationException">A <see cref="T:System.Web.UI.WebControls.WebParts.WebZone" /> control is nested within another zone or within a <see cref="T:System.Web.UI.WebControls.WebParts.Part" /> control.</exception>
		// Token: 0x06004A81 RID: 19073 RVA: 0x000F777C File Offset: 0x000F597C
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			Control parent = this.Parent;
			if (parent != null && (parent is WebZone || parent is Part))
			{
				throw new InvalidOperationException(SR.GetString("Zone_InvalidParent"));
			}
		}

		/// <summary>Renders the opening HTML tag of the zone control to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object. </summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x06004A82 RID: 19074 RVA: 0x000F77BC File Offset: 0x000F59BC
		public override void RenderBeginTag(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			if (!base.DesignMode && this.Page != null && this.Page.Request.Browser.Type == "IE5" && this.Page.Request.Browser.Platform == "MacPPC" && (!base.ControlStyleCreated || base.ControlStyle.Height == Unit.Empty))
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "1px");
			}
			base.RenderBeginTag(writer);
		}

		/// <summary>Renders the entire contents of a zone control between the beginning and ending tags to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object. </summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x06004A83 RID: 19075 RVA: 0x000F7874 File Offset: 0x000F5A74
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			if (this.HasHeader)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				TitleStyle headerStyle = this.HeaderStyle;
				if (!headerStyle.IsEmpty)
				{
					headerStyle.AddAttributesToRender(writer, this);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				this.RenderHeader(writer);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "100%");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			this.RenderBody(writer);
			writer.RenderEndTag();
			writer.RenderEndTag();
			if (this.HasFooter)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				TitleStyle footerStyle = this.FooterStyle;
				if (!footerStyle.IsEmpty)
				{
					footerStyle.AddAttributesToRender(writer, this);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				this.RenderFooter(writer);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
		}

		/// <summary>Overrides rendering for the header of a zone control.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x06004A84 RID: 19076 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void RenderHeader(HtmlTextWriter writer)
		{
		}

		/// <summary>Overrides rendering for the body of a zone control. </summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x06004A85 RID: 19077 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void RenderBody(HtmlTextWriter writer)
		{
		}

		/// <summary>Overrides rendering for the footer of a zone control.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x06004A86 RID: 19078 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void RenderFooter(HtmlTextWriter writer)
		{
		}

		/// <summary>Saves any view-state changes that have occurred after a page was posted back to the server.</summary>
		/// <returns>Returns the zone control's current view state. If no view state is associated with the zone, this method returns <see langword="null" />.</returns>
		// Token: 0x06004A87 RID: 19079 RVA: 0x000F7938 File Offset: 0x000F5B38
		protected override object SaveViewState()
		{
			object[] array = new object[]
			{
				base.SaveViewState(),
				(this._emptyZoneTextStyle != null) ? ((IStateManager)this._emptyZoneTextStyle).SaveViewState() : null,
				(this._footerStyle != null) ? ((IStateManager)this._footerStyle).SaveViewState() : null,
				(this._partStyle != null) ? ((IStateManager)this._partStyle).SaveViewState() : null,
				(this._partChromeStyle != null) ? ((IStateManager)this._partChromeStyle).SaveViewState() : null,
				(this._partTitleStyle != null) ? ((IStateManager)this._partTitleStyle).SaveViewState() : null,
				(this._headerStyle != null) ? ((IStateManager)this._headerStyle).SaveViewState() : null,
				(this._verbStyle != null) ? ((IStateManager)this._verbStyle).SaveViewState() : null,
				(this._errorStyle != null) ? ((IStateManager)this._errorStyle).SaveViewState() : null
			};
			for (int i = 0; i < 9; i++)
			{
				if (array[i] != null)
				{
					return array;
				}
			}
			return null;
		}

		/// <summary>Tracks changes to a zone control's view state.</summary>
		// Token: 0x06004A88 RID: 19080 RVA: 0x000F7A34 File Offset: 0x000F5C34
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this._emptyZoneTextStyle != null)
			{
				((IStateManager)this._emptyZoneTextStyle).TrackViewState();
			}
			if (this._footerStyle != null)
			{
				((IStateManager)this._footerStyle).TrackViewState();
			}
			if (this._partStyle != null)
			{
				((IStateManager)this._partStyle).TrackViewState();
			}
			if (this._partChromeStyle != null)
			{
				((IStateManager)this._partChromeStyle).TrackViewState();
			}
			if (this._partTitleStyle != null)
			{
				((IStateManager)this._partTitleStyle).TrackViewState();
			}
			if (this._headerStyle != null)
			{
				((IStateManager)this._headerStyle).TrackViewState();
			}
			if (this._verbStyle != null)
			{
				((IStateManager)this._verbStyle).TrackViewState();
			}
			if (this._errorStyle != null)
			{
				((IStateManager)this._errorStyle).TrackViewState();
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control associated with a <see cref="T:System.Web.UI.WebControls.WebParts.WebZone" /> control instance on a Web Parts page.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control that is associated with a zone.</returns>
		// Token: 0x170015FA RID: 5626
		// (get) Token: 0x06004A89 RID: 19081 RVA: 0x000F7ADF File Offset: 0x000F5CDF
		protected WebPartManager WebPartManager
		{
			get
			{
				return this._webPartManager;
			}
		}

		// Token: 0x040027FF RID: 10239
		private WebPartManager _webPartManager;

		// Token: 0x04002800 RID: 10240
		private const int baseIndex = 0;

		// Token: 0x04002801 RID: 10241
		private const int emptyZoneTextStyleIndex = 1;

		// Token: 0x04002802 RID: 10242
		private const int footerStyleIndex = 2;

		// Token: 0x04002803 RID: 10243
		private const int partStyleIndex = 3;

		// Token: 0x04002804 RID: 10244
		private const int partChromeStyleIndex = 4;

		// Token: 0x04002805 RID: 10245
		private const int partTitleStyleIndex = 5;

		// Token: 0x04002806 RID: 10246
		private const int headerStyleIndex = 6;

		// Token: 0x04002807 RID: 10247
		private const int verbStyleIndex = 7;

		// Token: 0x04002808 RID: 10248
		private const int errorStyleIndex = 8;

		// Token: 0x04002809 RID: 10249
		private const int viewStateArrayLength = 9;

		// Token: 0x0400280A RID: 10250
		private Style _emptyZoneTextStyle;

		// Token: 0x0400280B RID: 10251
		private TitleStyle _footerStyle;

		// Token: 0x0400280C RID: 10252
		private TableStyle _partStyle;

		// Token: 0x0400280D RID: 10253
		private Style _partChromeStyle;

		// Token: 0x0400280E RID: 10254
		private TitleStyle _partTitleStyle;

		// Token: 0x0400280F RID: 10255
		private TitleStyle _headerStyle;

		// Token: 0x04002810 RID: 10256
		private Style _verbStyle;

		// Token: 0x04002811 RID: 10257
		private Style _errorStyle;
	}
}
