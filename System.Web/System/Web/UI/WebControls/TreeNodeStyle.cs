using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the style of a node in the <see cref="T:System.Web.UI.WebControls.TreeView" /> control.</summary>
	// Token: 0x02000500 RID: 1280
	public sealed class TreeNodeStyle : Style
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> class.</summary>
		// Token: 0x06004015 RID: 16405 RVA: 0x000B7235 File Offset: 0x000B5435
		public TreeNodeStyle()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> class with the specified <see cref="T:System.Web.UI.StateBag" /> object information.</summary>
		/// <param name="bag">A <see cref="T:System.Web.UI.StateBag" /> that stores the style information.</param>
		// Token: 0x06004016 RID: 16406 RVA: 0x000B723D File Offset: 0x000B543D
		public TreeNodeStyle(StateBag bag)
			: base(bag)
		{
		}

		/// <summary>Gets or sets the amount of space between a parent node and a child node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> class is applied.</summary>
		/// <returns>The amount of space, in pixels, that is above and below the child nodes section of a parent node. The default is 0 pixels.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is of type <see cref="F:System.Web.UI.WebControls.UnitType.Percentage" /> or is less than <see langword="0" />.</exception>
		// Token: 0x170012BA RID: 4794
		// (get) Token: 0x06004017 RID: 16407 RVA: 0x000CEDEC File Offset: 0x000CCFEC
		// (set) Token: 0x06004018 RID: 16408 RVA: 0x000CEE18 File Offset: 0x000CD018
		[DefaultValue(typeof(Unit), "")]
		[WebSysDescription("TreeNodeStyle_ChildNodesPadding")]
		[WebCategory("Layout")]
		[NotifyParentProperty(true)]
		public Unit ChildNodesPadding
		{
			get
			{
				if (base.IsSet(524288))
				{
					return (Unit)base.ViewState["ChildNodesPadding"];
				}
				return Unit.Empty;
			}
			set
			{
				if (value.Type == UnitType.Percentage || value.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["ChildNodesPadding"] = value;
				this.SetBit(524288);
			}
		}

		/// <summary>Gets or sets the amount of space to the left and right of the text in the node.</summary>
		/// <returns>The amount of space, in pixels, that is to the left and right of the node's text. The default is 0 pixels.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is of type <see cref="F:System.Web.UI.WebControls.UnitType.Percentage" /> or is less than <see langword="0" />.</exception>
		// Token: 0x170012BB RID: 4795
		// (get) Token: 0x06004019 RID: 16409 RVA: 0x000B7246 File Offset: 0x000B5446
		// (set) Token: 0x0600401A RID: 16410 RVA: 0x000CEE70 File Offset: 0x000CD070
		[DefaultValue(typeof(Unit), "")]
		[WebSysDescription("TreeNodeStyle_HorizontalPadding")]
		[WebCategory("Layout")]
		[NotifyParentProperty(true)]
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

		// Token: 0x170012BC RID: 4796
		// (get) Token: 0x0600401B RID: 16411 RVA: 0x000CEEC5 File Offset: 0x000CD0C5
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

		/// <summary>Gets or sets the URL to an image that is displayed next to the node.</summary>
		/// <returns>The URL to a custom image that is displayed next to the node. The default is an empty string (""), which indicates that the <see cref="P:System.Web.UI.WebControls.TreeNodeStyle.ImageUrl" /> property is not set.</returns>
		/// <exception cref="T:System.ArgumentNullException">The selected value is <see langword="null" />.</exception>
		// Token: 0x170012BD RID: 4797
		// (get) Token: 0x0600401C RID: 16412 RVA: 0x000CEEE1 File Offset: 0x000CD0E1
		// (set) Token: 0x0600401D RID: 16413 RVA: 0x000CEF0B File Offset: 0x000CD10B
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[NotifyParentProperty(true)]
		[UrlProperty]
		[WebCategory("Appearance")]
		[WebSysDescription("TreeNodeStyle_ImageUrl")]
		public string ImageUrl
		{
			get
			{
				if (base.IsSet(1048576))
				{
					return (string)base.ViewState["ImageUrl"];
				}
				return string.Empty;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.ViewState["ImageUrl"] = value;
				this.SetBit(1048576);
			}
		}

		/// <summary>Gets or sets the amount of vertical spacing between the node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> object is applied and its adjacent nodes.</summary>
		/// <returns>The amount of vertical space, in pixels, between the node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> is applied and its adjacent nodes at the same level. The default is 0 pixels.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is of type <see cref="F:System.Web.UI.WebControls.UnitType.Percentage" /> or is less than <see langword="0" />.</exception>
		// Token: 0x170012BE RID: 4798
		// (get) Token: 0x0600401E RID: 16414 RVA: 0x000CEF37 File Offset: 0x000CD137
		// (set) Token: 0x0600401F RID: 16415 RVA: 0x000CEF64 File Offset: 0x000CD164
		[DefaultValue(typeof(Unit), "")]
		[WebSysDescription("TreeNodeStyle_NodeSpacing")]
		[WebCategory("Layout")]
		[NotifyParentProperty(true)]
		public Unit NodeSpacing
		{
			get
			{
				if (base.IsSet(262144))
				{
					return (Unit)base.ViewState["NodeSpacing"];
				}
				return Unit.Empty;
			}
			set
			{
				if (value.Type == UnitType.Percentage || value.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["NodeSpacing"] = value;
				this.SetBit(262144);
			}
		}

		/// <summary>Gets or sets the amount of space above and below the text for a node.</summary>
		/// <returns>The amount of space, in pixels, above and below a node's text. The default is 0 pixels.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is of type <see cref="F:System.Web.UI.WebControls.UnitType.Percentage" /> or is less than <see langword="0" />.</exception>
		// Token: 0x170012BF RID: 4799
		// (get) Token: 0x06004020 RID: 16416 RVA: 0x000B7361 File Offset: 0x000B5561
		// (set) Token: 0x06004021 RID: 16417 RVA: 0x000CEFBC File Offset: 0x000CD1BC
		[DefaultValue(typeof(Unit), "")]
		[WebSysDescription("TreeNodeStyle_VerticalPadding")]
		[WebCategory("Layout")]
		[NotifyParentProperty(true)]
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

		/// <summary>Copies the style properties of the specified <see cref="T:System.Web.UI.WebControls.Style" /> object into the current <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> object.</summary>
		/// <param name="s">The <see cref="T:System.Web.UI.WebControls.Style" /> to copy. </param>
		// Token: 0x06004022 RID: 16418 RVA: 0x000CF014 File Offset: 0x000CD214
		public override void CopyFrom(Style s)
		{
			if (s != null)
			{
				base.CopyFrom(s);
				TreeNodeStyle treeNodeStyle = s as TreeNodeStyle;
				if (treeNodeStyle != null && !treeNodeStyle.IsEmpty)
				{
					if (s.RegisteredCssClass.Length != 0)
					{
						if (treeNodeStyle.IsSet(65536))
						{
							base.ViewState.Remove("VerticalPadding");
							base.ClearBit(65536);
						}
						if (treeNodeStyle.IsSet(131072))
						{
							base.ViewState.Remove("HorizontalPadding");
							base.ClearBit(131072);
						}
					}
					else
					{
						if (treeNodeStyle.IsSet(65536))
						{
							this.VerticalPadding = treeNodeStyle.VerticalPadding;
						}
						if (treeNodeStyle.IsSet(131072))
						{
							this.HorizontalPadding = treeNodeStyle.HorizontalPadding;
						}
					}
					if (treeNodeStyle.IsSet(262144))
					{
						this.NodeSpacing = treeNodeStyle.NodeSpacing;
					}
					if (treeNodeStyle.IsSet(524288))
					{
						this.ChildNodesPadding = treeNodeStyle.ChildNodesPadding;
					}
					if (treeNodeStyle.IsSet(1048576))
					{
						this.ImageUrl = treeNodeStyle.ImageUrl;
					}
				}
			}
		}

		// Token: 0x06004023 RID: 16419 RVA: 0x000CF124 File Offset: 0x000CD324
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
				attributes.Add(HtmlTextWriterStyle.Padding, string.Format(CultureInfo.InvariantCulture, "{0} {1} {0} {1}", new object[]
				{
					this.VerticalPadding.IsEmpty ? Unit.Pixel(0) : this.VerticalPadding,
					this.HorizontalPadding.IsEmpty ? Unit.Pixel(0) : this.HorizontalPadding
				}));
			}
		}

		/// <summary>Combines the style properties of the specified <see cref="T:System.Web.UI.WebControls.Style" /> object with the style properties of the current <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> object.</summary>
		/// <param name="s">The <see cref="T:System.Web.UI.WebControls.Style" /> that will merge with the current node's settings. </param>
		// Token: 0x06004024 RID: 16420 RVA: 0x000CF30C File Offset: 0x000CD50C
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
				TreeNodeStyle treeNodeStyle = s as TreeNodeStyle;
				if (treeNodeStyle != null && !treeNodeStyle.IsEmpty)
				{
					if (s.RegisteredCssClass.Length == 0)
					{
						if (treeNodeStyle.IsSet(65536) && !base.IsSet(65536))
						{
							this.VerticalPadding = treeNodeStyle.VerticalPadding;
						}
						if (treeNodeStyle.IsSet(131072) && !base.IsSet(131072))
						{
							this.HorizontalPadding = treeNodeStyle.HorizontalPadding;
						}
					}
					if (treeNodeStyle.IsSet(262144) && !base.IsSet(262144))
					{
						this.NodeSpacing = treeNodeStyle.NodeSpacing;
					}
					if (treeNodeStyle.IsSet(524288) && !base.IsSet(524288))
					{
						this.ChildNodesPadding = treeNodeStyle.ChildNodesPadding;
					}
					if (treeNodeStyle.IsSet(1048576) && !base.IsSet(1048576))
					{
						this.ImageUrl = treeNodeStyle.ImageUrl;
					}
				}
			}
		}

		/// <summary>Returns the <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> object to its original state.</summary>
		// Token: 0x06004025 RID: 16421 RVA: 0x000CF41C File Offset: 0x000CD61C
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
				base.ViewState.Remove("NodeSpacing");
			}
			if (base.IsSet(524288))
			{
				base.ViewState.Remove("ChildNodesPadding");
			}
			this.ResetCachedStyles();
			base.Reset();
		}

		// Token: 0x06004026 RID: 16422 RVA: 0x000CF4A9 File Offset: 0x000CD6A9
		internal void ResetCachedStyles()
		{
			this._hyperLinkStyle = null;
		}

		// Token: 0x0400246D RID: 9325
		private const int PROP_VPADDING = 65536;

		// Token: 0x0400246E RID: 9326
		private const int PROP_HPADDING = 131072;

		// Token: 0x0400246F RID: 9327
		private const int PROP_NODESPACING = 262144;

		// Token: 0x04002470 RID: 9328
		private const int PROP_CHILDNODESPADDING = 524288;

		// Token: 0x04002471 RID: 9329
		private const int PROP_IMAGEURL = 1048576;

		// Token: 0x04002472 RID: 9330
		private HyperLinkStyle _hyperLinkStyle;
	}
}
