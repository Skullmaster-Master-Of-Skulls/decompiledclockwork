using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the style for the <see cref="T:System.Web.UI.WebControls.Table" /> control and some Web Parts.</summary>
	// Token: 0x020004EF RID: 1263
	public class TableStyle : Style
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.TableStyle" /> class using default values.</summary>
		// Token: 0x06003EEA RID: 16106 RVA: 0x000B7235 File Offset: 0x000B5435
		public TableStyle()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.TableStyle" /> class with the specified state bag information.</summary>
		/// <param name="bag">A <see cref="T:System.Web.UI.StateBag" /> that represents the state bag in which to store style information. </param>
		// Token: 0x06003EEB RID: 16107 RVA: 0x000B723D File Offset: 0x000B543D
		public TableStyle(StateBag bag)
			: base(bag)
		{
		}

		/// <summary>Gets or sets the URL of an image to display in the background of a table control.</summary>
		/// <returns>The URL of an image to display in the background of a table control. The default is <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The URL of the background image was set to <see langword="null" />. </exception>
		// Token: 0x17001259 RID: 4697
		// (get) Token: 0x06003EEC RID: 16108 RVA: 0x000BDE08 File Offset: 0x000BC008
		// (set) Token: 0x06003EED RID: 16109 RVA: 0x000BDE32 File Offset: 0x000BC032
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[UrlProperty]
		[WebSysDescription("TableStyle_BackImageUrl")]
		[NotifyParentProperty(true)]
		public virtual string BackImageUrl
		{
			get
			{
				if (base.IsSet(65536))
				{
					return (string)base.ViewState["BackImageUrl"];
				}
				return string.Empty;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.ViewState["BackImageUrl"] = value;
				this.SetBit(65536);
			}
		}

		/// <summary>Gets or sets the amount of space between the contents of the cell and the cell's border.</summary>
		/// <returns>The distance (in pixels) between the contents of a cell and the cell's border. The default is <see langword="-1" />, which indicates that this property is not set.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified distance is set to a value less than <see langword="-1" />. </exception>
		// Token: 0x1700125A RID: 4698
		// (get) Token: 0x06003EEE RID: 16110 RVA: 0x000CA1C9 File Offset: 0x000C83C9
		// (set) Token: 0x06003EEF RID: 16111 RVA: 0x000CA1EF File Offset: 0x000C83EF
		[WebCategory("Appearance")]
		[DefaultValue(-1)]
		[WebSysDescription("TableStyle_CellPadding")]
		[NotifyParentProperty(true)]
		public virtual int CellPadding
		{
			get
			{
				if (base.IsSet(131072))
				{
					return (int)base.ViewState["CellPadding"];
				}
				return -1;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("TableStyle_InvalidCellPadding"));
				}
				base.ViewState["CellPadding"] = value;
				this.SetBit(131072);
			}
		}

		/// <summary>Gets or sets the distance between table cells.</summary>
		/// <returns>The distance (in pixels) between table cells. The default is <see langword="-1" />, which indicates that this property is not set.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified distance is set to a value less than <see langword="-1" />. </exception>
		// Token: 0x1700125B RID: 4699
		// (get) Token: 0x06003EF0 RID: 16112 RVA: 0x000CA22B File Offset: 0x000C842B
		// (set) Token: 0x06003EF1 RID: 16113 RVA: 0x000CA251 File Offset: 0x000C8451
		[WebCategory("Appearance")]
		[DefaultValue(-1)]
		[WebSysDescription("TableStyle_CellSpacing")]
		[NotifyParentProperty(true)]
		public virtual int CellSpacing
		{
			get
			{
				if (base.IsSet(262144))
				{
					return (int)base.ViewState["CellSpacing"];
				}
				return -1;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("TableStyle_InvalidCellSpacing"));
				}
				base.ViewState["CellSpacing"] = value;
				this.SetBit(262144);
			}
		}

		/// <summary>Gets or sets a value that specifies whether the border between the cells of the table control is displayed.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.GridLines" /> enumeration values. The default is <see langword="Both" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified value is not one of the <see cref="T:System.Web.UI.WebControls.GridLines" /> enumeration values. </exception>
		// Token: 0x1700125C RID: 4700
		// (get) Token: 0x06003EF2 RID: 16114 RVA: 0x000CA28D File Offset: 0x000C848D
		// (set) Token: 0x06003EF3 RID: 16115 RVA: 0x000CA2B3 File Offset: 0x000C84B3
		[WebCategory("Appearance")]
		[DefaultValue(GridLines.None)]
		[WebSysDescription("TableStyle_GridLines")]
		[NotifyParentProperty(true)]
		public virtual GridLines GridLines
		{
			get
			{
				if (base.IsSet(524288))
				{
					return (GridLines)base.ViewState["GridLines"];
				}
				return GridLines.None;
			}
			set
			{
				if (value < GridLines.None || value > GridLines.Both)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["GridLines"] = value;
				this.SetBit(524288);
			}
		}

		/// <summary>Gets or sets the horizontal alignment of the table within its container.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.HorizontalAlign" /> enumeration values. The default is <see langword="NotSet" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified horizontal alignment is not one of the <see cref="T:System.Web.UI.WebControls.HorizontalAlign" /> enumeration values. </exception>
		// Token: 0x1700125D RID: 4701
		// (get) Token: 0x06003EF4 RID: 16116 RVA: 0x000CA2E9 File Offset: 0x000C84E9
		// (set) Token: 0x06003EF5 RID: 16117 RVA: 0x000CA30F File Offset: 0x000C850F
		[WebCategory("Layout")]
		[DefaultValue(HorizontalAlign.NotSet)]
		[WebSysDescription("TableStyle_HorizontalAlign")]
		[NotifyParentProperty(true)]
		public virtual HorizontalAlign HorizontalAlign
		{
			get
			{
				if (base.IsSet(1048576))
				{
					return (HorizontalAlign)base.ViewState["HorizontalAlign"];
				}
				return HorizontalAlign.NotSet;
			}
			set
			{
				if (value < HorizontalAlign.NotSet || value > HorizontalAlign.Justify)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["HorizontalAlign"] = value;
				this.SetBit(1048576);
			}
		}

		/// <summary>Adds information about the background image, cell spacing, cell padding, gridlines, and alignment to the list of attributes to render.</summary>
		/// <param name="writer">The output stream that renders HTML content to the client. </param>
		/// <param name="owner">The control associated with the style. </param>
		// Token: 0x06003EF6 RID: 16118 RVA: 0x000CA348 File Offset: 0x000C8548
		public override void AddAttributesToRender(HtmlTextWriter writer, WebControl owner)
		{
			base.AddAttributesToRender(writer, owner);
			int num = this.CellSpacing;
			if (num >= 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, num.ToString(NumberFormatInfo.InvariantInfo));
				if (num == 0)
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.BorderCollapse, "collapse");
				}
			}
			num = this.CellPadding;
			if (num >= 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, num.ToString(NumberFormatInfo.InvariantInfo));
			}
			HorizontalAlign horizontalAlign = this.HorizontalAlign;
			if (horizontalAlign != HorizontalAlign.NotSet)
			{
				string text = "Justify";
				switch (horizontalAlign)
				{
				case HorizontalAlign.Left:
					text = "Left";
					break;
				case HorizontalAlign.Center:
					text = "Center";
					break;
				case HorizontalAlign.Right:
					text = "Right";
					break;
				case HorizontalAlign.Justify:
					text = "Justify";
					break;
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Align, text);
			}
			GridLines gridLines = this.GridLines;
			if (gridLines != GridLines.None)
			{
				string text2 = string.Empty;
				switch (this.GridLines)
				{
				case GridLines.Horizontal:
					text2 = "rows";
					break;
				case GridLines.Vertical:
					text2 = "cols";
					break;
				case GridLines.Both:
					text2 = "all";
					break;
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Rules, text2);
			}
		}

		/// <summary>Copies non-blank elements from the specified style, overwriting existing style elements if necessary.</summary>
		/// <param name="s">The style to copy. </param>
		// Token: 0x06003EF7 RID: 16119 RVA: 0x000CA44C File Offset: 0x000C864C
		public override void CopyFrom(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				base.CopyFrom(s);
				TableStyle tableStyle = s as TableStyle;
				if (tableStyle != null)
				{
					if (s.RegisteredCssClass.Length != 0)
					{
						if (tableStyle.IsSet(65536))
						{
							base.ViewState.Remove("BackImageUrl");
							base.ClearBit(65536);
						}
					}
					else if (tableStyle.IsSet(65536))
					{
						this.BackImageUrl = tableStyle.BackImageUrl;
					}
					if (tableStyle.IsSet(131072))
					{
						this.CellPadding = tableStyle.CellPadding;
					}
					if (tableStyle.IsSet(262144))
					{
						this.CellSpacing = tableStyle.CellSpacing;
					}
					if (tableStyle.IsSet(524288))
					{
						this.GridLines = tableStyle.GridLines;
					}
					if (tableStyle.IsSet(1048576))
					{
						this.HorizontalAlign = tableStyle.HorizontalAlign;
					}
				}
			}
		}

		/// <summary>Adds the style properties of the <see cref="T:System.Web.UI.WebControls.TableStyle" /> object to the specified <see cref="T:System.Web.UI.CssStyleCollection" /> collection.</summary>
		/// <param name="attributes">The <see cref="T:System.Web.UI.CssStyleCollection" /> to which to add the style properties. </param>
		/// <param name="urlResolver">An object implemented by the <see cref="T:System.Web.UI.IUrlResolutionService" /> that contains the context information for the current location (URL). </param>
		// Token: 0x06003EF8 RID: 16120 RVA: 0x000CA534 File Offset: 0x000C8734
		protected override void FillStyleAttributes(CssStyleCollection attributes, IUrlResolutionService urlResolver)
		{
			base.FillStyleAttributes(attributes, urlResolver);
			string text = this.BackImageUrl;
			if (text.Length != 0)
			{
				if (urlResolver != null)
				{
					text = urlResolver.ResolveClientUrl(text);
				}
				attributes.Add(HtmlTextWriterStyle.BackgroundImage, text);
			}
		}

		/// <summary>Copies non-blank elements from the specified style, but will not overwrite any existing style elements.</summary>
		/// <param name="s">The style to copy. </param>
		// Token: 0x06003EF9 RID: 16121 RVA: 0x000CA56C File Offset: 0x000C876C
		public override void MergeWith(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				if (this.IsEmpty)
				{
					this.CopyFrom(s);
					return;
				}
				base.MergeWith(s);
				TableStyle tableStyle = s as TableStyle;
				if (tableStyle != null)
				{
					if (s.RegisteredCssClass.Length == 0 && tableStyle.IsSet(65536) && !base.IsSet(65536))
					{
						this.BackImageUrl = tableStyle.BackImageUrl;
					}
					if (tableStyle.IsSet(131072) && !base.IsSet(131072))
					{
						this.CellPadding = tableStyle.CellPadding;
					}
					if (tableStyle.IsSet(262144) && !base.IsSet(262144))
					{
						this.CellSpacing = tableStyle.CellSpacing;
					}
					if (tableStyle.IsSet(524288) && !base.IsSet(524288))
					{
						this.GridLines = tableStyle.GridLines;
					}
					if (tableStyle.IsSet(1048576) && !base.IsSet(1048576))
					{
						this.HorizontalAlign = tableStyle.HorizontalAlign;
					}
				}
			}
		}

		/// <summary>Clears any defined style elements of the style.</summary>
		// Token: 0x06003EFA RID: 16122 RVA: 0x000CA67C File Offset: 0x000C887C
		public override void Reset()
		{
			if (base.IsSet(65536))
			{
				base.ViewState.Remove("BackImageUrl");
			}
			if (base.IsSet(131072))
			{
				base.ViewState.Remove("CellPadding");
			}
			if (base.IsSet(262144))
			{
				base.ViewState.Remove("CellSpacing");
			}
			if (base.IsSet(524288))
			{
				base.ViewState.Remove("GridLines");
			}
			if (base.IsSet(1048576))
			{
				base.ViewState.Remove("HorizontalAlign");
			}
			base.Reset();
		}

		// Token: 0x0400241D RID: 9245
		internal const int PROP_BACKIMAGEURL = 65536;

		// Token: 0x0400241E RID: 9246
		internal const int PROP_CELLPADDING = 131072;

		// Token: 0x0400241F RID: 9247
		internal const int PROP_CELLSPACING = 262144;

		// Token: 0x04002420 RID: 9248
		internal const int PROP_GRIDLINES = 524288;

		// Token: 0x04002421 RID: 9249
		internal const int PROP_HORZALIGN = 1048576;
	}
}
