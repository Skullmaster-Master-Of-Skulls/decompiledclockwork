using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Serves as the base class that defines the methods, properties and events common to all controls in the <see cref="N:System.Web.UI.WebControls" /> namespace.</summary>
	// Token: 0x02000513 RID: 1299
	[ParseChildren(true)]
	[PersistChildren(false)]
	[Themeable(true)]
	public class WebControl : Control, IAttributeAccessor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebControl" /> class that represents a <see langword="Span" /> HTML tag.</summary>
		// Token: 0x0600412E RID: 16686 RVA: 0x000D54EA File Offset: 0x000D36EA
		protected WebControl()
			: this(HtmlTextWriterTag.Span)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebControl" /> class using the specified HTML tag.</summary>
		/// <param name="tag">One of the <see cref="T:System.Web.UI.HtmlTextWriterTag" /> values. </param>
		// Token: 0x0600412F RID: 16687 RVA: 0x000D54F4 File Offset: 0x000D36F4
		public WebControl(HtmlTextWriterTag tag)
		{
			this.tagKey = tag;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebControl" /> class using the specified HTML tag.</summary>
		/// <param name="tag">An HTML tag. </param>
		// Token: 0x06004130 RID: 16688 RVA: 0x000D5503 File Offset: 0x000D3703
		protected WebControl(string tag)
		{
			this.tagKey = HtmlTextWriterTag.Unknown;
			this.tagName = tag;
		}

		/// <summary>Gets or sets the access key that allows you to quickly navigate to the Web server control.</summary>
		/// <returns>The access key for quick navigation to the Web server control. The default value is <see cref="F:System.String.Empty" />, which indicates that this property is not set.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified access key is neither <see langword="null" />, <see cref="F:System.String.Empty" /> nor a single character string. </exception>
		// Token: 0x1700130E RID: 4878
		// (get) Token: 0x06004131 RID: 16689 RVA: 0x000D551C File Offset: 0x000D371C
		// (set) Token: 0x06004132 RID: 16690 RVA: 0x000D5557 File Offset: 0x000D3757
		[DefaultValue("")]
		[WebCategory("Accessibility")]
		[WebSysDescription("WebControl_AccessKey")]
		public virtual string AccessKey
		{
			get
			{
				if (this._webControlFlags[4])
				{
					string text = (string)this.ViewState["AccessKey"];
					if (text != null)
					{
						return text;
					}
				}
				return string.Empty;
			}
			set
			{
				if (value != null && value.Length > 1)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("WebControl_InvalidAccessKey"));
				}
				this.ViewState["AccessKey"] = value;
				this._webControlFlags.Set(4);
			}
		}

		/// <summary>Gets the collection of arbitrary attributes (for rendering only) that do not correspond to properties on the control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.AttributeCollection" /> of name and value pairs.</returns>
		// Token: 0x1700130F RID: 4879
		// (get) Token: 0x06004133 RID: 16691 RVA: 0x000D5598 File Offset: 0x000D3798
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("WebControl_Attributes")]
		public AttributeCollection Attributes
		{
			get
			{
				if (this.attrColl == null)
				{
					if (this.attrState == null)
					{
						this.attrState = new StateBag(true);
						if (base.IsTrackingViewState)
						{
							this.attrState.TrackViewState();
						}
					}
					this.attrColl = new AttributeCollection(this.attrState);
				}
				return this.attrColl;
			}
		}

		/// <summary>Gets or sets the background color of the Web server control.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that represents the background color of the control. The default is <see cref="F:System.Drawing.Color.Empty" />, which indicates that this property is not set.</returns>
		// Token: 0x17001310 RID: 4880
		// (get) Token: 0x06004134 RID: 16692 RVA: 0x000D55EB File Offset: 0x000D37EB
		// (set) Token: 0x06004135 RID: 16693 RVA: 0x000D5606 File Offset: 0x000D3806
		[WebCategory("Appearance")]
		[DefaultValue(typeof(Color), "")]
		[WebSysDescription("WebControl_BackColor")]
		[TypeConverter(typeof(WebColorConverter))]
		public virtual Color BackColor
		{
			get
			{
				if (!this.ControlStyleCreated)
				{
					return Color.Empty;
				}
				return this.ControlStyle.BackColor;
			}
			set
			{
				this.ControlStyle.BackColor = value;
			}
		}

		/// <summary>Gets or sets the border color of the Web control.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that represents the border color of the control. The default is <see cref="F:System.Drawing.Color.Empty" />, which indicates that this property is not set.</returns>
		// Token: 0x17001311 RID: 4881
		// (get) Token: 0x06004136 RID: 16694 RVA: 0x000D5614 File Offset: 0x000D3814
		// (set) Token: 0x06004137 RID: 16695 RVA: 0x000D562F File Offset: 0x000D382F
		[WebCategory("Appearance")]
		[DefaultValue(typeof(Color), "")]
		[WebSysDescription("WebControl_BorderColor")]
		[TypeConverter(typeof(WebColorConverter))]
		public virtual Color BorderColor
		{
			get
			{
				if (!this.ControlStyleCreated)
				{
					return Color.Empty;
				}
				return this.ControlStyle.BorderColor;
			}
			set
			{
				this.ControlStyle.BorderColor = value;
			}
		}

		/// <summary>Gets or sets the border width of the Web server control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> that represents the border width of a Web server control. The default value is <see cref="F:System.Web.UI.WebControls.Unit.Empty" />, which indicates that this property is not set.</returns>
		/// <exception cref="T:System.ArgumentException">The specified border width is a negative value. </exception>
		// Token: 0x17001312 RID: 4882
		// (get) Token: 0x06004138 RID: 16696 RVA: 0x000D563D File Offset: 0x000D383D
		// (set) Token: 0x06004139 RID: 16697 RVA: 0x000D5658 File Offset: 0x000D3858
		[WebCategory("Appearance")]
		[DefaultValue(typeof(Unit), "")]
		[WebSysDescription("WebControl_BorderWidth")]
		public virtual Unit BorderWidth
		{
			get
			{
				if (!this.ControlStyleCreated)
				{
					return Unit.Empty;
				}
				return this.ControlStyle.BorderWidth;
			}
			set
			{
				this.ControlStyle.BorderWidth = value;
			}
		}

		/// <summary>Gets or sets the border style of the Web server control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.BorderStyle" /> enumeration values. The default is <see langword="NotSet" />.</returns>
		// Token: 0x17001313 RID: 4883
		// (get) Token: 0x0600413A RID: 16698 RVA: 0x000D5666 File Offset: 0x000D3866
		// (set) Token: 0x0600413B RID: 16699 RVA: 0x000D567D File Offset: 0x000D387D
		[WebCategory("Appearance")]
		[DefaultValue(BorderStyle.NotSet)]
		[WebSysDescription("WebControl_BorderStyle")]
		public virtual BorderStyle BorderStyle
		{
			get
			{
				if (!this.ControlStyleCreated)
				{
					return BorderStyle.NotSet;
				}
				return this.ControlStyle.BorderStyle;
			}
			set
			{
				this.ControlStyle.BorderStyle = value;
			}
		}

		/// <summary>Gets the style of the Web server control. This property is used primarily by control developers.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that encapsulates the appearance properties of the Web server control.</returns>
		// Token: 0x17001314 RID: 4884
		// (get) Token: 0x0600413C RID: 16700 RVA: 0x000D568C File Offset: 0x000D388C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("WebControl_ControlStyle")]
		public Style ControlStyle
		{
			get
			{
				if (this.controlStyle == null)
				{
					this.controlStyle = this.CreateControlStyle();
					if (base.IsTrackingViewState)
					{
						this.controlStyle.TrackViewState();
					}
					if (this._webControlFlags[1])
					{
						this._webControlFlags.Clear(1);
						this.controlStyle.LoadViewState(null);
					}
				}
				return this.controlStyle;
			}
		}

		/// <summary>Gets a value indicating whether a <see cref="T:System.Web.UI.WebControls.Style" /> object has been created for the <see cref="P:System.Web.UI.WebControls.WebControl.ControlStyle" /> property. This property is primarily used by control developers.</summary>
		/// <returns>
		///     <see langword="true" /> if a <see cref="T:System.Web.UI.WebControls.Style" /> object has been created for the <see cref="P:System.Web.UI.WebControls.WebControl.ControlStyle" /> property; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001315 RID: 4885
		// (get) Token: 0x0600413D RID: 16701 RVA: 0x000D56EC File Offset: 0x000D38EC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[WebSysDescription("WebControl_ControlStyleCreated")]
		public bool ControlStyleCreated
		{
			get
			{
				return this.controlStyle != null;
			}
		}

		/// <summary>Gets or sets the Cascading Style Sheet (CSS) class rendered by the Web server control on the client.</summary>
		/// <returns>The CSS class rendered by the Web server control on the client. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17001316 RID: 4886
		// (get) Token: 0x0600413E RID: 16702 RVA: 0x000D56F7 File Offset: 0x000D38F7
		// (set) Token: 0x0600413F RID: 16703 RVA: 0x000D5712 File Offset: 0x000D3912
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("WebControl_CSSClassName")]
		[CssClassProperty]
		public virtual string CssClass
		{
			get
			{
				if (!this.ControlStyleCreated)
				{
					return string.Empty;
				}
				return this.ControlStyle.CssClass;
			}
			set
			{
				this.ControlStyle.CssClass = value;
			}
		}

		/// <summary>Gets or sets the CSS class to apply to the rendered HTML element when the control is disabled.</summary>
		/// <returns>The CSS class that should be applied to the rendered HTML element when the control is disabled. The default value is "aspNetDisabled".</returns>
		// Token: 0x17001317 RID: 4887
		// (get) Token: 0x06004140 RID: 16704 RVA: 0x000D5720 File Offset: 0x000D3920
		// (set) Token: 0x06004141 RID: 16705 RVA: 0x000D5730 File Offset: 0x000D3930
		public static string DisabledCssClass
		{
			get
			{
				return WebControl._disabledCssClass ?? string.Empty;
			}
			set
			{
				WebControl._disabledCssClass = value;
			}
		}

		/// <summary>Gets a collection of text attributes that will be rendered as a style attribute on the outer tag of the Web server control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.CssStyleCollection" /> that contains the HTML style attributes to render on the outer tag of the Web server control.</returns>
		// Token: 0x17001318 RID: 4888
		// (get) Token: 0x06004142 RID: 16706 RVA: 0x000D5738 File Offset: 0x000D3938
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("WebControl_Style")]
		public CssStyleCollection Style
		{
			get
			{
				return this.Attributes.CssStyle;
			}
		}

		/// <summary>Gets or sets a value indicating whether the Web server control is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if control is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001319 RID: 4889
		// (get) Token: 0x06004143 RID: 16707 RVA: 0x000D5745 File Offset: 0x000D3945
		// (set) Token: 0x06004144 RID: 16708 RVA: 0x000D575C File Offset: 0x000D395C
		[Bindable(true)]
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue(true)]
		[WebSysDescription("WebControl_Enabled")]
		public virtual bool Enabled
		{
			get
			{
				return !this.flags[524288];
			}
			set
			{
				bool flag = !this.flags[524288];
				if (flag != value)
				{
					if (!value)
					{
						this.flags.Set(524288);
					}
					else
					{
						this.flags.Clear(524288);
					}
					if (base.IsTrackingViewState)
					{
						this._webControlFlags.Set(2);
					}
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether themes apply to this control.</summary>
		/// <returns>
		///     <see langword="true" /> to use themes; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x1700131A RID: 4890
		// (get) Token: 0x06004145 RID: 16709 RVA: 0x00075AE5 File Offset: 0x00073CE5
		// (set) Token: 0x06004146 RID: 16710 RVA: 0x00075AED File Offset: 0x00073CED
		[Browsable(true)]
		public override bool EnableTheming
		{
			get
			{
				return base.EnableTheming;
			}
			set
			{
				base.EnableTheming = value;
			}
		}

		/// <summary>Gets the font properties associated with the Web server control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.FontInfo" /> that represents the font properties of the Web server control.</returns>
		// Token: 0x1700131B RID: 4891
		// (get) Token: 0x06004147 RID: 16711 RVA: 0x000D57BA File Offset: 0x000D39BA
		[WebCategory("Appearance")]
		[WebSysDescription("WebControl_Font")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		public virtual FontInfo Font
		{
			get
			{
				return this.ControlStyle.Font;
			}
		}

		/// <summary>Gets or sets the foreground color (typically the color of the text) of the Web server control.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that represents the foreground color of the control. The default is <see cref="F:System.Drawing.Color.Empty" />.</returns>
		// Token: 0x1700131C RID: 4892
		// (get) Token: 0x06004148 RID: 16712 RVA: 0x000D57C7 File Offset: 0x000D39C7
		// (set) Token: 0x06004149 RID: 16713 RVA: 0x000D57E2 File Offset: 0x000D39E2
		[WebCategory("Appearance")]
		[DefaultValue(typeof(Color), "")]
		[WebSysDescription("WebControl_ForeColor")]
		[TypeConverter(typeof(WebColorConverter))]
		public virtual Color ForeColor
		{
			get
			{
				if (!this.ControlStyleCreated)
				{
					return Color.Empty;
				}
				return this.ControlStyle.ForeColor;
			}
			set
			{
				this.ControlStyle.ForeColor = value;
			}
		}

		/// <summary>Gets a value indicating whether the control has attributes set.</summary>
		/// <returns>
		///     <see langword="true" /> if the control has attributes set; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700131D RID: 4893
		// (get) Token: 0x0600414A RID: 16714 RVA: 0x000D57F0 File Offset: 0x000D39F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool HasAttributes
		{
			get
			{
				return (this.attrColl != null && this.attrColl.Count > 0) || (this.attrState != null && this.attrState.Count > 0);
			}
		}

		/// <summary>Gets or sets the height of the Web server control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> that represents the height of the control. The default is <see cref="F:System.Web.UI.WebControls.Unit.Empty" />.</returns>
		/// <exception cref="T:System.ArgumentException">The height was set to a negative value.</exception>
		// Token: 0x1700131E RID: 4894
		// (get) Token: 0x0600414B RID: 16715 RVA: 0x000D5822 File Offset: 0x000D3A22
		// (set) Token: 0x0600414C RID: 16716 RVA: 0x000D583D File Offset: 0x000D3A3D
		[WebCategory("Layout")]
		[DefaultValue(typeof(Unit), "")]
		[WebSysDescription("WebControl_Height")]
		public virtual Unit Height
		{
			get
			{
				if (!this.ControlStyleCreated)
				{
					return Unit.Empty;
				}
				return this.ControlStyle.Height;
			}
			set
			{
				this.ControlStyle.Height = value;
			}
		}

		/// <summary>Gets a value indicating whether the control is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.WebControl" /> object is enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700131F RID: 4895
		// (get) Token: 0x0600414D RID: 16717 RVA: 0x000D584C File Offset: 0x000D3A4C
		protected internal bool IsEnabled
		{
			get
			{
				for (Control control = this; control != null; control = control.Parent)
				{
					if (control.flags[524288])
					{
						return false;
					}
				}
				return true;
			}
		}

		/// <summary>Gets a value that indicates whether the control should set the <see langword="disabled" /> attribute of the rendered HTML element to "disabled" when the control's <see cref="P:System.Web.UI.WebControls.WebControl.IsEnabled" /> property is <see langword="false" />.</summary>
		/// <returns>Always <see langword="true" />.</returns>
		// Token: 0x17001320 RID: 4896
		// (get) Token: 0x0600414E RID: 16718 RVA: 0x000097B7 File Offset: 0x000079B7
		[Browsable(false)]
		public virtual bool SupportsDisabledAttribute
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001321 RID: 4897
		// (get) Token: 0x0600414F RID: 16719 RVA: 0x00007722 File Offset: 0x00005922
		internal virtual bool RequiresLegacyRendering
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets or sets the skin to apply to the control.</summary>
		/// <returns>The name of the skin to apply to the control. The default is <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.ArgumentException">The skin specified in the <see cref="P:System.Web.UI.WebControls.WebControl.SkinID" /> property does not exist in the theme.</exception>
		// Token: 0x17001322 RID: 4898
		// (get) Token: 0x06004150 RID: 16720 RVA: 0x000B0E20 File Offset: 0x000AF020
		// (set) Token: 0x06004151 RID: 16721 RVA: 0x000B0E28 File Offset: 0x000AF028
		[Browsable(true)]
		public override string SkinID
		{
			get
			{
				return base.SkinID;
			}
			set
			{
				base.SkinID = value;
			}
		}

		/// <summary>Gets or sets the tab index of the Web server control.</summary>
		/// <returns>The tab index of the Web server control. The default is <see langword="0" />, which indicates that this property is not set.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified tab index is not between -32768 and 32767. </exception>
		// Token: 0x17001323 RID: 4899
		// (get) Token: 0x06004152 RID: 16722 RVA: 0x000D587C File Offset: 0x000D3A7C
		// (set) Token: 0x06004153 RID: 16723 RVA: 0x000D58B4 File Offset: 0x000D3AB4
		[DefaultValue(0)]
		[WebCategory("Accessibility")]
		[WebSysDescription("WebControl_TabIndex")]
		public virtual short TabIndex
		{
			get
			{
				if (this._webControlFlags[16])
				{
					object obj = this.ViewState["TabIndex"];
					if (obj != null)
					{
						return (short)obj;
					}
				}
				return 0;
			}
			set
			{
				this.ViewState["TabIndex"] = value;
				this._webControlFlags.Set(16);
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.HtmlTextWriterTag" /> value that corresponds to this Web server control. This property is used primarily by control developers.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.HtmlTextWriterTag" /> enumeration values.</returns>
		// Token: 0x17001324 RID: 4900
		// (get) Token: 0x06004154 RID: 16724 RVA: 0x000D58D9 File Offset: 0x000D3AD9
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected virtual HtmlTextWriterTag TagKey
		{
			get
			{
				return this.tagKey;
			}
		}

		/// <summary>Gets the name of the control tag. This property is used primarily by control developers.</summary>
		/// <returns>The name of the control tag.</returns>
		// Token: 0x17001325 RID: 4901
		// (get) Token: 0x06004155 RID: 16725 RVA: 0x000D58E4 File Offset: 0x000D3AE4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected virtual string TagName
		{
			get
			{
				if (this.tagName == null && this.TagKey != HtmlTextWriterTag.Unknown)
				{
					this.tagName = Enum.Format(typeof(HtmlTextWriterTag), this.TagKey, "G").ToLower(CultureInfo.InvariantCulture);
				}
				return this.tagName;
			}
		}

		/// <summary>Gets or sets the text displayed when the mouse pointer hovers over the Web server control.</summary>
		/// <returns>The text displayed when the mouse pointer hovers over the Web server control. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17001326 RID: 4902
		// (get) Token: 0x06004156 RID: 16726 RVA: 0x000D5938 File Offset: 0x000D3B38
		// (set) Token: 0x06004157 RID: 16727 RVA: 0x000D5973 File Offset: 0x000D3B73
		[WebCategory("Behavior")]
		[Localizable(true)]
		[DefaultValue("")]
		[WebSysDescription("WebControl_Tooltip")]
		public virtual string ToolTip
		{
			get
			{
				if (this._webControlFlags[8])
				{
					string text = (string)this.ViewState["ToolTip"];
					if (text != null)
					{
						return text;
					}
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ToolTip"] = value;
				this._webControlFlags.Set(8);
			}
		}

		/// <summary>Gets or sets the width of the Web server control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> that represents the width of the control. The default is <see cref="F:System.Web.UI.WebControls.Unit.Empty" />.</returns>
		/// <exception cref="T:System.ArgumentException">The width of the Web server control was set to a negative value. </exception>
		// Token: 0x17001327 RID: 4903
		// (get) Token: 0x06004158 RID: 16728 RVA: 0x000D5992 File Offset: 0x000D3B92
		// (set) Token: 0x06004159 RID: 16729 RVA: 0x000D59AD File Offset: 0x000D3BAD
		[WebCategory("Layout")]
		[DefaultValue(typeof(Unit), "")]
		[WebSysDescription("WebControl_Width")]
		public virtual Unit Width
		{
			get
			{
				if (!this.ControlStyleCreated)
				{
					return Unit.Empty;
				}
				return this.ControlStyle.Width;
			}
			set
			{
				this.ControlStyle.Width = value;
			}
		}

		/// <summary>Adds HTML attributes and styles that need to be rendered to the specified <see cref="T:System.Web.UI.HtmlTextWriterTag" />. This method is used primarily by control developers.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client. </param>
		// Token: 0x0600415A RID: 16730 RVA: 0x000D59BC File Offset: 0x000D3BBC
		protected virtual void AddAttributesToRender(HtmlTextWriter writer)
		{
			if (this.ID != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID);
			}
			if (this._webControlFlags[4])
			{
				string accessKey = this.AccessKey;
				if (accessKey.Length > 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Accesskey, accessKey);
				}
			}
			if (!this.Enabled)
			{
				if (this.SupportsDisabledAttribute)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
				}
				if (this.RenderingCompatibility >= VersionUtil.Framework40 && !string.IsNullOrEmpty(WebControl.DisabledCssClass))
				{
					if (string.IsNullOrEmpty(this.CssClass))
					{
						this.ControlStyle.CssClass = WebControl.DisabledCssClass;
					}
					else
					{
						this.ControlStyle.CssClass = WebControl.DisabledCssClass + " " + this.CssClass;
					}
				}
			}
			if (this._webControlFlags[16])
			{
				int tabIndex = (int)this.TabIndex;
				if (tabIndex != 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, tabIndex.ToString(NumberFormatInfo.InvariantInfo));
				}
			}
			if (this._webControlFlags[8])
			{
				string toolTip = this.ToolTip;
				if (toolTip.Length > 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Title, toolTip);
				}
			}
			if (this.TagKey == HtmlTextWriterTag.Span || this.TagKey == HtmlTextWriterTag.A)
			{
				this.AddDisplayInlineBlockIfNeeded(writer);
			}
			if (this.ControlStyleCreated && !this.ControlStyle.IsEmpty)
			{
				this.ControlStyle.AddAttributesToRender(writer, this);
			}
			if (this.attrState != null)
			{
				AttributeCollection attributes = this.Attributes;
				foreach (object obj in attributes.Keys)
				{
					string text = (string)obj;
					writer.AddAttribute(text, attributes[text]);
				}
			}
		}

		// Token: 0x0600415B RID: 16731 RVA: 0x000D5B54 File Offset: 0x000D3D54
		internal void AddDisplayInlineBlockIfNeeded(HtmlTextWriter writer)
		{
			if ((!this.RequiresLegacyRendering || !base.EnableLegacyRendering) && (this.BorderStyle != BorderStyle.NotSet || !this.BorderWidth.IsEmpty || !this.Height.IsEmpty || !this.Width.IsEmpty))
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "inline-block");
			}
		}

		/// <summary>Copies any nonblank elements of the specified style to the Web control, overwriting any existing style elements of the control. This method is primarily used by control developers.</summary>
		/// <param name="s">A <see cref="T:System.Web.UI.WebControls.Style" /> that represents the style to be copied. </param>
		// Token: 0x0600415C RID: 16732 RVA: 0x000D5BB6 File Offset: 0x000D3DB6
		public void ApplyStyle(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				this.ControlStyle.CopyFrom(s);
			}
		}

		/// <summary>Copies the properties not encapsulated by the <see cref="P:System.Web.UI.WebControls.WebControl.Style" /> object from the specified Web server control to the Web server control that this method is called from. This method is used primarily by control developers.</summary>
		/// <param name="controlSrc">A <see cref="T:System.Web.UI.WebControls.WebControl" /> that represents the source control with properties to be copied to the Web server control that this method is called from. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="controlSrc" /> is <see langword="null" />.</exception>
		// Token: 0x0600415D RID: 16733 RVA: 0x000D5BD0 File Offset: 0x000D3DD0
		public void CopyBaseAttributes(WebControl controlSrc)
		{
			if (controlSrc == null)
			{
				throw new ArgumentNullException("controlSrc");
			}
			if (controlSrc._webControlFlags[4])
			{
				this.AccessKey = controlSrc.AccessKey;
			}
			if (!controlSrc.Enabled)
			{
				this.Enabled = false;
			}
			if (controlSrc._webControlFlags[8])
			{
				this.ToolTip = controlSrc.ToolTip;
			}
			if (controlSrc._webControlFlags[16])
			{
				this.TabIndex = controlSrc.TabIndex;
			}
			if (controlSrc.HasAttributes)
			{
				foreach (object obj in controlSrc.Attributes.Keys)
				{
					string text = (string)obj;
					this.Attributes[text] = controlSrc.Attributes[text];
				}
			}
		}

		/// <summary>Creates the style object that is used internally by the <see cref="T:System.Web.UI.WebControls.WebControl" /> class to implement all style related properties. This method is used primarily by control developers.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that is used to implement all style-related properties of the control.</returns>
		// Token: 0x0600415E RID: 16734 RVA: 0x000D5CB4 File Offset: 0x000D3EB4
		protected virtual Style CreateControlStyle()
		{
			return new Style(this.ViewState);
		}

		/// <summary>Restores view-state information from a previous request that was saved with the <see cref="M:System.Web.UI.WebControls.WebControl.SaveViewState" /> method. </summary>
		/// <param name="savedState">An object that represents the control state to restore. </param>
		// Token: 0x0600415F RID: 16735 RVA: 0x000D5CC4 File Offset: 0x000D3EC4
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				Pair pair = (Pair)savedState;
				base.LoadViewState(pair.First);
				if (this.ControlStyleCreated || this.ViewState["_!SB"] != null)
				{
					this.ControlStyle.LoadViewState(null);
				}
				else
				{
					this._webControlFlags.Set(1);
				}
				if (pair.Second != null)
				{
					if (this.attrState == null)
					{
						this.attrState = new StateBag(true);
						this.attrState.TrackViewState();
					}
					this.attrState.LoadViewState(pair.Second);
				}
			}
			object obj = this.ViewState["Enabled"];
			if (obj != null)
			{
				if (!(bool)obj)
				{
					this.flags.Set(524288);
				}
				else
				{
					this.flags.Clear(524288);
				}
				this._webControlFlags.Set(2);
			}
			if (((IDictionary)this.ViewState).Contains("AccessKey"))
			{
				this._webControlFlags.Set(4);
			}
			if (((IDictionary)this.ViewState).Contains("TabIndex"))
			{
				this._webControlFlags.Set(16);
			}
			if (((IDictionary)this.ViewState).Contains("ToolTip"))
			{
				this._webControlFlags.Set(8);
			}
		}

		/// <summary>Causes the control to track changes to its view state so they can be stored in the object's <see cref="P:System.Web.UI.Control.ViewState" /> property.</summary>
		// Token: 0x06004160 RID: 16736 RVA: 0x000D5DF8 File Offset: 0x000D3FF8
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this.ControlStyleCreated)
			{
				this.ControlStyle.TrackViewState();
			}
			if (this.attrState != null)
			{
				this.attrState.TrackViewState();
			}
		}

		/// <summary>Copies any nonblank elements of the specified style to the Web control, but will not overwrite any existing style elements of the control. This method is used primarily by control developers.</summary>
		/// <param name="s">A <see cref="T:System.Web.UI.WebControls.Style" /> that represents the style to be copied. </param>
		// Token: 0x06004161 RID: 16737 RVA: 0x000D5E26 File Offset: 0x000D4026
		public void MergeStyle(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				this.ControlStyle.MergeWith(s);
			}
		}

		/// <summary>Renders the control to the specified HTML writer.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> object that receives the control content. </param>
		// Token: 0x06004162 RID: 16738 RVA: 0x000D5E3F File Offset: 0x000D403F
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.RenderBeginTag(writer);
			this.RenderContents(writer);
			this.RenderEndTag(writer);
		}

		/// <summary>Renders the HTML opening tag of the control to the specified writer. This method is used primarily by control developers.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client. </param>
		// Token: 0x06004163 RID: 16739 RVA: 0x000D5E58 File Offset: 0x000D4058
		public virtual void RenderBeginTag(HtmlTextWriter writer)
		{
			this.AddAttributesToRender(writer);
			HtmlTextWriterTag htmlTextWriterTag = this.TagKey;
			if (htmlTextWriterTag != HtmlTextWriterTag.Unknown)
			{
				writer.RenderBeginTag(htmlTextWriterTag);
				return;
			}
			writer.RenderBeginTag(this.TagName);
		}

		/// <summary>Renders the HTML closing tag of the control into the specified writer. This method is used primarily by control developers.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client. </param>
		// Token: 0x06004164 RID: 16740 RVA: 0x000D5E8A File Offset: 0x000D408A
		public virtual void RenderEndTag(HtmlTextWriter writer)
		{
			writer.RenderEndTag();
		}

		/// <summary>Renders the contents of the control to the specified writer. This method is used primarily by control developers.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client. </param>
		// Token: 0x06004165 RID: 16741 RVA: 0x000D5E92 File Offset: 0x000D4092
		protected internal virtual void RenderContents(HtmlTextWriter writer)
		{
			base.Render(writer);
		}

		/// <summary>Saves any state that was modified after the <see cref="M:System.Web.UI.WebControls.Style.TrackViewState" /> method was invoked.</summary>
		/// <returns>An object that contains the current view state of the control; otherwise, if there is no view state associated with the control, <see langword="null" />.</returns>
		// Token: 0x06004166 RID: 16742 RVA: 0x000D5E9C File Offset: 0x000D409C
		protected override object SaveViewState()
		{
			Pair pair = null;
			if (this._webControlFlags[2])
			{
				this.ViewState["Enabled"] = !this.flags[524288];
			}
			if (this.ControlStyleCreated)
			{
				this.ControlStyle.SaveViewState();
			}
			object obj = base.SaveViewState();
			object obj2 = null;
			if (this.attrState != null)
			{
				obj2 = this.attrState.SaveViewState();
			}
			if (obj != null || obj2 != null)
			{
				pair = new Pair(obj, obj2);
			}
			return pair;
		}

		/// <summary>Gets an attribute of the Web control with the specified name.</summary>
		/// <param name="name">The name of the attribute.</param>
		/// <returns>The value of the attribute.</returns>
		// Token: 0x06004167 RID: 16743 RVA: 0x000D5F21 File Offset: 0x000D4121
		string IAttributeAccessor.GetAttribute(string name)
		{
			if (this.attrState == null)
			{
				return null;
			}
			return (string)this.attrState[name];
		}

		/// <summary>Sets an attribute of the Web control to the specified name and value.</summary>
		/// <param name="name">The name component of the attribute's name/value pair.</param>
		/// <param name="value">The value component of the attribute's name/value pair.</param>
		// Token: 0x06004168 RID: 16744 RVA: 0x000D5F3E File Offset: 0x000D413E
		void IAttributeAccessor.SetAttribute(string name, string value)
		{
			this.Attributes[name] = value;
		}

		// Token: 0x04002505 RID: 9477
		private static string _disabledCssClass = "aspNetDisabled";

		// Token: 0x04002506 RID: 9478
		private string tagName;

		// Token: 0x04002507 RID: 9479
		private HtmlTextWriterTag tagKey;

		// Token: 0x04002508 RID: 9480
		private AttributeCollection attrColl;

		// Token: 0x04002509 RID: 9481
		private StateBag attrState;

		// Token: 0x0400250A RID: 9482
		private Style controlStyle;

		// Token: 0x0400250B RID: 9483
		private SimpleBitVector32 _webControlFlags;

		// Token: 0x0400250C RID: 9484
		private const int deferStyleLoadViewState = 1;

		// Token: 0x0400250D RID: 9485
		private const int disabledDirty = 2;

		// Token: 0x0400250E RID: 9486
		private const int accessKeySet = 4;

		// Token: 0x0400250F RID: 9487
		private const int toolTipSet = 8;

		// Token: 0x04002510 RID: 9488
		private const int tabIndexSet = 16;
	}
}
