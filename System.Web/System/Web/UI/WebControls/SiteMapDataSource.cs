using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides a data source control that Web server controls and other controls can use to bind to hierarchical site map data.</summary>
	// Token: 0x020004C6 RID: 1222
	[Designer("System.Web.UI.Design.WebControls.SiteMapDataSourceDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	[ToolboxBitmap(typeof(SiteMapDataSource))]
	[WebSysDescription("SiteMapDataSource_Description")]
	[WebSysDisplayName("SiteMapDataSource_DisplayName")]
	public class SiteMapDataSource : HierarchicalDataSourceControl, IDataSource, IListSource
	{
		/// <summary>Gets a value indicating whether the data source control contains a collection of data source view objects.</summary>
		/// <returns>
		///     <see langword="true" /> if the data source control contains a collection of data source view objects; otherwise, <see langword="false" />.</returns>
		// Token: 0x170011BC RID: 4540
		// (get) Token: 0x06003CBB RID: 15547 RVA: 0x000C45A8 File Offset: 0x000C27A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("SiteMapDataSource_ContainsListCollection")]
		public virtual bool ContainsListCollection
		{
			get
			{
				return ListSourceHelper.ContainsListCollection(this);
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Web.SiteMapProvider" /> object that is associated with the data source control.</summary>
		/// <returns>A <see cref="T:System.Web.SiteMapProvider" /> that is associated with the data source control; otherwise, if no provider is explicitly set, the default site map provider.</returns>
		/// <exception cref="T:System.Web.HttpException">The provider named by the <see cref="P:System.Web.UI.WebControls.SiteMapDataSource.SiteMapProvider" /> is not available.- or -No default provider is configured for the site.</exception>
		// Token: 0x170011BD RID: 4541
		// (get) Token: 0x06003CBC RID: 15548 RVA: 0x000C45B0 File Offset: 0x000C27B0
		// (set) Token: 0x06003CBD RID: 15549 RVA: 0x000C463F File Offset: 0x000C283F
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("SiteMapDataSource_Provider")]
		public SiteMapProvider Provider
		{
			get
			{
				if (this._provider != null)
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
				if (this._provider != value)
				{
					this._provider = value;
					this.OnDataSourceChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether the starting node is retrieved and displayed. </summary>
		/// <returns>
		///     <see langword="true" /> if the starting node is displayed; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170011BE RID: 4542
		// (get) Token: 0x06003CBE RID: 15550 RVA: 0x000C465C File Offset: 0x000C285C
		// (set) Token: 0x06003CBF RID: 15551 RVA: 0x000C4685 File Offset: 0x000C2885
		[DefaultValue(true)]
		[WebCategory("Behavior")]
		[WebSysDescription("SiteMapDataSource_ShowStartingNode")]
		public virtual bool ShowStartingNode
		{
			get
			{
				object obj = this.ViewState["ShowStartingNode"];
				return obj == null || (bool)obj;
			}
			set
			{
				if (value != this.ShowStartingNode)
				{
					this.ViewState["ShowStartingNode"] = value;
					this.OnDataSourceChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets or sets the name of the site map provider that the data source binds to.</summary>
		/// <returns>The name of the site map provider that the <see cref="T:System.Web.UI.WebControls.SiteMapDataSource" /> binds to. By default, the value is <see cref="F:System.String.Empty" />, and the default site map provider for the site is used.</returns>
		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x06003CC0 RID: 15552 RVA: 0x000C46B4 File Offset: 0x000C28B4
		// (set) Token: 0x06003CC1 RID: 15553 RVA: 0x000C46E1 File Offset: 0x000C28E1
		[DefaultValue("")]
		[WebCategory("Behavior")]
		[WebSysDescription("SiteMapDataSource_SiteMapProvider")]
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
				if (value != this.SiteMapProvider)
				{
					this._provider = null;
					this.ViewState["SiteMapProvider"] = value;
					this.OnDataSourceChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets or sets a positive or negative integer offset from the starting node that determines the root hierarchy that is exposed by the data source control.</summary>
		/// <returns>The default is 0, which indicates that the root hierarchy exposed by the <see cref="T:System.Web.UI.WebControls.SiteMapDataSource" /> is the same as the starting node.</returns>
		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x06003CC2 RID: 15554 RVA: 0x000C4714 File Offset: 0x000C2914
		// (set) Token: 0x06003CC3 RID: 15555 RVA: 0x000C473D File Offset: 0x000C293D
		[DefaultValue(0)]
		[WebCategory("Behavior")]
		[WebSysDescription("SiteMapDataSource_StartingNodeOffset")]
		public virtual int StartingNodeOffset
		{
			get
			{
				object obj = this.ViewState["StartingNodeOffset"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				if (value != this.StartingNodeOffset)
				{
					this.ViewState["StartingNodeOffset"] = value;
					this.OnDataSourceChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether the site map node tree is retrieved using the node that represents the current page.</summary>
		/// <returns>
		///     <see langword="true" /> if the node tree is retrieved relative to the current page; otherwise, <see langword="false" />. The default is <see langword="false" />. </returns>
		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x06003CC4 RID: 15556 RVA: 0x000C476C File Offset: 0x000C296C
		// (set) Token: 0x06003CC5 RID: 15557 RVA: 0x000C4795 File Offset: 0x000C2995
		[DefaultValue(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("SiteMapDataSource_StartFromCurrentNode")]
		public virtual bool StartFromCurrentNode
		{
			get
			{
				object obj = this.ViewState["StartFromCurrentNode "];
				return obj != null && (bool)obj;
			}
			set
			{
				if (value != this.StartFromCurrentNode)
				{
					this.ViewState["StartFromCurrentNode "] = value;
					this.OnDataSourceChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets or sets a node in the site map that the data source then uses as a reference point to retrieve nodes from a hierarchical site map.</summary>
		/// <returns>The URL of a node in the site map. The <see cref="T:System.Web.UI.WebControls.SiteMapDataSource" /> retrieves the identified <see cref="T:System.Web.SiteMapNode" /> and any child nodes from the site map. The default is an <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x06003CC6 RID: 15558 RVA: 0x000C47C4 File Offset: 0x000C29C4
		// (set) Token: 0x06003CC7 RID: 15559 RVA: 0x000C47F1 File Offset: 0x000C29F1
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("Behavior")]
		[WebSysDescription("SiteMapDataSource_StartingNodeUrl")]
		public virtual string StartingNodeUrl
		{
			get
			{
				string text = this.ViewState["StartingNodeUrl"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				if (value != this.StartingNodeUrl)
				{
					this.ViewState["StartingNodeUrl"] = value;
					this.OnDataSourceChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x06003CC8 RID: 15560 RVA: 0x000C4820 File Offset: 0x000C2A20
		private SiteMapNodeCollection GetNodes()
		{
			int num = this.StartingNodeOffset;
			if (!string.IsNullOrEmpty(this.StartingNodeUrl) && this.StartFromCurrentNode)
			{
				throw new InvalidOperationException(SR.GetString("SiteMapDataSource_StartingNodeUrlAndStartFromcurrentNode_Defined"));
			}
			SiteMapNode siteMapNode;
			if (this.StartFromCurrentNode)
			{
				siteMapNode = this.Provider.CurrentNode;
			}
			else if (!string.IsNullOrEmpty(this.StartingNodeUrl))
			{
				siteMapNode = this.Provider.FindSiteMapNode(this.MakeUrlAbsolute(this.StartingNodeUrl));
				if (siteMapNode == null)
				{
					throw new ArgumentException(SR.GetString("SiteMapPath_CannotFindUrl", new object[] { this.StartingNodeUrl }));
				}
			}
			else
			{
				siteMapNode = this.Provider.RootNode;
			}
			if (siteMapNode == null)
			{
				return null;
			}
			if (num <= 0)
			{
				if (num != 0)
				{
					this.Provider.HintNeighborhoodNodes(siteMapNode, Math.Abs(num), 0);
					SiteMapNode siteMapNode2 = siteMapNode.ParentNode;
					while (num < 0 && siteMapNode2 != null)
					{
						siteMapNode = siteMapNode.ParentNode;
						siteMapNode2 = siteMapNode.ParentNode;
						num++;
					}
				}
				return this.GetNodes(siteMapNode);
			}
			SiteMapNode currentNodeAndHintAncestorNodes = this.Provider.GetCurrentNodeAndHintAncestorNodes(-1);
			if (currentNodeAndHintAncestorNodes == null || !currentNodeAndHintAncestorNodes.IsDescendantOf(siteMapNode) || currentNodeAndHintAncestorNodes.Equals(siteMapNode))
			{
				return null;
			}
			SiteMapNode siteMapNode3 = currentNodeAndHintAncestorNodes;
			for (int i = 0; i < num; i++)
			{
				siteMapNode3 = siteMapNode3.ParentNode;
				if (siteMapNode3 == null || siteMapNode3.Equals(siteMapNode))
				{
					return this.GetNodes(currentNodeAndHintAncestorNodes);
				}
			}
			SiteMapNode siteMapNode4 = currentNodeAndHintAncestorNodes;
			while (siteMapNode3 != null && !siteMapNode3.Equals(siteMapNode))
			{
				siteMapNode4 = siteMapNode4.ParentNode;
				siteMapNode3 = siteMapNode3.ParentNode;
			}
			return this.GetNodes(siteMapNode4);
		}

		// Token: 0x06003CC9 RID: 15561 RVA: 0x000C498A File Offset: 0x000C2B8A
		private SiteMapNodeCollection GetNodes(SiteMapNode node)
		{
			if (this.ShowStartingNode)
			{
				return new SiteMapNodeCollection(node);
			}
			return node.ChildNodes;
		}

		/// <summary>Retrieves a single view on the site map data for the <see cref="T:System.Web.SiteMapProvider" /> object according to the starting node and other properties of the data source.</summary>
		/// <param name="viewPath">The URL of the starting node, specified by the <see cref="P:System.Web.UI.WebControls.SiteMapDataSource.StartingNodeUrl" />. </param>
		/// <returns>A <see cref="T:System.Web.UI.HierarchicalDataSourceView" /> helper object on the site map data, starting with the node that is identified by the <see cref="P:System.Web.UI.WebControls.SiteMapDataSource.StartingNodeUrl" /> or its child, if the <see cref="P:System.Web.UI.WebControls.SiteMapDataSource.ShowStartingNode" /> is <see langword="false" />.</returns>
		/// <exception cref="T:System.Web.HttpException">No <see cref="T:System.Web.SiteMapProvider" /> is configured or available for the site. </exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.UI.WebControls.SiteMapDataSource.StartFromCurrentNode" /> is <see langword="true" /> but the <see cref="P:System.Web.UI.WebControls.SiteMapDataSource.StartingNodeUrl" /> is set.</exception>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Web.UI.WebControls.SiteMapDataSource.StartingNodeUrl" /> is set but the <see cref="T:System.Web.UI.WebControls.SiteMapDataSource" /> cannot resolve a node for the specified URL.</exception>
		// Token: 0x06003CCA RID: 15562 RVA: 0x000C49A1 File Offset: 0x000C2BA1
		protected override HierarchicalDataSourceView GetHierarchicalView(string viewPath)
		{
			if (this.Provider == null)
			{
				throw new HttpException(SR.GetString("SiteMapDataSource_ProviderNotFound", new object[] { this.SiteMapProvider }));
			}
			return this.GetTreeView(viewPath);
		}

		/// <summary>Retrieves a list of data source controls that can be used as sources of lists of data.</summary>
		/// <returns>An <see cref="T:System.Collections.IList" /> of data source controls that can be used as sources of lists of data.</returns>
		// Token: 0x06003CCB RID: 15563 RVA: 0x000C49D1 File Offset: 0x000C2BD1
		public virtual IList GetList()
		{
			return ListSourceHelper.GetList(this);
		}

		// Token: 0x06003CCC RID: 15564 RVA: 0x000C49DC File Offset: 0x000C2BDC
		internal SiteMapNodeCollection GetPathNodeCollection(string viewPath)
		{
			SiteMapNodeCollection siteMapNodeCollection = null;
			if (string.IsNullOrEmpty(viewPath))
			{
				siteMapNodeCollection = this.GetNodes();
			}
			else
			{
				SiteMapNode siteMapNode = this.Provider.FindSiteMapNodeFromKey(viewPath);
				if (siteMapNode != null)
				{
					siteMapNodeCollection = siteMapNode.ChildNodes;
				}
			}
			if (siteMapNodeCollection == null)
			{
				siteMapNodeCollection = SiteMapNodeCollection.Empty;
			}
			return siteMapNodeCollection;
		}

		// Token: 0x06003CCD RID: 15565 RVA: 0x000C4A20 File Offset: 0x000C2C20
		private HierarchicalDataSourceView GetTreeView(string viewPath)
		{
			if (string.IsNullOrEmpty(viewPath))
			{
				SiteMapNodeCollection nodes = this.GetNodes();
				if (nodes != null)
				{
					return nodes.GetHierarchicalDataSourceView();
				}
			}
			else
			{
				SiteMapNode siteMapNode = this.Provider.FindSiteMapNodeFromKey(viewPath);
				if (siteMapNode != null)
				{
					return siteMapNode.ChildNodes.GetHierarchicalDataSourceView();
				}
			}
			return SiteMapNodeCollection.Empty.GetHierarchicalDataSourceView();
		}

		/// <summary>Retrieves a named view on the site map data of the site map provider according to the starting node and other properties of the data source.</summary>
		/// <param name="viewName">The name of the data source view to retrieve.</param>
		/// <returns>A <see cref="T:System.Web.UI.HierarchicalDataSourceView" /> helper object on the site map data, according to the starting node that is identified by the <see cref="P:System.Web.UI.WebControls.SiteMapDataSource.StartingNodeUrl" /> property or its child, if the <see cref="P:System.Web.UI.WebControls.SiteMapDataSource.ShowStartingNode" /> is <see langword="false" />.</returns>
		/// <exception cref="T:System.Web.HttpException">The <see cref="P:System.Web.UI.WebControls.SiteMapDataSource.Provider" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.UI.WebControls.SiteMapDataSource.StartFromCurrentNode" /> is <see langword="true" /> but the <see cref="P:System.Web.UI.WebControls.SiteMapDataSource.StartingNodeUrl" /> is set.</exception>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Web.UI.WebControls.SiteMapDataSource.StartingNodeUrl" /> is set but the <see cref="T:System.Web.UI.WebControls.SiteMapDataSource" /> cannot resolve a node for the specified URL.</exception>
		// Token: 0x06003CCE RID: 15566 RVA: 0x000C4A70 File Offset: 0x000C2C70
		public virtual DataSourceView GetView(string viewName)
		{
			if (this.Provider == null)
			{
				throw new HttpException(SR.GetString("SiteMapDataSource_ProviderNotFound", new object[] { this.SiteMapProvider }));
			}
			if (this._dataSourceView == null)
			{
				this._dataSourceView = SiteMapNodeCollection.ReadOnly(this.GetPathNodeCollection(viewName)).GetDataSourceView(this, string.Empty);
			}
			return this._dataSourceView;
		}

		/// <summary>Retrieves a collection of named views for the data source control.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> of named <see cref="T:System.Web.UI.WebControls.SiteMapDataSourceView" /> objects associated with the <see cref="T:System.Web.UI.WebControls.SiteMapDataSource" />. Because the <see cref="T:System.Web.UI.WebControls.SiteMapDataSource" /> supports only one named view, the <see cref="M:System.Web.UI.WebControls.SiteMapDataSource.GetViewNames" /> method returns an <see cref="T:System.Collections.ICollection" /> with one <see cref="F:System.String.Empty" /> element.</returns>
		// Token: 0x06003CCF RID: 15567 RVA: 0x000C4ACF File Offset: 0x000C2CCF
		public virtual ICollection GetViewNames()
		{
			if (this._viewNames == null)
			{
				this._viewNames = new string[] { "DefaultView" };
			}
			return this._viewNames;
		}

		// Token: 0x06003CD0 RID: 15568 RVA: 0x000C4AF4 File Offset: 0x000C2CF4
		private string MakeUrlAbsolute(string url)
		{
			if (url.Length == 0 || !UrlPath.IsRelativeUrl(url))
			{
				return url;
			}
			string appRelativeTemplateSourceDirectory = base.AppRelativeTemplateSourceDirectory;
			if (appRelativeTemplateSourceDirectory.Length == 0)
			{
				return url;
			}
			return UrlPath.Combine(appRelativeTemplateSourceDirectory, url);
		}

		/// <summary>Occurs when a data source control has changed in some way that affects data-bound controls.</summary>
		// Token: 0x140000E8 RID: 232
		// (add) Token: 0x06003CD1 RID: 15569 RVA: 0x000C4B2B File Offset: 0x000C2D2B
		// (remove) Token: 0x06003CD2 RID: 15570 RVA: 0x000C4B34 File Offset: 0x000C2D34
		event EventHandler IDataSource.DataSourceChanged
		{
			add
			{
				((IHierarchicalDataSource)this).DataSourceChanged += value;
			}
			remove
			{
				((IHierarchicalDataSource)this).DataSourceChanged -= value;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IDataSource.GetView(System.String)" />.</summary>
		/// <param name="viewName">The URL of the root node of the view. </param>
		/// <returns>A <see cref="T:System.Web.UI.HierarchicalDataSourceView" /> helper object on the site map data, according to the starting node identified by the <see cref="P:System.Web.UI.WebControls.SiteMapDataSource.StartingNodeUrl" /> property or its child, if the <see cref="P:System.Web.UI.WebControls.SiteMapDataSource.ShowStartingNode" /> is <see langword="false" />.</returns>
		/// <exception cref="T:System.Web.HttpException">No <see cref="T:System.Web.SiteMapProvider" /> is configured or available for the site. </exception>
		// Token: 0x06003CD3 RID: 15571 RVA: 0x000C4B3D File Offset: 0x000C2D3D
		DataSourceView IDataSource.GetView(string viewName)
		{
			return this.GetView(viewName);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IDataSource.GetViewNames" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> of named <see cref="T:System.Web.UI.WebControls.SiteMapDataSourceView" /> objects associated with the <see cref="T:System.Web.UI.WebControls.SiteMapDataSource" />. Because the <see cref="T:System.Web.UI.WebControls.SiteMapDataSource" /> supports only one named view, the <see cref="M:System.Web.UI.WebControls.SiteMapDataSource.GetViewNames" /> returns a collection containing one element set to <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x06003CD4 RID: 15572 RVA: 0x000C4B46 File Offset: 0x000C2D46
		ICollection IDataSource.GetViewNames()
		{
			return this.GetViewNames();
		}

		/// <summary>Gets a value that indicates whether the collection is a collection of <see cref="T:System.Collections.IList" /> objects.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.SiteMapDataSource" /> is associated with one or more <see cref="T:System.Web.UI.WebControls.SiteMapDataSourceView" /> objects; otherwise, <see langword="false" />.</returns>
		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x06003CD5 RID: 15573 RVA: 0x000C4B4E File Offset: 0x000C2D4E
		bool IListSource.ContainsListCollection
		{
			get
			{
				return !base.DesignMode && this.ContainsListCollection;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.ComponentModel.IListSource.GetList" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IList" /> of data source controls that can be used as sources of lists of data.</returns>
		// Token: 0x06003CD6 RID: 15574 RVA: 0x000C4B60 File Offset: 0x000C2D60
		IList IListSource.GetList()
		{
			if (base.DesignMode)
			{
				return null;
			}
			return this.GetList();
		}

		// Token: 0x04002391 RID: 9105
		private const string DefaultViewName = "DefaultView";

		// Token: 0x04002392 RID: 9106
		private ICollection _viewNames;

		// Token: 0x04002393 RID: 9107
		private SiteMapDataSourceView _dataSourceView;

		// Token: 0x04002394 RID: 9108
		private SiteMapProvider _provider;
	}
}
