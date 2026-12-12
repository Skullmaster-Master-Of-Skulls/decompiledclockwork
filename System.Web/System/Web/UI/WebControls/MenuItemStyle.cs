using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the style of a menu item in a <see cref="T:System.Web.UI.WebControls.Menu" /> control. This class cannot be inherited.</summary>
	// Token: 0x02000472 RID: 1138
	public sealed class MenuItemStyle : Style
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> class.</summary>
		// Token: 0x0600383C RID: 14396 RVA: 0x000B7235 File Offset: 0x000B5435
		public MenuItemStyle()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> class using the specified state information.</summary>
		/// <param name="bag">A <see cref="T:System.Web.UI.StateBag" /> that represents the state bag in which menu item style information is stored.</param>
		// Token: 0x0600383D RID: 14397 RVA: 0x000B723D File Offset: 0x000B543D
		public MenuItemStyle(StateBag bag)
			: base(bag)
		{
		}

		/// <summary>Gets or sets the amount of space to the left and right of the menu item's text.</summary>
		/// <returns>The amount of space (in pixels) to the left and right of the menu item's text. The default is 0.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is of type <see cref="F:System.Web.UI.WebControls.UnitType.Percentage" />.- or -The selected value is less than <see langword="0" />.</exception>
		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x0600383E RID: 14398 RVA: 0x000B7246 File Offset: 0x000B5446
		// (set) Token: 0x0600383F RID: 14399 RVA: 0x000B7270 File Offset: 0x000B5470
		[DefaultValue(typeof(Unit), "")]
		[WebCategory("Layout")]
		[NotifyParentProperty(true)]
		[WebSysDescription("MenuItemStyle_HorizontalPadding")]
		public Unit HorizontalPadding
		{
			get
			{
				if (base.IsSet(131072))
				{
					return (Unit)base.ViewState["HorizontalPadding"];
				}
				return Unit.Empty;
			}
			set
			{
				if (value.Type == UnitType.Percentage || value.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["HorizontalPadding"] = value;
				this.SetBit(131072);
			}
		}

		// Token: 0x1700107F RID: 4223
		// (get) Token: 0x06003840 RID: 14400 RVA: 0x000B72C5 File Offset: 0x000B54C5
		internal HyperLinkStyle HyperLinkStyle
		{
			get
			{
				if (this._hyperLinkStyle == null)
				{
					this._hyperLinkStyle = new HyperLinkStyle(this);
				}
				return this._hyperLinkStyle;
			}
		}

		/// <summary>Gets or sets the amount of vertical spacing between the menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> object is applied and its adjacent menu items.</summary>
		/// <returns>The amount of vertical spacing (in pixels) between the menu item to which the <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> object is applied and its adjacent menu items. The default is 0.</returns>
		// Token: 0x17001080 RID: 4224
		// (get) Token: 0x06003841 RID: 14401 RVA: 0x000B72E1 File Offset: 0x000B54E1
		// (set) Token: 0x06003842 RID: 14402 RVA: 0x000B730C File Offset: 0x000B550C
		[DefaultValue(typeof(Unit), "")]
		[WebCategory("Layout")]
		[NotifyParentProperty(true)]
		[WebSysDescription("MenuItemStyle_ItemSpacing")]
		public Unit ItemSpacing
		{
			get
			{
				if (base.IsSet(262144))
				{
					return (Unit)base.ViewState["ItemSpacing"];
				}
				return Unit.Empty;
			}
			set
			{
				if (value.Type == UnitType.Percentage || value.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["ItemSpacing"] = value;
				this.SetBit(262144);
			}
		}

		/// <summary>Gets or sets the amount of space above and below a menu item's text.</summary>
		/// <returns>The amount of space (in pixels) above and below a menu item's text. The default is 0.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is of type <see cref="F:System.Web.UI.WebControls.UnitType.Percentage" />.- or -The selected value is less than <see langword="0" />.</exception>
		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x06003843 RID: 14403 RVA: 0x000B7361 File Offset: 0x000B5561
		// (set) Token: 0x06003844 RID: 14404 RVA: 0x000B738C File Offset: 0x000B558C
		[DefaultValue(typeof(Unit), "")]
		[WebCategory("Layout")]
		[NotifyParentProperty(true)]
		[WebSysDescription("MenuItemStyle_VerticalPadding")]
		public Unit VerticalPadding
		{
			get
			{
				if (base.IsSet(65536))
				{
					return (Unit)base.ViewState["VerticalPadding"];
				}
				return Unit.Empty;
			}
			set
			{
				if (value.Type == UnitType.Percentage || value.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["VerticalPadding"] = value;
				this.SetBit(65536);
			}
		}

		/// <summary>Copies the style properties of the specified <see cref="T:System.Web.UI.WebControls.Style" /> object into the current instance of the <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> class.</summary>
		/// <param name="s">The <see cref="T:System.Web.UI.WebControls.Style" /> to copy.</param>
		// Token: 0x06003845 RID: 14405 RVA: 0x000B73E4 File Offset: 0x000B55E4
		public override void CopyFrom(Style s)
		{
			if (s != null)
			{
				base.CopyFrom(s);
				MenuItemStyle menuItemStyle = s as MenuItemStyle;
				if (menuItemStyle != null && !menuItemStyle.IsEmpty)
				{
					if (s.RegisteredCssClass.Length != 0)
					{
						if (menuItemStyle.IsSet(65536))
						{
							base.ViewState.Remove("VerticalPadding");
							base.ClearBit(65536);
						}
						if (menuItemStyle.IsSet(131072))
						{
							base.ViewState.Remove("HorizontalPadding");
							base.ClearBit(131072);
						}
					}
					else
					{
						if (menuItemStyle.IsSet(65536))
						{
							this.VerticalPadding = menuItemStyle.VerticalPadding;
						}
						if (menuItemStyle.IsSet(131072))
						{
							this.HorizontalPadding = menuItemStyle.HorizontalPadding;
						}
					}
					if (menuItemStyle.IsSet(262144))
					{
						this.ItemSpacing = menuItemStyle.ItemSpacing;
					}
				}
			}
		}

		// Token: 0x06003846 RID: 14406 RVA: 0x000B74C0 File Offset: 0x000B56C0
		protected override void FillStyleAttributes(CssStyleCollection attributes, IUrlResolutionService urlResolver)
		{
			StateBag viewState = base.ViewState;
			if (base.IsSet(8))
			{
				Color color = (Color)viewState["BackColor"];
				if (!color.IsEmpty)
				{
					attributes.Add(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(color));
				}
			}
			if (base.IsSet(16))
			{
				Color color = (Color)viewState["BorderColor"];
				if (!color.IsEmpty)
				{
					attributes.Add(HtmlTextWriterStyle.BorderColor, ColorTranslator.ToHtml(color));
				}
			}
			BorderStyle borderStyle = base.BorderStyle;
			Unit borderWidth = base.BorderWidth;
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
			if (base.IsSet(128))
			{
				Unit unit = (Unit)viewState["Height"];
				if (!unit.IsEmpty)
				{
					attributes.Add(HtmlTextWriterStyle.Height, unit.ToString(CultureInfo.InvariantCulture));
				}
			}
			if (base.IsSet(256))
			{
				Unit unit = (Unit)viewState["Width"];
				if (!unit.IsEmpty)
				{
					attributes.Add(HtmlTextWriterStyle.Width, unit.ToString(CultureInfo.InvariantCulture));
				}
			}
			if (!this.HorizontalPadding.IsEmpty || !this.VerticalPadding.IsEmpty)
			{
				Unit unit2 = (this.VerticalPadding.IsEmpty ? Unit.Pixel(0) : this.VerticalPadding);
				Unit unit3 = (this.HorizontalPadding.IsEmpty ? Unit.Pixel(0) : this.HorizontalPadding);
				attributes.Add(HtmlTextWriterStyle.Padding, string.Format(CultureInfo.InvariantCulture, "{0} {1} {0} {1}", new object[]
				{
					unit2.ToString(CultureInfo.InvariantCulture),
					unit3.ToString(CultureInfo.InvariantCulture)
				}));
			}
		}

		/// <summary>Combines the style properties of the specified <see cref="T:System.Web.UI.WebControls.Style" /> object with those of the current instance of the <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> class.</summary>
		/// <param name="s">The <see cref="T:System.Web.UI.WebControls.Style" /> to combine settings with.</param>
		// Token: 0x06003847 RID: 14407 RVA: 0x000B76BC File Offset: 0x000B58BC
		public override void MergeWith(Style s)
		{
			if (s != null)
			{
				if (this.IsEmpty)
				{
					this.CopyFrom(s);
					return;
				}
				base.MergeWith(s);
				MenuItemStyle menuItemStyle = s as MenuItemStyle;
				if (menuItemStyle != null && !menuItemStyle.IsEmpty)
				{
					if (s.RegisteredCssClass.Length == 0)
					{
						if (menuItemStyle.IsSet(65536) && !base.IsSet(65536))
						{
							this.VerticalPadding = menuItemStyle.VerticalPadding;
						}
						if (menuItemStyle.IsSet(131072) && !base.IsSet(131072))
						{
							this.HorizontalPadding = menuItemStyle.HorizontalPadding;
						}
					}
					if (menuItemStyle.IsSet(262144) && !base.IsSet(262144))
					{
						this.ItemSpacing = menuItemStyle.ItemSpacing;
					}
				}
			}
		}

		/// <summary>Returns the current instance of the <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> class to its original state.</summary>
		// Token: 0x06003848 RID: 14408 RVA: 0x000B777C File Offset: 0x000B597C
		public override void Reset()
		{
			if (base.IsSet(65536))
			{
				base.ViewState.Remove("VerticalPadding");
			}
			if (base.IsSet(131072))
			{
				base.ViewState.Remove("HorizontalPadding");
			}
			if (base.IsSet(262144))
			{
				base.ViewState.Remove("ItemSpacing");
			}
			this.ResetCachedStyles();
			base.Reset();
		}

		// Token: 0x06003849 RID: 14409 RVA: 0x000B77EC File Offset: 0x000B59EC
		internal void ResetCachedStyles()
		{
			this._hyperLinkStyle = null;
		}

		// Token: 0x04002276 RID: 8822
		private const int PROP_VPADDING = 65536;

		// Token: 0x04002277 RID: 8823
		private const int PROP_HPADDING = 131072;

		// Token: 0x04002278 RID: 8824
		private const int PROP_ITEMSPACING = 262144;

		// Token: 0x04002279 RID: 8825
		private HyperLinkStyle _hyperLinkStyle;
	}
}
