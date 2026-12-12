using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Displays a set of text or image hyperlinks that enable users to more easily navigate a Web site, while taking a minimal amount of page space.</summary>
	// Token: 0x020004CD RID: 1229
	[Designer("System.Web.UI.Design.WebControls.SiteMapPathDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class SiteMapPath : CompositeControl
	{
		/// <summary>Gets the style used for the display text for the current node.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.Style" /> that contains the style settings for the display text for the current node of the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control.</returns>
		// Token: 0x170011CB RID: 4555
		// (get) Token: 0x06003CF0 RID: 15600 RVA: 0x000C4C70 File Offset: 0x000C2E70
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("SiteMapPath_CurrentNodeStyle")]
		public Style CurrentNodeStyle
		{
			get
			{
				if (this._currentNodeStyle == null)
				{
					this._currentNodeStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._currentNodeStyle).TrackViewState();
					}
				}
				return this._currentNodeStyle;
			}
		}

		/// <summary>Gets or sets a control template to use for the node of a site navigation path that represents the currently displayed page.</summary>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> object that implements the <see cref="M:System.Web.UI.ITemplate.InstantiateIn(System.Web.UI.Control)" /> method, to render custom content for the navigation path node that represents the currently displayed page.</returns>
		// Token: 0x170011CC RID: 4556
		// (get) Token: 0x06003CF1 RID: 15601 RVA: 0x000C4C9E File Offset: 0x000C2E9E
		// (set) Token: 0x06003CF2 RID: 15602 RVA: 0x000C4CA6 File Offset: 0x000C2EA6
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(SiteMapNodeItem))]
		[WebSysDescription("SiteMapPath_CurrentNodeTemplate")]
		public virtual ITemplate CurrentNodeTemplate
		{
			get
			{
				return this._currentNodeTemplate;
			}
			set
			{
				this._currentNodeTemplate = value;
			}
		}

		/// <summary>Gets the style used for the display text for all nodes in the site navigation path.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.Style" /> that contains the style settings for the display text in the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control.</returns>
		// Token: 0x170011CD RID: 4557
		// (get) Token: 0x06003CF3 RID: 15603 RVA: 0x000C4CAF File Offset: 0x000C2EAF
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("SiteMapPath_NodeStyle")]
		public Style NodeStyle
		{
			get
			{
				if (this._nodeStyle == null)
				{
					this._nodeStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._nodeStyle).TrackViewState();
					}
				}
				return this._nodeStyle;
			}
		}

		/// <summary>Gets or sets a control template to use for all functional nodes of a site navigation path.</summary>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> object that implements the <see cref="M:System.Web.UI.ITemplate.InstantiateIn(System.Web.UI.Control)" /> method, to render custom content for each node of a navigation path.</returns>
		// Token: 0x170011CE RID: 4558
		// (get) Token: 0x06003CF4 RID: 15604 RVA: 0x000C4CDD File Offset: 0x000C2EDD
		// (set) Token: 0x06003CF5 RID: 15605 RVA: 0x000C4CE5 File Offset: 0x000C2EE5
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(SiteMapNodeItem))]
		[WebSysDescription("SiteMapPath_NodeTemplate")]
		public virtual ITemplate NodeTemplate
		{
			get
			{
				return this._nodeTemplate;
			}
			set
			{
				this._nodeTemplate = value;
			}
		}

		/// <summary>Gets or sets the number of levels of parent nodes the control displays, relative to the currently displayed node.</summary>
		/// <returns>An integer that specifies the number of levels of parent nodes displayed, relative to the current context node. The default value is -1, which indicates no restriction on the number of parent levels that the control displays.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value for <see cref="P:System.Web.UI.WebControls.SiteMapPath.ParentLevelsDisplayed" /> is less than -1.</exception>
		// Token: 0x170011CF RID: 4559
		// (get) Token: 0x06003CF6 RID: 15606 RVA: 0x000C4CF0 File Offset: 0x000C2EF0
		// (set) Token: 0x06003CF7 RID: 15607 RVA: 0x000C4D19 File Offset: 0x000C2F19
		[DefaultValue(-1)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("SiteMapPath_ParentLevelsDisplayed")]
		public virtual int ParentLevelsDisplayed
		{
			get
			{
				object obj = this.ViewState["ParentLevelsDisplayed"];
				if (obj == null)
				{
					return -1;
				}
				return (int)obj;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["ParentLevelsDisplayed"] = value;
			}
		}

		/// <summary>Gets or sets the order that the navigation path nodes are rendered in.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.PathDirection" /> that indicates the hierarchical order that navigation nodes are rendered in. The default is <see cref="F:System.Web.UI.WebControls.PathDirection.RootToCurrent" />, which indicates that the nodes are rendered in hierarchical order from the top-most node to the current node, from left to right.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value for <see cref="P:System.Web.UI.WebControls.SiteMapPath.PathDirection" /> is not one of the base <see cref="T:System.Web.UI.WebControls.PathDirection" /> enumerations. </exception>
		// Token: 0x170011D0 RID: 4560
		// (get) Token: 0x06003CF8 RID: 15608 RVA: 0x000C4D40 File Offset: 0x000C2F40
		// (set) Token: 0x06003CF9 RID: 15609 RVA: 0x000C4D69 File Offset: 0x000C2F69
		[DefaultValue(PathDirection.RootToCurrent)]
		[WebCategory("Appearance")]
		[WebSysDescription("SiteMapPath_PathDirection")]
		public virtual PathDirection PathDirection
		{
			get
			{
				object obj = this.ViewState["PathDirection"];
				if (obj == null)
				{
					return PathDirection.RootToCurrent;
				}
				return (PathDirection)obj;
			}
			set
			{
				if (value < PathDirection.RootToCurrent || value > PathDirection.CurrentToRoot)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["PathDirection"] = value;
			}
		}

		/// <summary>Gets or sets the string that delimits <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> nodes in the rendered navigation path.</summary>
		/// <returns>A string that represents the delimiter for the nodes in a navigation path. The default is " &gt; ", which is a character pointing from left to right, and corresponds to the default <see cref="T:System.Web.UI.WebControls.PathDirection" />, which is set to <see cref="F:System.Web.UI.WebControls.PathDirection.RootToCurrent" />.</returns>
		// Token: 0x170011D1 RID: 4561
		// (get) Token: 0x06003CFA RID: 15610 RVA: 0x000C4D94 File Offset: 0x000C2F94
		// (set) Token: 0x06003CFB RID: 15611 RVA: 0x000C4DC1 File Offset: 0x000C2FC1
		[DefaultValue(" > ")]
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDescription("SiteMapPath_PathSeparator")]
		public virtual string PathSeparator
		{
			get
			{
				string text = (string)this.ViewState["PathSeparator"];
				if (text == null)
				{
					return " > ";
				}
				return text;
			}
			set
			{
				this.ViewState["PathSeparator"] = value;
			}
		}

		/// <summary>Gets the style used for the <see cref="P:System.Web.UI.WebControls.SiteMapPath.PathSeparator" /> string.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.Style" /> that contains the style settings of the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control's <see cref="P:System.Web.UI.WebControls.SiteMapPath.PathSeparator" /> text.</returns>
		// Token: 0x170011D2 RID: 4562
		// (get) Token: 0x06003CFC RID: 15612 RVA: 0x000C4DD4 File Offset: 0x000C2FD4
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("SiteMapPath_PathSeparatorStyle")]
		public Style PathSeparatorStyle
		{
			get
			{
				if (this._pathSeparatorStyle == null)
				{
					this._pathSeparatorStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._pathSeparatorStyle).TrackViewState();
					}
				}
				return this._pathSeparatorStyle;
			}
		}

		/// <summary>Gets or sets a control template to use for the path delimiter of a site navigation path.</summary>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> object that implements the <see cref="M:System.Web.UI.ITemplate.InstantiateIn(System.Web.UI.Control)" /> method, to render custom content for the path delimiter of a navigation path.</returns>
		// Token: 0x170011D3 RID: 4563
		// (get) Token: 0x06003CFD RID: 15613 RVA: 0x000C4E02 File Offset: 0x000C3002
		// (set) Token: 0x06003CFE RID: 15614 RVA: 0x000C4E0A File Offset: 0x000C300A
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(SiteMapNodeItem))]
		[WebSysDescription("SiteMapPath_PathSeparatorTemplate")]
		public virtual ITemplate PathSeparatorTemplate
		{
			get
			{
				return this._pathSeparatorTemplate;
			}
			set
			{
				this._pathSeparatorTemplate = value;
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Web.SiteMapProvider" /> that is associated with the Web server control.</summary>
		/// <returns>A <see cref="T:System.Web.SiteMapProvider" /> instance that is associated with the control. If no provider is explicitly set, the default site map provider is used.</returns>
		/// <exception cref="T:System.Web.HttpException">The provider named by the <see cref="P:System.Web.UI.WebControls.SiteMapDataSource.SiteMapProvider" /> property is not available.- or -There is no default provider configured for the site.</exception>
		// Token: 0x170011D4 RID: 4564
		// (get) Token: 0x06003CFF RID: 15615 RVA: 0x000C4E14 File Offset: 0x000C3014
		// (set) Token: 0x06003D00 RID: 15616 RVA: 0x000C4EAB File Offset: 0x000C30AB
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("SiteMapPath_Provider")]
		public SiteMapProvider Provider
		{
			get
			{
				if (this._provider != null || base.DesignMode)
				{
					return this._provider;
				}
				if (string.IsNullOrEmpty(this.SiteMapProvider))
				{
					this._provider = SiteMap.Provider;
					if (this._provider == null)
					{
						throw new HttpException(SR.GetString("SiteMapDataSource_DefaultProviderNotFound"));
					}
				}
				else
				{
					this._provider = SiteMap.Providers[this.SiteMapProvider];
					if (this._provider == null)
					{
						throw new HttpException(SR.GetString("SiteMapDataSource_ProviderNotFound", new object[] { this.SiteMapProvider }));
					}
				}
				return this._provider;
			}
			set
			{
				this._provider = value;
			}
		}

		/// <summary>Indicates whether the site navigation node that represents the currently displayed page is rendered as a hyperlink.</summary>
		/// <returns>
		///     <see langword="true" /> if the node that represents the current page is rendered as a hyperlink; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x170011D5 RID: 4565
		// (get) Token: 0x06003D01 RID: 15617 RVA: 0x000C4EB4 File Offset: 0x000C30B4
		// (set) Token: 0x06003D02 RID: 15618 RVA: 0x000C4EDD File Offset: 0x000C30DD
		[DefaultValue(false)]
		[WebCategory("Appearance")]
		[WebSysDescription("SiteMapPath_RenderCurrentNodeAsLink")]
		public virtual bool RenderCurrentNodeAsLink
		{
			get
			{
				object obj = this.ViewState["RenderCurrentNodeAsLink"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["RenderCurrentNodeAsLink"] = value;
			}
		}

		/// <summary>Gets the style for the root node display text.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.Style" /> that contains the style settings for the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control root node display text.</returns>
		// Token: 0x170011D6 RID: 4566
		// (get) Token: 0x06003D03 RID: 15619 RVA: 0x000C4EF5 File Offset: 0x000C30F5
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[WebSysDescription("SiteMapPath_RootNodeStyle")]
		public Style RootNodeStyle
		{
			get
			{
				if (this._rootNodeStyle == null)
				{
					this._rootNodeStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._rootNodeStyle).TrackViewState();
					}
				}
				return this._rootNodeStyle;
			}
		}

		/// <summary>Gets or sets a control template to use for the root node of a site navigation path.</summary>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> object that implements the <see cref="M:System.Web.UI.ITemplate.InstantiateIn(System.Web.UI.Control)" /> method, to render custom content for the root node of a navigation path.</returns>
		// Token: 0x170011D7 RID: 4567
		// (get) Token: 0x06003D04 RID: 15620 RVA: 0x000C4F23 File Offset: 0x000C3123
		// (set) Token: 0x06003D05 RID: 15621 RVA: 0x000C4F2B File Offset: 0x000C312B
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(SiteMapNodeItem))]
		[WebSysDescription("SiteMapPath_RootNodeTemplate")]
		public virtual ITemplate RootNodeTemplate
		{
			get
			{
				return this._rootNodeTemplate;
			}
			set
			{
				this._rootNodeTemplate = value;
			}
		}

		/// <summary>Gets or sets a value that is used to render alternate text for screen readers to skip the control's content.</summary>
		/// <returns>A string that the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control renders as alternate text with an invisible image, as a hint to screen readers. The default value is "Skip Navigation Links". </returns>
		// Token: 0x170011D8 RID: 4568
		// (get) Token: 0x06003D06 RID: 15622 RVA: 0x000C4F34 File Offset: 0x000C3134
		// (set) Token: 0x06003D07 RID: 15623 RVA: 0x000B218E File Offset: 0x000B038E
		[Localizable(true)]
		[WebCategory("Accessibility")]
		[WebSysDefaultValue("SiteMapPath_Default_SkipToContentText")]
		[WebSysDescription("SiteMapPath_SkipToContentText")]
		public virtual string SkipLinkText
		{
			get
			{
				string text = this.ViewState["SkipLinkText"] as string;
				if (text != null)
				{
					return text;
				}
				return SR.GetString("SiteMapPath_Default_SkipToContentText");
			}
			set
			{
				this.ViewState["SkipLinkText"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control writes an additional hyperlink attribute for hyperlinked navigation nodes. Depending on client support, when a mouse hovers over a hyperlink that has the additional attribute set, a ToolTip is displayed.</summary>
		/// <returns>
		///     <see langword="true" /> if alternate text should be written for hyperlinked navigation nodes; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x170011D9 RID: 4569
		// (get) Token: 0x06003D08 RID: 15624 RVA: 0x000C4F68 File Offset: 0x000C3168
		// (set) Token: 0x06003D09 RID: 15625 RVA: 0x000C4F91 File Offset: 0x000C3191
		[DefaultValue(true)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("SiteMapPath_ShowToolTips")]
		public virtual bool ShowToolTips
		{
			get
			{
				object obj = this.ViewState["ShowToolTips"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["ShowToolTips"] = value;
			}
		}

		/// <summary>Gets or sets the name of the <see cref="T:System.Web.SiteMapProvider" /> used to render the site navigation control.</summary>
		/// <returns>The name of a <see cref="T:System.Web.SiteMapProvider" /> that defines the navigation structure for the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> to display. All available providers are contained in the <see cref="P:System.Web.SiteMap.Providers" /> collection, and can be enumerated and retrieved by name using the <see cref="P:System.Web.SiteMapProviderCollection.Item(System.String)" /> property.</returns>
		// Token: 0x170011DA RID: 4570
		// (get) Token: 0x06003D0A RID: 15626 RVA: 0x000C4FAC File Offset: 0x000C31AC
		// (set) Token: 0x06003D0B RID: 15627 RVA: 0x000C4FD9 File Offset: 0x000C31D9
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("SiteMapPath_SiteMapProvider")]
		public virtual string SiteMapProvider
		{
			get
			{
				string text = this.ViewState["SiteMapProvider"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["SiteMapProvider"] = value;
				this._provider = null;
			}
		}

		/// <summary>Occurs when a <see cref="T:System.Web.UI.WebControls.SiteMapNodeItem" /> is created by the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> and is associated with its corresponding <see cref="T:System.Web.SiteMapNode" />. This event is raised by the <see cref="M:System.Web.UI.WebControls.SiteMapPath.OnItemCreated(System.Web.UI.WebControls.SiteMapNodeItemEventArgs)" /> method.</summary>
		// Token: 0x140000E9 RID: 233
		// (add) Token: 0x06003D0C RID: 15628 RVA: 0x000C4FF3 File Offset: 0x000C31F3
		// (remove) Token: 0x06003D0D RID: 15629 RVA: 0x000C5006 File Offset: 0x000C3206
		[WebCategory("Action")]
		[WebSysDescription("DataControls_OnItemCreated")]
		public event SiteMapNodeItemEventHandler ItemCreated
		{
			add
			{
				base.Events.AddHandler(SiteMapPath._eventItemCreated, value);
			}
			remove
			{
				base.Events.RemoveHandler(SiteMapPath._eventItemCreated, value);
			}
		}

		/// <summary>Occurs after a <see cref="T:System.Web.UI.WebControls.SiteMapNodeItem" /> has been bound to its underlying <see cref="T:System.Web.SiteMapNode" /> data by the <see cref="T:System.Web.UI.WebControls.SiteMapPath" />. This event is raised by the <see cref="M:System.Web.UI.WebControls.SiteMapPath.OnItemDataBound(System.Web.UI.WebControls.SiteMapNodeItemEventArgs)" /> method.</summary>
		// Token: 0x140000EA RID: 234
		// (add) Token: 0x06003D0E RID: 15630 RVA: 0x000C5019 File Offset: 0x000C3219
		// (remove) Token: 0x06003D0F RID: 15631 RVA: 0x000C502C File Offset: 0x000C322C
		[WebCategory("Action")]
		[WebSysDescription("SiteMapPath_OnItemDataBound")]
		public event SiteMapNodeItemEventHandler ItemDataBound
		{
			add
			{
				base.Events.AddHandler(SiteMapPath._eventItemDataBound, value);
			}
			remove
			{
				base.Events.RemoveHandler(SiteMapPath._eventItemDataBound, value);
			}
		}

		/// <summary>Clears the current child controls collection, and rebuilds it by calling the <see cref="M:System.Web.UI.WebControls.SiteMapPath.CreateControlHierarchy" /> method.</summary>
		// Token: 0x06003D10 RID: 15632 RVA: 0x000C503F File Offset: 0x000C323F
		protected internal override void CreateChildControls()
		{
			this.Controls.Clear();
			this.CreateControlHierarchy();
			base.ClearChildState();
		}

		/// <summary>Examines the site map structure provided by the <see cref="P:System.Web.UI.WebControls.SiteMapPath.SiteMapProvider" /> and builds a child controls collection based on the styles and templates defined for the functional nodes.</summary>
		/// <exception cref="T:System.Web.HttpException">No <see cref="P:System.Web.UI.WebControls.SiteMapPath.SiteMapProvider" /> is available to the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control. </exception>
		// Token: 0x06003D11 RID: 15633 RVA: 0x000C5058 File Offset: 0x000C3258
		protected virtual void CreateControlHierarchy()
		{
			if (this.Provider == null)
			{
				return;
			}
			int num = 0;
			this.CreateMergedStyles();
			SiteMapNode currentNodeAndHintAncestorNodes = this.Provider.GetCurrentNodeAndHintAncestorNodes(-1);
			if (currentNodeAndHintAncestorNodes != null)
			{
				SiteMapNode parentNode = currentNodeAndHintAncestorNodes.ParentNode;
				if (parentNode != null)
				{
					this.CreateControlHierarchyRecursive(ref num, parentNode, this.ParentLevelsDisplayed);
				}
				this.CreateItem(num++, SiteMapNodeItemType.Current, currentNodeAndHintAncestorNodes);
			}
		}

		// Token: 0x06003D12 RID: 15634 RVA: 0x000C50B0 File Offset: 0x000C32B0
		private void CreateControlHierarchyRecursive(ref int index, SiteMapNode node, int parentLevels)
		{
			if (parentLevels == 0)
			{
				return;
			}
			SiteMapNode parentNode = node.ParentNode;
			if (parentNode != null)
			{
				this.CreateControlHierarchyRecursive(ref index, parentNode, parentLevels - 1);
				int num = index;
				index = num + 1;
				this.CreateItem(num, SiteMapNodeItemType.Parent, node);
			}
			else
			{
				int num = index;
				index = num + 1;
				this.CreateItem(num, SiteMapNodeItemType.Root, node);
			}
			this.CreateItem(index, SiteMapNodeItemType.PathSeparator, null);
		}

		// Token: 0x06003D13 RID: 15635 RVA: 0x000C5108 File Offset: 0x000C3308
		private SiteMapNodeItem CreateItem(int itemIndex, SiteMapNodeItemType itemType, SiteMapNode node)
		{
			SiteMapNodeItem siteMapNodeItem = new SiteMapNodeItem(itemIndex, itemType);
			int num = ((this.PathDirection == PathDirection.CurrentToRoot) ? 0 : (-1));
			SiteMapNodeItemEventArgs e = new SiteMapNodeItemEventArgs(siteMapNodeItem);
			siteMapNodeItem.SiteMapNode = node;
			this.InitializeItem(siteMapNodeItem);
			this.OnItemCreated(e);
			this.Controls.AddAt(num, siteMapNodeItem);
			siteMapNodeItem.DataBind();
			this.OnItemDataBound(e);
			siteMapNodeItem.SiteMapNode = null;
			siteMapNodeItem.EnableViewState = false;
			return siteMapNodeItem;
		}

		// Token: 0x06003D14 RID: 15636 RVA: 0x000C5170 File Offset: 0x000C3370
		private void CopyStyle(Style toStyle, Style fromStyle)
		{
			if (fromStyle != null && fromStyle.IsSet(8192))
			{
				toStyle.Font.Underline = fromStyle.Font.Underline;
			}
			toStyle.CopyFrom(fromStyle);
		}

		// Token: 0x06003D15 RID: 15637 RVA: 0x000C51A0 File Offset: 0x000C33A0
		private void CreateMergedStyles()
		{
			this._mergedCurrentNodeStyle = new Style();
			this.CopyStyle(this._mergedCurrentNodeStyle, this._nodeStyle);
			this.CopyStyle(this._mergedCurrentNodeStyle, this._currentNodeStyle);
			this._mergedRootNodeStyle = new Style();
			this.CopyStyle(this._mergedRootNodeStyle, this._nodeStyle);
			this.CopyStyle(this._mergedRootNodeStyle, this._rootNodeStyle);
		}

		/// <summary>Binds a data source to the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control and its child controls.</summary>
		// Token: 0x06003D16 RID: 15638 RVA: 0x000C520B File Offset: 0x000C340B
		public override void DataBind()
		{
			this.OnDataBinding(EventArgs.Empty);
		}

		/// <summary>Populates a <see cref="T:System.Web.UI.WebControls.SiteMapNodeItem" />, which is a Web server control that represents a <see cref="T:System.Web.SiteMapNode" />, with a set of child controls based on the node's function and the specified templates and styles for the node.</summary>
		/// <param name="item">The <see cref="T:System.Web.UI.WebControls.SiteMapNodeItem" /> to initialize. </param>
		// Token: 0x06003D17 RID: 15639 RVA: 0x000C5218 File Offset: 0x000C3418
		protected virtual void InitializeItem(SiteMapNodeItem item)
		{
			ITemplate template = null;
			Style style = null;
			SiteMapNodeItemType itemType = item.ItemType;
			SiteMapNode siteMapNode = item.SiteMapNode;
			switch (itemType)
			{
			case SiteMapNodeItemType.Root:
				template = ((this.RootNodeTemplate != null) ? this.RootNodeTemplate : this.NodeTemplate);
				style = this._mergedRootNodeStyle;
				break;
			case SiteMapNodeItemType.Parent:
				template = this.NodeTemplate;
				style = this._nodeStyle;
				break;
			case SiteMapNodeItemType.Current:
				template = ((this.CurrentNodeTemplate != null) ? this.CurrentNodeTemplate : this.NodeTemplate);
				style = this._mergedCurrentNodeStyle;
				break;
			case SiteMapNodeItemType.PathSeparator:
				template = this.PathSeparatorTemplate;
				style = this._pathSeparatorStyle;
				break;
			}
			if (template != null)
			{
				template.InstantiateIn(item);
				item.ApplyStyle(style);
				return;
			}
			if (itemType == SiteMapNodeItemType.PathSeparator)
			{
				Literal literal = new Literal();
				literal.Mode = LiteralMode.Encode;
				literal.Text = this.PathSeparator;
				item.Controls.Add(literal);
				item.ApplyStyle(style);
				return;
			}
			if (itemType == SiteMapNodeItemType.Current && !this.RenderCurrentNodeAsLink)
			{
				Literal literal2 = new Literal();
				literal2.Mode = LiteralMode.Encode;
				literal2.Text = siteMapNode.Title;
				item.Controls.Add(literal2);
				item.ApplyStyle(style);
				return;
			}
			HyperLink hyperLink = new HyperLink();
			if (style != null && style.IsSet(8192))
			{
				hyperLink.Font.Underline = style.Font.Underline;
			}
			hyperLink.EnableTheming = false;
			hyperLink.Enabled = this.Enabled;
			if (siteMapNode.Url.StartsWith("\\\\", StringComparison.Ordinal))
			{
				hyperLink.NavigateUrl = base.ResolveClientUrl(HttpUtility.UrlPathEncode(siteMapNode.Url));
			}
			else
			{
				hyperLink.NavigateUrl = ((this.Context != null) ? this.Context.Response.ApplyAppPathModifier(base.ResolveClientUrl(HttpUtility.UrlPathEncode(siteMapNode.Url))) : siteMapNode.Url);
			}
			hyperLink.Text = HttpUtility.HtmlEncode(siteMapNode.Title);
			if (this.ShowToolTips)
			{
				hyperLink.ToolTip = siteMapNode.Description;
			}
			item.Controls.Add(hyperLink);
			hyperLink.ApplyStyle(style);
		}

		/// <summary>Restores view-state information from a previous request that was saved with the <see cref="M:System.Web.UI.WebControls.SiteMapPath.SaveViewState" /> method.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that represents the control state to be restored. </param>
		// Token: 0x06003D18 RID: 15640 RVA: 0x000C5418 File Offset: 0x000C3618
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				object[] array = (object[])savedState;
				base.LoadViewState(array[0]);
				if (array[1] != null)
				{
					((IStateManager)this.CurrentNodeStyle).LoadViewState(array[1]);
				}
				if (array[2] != null)
				{
					((IStateManager)this.NodeStyle).LoadViewState(array[2]);
				}
				if (array[3] != null)
				{
					((IStateManager)this.RootNodeStyle).LoadViewState(array[3]);
				}
				if (array[4] != null)
				{
					((IStateManager)this.PathSeparatorStyle).LoadViewState(array[4]);
					return;
				}
			}
			else
			{
				base.LoadViewState(null);
			}
		}

		/// <summary>Overrides the <see cref="M:System.Web.UI.Control.OnDataBinding(System.EventArgs)" /> method of the <see cref="T:System.Web.UI.WebControls.CompositeControl" /> class and raises the <see cref="E:System.Web.UI.Control.DataBinding" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains event data. </param>
		// Token: 0x06003D19 RID: 15641 RVA: 0x000C548C File Offset: 0x000C368C
		protected override void OnDataBinding(EventArgs e)
		{
			base.OnDataBinding(e);
			this.Controls.Clear();
			base.ClearChildState();
			this.CreateControlHierarchy();
			base.ChildControlsCreated = true;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.SiteMapPath.ItemCreated" /> event of the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.SiteMapNodeItemEventArgs" /> that contains event data. </param>
		// Token: 0x06003D1A RID: 15642 RVA: 0x000C54B4 File Offset: 0x000C36B4
		protected virtual void OnItemCreated(SiteMapNodeItemEventArgs e)
		{
			SiteMapNodeItemEventHandler siteMapNodeItemEventHandler = (SiteMapNodeItemEventHandler)base.Events[SiteMapPath._eventItemCreated];
			if (siteMapNodeItemEventHandler != null)
			{
				siteMapNodeItemEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.SiteMapPath.ItemDataBound" /> event of the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.SiteMapNodeItemEventArgs" /> that contains event data. </param>
		// Token: 0x06003D1B RID: 15643 RVA: 0x000C54E4 File Offset: 0x000C36E4
		protected virtual void OnItemDataBound(SiteMapNodeItemEventArgs e)
		{
			SiteMapNodeItemEventHandler siteMapNodeItemEventHandler = (SiteMapNodeItemEventHandler)base.Events[SiteMapPath._eventItemDataBound];
			if (siteMapNodeItemEventHandler != null)
			{
				siteMapNodeItemEventHandler(this, e);
			}
		}

		/// <summary>Writes the <see cref="T:System.Web.UI.WebControls.CompositeControl" /> content to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object, for display on the client.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered output.</param>
		// Token: 0x06003D1C RID: 15644 RVA: 0x000C5512 File Offset: 0x000C3712
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (base.DesignMode)
			{
				base.ChildControlsCreated = false;
				this.EnsureChildControls();
			}
			base.Render(writer);
		}

		/// <summary>Renders the nodes in the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream used to write content to a Web page.</param>
		// Token: 0x06003D1D RID: 15645 RVA: 0x000C5530 File Offset: 0x000C3730
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			ControlRenderingHelper.WriteSkipLinkStart(writer, this.RenderingCompatibility, base.DesignMode, this.SkipLinkText, base.SpacerImageUrl, this.ClientID);
			base.RenderContents(writer);
			ControlRenderingHelper.WriteSkipLinkEnd(writer, base.DesignMode, this.SkipLinkText, this.ClientID);
		}

		/// <summary>Saves changes to view state for the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control.</summary>
		/// <returns>Returns the server control's current view state. If there is no view state associated with the control, this method returns <see langword="null" />.</returns>
		// Token: 0x06003D1E RID: 15646 RVA: 0x000C5580 File Offset: 0x000C3780
		protected override object SaveViewState()
		{
			object[] array = new object[]
			{
				base.SaveViewState(),
				(this._currentNodeStyle != null) ? ((IStateManager)this._currentNodeStyle).SaveViewState() : null,
				(this._nodeStyle != null) ? ((IStateManager)this._nodeStyle).SaveViewState() : null,
				(this._rootNodeStyle != null) ? ((IStateManager)this._rootNodeStyle).SaveViewState() : null,
				(this._pathSeparatorStyle != null) ? ((IStateManager)this._pathSeparatorStyle).SaveViewState() : null
			};
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null)
				{
					return array;
				}
			}
			return null;
		}

		/// <summary>Tracks changes to the <see cref="T:System.Web.UI.WebControls.SiteMapPath" /> control's view state.</summary>
		// Token: 0x06003D1F RID: 15647 RVA: 0x000C5618 File Offset: 0x000C3818
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this._currentNodeStyle != null)
			{
				((IStateManager)this._currentNodeStyle).TrackViewState();
			}
			if (this._nodeStyle != null)
			{
				((IStateManager)this._nodeStyle).TrackViewState();
			}
			if (this._rootNodeStyle != null)
			{
				((IStateManager)this._rootNodeStyle).TrackViewState();
			}
			if (this._pathSeparatorStyle != null)
			{
				((IStateManager)this._pathSeparatorStyle).TrackViewState();
			}
		}

		// Token: 0x040023A1 RID: 9121
		private const string _defaultSeparator = " > ";

		// Token: 0x040023A2 RID: 9122
		private static readonly object _eventItemCreated = new object();

		// Token: 0x040023A3 RID: 9123
		private static readonly object _eventItemDataBound = new object();

		// Token: 0x040023A4 RID: 9124
		private SiteMapProvider _provider;

		// Token: 0x040023A5 RID: 9125
		private Style _currentNodeStyle;

		// Token: 0x040023A6 RID: 9126
		private Style _rootNodeStyle;

		// Token: 0x040023A7 RID: 9127
		private Style _nodeStyle;

		// Token: 0x040023A8 RID: 9128
		private Style _pathSeparatorStyle;

		// Token: 0x040023A9 RID: 9129
		private Style _mergedCurrentNodeStyle;

		// Token: 0x040023AA RID: 9130
		private Style _mergedRootNodeStyle;

		// Token: 0x040023AB RID: 9131
		private ITemplate _currentNodeTemplate;

		// Token: 0x040023AC RID: 9132
		private ITemplate _rootNodeTemplate;

		// Token: 0x040023AD RID: 9133
		private ITemplate _nodeTemplate;

		// Token: 0x040023AE RID: 9134
		private ITemplate _pathSeparatorTemplate;
	}
}
