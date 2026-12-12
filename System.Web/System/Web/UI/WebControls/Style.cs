using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the style of a Web server control.</summary>
	// Token: 0x020004DC RID: 1244
	[ToolboxItem(false)]
	[TypeConverter(typeof(EmptyStringExpandableObjectConverter))]
	public class Style : Component, IStateManager
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Style" /> class using default values.</summary>
		// Token: 0x06003DFC RID: 15868 RVA: 0x000C79F2 File Offset: 0x000C5BF2
		public Style()
			: this(null)
		{
			this.ownStateBag = true;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Style" /> class with the specified state bag information.</summary>
		/// <param name="bag">A <see cref="T:System.Web.UI.StateBag" /> that represents the state bag in which to store style information. </param>
		// Token: 0x06003DFD RID: 15869 RVA: 0x000C7A02 File Offset: 0x000C5C02
		public Style(StateBag bag)
		{
			this.statebag = bag;
			this.marked = false;
			this.setBits = 0;
			GC.SuppressFinalize(this);
		}

		/// <summary>Gets or sets the background color of the Web server control.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that represents the background color of the control. The default is <see cref="F:System.Drawing.Color.Empty" />, which indicates that this property is not set.</returns>
		// Token: 0x17001219 RID: 4633
		// (get) Token: 0x06003DFE RID: 15870 RVA: 0x000C7A25 File Offset: 0x000C5C25
		// (set) Token: 0x06003DFF RID: 15871 RVA: 0x000C7A4B File Offset: 0x000C5C4B
		[WebCategory("Appearance")]
		[DefaultValue(typeof(Color), "")]
		[WebSysDescription("Style_BackColor")]
		[NotifyParentProperty(true)]
		[TypeConverter(typeof(WebColorConverter))]
		public Color BackColor
		{
			get
			{
				if (this.IsSet(8))
				{
					return (Color)this.ViewState["BackColor"];
				}
				return Color.Empty;
			}
			set
			{
				this.ViewState["BackColor"] = value;
				this.SetBit(8);
			}
		}

		/// <summary>Gets or sets the border color of the Web server control.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that represents the border color of the control. The default is <see cref="F:System.Drawing.Color.Empty" />, which indicates that this property is not set.</returns>
		// Token: 0x1700121A RID: 4634
		// (get) Token: 0x06003E00 RID: 15872 RVA: 0x000C7A6A File Offset: 0x000C5C6A
		// (set) Token: 0x06003E01 RID: 15873 RVA: 0x000C7A91 File Offset: 0x000C5C91
		[WebCategory("Appearance")]
		[DefaultValue(typeof(Color), "")]
		[WebSysDescription("Style_BorderColor")]
		[NotifyParentProperty(true)]
		[TypeConverter(typeof(WebColorConverter))]
		public Color BorderColor
		{
			get
			{
				if (this.IsSet(16))
				{
					return (Color)this.ViewState["BorderColor"];
				}
				return Color.Empty;
			}
			set
			{
				this.ViewState["BorderColor"] = value;
				this.SetBit(16);
			}
		}

		/// <summary>Gets or sets the border width of the Web server control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> that represents the border width of a Web server control. The default value is <see cref="F:System.Web.UI.WebControls.Unit.Empty" />, which indicates that this property is not set.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified border width is a negative value. </exception>
		// Token: 0x1700121B RID: 4635
		// (get) Token: 0x06003E02 RID: 15874 RVA: 0x000C7AB1 File Offset: 0x000C5CB1
		// (set) Token: 0x06003E03 RID: 15875 RVA: 0x000C7AD8 File Offset: 0x000C5CD8
		[WebCategory("Appearance")]
		[DefaultValue(typeof(Unit), "")]
		[WebSysDescription("Style_BorderWidth")]
		[NotifyParentProperty(true)]
		public Unit BorderWidth
		{
			get
			{
				if (this.IsSet(32))
				{
					return (Unit)this.ViewState["BorderWidth"];
				}
				return Unit.Empty;
			}
			set
			{
				if (value.Type == UnitType.Percentage || value.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("Style_InvalidBorderWidth"));
				}
				this.ViewState["BorderWidth"] = value;
				this.SetBit(32);
			}
		}

		/// <summary>Gets or sets the border style of the Web server control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.BorderStyle" /> enumeration values. The default is <see langword="NotSet" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is not one of the <see cref="T:System.Web.UI.WebControls.BorderStyle" /> enumeration values.</exception>
		// Token: 0x1700121C RID: 4636
		// (get) Token: 0x06003E04 RID: 15876 RVA: 0x000C7B34 File Offset: 0x000C5D34
		// (set) Token: 0x06003E05 RID: 15877 RVA: 0x000C7B57 File Offset: 0x000C5D57
		[WebCategory("Appearance")]
		[DefaultValue(BorderStyle.NotSet)]
		[WebSysDescription("Style_BorderStyle")]
		[NotifyParentProperty(true)]
		public BorderStyle BorderStyle
		{
			get
			{
				if (this.IsSet(64))
				{
					return (BorderStyle)this.ViewState["BorderStyle"];
				}
				return BorderStyle.NotSet;
			}
			set
			{
				if (value < BorderStyle.NotSet || value > BorderStyle.Outset)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["BorderStyle"] = value;
				this.SetBit(64);
			}
		}

		/// <summary>Gets or sets the cascading style sheet (CSS) class rendered by the Web server control on the client.</summary>
		/// <returns>The CSS class rendered by the Web server control on the client. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x1700121D RID: 4637
		// (get) Token: 0x06003E06 RID: 15878 RVA: 0x000C7B8C File Offset: 0x000C5D8C
		// (set) Token: 0x06003E07 RID: 15879 RVA: 0x000C7BC8 File Offset: 0x000C5DC8
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("Style_CSSClass")]
		[NotifyParentProperty(true)]
		[CssClassProperty]
		public string CssClass
		{
			get
			{
				if (!this.IsSet(2))
				{
					return string.Empty;
				}
				string text = (string)this.ViewState["CssClass"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["CssClass"] = value;
				this.SetBit(2);
			}
		}

		/// <summary>Gets the font properties associated with the Web server control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.FontInfo" /> that represents the font properties of the Web server control.</returns>
		// Token: 0x1700121E RID: 4638
		// (get) Token: 0x06003E08 RID: 15880 RVA: 0x000C7BE2 File Offset: 0x000C5DE2
		[WebCategory("Appearance")]
		[WebSysDescription("Style_Font")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		public FontInfo Font
		{
			get
			{
				if (this.fontInfo == null)
				{
					this.fontInfo = new FontInfo(this);
				}
				return this.fontInfo;
			}
		}

		/// <summary>Gets or sets the foreground color (typically the color of the text) of the Web server control.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that represents the foreground color of the control. The default is <see cref="F:System.Drawing.Color.Empty" />.</returns>
		// Token: 0x1700121F RID: 4639
		// (get) Token: 0x06003E09 RID: 15881 RVA: 0x000C7BFE File Offset: 0x000C5DFE
		// (set) Token: 0x06003E0A RID: 15882 RVA: 0x000C7C24 File Offset: 0x000C5E24
		[WebCategory("Appearance")]
		[DefaultValue(typeof(Color), "")]
		[WebSysDescription("Style_ForeColor")]
		[NotifyParentProperty(true)]
		[TypeConverter(typeof(WebColorConverter))]
		public Color ForeColor
		{
			get
			{
				if (this.IsSet(4))
				{
					return (Color)this.ViewState["ForeColor"];
				}
				return Color.Empty;
			}
			set
			{
				this.ViewState["ForeColor"] = value;
				this.SetBit(4);
			}
		}

		/// <summary>Gets or sets the height of the Web server control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> that represents the height of the Web server control. The default is <see cref="F:System.Web.UI.WebControls.Unit.Empty" />, which indicates that this property is not set.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.WebControls.Unit.Value" /> property of the <see cref="T:System.Web.UI.WebControls.Unit" /> is negative. </exception>
		// Token: 0x17001220 RID: 4640
		// (get) Token: 0x06003E0B RID: 15883 RVA: 0x000C7C43 File Offset: 0x000C5E43
		// (set) Token: 0x06003E0C RID: 15884 RVA: 0x000C7C70 File Offset: 0x000C5E70
		[WebCategory("Layout")]
		[DefaultValue(typeof(Unit), "")]
		[WebSysDescription("Style_Height")]
		[NotifyParentProperty(true)]
		public Unit Height
		{
			get
			{
				if (this.IsSet(128))
				{
					return (Unit)this.ViewState["Height"];
				}
				return Unit.Empty;
			}
			set
			{
				if (value.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("Style_InvalidHeight"));
				}
				this.ViewState["Height"] = value;
				this.SetBit(128);
			}
		}

		/// <summary>A protected property. Gets a value indicating whether any style elements have been defined in the state bag.</summary>
		/// <returns>
		///     <see langword="true" /> if the state bag has no style elements defined; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001221 RID: 4641
		// (get) Token: 0x06003E0D RID: 15885 RVA: 0x000C7CC5 File Offset: 0x000C5EC5
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual bool IsEmpty
		{
			get
			{
				return this.setBits == 0 && this.RegisteredCssClass.Length == 0;
			}
		}

		/// <summary>Returns a value indicating whether any style elements have been defined in the state bag.</summary>
		/// <returns>
		///     <see langword="true" /> if there are style elements defined in the state bag; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001222 RID: 4642
		// (get) Token: 0x06003E0E RID: 15886 RVA: 0x000C7CDF File Offset: 0x000C5EDF
		protected bool IsTrackingViewState
		{
			get
			{
				return this.marked;
			}
		}

		/// <summary>Gets the cascading style sheet (CSS) class that is registered with the control.</summary>
		/// <returns>The CSS class name with which the current instance was registered on the page.</returns>
		// Token: 0x17001223 RID: 4643
		// (get) Token: 0x06003E0F RID: 15887 RVA: 0x000C7CE7 File Offset: 0x000C5EE7
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public string RegisteredCssClass
		{
			get
			{
				if (this.registeredCssClass == null)
				{
					return string.Empty;
				}
				return this.registeredCssClass;
			}
		}

		/// <summary>Gets the state bag that holds the style elements.</summary>
		/// <returns>A state bag that holds the style elements defined in it.</returns>
		// Token: 0x17001224 RID: 4644
		// (get) Token: 0x06003E10 RID: 15888 RVA: 0x000C7CFD File Offset: 0x000C5EFD
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected internal StateBag ViewState
		{
			get
			{
				if (this.statebag == null)
				{
					this.statebag = new StateBag(false);
					if (this.IsTrackingViewState)
					{
						this.statebag.TrackViewState();
					}
				}
				return this.statebag;
			}
		}

		/// <summary>Gets or sets the width of the Web server control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> that represents the width of the Web server control. The default is <see cref="F:System.Web.UI.WebControls.Unit.Empty" />, which indicates that this property is not set.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.WebControls.Unit.Value" /> property of the <see cref="T:System.Web.UI.WebControls.Unit" /> is negative. </exception>
		// Token: 0x17001225 RID: 4645
		// (get) Token: 0x06003E11 RID: 15889 RVA: 0x000C7D2C File Offset: 0x000C5F2C
		// (set) Token: 0x06003E12 RID: 15890 RVA: 0x000C7D58 File Offset: 0x000C5F58
		[WebCategory("Layout")]
		[DefaultValue(typeof(Unit), "")]
		[WebSysDescription("Style_Width")]
		[NotifyParentProperty(true)]
		public Unit Width
		{
			get
			{
				if (this.IsSet(256))
				{
					return (Unit)this.ViewState["Width"];
				}
				return Unit.Empty;
			}
			set
			{
				if (value.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("Style_InvalidWidth"));
				}
				this.ViewState["Width"] = value;
				this.SetBit(256);
			}
		}

		/// <summary>Adds HTML attributes and styles that need to be rendered to the specified <see cref="T:System.Web.UI.HtmlTextWriter" />. This method is primarily used by control developers.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client. </param>
		// Token: 0x06003E13 RID: 15891 RVA: 0x000C7DAD File Offset: 0x000C5FAD
		public void AddAttributesToRender(HtmlTextWriter writer)
		{
			this.AddAttributesToRender(writer, null);
		}

		/// <summary>Adds HTML attributes and styles that need to be rendered to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> and Web server control. This method is primarily used by control developers.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client. </param>
		/// <param name="owner">A <see cref="T:System.Web.UI.WebControls.WebControl" /> or <see cref="T:System.Web.UI.WebControls.WebControl" /> derived object that represents the Web server control associated with the <see cref="T:System.Web.UI.WebControls.Style" />. </param>
		// Token: 0x06003E14 RID: 15892 RVA: 0x000C7DB8 File Offset: 0x000C5FB8
		public virtual void AddAttributesToRender(HtmlTextWriter writer, WebControl owner)
		{
			string text = string.Empty;
			bool flag = true;
			if (this.IsSet(2))
			{
				text = (string)this.ViewState["CssClass"];
				if (text == null)
				{
					text = string.Empty;
				}
			}
			if (!string.IsNullOrEmpty(this.registeredCssClass))
			{
				flag = false;
				if (text.Length != 0)
				{
					text = text + " " + this.registeredCssClass;
				}
				else
				{
					text = this.registeredCssClass;
				}
			}
			if (text.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, text);
			}
			if (flag)
			{
				CssStyleCollection styleAttributes = this.GetStyleAttributes(owner);
				styleAttributes.Render(writer);
			}
		}

		// Token: 0x06003E15 RID: 15893 RVA: 0x000C7E4B File Offset: 0x000C604B
		internal void ClearBit(int bit)
		{
			this.setBits &= ~bit;
		}

		/// <summary>Duplicates the style properties of the specified <see cref="T:System.Web.UI.WebControls.Style" /> into the instance of the <see cref="T:System.Web.UI.WebControls.Style" /> class that this method is called from.</summary>
		/// <param name="s">A <see cref="T:System.Web.UI.WebControls.Style" /> that represents the style to copy. </param>
		/// <exception cref="T:System.InvalidOperationException">
		///         <see cref="P:System.Web.UI.WebControls.Style.RegisteredCssClass" /> has been set.</exception>
		// Token: 0x06003E16 RID: 15894 RVA: 0x000C7E5C File Offset: 0x000C605C
		public virtual void CopyFrom(Style s)
		{
			if (this.RegisteredCssClass.Length != 0)
			{
				throw new InvalidOperationException(SR.GetString("Style_RegisteredStylesAreReadOnly"));
			}
			if (s != null && !s.IsEmpty)
			{
				this.Font.CopyFrom(s.Font);
				if (s.IsSet(2))
				{
					this.CssClass = s.CssClass;
				}
				if (s.RegisteredCssClass.Length != 0)
				{
					if (this.IsSet(2))
					{
						this.CssClass = this.CssClass + " " + s.RegisteredCssClass;
					}
					else
					{
						this.CssClass = s.RegisteredCssClass;
					}
					if (s.IsSet(8) && s.BackColor != Color.Empty)
					{
						this.ViewState.Remove("BackColor");
						this.ClearBit(8);
					}
					if (s.IsSet(4) && s.ForeColor != Color.Empty)
					{
						this.ViewState.Remove("ForeColor");
						this.ClearBit(4);
					}
					if (s.IsSet(16) && s.BorderColor != Color.Empty)
					{
						this.ViewState.Remove("BorderColor");
						this.ClearBit(16);
					}
					if (s.IsSet(32) && s.BorderWidth != Unit.Empty)
					{
						this.ViewState.Remove("BorderWidth");
						this.ClearBit(32);
					}
					if (s.IsSet(64))
					{
						this.ViewState.Remove("BorderStyle");
						this.ClearBit(64);
					}
					if (s.IsSet(128) && s.Height != Unit.Empty)
					{
						this.ViewState.Remove("Height");
						this.ClearBit(128);
					}
					if (s.IsSet(256) && s.Width != Unit.Empty)
					{
						this.ViewState.Remove("Width");
						this.ClearBit(256);
						return;
					}
				}
				else
				{
					if (s.IsSet(8) && s.BackColor != Color.Empty)
					{
						this.BackColor = s.BackColor;
					}
					if (s.IsSet(4) && s.ForeColor != Color.Empty)
					{
						this.ForeColor = s.ForeColor;
					}
					if (s.IsSet(16) && s.BorderColor != Color.Empty)
					{
						this.BorderColor = s.BorderColor;
					}
					if (s.IsSet(32) && s.BorderWidth != Unit.Empty)
					{
						this.BorderWidth = s.BorderWidth;
					}
					if (s.IsSet(64))
					{
						this.BorderStyle = s.BorderStyle;
					}
					if (s.IsSet(128) && s.Height != Unit.Empty)
					{
						this.Height = s.Height;
					}
					if (s.IsSet(256) && s.Width != Unit.Empty)
					{
						this.Width = s.Width;
					}
				}
			}
		}

		/// <summary>Adds the specified object's style properties to a <see cref="T:System.Web.UI.CssStyleCollection" /> object.</summary>
		/// <param name="attributes">The <see cref="T:System.Web.UI.CssStyleCollection" /> object to which to add the style properties. </param>
		/// <param name="urlResolver">A <see cref="T:System.Web.UI.IUrlResolutionService" /> -implemented object that contains the context information for the current location (URL). </param>
		// Token: 0x06003E17 RID: 15895 RVA: 0x000C8174 File Offset: 0x000C6374
		protected virtual void FillStyleAttributes(CssStyleCollection attributes, IUrlResolutionService urlResolver)
		{
			StateBag viewState = this.ViewState;
			if (this.IsSet(4))
			{
				Color color = (Color)viewState["ForeColor"];
				if (!color.IsEmpty)
				{
					attributes.Add(HtmlTextWriterStyle.Color, ColorTranslator.ToHtml(color));
				}
			}
			if (this.IsSet(8))
			{
				Color color = (Color)viewState["BackColor"];
				if (!color.IsEmpty)
				{
					attributes.Add(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(color));
				}
			}
			if (this.IsSet(16))
			{
				Color color = (Color)viewState["BorderColor"];
				if (!color.IsEmpty)
				{
					attributes.Add(HtmlTextWriterStyle.BorderColor, ColorTranslator.ToHtml(color));
				}
			}
			BorderStyle borderStyle = this.BorderStyle;
			Unit borderWidth = this.BorderWidth;
			if (!borderWidth.IsEmpty)
			{
				attributes.Add(HtmlTextWriterStyle.BorderWidth, borderWidth.ToString(CultureInfo.InvariantCulture));
				if (borderStyle == BorderStyle.NotSet)
				{
					if (borderWidth.Value != 0.0)
					{
						attributes.Add(HtmlTextWriterStyle.BorderStyle, "solid");
					}
				}
				else
				{
					attributes.Add(HtmlTextWriterStyle.BorderStyle, Style.borderStyles[(int)borderStyle]);
				}
			}
			else if (borderStyle != BorderStyle.NotSet)
			{
				attributes.Add(HtmlTextWriterStyle.BorderStyle, Style.borderStyles[(int)borderStyle]);
			}
			FontInfo font = this.Font;
			string[] names = font.Names;
			if (names.Length != 0)
			{
				attributes.Add(HtmlTextWriterStyle.FontFamily, Style.FormatStringArray(names, ','));
			}
			FontUnit size = font.Size;
			if (!size.IsEmpty)
			{
				attributes.Add(HtmlTextWriterStyle.FontSize, size.ToString(CultureInfo.InvariantCulture));
			}
			if (this.IsSet(2048))
			{
				if (font.Bold)
				{
					attributes.Add(HtmlTextWriterStyle.FontWeight, "bold");
				}
				else
				{
					attributes.Add(HtmlTextWriterStyle.FontWeight, "normal");
				}
			}
			if (this.IsSet(4096))
			{
				if (font.Italic)
				{
					attributes.Add(HtmlTextWriterStyle.FontStyle, "italic");
				}
				else
				{
					attributes.Add(HtmlTextWriterStyle.FontStyle, "normal");
				}
			}
			string text = string.Empty;
			if (font.Underline)
			{
				text = "underline";
			}
			if (font.Overline)
			{
				text += " overline";
			}
			if (font.Strikeout)
			{
				text += " line-through";
			}
			if (text.Length > 0)
			{
				attributes.Add(HtmlTextWriterStyle.TextDecoration, text);
			}
			else if (this.IsSet(8192) || this.IsSet(16384) || this.IsSet(32768))
			{
				attributes.Add(HtmlTextWriterStyle.TextDecoration, "none");
			}
			if (this.IsSet(128))
			{
				Unit unit = (Unit)viewState["Height"];
				if (!unit.IsEmpty)
				{
					attributes.Add(HtmlTextWriterStyle.Height, unit.ToString(CultureInfo.InvariantCulture));
				}
			}
			if (this.IsSet(256))
			{
				Unit unit = (Unit)viewState["Width"];
				if (!unit.IsEmpty)
				{
					attributes.Add(HtmlTextWriterStyle.Width, unit.ToString(CultureInfo.InvariantCulture));
				}
			}
		}

		// Token: 0x06003E18 RID: 15896 RVA: 0x000C8440 File Offset: 0x000C6640
		private static string FormatStringArray(string[] array, char delimiter)
		{
			int num = array.Length;
			if (num == 1)
			{
				return array[0];
			}
			if (num == 0)
			{
				return string.Empty;
			}
			return string.Join(delimiter.ToString(CultureInfo.InvariantCulture), array);
		}

		/// <summary>Retrieves the <see cref="T:System.Web.UI.CssStyleCollection" /> object for the specified <see cref="T:System.Web.UI.IUrlResolutionService" />-implemented object.</summary>
		/// <param name="urlResolver">A <see cref="T:System.Web.UI.IUrlResolutionService" />-implemented object that contains the context information for the current location (URL). </param>
		/// <returns>A <see cref="T:System.Web.UI.CssStyleCollection" /> object.</returns>
		// Token: 0x06003E19 RID: 15897 RVA: 0x000C8474 File Offset: 0x000C6674
		public CssStyleCollection GetStyleAttributes(IUrlResolutionService urlResolver)
		{
			CssStyleCollection cssStyleCollection = new CssStyleCollection();
			this.FillStyleAttributes(cssStyleCollection, urlResolver);
			return cssStyleCollection;
		}

		// Token: 0x06003E1A RID: 15898 RVA: 0x000C8490 File Offset: 0x000C6690
		internal bool IsSet(int propKey)
		{
			return (this.setBits & propKey) != 0;
		}

		/// <summary>Loads the previously saved state.</summary>
		/// <param name="state">The previously saved state. </param>
		// Token: 0x06003E1B RID: 15899 RVA: 0x000C84A0 File Offset: 0x000C66A0
		protected internal void LoadViewState(object state)
		{
			if (state != null && this.ownStateBag)
			{
				this.ViewState.LoadViewState(state);
			}
			if (this.statebag != null)
			{
				object obj = this.ViewState["_!SB"];
				if (obj != null)
				{
					this.markedBits = (int)obj;
					this.setBits |= this.markedBits;
				}
			}
		}

		/// <summary>A protected method. Marks the beginning for tracking state changes on the control. Any changes made after tracking has begun will be tracked and saved as part of the control view state.</summary>
		// Token: 0x06003E1C RID: 15900 RVA: 0x000C84FF File Offset: 0x000C66FF
		protected internal virtual void TrackViewState()
		{
			if (this.ownStateBag)
			{
				this.ViewState.TrackViewState();
			}
			this.marked = true;
		}

		/// <summary>Combines the style properties of the specified <see cref="T:System.Web.UI.WebControls.Style" /> with the instance of the <see cref="T:System.Web.UI.WebControls.Style" /> class that this method is called from.</summary>
		/// <param name="s">A <see cref="T:System.Web.UI.WebControls.Style" /> that represents the style to combine. </param>
		/// <exception cref="T:System.InvalidOperationException">
		///         <see cref="P:System.Web.UI.WebControls.Style.RegisteredCssClass" /> has been set.</exception>
		// Token: 0x06003E1D RID: 15901 RVA: 0x000C851C File Offset: 0x000C671C
		public virtual void MergeWith(Style s)
		{
			if (this.RegisteredCssClass.Length != 0)
			{
				throw new InvalidOperationException(SR.GetString("Style_RegisteredStylesAreReadOnly"));
			}
			if (s == null || s.IsEmpty)
			{
				return;
			}
			if (this.IsEmpty)
			{
				this.CopyFrom(s);
				return;
			}
			this.Font.MergeWith(s.Font);
			if (s.IsSet(2) && !this.IsSet(2))
			{
				this.CssClass = s.CssClass;
			}
			if (s.RegisteredCssClass.Length == 0)
			{
				if (s.IsSet(8) && (!this.IsSet(8) || this.BackColor == Color.Empty))
				{
					this.BackColor = s.BackColor;
				}
				if (s.IsSet(4) && (!this.IsSet(4) || this.ForeColor == Color.Empty))
				{
					this.ForeColor = s.ForeColor;
				}
				if (s.IsSet(16) && (!this.IsSet(16) || this.BorderColor == Color.Empty))
				{
					this.BorderColor = s.BorderColor;
				}
				if (s.IsSet(32) && (!this.IsSet(32) || this.BorderWidth == Unit.Empty))
				{
					this.BorderWidth = s.BorderWidth;
				}
				if (s.IsSet(64) && !this.IsSet(64))
				{
					this.BorderStyle = s.BorderStyle;
				}
				if (s.IsSet(128) && (!this.IsSet(128) || this.Height == Unit.Empty))
				{
					this.Height = s.Height;
				}
				if (s.IsSet(256) && (!this.IsSet(256) || this.Width == Unit.Empty))
				{
					this.Width = s.Width;
					return;
				}
			}
			else
			{
				if (this.IsSet(2))
				{
					this.CssClass = this.CssClass + " " + s.RegisteredCssClass;
					return;
				}
				this.CssClass = s.RegisteredCssClass;
			}
		}

		/// <summary>Removes any defined style elements from the state bag.</summary>
		// Token: 0x06003E1E RID: 15902 RVA: 0x000C8728 File Offset: 0x000C6928
		public virtual void Reset()
		{
			if (this.statebag != null)
			{
				if (this.IsSet(2))
				{
					this.ViewState.Remove("CssClass");
				}
				if (this.IsSet(8))
				{
					this.ViewState.Remove("BackColor");
				}
				if (this.IsSet(4))
				{
					this.ViewState.Remove("ForeColor");
				}
				if (this.IsSet(16))
				{
					this.ViewState.Remove("BorderColor");
				}
				if (this.IsSet(32))
				{
					this.ViewState.Remove("BorderWidth");
				}
				if (this.IsSet(64))
				{
					this.ViewState.Remove("BorderStyle");
				}
				if (this.IsSet(128))
				{
					this.ViewState.Remove("Height");
				}
				if (this.IsSet(256))
				{
					this.ViewState.Remove("Width");
				}
				this.Font.Reset();
				this.ViewState.Remove("_!SB");
				this.markedBits = 0;
			}
			this.setBits = 0;
		}

		/// <summary>A protected method. Saves any state that has been modified after the <see cref="M:System.Web.UI.WebControls.Style.TrackViewState" /> method was invoked.</summary>
		/// <returns>An object that represents the saved state. The default is <see langword="null" />.</returns>
		// Token: 0x06003E1F RID: 15903 RVA: 0x000C883C File Offset: 0x000C6A3C
		protected internal virtual object SaveViewState()
		{
			if (this.statebag != null)
			{
				if (this.markedBits != 0)
				{
					this.ViewState["_!SB"] = this.markedBits;
				}
				if (this.ownStateBag)
				{
					return this.ViewState.SaveViewState();
				}
			}
			return null;
		}

		/// <summary>A protected internal method. Sets an internal bitmask field that indicates the style properties that are stored in the state bag.</summary>
		/// <param name="bit">A bitmask value.</param>
		// Token: 0x06003E20 RID: 15904 RVA: 0x000C8889 File Offset: 0x000C6A89
		protected internal virtual void SetBit(int bit)
		{
			this.setBits |= bit;
			if (this.IsTrackingViewState)
			{
				this.markedBits |= bit;
			}
		}

		/// <summary>Marks the <see cref="T:System.Web.UI.WebControls.Style" /> so that its state will be recorded in view state.</summary>
		// Token: 0x06003E21 RID: 15905 RVA: 0x000C88AF File Offset: 0x000C6AAF
		public void SetDirty()
		{
			this.ViewState.SetDirty(true);
			this.markedBits = this.setBits;
		}

		// Token: 0x06003E22 RID: 15906 RVA: 0x000C88C9 File Offset: 0x000C6AC9
		internal void SetRegisteredCssClass(string cssClass)
		{
			this.registeredCssClass = cssClass;
		}

		/// <summary>Gets a value that indicates whether a server control is tracking its view state changes.</summary>
		/// <returns>
		///     <see langword="true" /> if there are style elements defined in the view state bag; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001226 RID: 4646
		// (get) Token: 0x06003E23 RID: 15907 RVA: 0x000C88D2 File Offset: 0x000C6AD2
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState;
			}
		}

		/// <summary>Loads the previously saved state.</summary>
		/// <param name="state">The previously saved state.</param>
		// Token: 0x06003E24 RID: 15908 RVA: 0x000C88DA File Offset: 0x000C6ADA
		void IStateManager.LoadViewState(object state)
		{
			this.LoadViewState(state);
		}

		/// <summary>Starts tracking state changes.</summary>
		// Token: 0x06003E25 RID: 15909 RVA: 0x000C88E3 File Offset: 0x000C6AE3
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		/// <summary>Returns the object containing state changes.</summary>
		/// <returns>An object that represents the saved state. The default is <see langword="null" />.</returns>
		// Token: 0x06003E26 RID: 15910 RVA: 0x000C88EB File Offset: 0x000C6AEB
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x040023E9 RID: 9193
		internal const int UNUSED = 1;

		// Token: 0x040023EA RID: 9194
		internal const int PROP_CSSCLASS = 2;

		// Token: 0x040023EB RID: 9195
		internal const int PROP_FORECOLOR = 4;

		// Token: 0x040023EC RID: 9196
		internal const int PROP_BACKCOLOR = 8;

		// Token: 0x040023ED RID: 9197
		internal const int PROP_BORDERCOLOR = 16;

		// Token: 0x040023EE RID: 9198
		internal const int PROP_BORDERWIDTH = 32;

		// Token: 0x040023EF RID: 9199
		internal const int PROP_BORDERSTYLE = 64;

		// Token: 0x040023F0 RID: 9200
		internal const int PROP_HEIGHT = 128;

		// Token: 0x040023F1 RID: 9201
		internal const int PROP_WIDTH = 256;

		// Token: 0x040023F2 RID: 9202
		internal const int PROP_FONT_NAMES = 512;

		// Token: 0x040023F3 RID: 9203
		internal const int PROP_FONT_SIZE = 1024;

		// Token: 0x040023F4 RID: 9204
		internal const int PROP_FONT_BOLD = 2048;

		// Token: 0x040023F5 RID: 9205
		internal const int PROP_FONT_ITALIC = 4096;

		// Token: 0x040023F6 RID: 9206
		internal const int PROP_FONT_UNDERLINE = 8192;

		// Token: 0x040023F7 RID: 9207
		internal const int PROP_FONT_OVERLINE = 16384;

		// Token: 0x040023F8 RID: 9208
		internal const int PROP_FONT_STRIKEOUT = 32768;

		// Token: 0x040023F9 RID: 9209
		internal const string SetBitsKey = "_!SB";

		// Token: 0x040023FA RID: 9210
		private StateBag statebag;

		// Token: 0x040023FB RID: 9211
		private FontInfo fontInfo;

		// Token: 0x040023FC RID: 9212
		private string registeredCssClass;

		// Token: 0x040023FD RID: 9213
		private bool ownStateBag;

		// Token: 0x040023FE RID: 9214
		private bool marked;

		// Token: 0x040023FF RID: 9215
		private int setBits;

		// Token: 0x04002400 RID: 9216
		private int markedBits;

		// Token: 0x04002401 RID: 9217
		internal static readonly string[] borderStyles = new string[] { "NotSet", "None", "Dotted", "Dashed", "Solid", "Double", "Groove", "Ridge", "Inset", "Outset" };
	}
}
