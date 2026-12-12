using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration.Provider;
using System.Web.UI;
using System.Web.Util;

namespace System.Web
{
	/// <summary>Provides a common base class for all site map data providers, and a way for developers to implement custom site map data providers that can be used with the ASP.NET site map infrastructure as persistent stores for <see cref="T:System.Web.SiteMap" /> objects. </summary>
	// Token: 0x020000F8 RID: 248
	public abstract class SiteMapProvider : ProviderBase
	{
		/// <summary>Gets the <see cref="T:System.Web.SiteMapNode" /> object that represents the currently requested page.</summary>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents the currently requested page; otherwise, <see langword="null" />, if the <see cref="T:System.Web.SiteMapNode" /> is not found or cannot be returned for the current user.</returns>
		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06000EFF RID: 3839 RVA: 0x0002A63C File Offset: 0x0002883C
		public virtual SiteMapNode CurrentNode
		{
			get
			{
				HttpContext httpContext = HttpContext.Current;
				SiteMapNode siteMapNode = this.ResolveSiteMapNode(httpContext);
				if (siteMapNode == null)
				{
					siteMapNode = this.FindSiteMapNode(httpContext);
				}
				return this.ReturnNodeIfAccessible(siteMapNode);
			}
		}

		/// <summary>Gets or sets a Boolean value indicating whether localized values of <see cref="T:System.Web.SiteMapNode" /> attributes are returned.</summary>
		/// <returns>
		///     <see langword="true" /> if a localized value of the <see cref="T:System.Web.SiteMapNode" /> attributes are returned; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06000F00 RID: 3840 RVA: 0x0002A66B File Offset: 0x0002886B
		// (set) Token: 0x06000F01 RID: 3841 RVA: 0x0002A673 File Offset: 0x00028873
		public bool EnableLocalization
		{
			get
			{
				return this._enableLocalization;
			}
			set
			{
				this._enableLocalization = value;
			}
		}

		/// <summary>Gets or sets the parent <see cref="T:System.Web.SiteMapProvider" /> object of the current provider.</summary>
		/// <returns>The parent provider of the current <see cref="T:System.Web.SiteMapProvider" />.</returns>
		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06000F02 RID: 3842 RVA: 0x0002A67C File Offset: 0x0002887C
		// (set) Token: 0x06000F03 RID: 3843 RVA: 0x0002A684 File Offset: 0x00028884
		public virtual SiteMapProvider ParentProvider
		{
			get
			{
				return this._parentProvider;
			}
			set
			{
				this._parentProvider = value;
			}
		}

		/// <summary>Get or sets the resource key that is used for localizing <see cref="T:System.Web.SiteMapNode" /> attributes. </summary>
		/// <returns>A string containing the resource key name.</returns>
		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06000F04 RID: 3844 RVA: 0x0002A68D File Offset: 0x0002888D
		// (set) Token: 0x06000F05 RID: 3845 RVA: 0x0002A695 File Offset: 0x00028895
		public string ResourceKey
		{
			get
			{
				return this._resourceKey;
			}
			set
			{
				this._resourceKey = value;
			}
		}

		/// <summary>Gets the root <see cref="T:System.Web.SiteMapProvider" /> object in the current provider hierarchy.</summary>
		/// <returns>An <see cref="T:System.Web.SiteMapProvider" /> that is the top-level site map provider in the provider hierarchy that the current provider belongs to.</returns>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">There is a circular reference to the current site map provider. </exception>
		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06000F06 RID: 3846 RVA: 0x0002A6A0 File Offset: 0x000288A0
		public virtual SiteMapProvider RootProvider
		{
			get
			{
				if (this._rootProvider == null)
				{
					object @lock = this._lock;
					lock (@lock)
					{
						if (this._rootProvider == null)
						{
							Hashtable hashtable = new Hashtable();
							SiteMapProvider siteMapProvider = this;
							hashtable.Add(siteMapProvider, null);
							while (siteMapProvider.ParentProvider != null)
							{
								if (hashtable.Contains(siteMapProvider.ParentProvider))
								{
									throw new ProviderException(SR.GetString("SiteMapProvider_Circular_Provider"));
								}
								siteMapProvider = siteMapProvider.ParentProvider;
								hashtable.Add(siteMapProvider, null);
							}
							this._rootProvider = siteMapProvider;
						}
					}
				}
				return this._rootProvider;
			}
		}

		/// <summary>Gets the root <see cref="T:System.Web.SiteMapNode" /> object of the site map data that the current provider represents.</summary>
		/// <returns>The root <see cref="T:System.Web.SiteMapNode" /> of the current site map data provider. The default implementation performs security trimming on the returned node.</returns>
		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06000F07 RID: 3847 RVA: 0x0002A740 File Offset: 0x00028940
		public virtual SiteMapNode RootNode
		{
			get
			{
				SiteMapNode rootNodeCore = this.GetRootNodeCore();
				return this.ReturnNodeIfAccessible(rootNodeCore);
			}
		}

		/// <summary>Gets a Boolean value indicating whether a site map provider filters site map nodes based on a user's role.</summary>
		/// <returns>
		///     <see langword="true" /> if the provider is configured to filter nodes based on role; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06000F08 RID: 3848 RVA: 0x0002A75B File Offset: 0x0002895B
		public bool SecurityTrimmingEnabled
		{
			get
			{
				return this._securityTrimmingEnabled;
			}
		}

		/// <summary>Occurs when the <see cref="P:System.Web.SiteMapProvider.CurrentNode" /> property is called. </summary>
		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06000F09 RID: 3849 RVA: 0x0002A764 File Offset: 0x00028964
		// (remove) Token: 0x06000F0A RID: 3850 RVA: 0x0002A79C File Offset: 0x0002899C
		public event SiteMapResolveEventHandler SiteMapResolve;

		/// <summary>Adds a <see cref="T:System.Web.SiteMapNode" /> object to the node collection that is maintained by the site map provider.</summary>
		/// <param name="node">The <see cref="T:System.Web.SiteMapNode" /> to add to the node collection maintained by the provider. </param>
		// Token: 0x06000F0B RID: 3851 RVA: 0x0002A7D1 File Offset: 0x000289D1
		protected virtual void AddNode(SiteMapNode node)
		{
			this.AddNode(node, null);
		}

		/// <summary>Adds a <see cref="T:System.Web.SiteMapNode" /> object to the node collection that is maintained by the site map provider and specifies the parent <see cref="T:System.Web.SiteMapNode" /> object. </summary>
		/// <param name="node">The <see cref="T:System.Web.SiteMapNode" /> to add to the node collection maintained by the provider.</param>
		/// <param name="parentNode">The <see cref="T:System.Web.SiteMapNode" /> that is the parent of <paramref name="node" />.</param>
		/// <exception cref="T:System.NotImplementedException">In all cases.</exception>
		// Token: 0x06000F0C RID: 3852 RVA: 0x00003ABB File Offset: 0x00001CBB
		protected internal virtual void AddNode(SiteMapNode node, SiteMapNode parentNode)
		{
			throw new NotImplementedException();
		}

		/// <summary>Retrieves a <see cref="T:System.Web.SiteMapNode" /> object that represents the currently requested page using the specified <see cref="T:System.Web.HttpContext" /> object.</summary>
		/// <param name="context">The <see cref="T:System.Web.HttpContext" /> used to match node information with the URL of the requested page.</param>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents the currently requested page; otherwise, <see langword="null" />, if no corresponding <see cref="T:System.Web.SiteMapNode" /> can be found in the <see cref="T:System.Web.SiteMapNode" /> or if the page context is <see langword="null" />. </returns>
		// Token: 0x06000F0D RID: 3853 RVA: 0x0002A7DC File Offset: 0x000289DC
		public virtual SiteMapNode FindSiteMapNode(HttpContext context)
		{
			if (context == null)
			{
				return null;
			}
			string rawUrl = context.Request.RawUrl;
			SiteMapNode siteMapNode = this.FindSiteMapNode(rawUrl);
			if (siteMapNode == null)
			{
				int num = rawUrl.IndexOf("?", StringComparison.Ordinal);
				if (num != -1)
				{
					siteMapNode = this.FindSiteMapNode(rawUrl.Substring(0, num));
				}
				if (siteMapNode == null)
				{
					Page page = context.CurrentHandler as Page;
					if (page != null)
					{
						string clientQueryString = page.ClientQueryString;
						if (clientQueryString.Length > 0)
						{
							siteMapNode = this.FindSiteMapNode(context.Request.Path + "?" + clientQueryString);
						}
					}
					if (siteMapNode == null)
					{
						siteMapNode = this.FindSiteMapNode(context.Request.Path);
					}
				}
			}
			return siteMapNode;
		}

		/// <summary>Retrieves a <see cref="T:System.Web.SiteMapNode" /> object based on a specified key.</summary>
		/// <param name="key">A lookup key with which a <see cref="T:System.Web.SiteMapNode" /> is created.</param>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents the page identified by <paramref name="key" />; otherwise, <see langword="null" />, if no corresponding <see cref="T:System.Web.SiteMapNode" /> is found or if security trimming is enabled and the <see cref="T:System.Web.SiteMapNode" /> cannot be returned for the current user. The default is <see langword="null" />.</returns>
		// Token: 0x06000F0E RID: 3854 RVA: 0x0002A87F File Offset: 0x00028A7F
		public virtual SiteMapNode FindSiteMapNodeFromKey(string key)
		{
			return this.FindSiteMapNode(key);
		}

		/// <summary>When overridden in a derived class, retrieves a <see cref="T:System.Web.SiteMapNode" /> object that represents the page at the specified URL.</summary>
		/// <param name="rawUrl">A URL that identifies the page for which to retrieve a <see cref="T:System.Web.SiteMapNode" />. </param>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents the page identified by <paramref name="rawURL" />; otherwise, <see langword="null" />, if no corresponding <see cref="T:System.Web.SiteMapNode" /> is found or if security trimming is enabled and the <see cref="T:System.Web.SiteMapNode" /> cannot be returned for the current user.</returns>
		// Token: 0x06000F0F RID: 3855
		public abstract SiteMapNode FindSiteMapNode(string rawUrl);

		/// <summary>When overridden in a derived class, retrieves the child nodes of a specific <see cref="T:System.Web.SiteMapNode" />.</summary>
		/// <param name="node">The <see cref="T:System.Web.SiteMapNode" /> for which to retrieve all child nodes. </param>
		/// <returns>A read-only <see cref="T:System.Web.SiteMapNodeCollection" /> that contains the immediate child nodes of the specified <see cref="T:System.Web.SiteMapNode" />; otherwise, <see langword="null" /> or an empty collection, if no child nodes exist.</returns>
		// Token: 0x06000F10 RID: 3856
		public abstract SiteMapNodeCollection GetChildNodes(SiteMapNode node);

		/// <summary>Provides an optimized lookup method for site map providers when retrieving the node for the currently requested page and fetching the parent and ancestor site map nodes for the current page.</summary>
		/// <param name="upLevel">The number of ancestor site map node generations to get. A value of -1 indicates that all ancestors might be retrieved and cached by the provider.</param>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents the currently requested page; otherwise, <see langword="null" />, if the <see cref="T:System.Web.SiteMapNode" /> is not found or cannot be returned for the current user.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="upLevel" /> is less than -1.</exception>
		// Token: 0x06000F11 RID: 3857 RVA: 0x0002A888 File Offset: 0x00028A88
		public virtual SiteMapNode GetCurrentNodeAndHintAncestorNodes(int upLevel)
		{
			if (upLevel < -1)
			{
				throw new ArgumentOutOfRangeException("upLevel");
			}
			return this.CurrentNode;
		}

		/// <summary>Provides an optimized lookup method for site map providers when retrieving the node for the currently requested page and fetching the site map nodes in the proximity of the current node.</summary>
		/// <param name="upLevel">The number of ancestor <see cref="T:System.Web.SiteMapNode" /> generations to fetch. 0 indicates no ancestor nodes are retrieved and -1 indicates that all ancestors might be retrieved and cached by the provider.</param>
		/// <param name="downLevel">The number of child <see cref="T:System.Web.SiteMapNode" /> generations to fetch. 0 indicates no descendant nodes are retrieved and a -1 indicates that all descendant nodes might be retrieved and cached by the provider.</param>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents the currently requested page; otherwise, <see langword="null" />, if the <see cref="T:System.Web.SiteMapNode" /> is not found or cannot be returned for the current user.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="upLevel" /> or <paramref name="downLevel" /> is less than -1.</exception>
		// Token: 0x06000F12 RID: 3858 RVA: 0x0002A89F File Offset: 0x00028A9F
		public virtual SiteMapNode GetCurrentNodeAndHintNeighborhoodNodes(int upLevel, int downLevel)
		{
			if (upLevel < -1)
			{
				throw new ArgumentOutOfRangeException("upLevel");
			}
			if (downLevel < -1)
			{
				throw new ArgumentOutOfRangeException("downLevel");
			}
			return this.CurrentNode;
		}

		/// <summary>When overridden in a derived class, retrieves the parent node of a specific <see cref="T:System.Web.SiteMapNode" /> object.</summary>
		/// <param name="node">The <see cref="T:System.Web.SiteMapNode" /> for which to retrieve the parent node. </param>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents the parent of <paramref name="node" />; otherwise, <see langword="null" />, if the <see cref="T:System.Web.SiteMapNode" /> has no parent or security trimming is enabled and the parent node is not accessible to the current user.
		///       <see cref="M:System.Web.SiteMapProvider.GetParentNode(System.Web.SiteMapNode)" /> might also return <see langword="null" /> if the parent node belongs to a different provider. In this case, use the <see cref="P:System.Web.SiteMapNode.ParentNode" /> property of <paramref name="node" /> instead.</returns>
		// Token: 0x06000F13 RID: 3859
		public abstract SiteMapNode GetParentNode(SiteMapNode node);

		/// <summary>Provides an optimized lookup method for site map providers when retrieving an ancestor node for the currently requested page and fetching the descendant nodes for the ancestor.</summary>
		/// <param name="walkupLevels">The number of ancestor node levels to traverse when retrieving the requested ancestor node. </param>
		/// <param name="relativeDepthFromWalkup">The number of descendant node levels to retrieve from the target ancestor node. </param>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents an ancestor <see cref="T:System.Web.SiteMapNode" /> of the currently requested page; otherwise, <see langword="null" />, if the current or ancestor <see cref="T:System.Web.SiteMapNode" /> is not found or cannot be returned for the current user.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="walkupLevels" /> or <paramref name="relativeDepthFromWalkup" /> is less than 0.</exception>
		// Token: 0x06000F14 RID: 3860 RVA: 0x0002A8C8 File Offset: 0x00028AC8
		public virtual SiteMapNode GetParentNodeRelativeToCurrentNodeAndHintDownFromParent(int walkupLevels, int relativeDepthFromWalkup)
		{
			if (walkupLevels < 0)
			{
				throw new ArgumentOutOfRangeException("walkupLevels");
			}
			if (relativeDepthFromWalkup < 0)
			{
				throw new ArgumentOutOfRangeException("relativeDepthFromWalkup");
			}
			SiteMapNode currentNodeAndHintAncestorNodes = this.GetCurrentNodeAndHintAncestorNodes(walkupLevels);
			if (currentNodeAndHintAncestorNodes == null)
			{
				return null;
			}
			SiteMapNode parentNodesInternal = this.GetParentNodesInternal(currentNodeAndHintAncestorNodes, walkupLevels);
			if (parentNodesInternal == null)
			{
				return null;
			}
			this.HintNeighborhoodNodes(parentNodesInternal, 0, relativeDepthFromWalkup);
			return parentNodesInternal;
		}

		/// <summary>Provides an optimized lookup method for site map providers when retrieving an ancestor node for the specified <see cref="T:System.Web.SiteMapNode" /> object and fetching its child nodes.</summary>
		/// <param name="node">The <see cref="T:System.Web.SiteMapNode" /> that acts as a reference point for <paramref name="walkupLevels" /> and <paramref name="relativeDepthFromWalkup" />. </param>
		/// <param name="walkupLevels">The number of ancestor node levels to traverse when retrieving the requested ancestor node.</param>
		/// <param name="relativeDepthFromWalkup">The number of descendant node levels to retrieve from the target ancestor node.</param>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents an ancestor of <paramref name="node" />; otherwise, <see langword="null" />, if the current or ancestor <see cref="T:System.Web.SiteMapNode" /> is not found or cannot be returned for the current user.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified for <paramref name="walkupLevels" /> or <paramref name="relativeDepthFromWalkup" /> is less than 0.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="node" /> is <see langword="null" />.</exception>
		// Token: 0x06000F15 RID: 3861 RVA: 0x0002A918 File Offset: 0x00028B18
		public virtual SiteMapNode GetParentNodeRelativeToNodeAndHintDownFromParent(SiteMapNode node, int walkupLevels, int relativeDepthFromWalkup)
		{
			if (walkupLevels < 0)
			{
				throw new ArgumentOutOfRangeException("walkupLevels");
			}
			if (relativeDepthFromWalkup < 0)
			{
				throw new ArgumentOutOfRangeException("relativeDepthFromWalkup");
			}
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			this.HintAncestorNodes(node, walkupLevels);
			SiteMapNode parentNodesInternal = this.GetParentNodesInternal(node, walkupLevels);
			if (parentNodesInternal == null)
			{
				return null;
			}
			this.HintNeighborhoodNodes(parentNodesInternal, 0, relativeDepthFromWalkup);
			return parentNodesInternal;
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x0002A971 File Offset: 0x00028B71
		private SiteMapNode GetParentNodesInternal(SiteMapNode node, int walkupLevels)
		{
			if (walkupLevels <= 0)
			{
				return node;
			}
			do
			{
				node = node.ParentNode;
				walkupLevels--;
			}
			while (node != null && walkupLevels != 0);
			return node;
		}

		/// <summary>When overridden in a derived class, retrieves the root node of all the nodes that are currently managed by the current provider. </summary>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents the root node of the set of nodes that the current provider manages. </returns>
		// Token: 0x06000F17 RID: 3863
		protected internal abstract SiteMapNode GetRootNodeCore();

		/// <summary>Retrieves the root node of all the nodes that are currently managed by the specified site map provider.</summary>
		/// <param name="provider">The provider that calls the <see cref="M:System.Web.SiteMapProvider.GetRootNodeCore" />.</param>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents the root node of the set of nodes that is managed by <paramref name="provider" />.</returns>
		// Token: 0x06000F18 RID: 3864 RVA: 0x0002A98D File Offset: 0x00028B8D
		protected static SiteMapNode GetRootNodeCoreFromProvider(SiteMapProvider provider)
		{
			return provider.GetRootNodeCore();
		}

		/// <summary>Provides a method that site map providers can override to perform an optimized retrieval of one or more levels of parent and ancestor nodes, relative to the specified <see cref="T:System.Web.SiteMapNode" /> object. </summary>
		/// <param name="node">The <see cref="T:System.Web.SiteMapNode" /> that acts as a reference point for <paramref name="upLevel" />.</param>
		/// <param name="upLevel">The number of ancestor <see cref="T:System.Web.SiteMapNode" /> generations to fetch. 0 indicates no ancestor nodes are retrieved and -1 indicates that all ancestors might be retrieved and cached.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="upLevel" /> is less than -1.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="node" /> is <see langword="null" />.</exception>
		// Token: 0x06000F19 RID: 3865 RVA: 0x0002A995 File Offset: 0x00028B95
		public virtual void HintAncestorNodes(SiteMapNode node, int upLevel)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (upLevel < -1)
			{
				throw new ArgumentOutOfRangeException("upLevel");
			}
		}

		/// <summary>Provides a method that site map providers can override to perform an optimized retrieval of nodes found in the proximity of the specified node. </summary>
		/// <param name="node">The <see cref="T:System.Web.SiteMapNode" /> that acts as a reference point for <paramref name="upLevel" />.</param>
		/// <param name="upLevel">The number of ancestor <see cref="T:System.Web.SiteMapNode" /> generations to fetch. 0 indicates no ancestor nodes are retrieved and -1 indicates that all ancestors (and their descendant nodes to the level of <paramref name="node" />) might be retrieved and cached.</param>
		/// <param name="downLevel">The number of descendant <see cref="T:System.Web.SiteMapNode" /> generations to fetch. 0 indicates no descendant nodes are retrieved and -1 indicates that all descendant nodes might be retrieved and cached.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="upLevel" /> or <paramref name="downLevel" /> is less than -1.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="node" /> is <see langword="null" />.</exception>
		// Token: 0x06000F1A RID: 3866 RVA: 0x0002A9B4 File Offset: 0x00028BB4
		public virtual void HintNeighborhoodNodes(SiteMapNode node, int upLevel, int downLevel)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (upLevel < -1)
			{
				throw new ArgumentOutOfRangeException("upLevel");
			}
			if (downLevel < -1)
			{
				throw new ArgumentOutOfRangeException("downLevel");
			}
		}

		/// <summary>Initializes the <see cref="T:System.Web.SiteMapProvider" /> implementation, including any resources that are needed to load site map data from persistent storage.</summary>
		/// <param name="name">The <see cref="P:System.Configuration.Provider.ProviderBase.Name" /> of the provider to initialize. </param>
		/// <param name="attributes">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> that can contain additional attributes to help initialize the provider. These attributes are read from the site map provider configuration in the Web.config file. </param>
		// Token: 0x06000F1B RID: 3867 RVA: 0x0002A9E4 File Offset: 0x00028BE4
		public override void Initialize(string name, NameValueCollection attributes)
		{
			if (attributes != null)
			{
				if (string.IsNullOrEmpty(attributes["description"]))
				{
					attributes.Remove("description");
					attributes.Add("description", base.GetType().Name);
				}
				ProviderUtil.GetAndRemoveBooleanAttribute(attributes, "securityTrimmingEnabled", this.Name, ref this._securityTrimmingEnabled);
			}
			base.Initialize(name, attributes);
		}

		/// <summary>Retrieves a Boolean value indicating whether the specified <see cref="T:System.Web.SiteMapNode" /> object can be viewed by the user in the specified context.</summary>
		/// <param name="context">The <see cref="T:System.Web.HttpContext" /> that contains user information.</param>
		/// <param name="node">The <see cref="T:System.Web.SiteMapNode" /> that is requested by the user.</param>
		/// <returns>
		///     <see langword="true" /> if security trimming is enabled and <paramref name="node" /> can be viewed by the user or security trimming is not enabled; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="context" /> is <see langword="null" />.- or -
		///         <paramref name="node" /> is <see langword="null" />.</exception>
		// Token: 0x06000F1C RID: 3868 RVA: 0x0002AA48 File Offset: 0x00028C48
		public virtual bool IsAccessibleToUser(HttpContext context, SiteMapNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (!this.SecurityTrimmingEnabled)
			{
				return true;
			}
			if (node.Roles != null)
			{
				foreach (object obj in node.Roles)
				{
					string text = (string)obj;
					if (text == "*" || (context.User != null && context.User.IsInRole(text)))
					{
						return true;
					}
				}
			}
			VirtualPath virtualPath = node.VirtualPath;
			return !(virtualPath == null) && virtualPath.IsWithinAppRoot && Util.IsUserAllowedToPath(context, virtualPath);
		}

		/// <summary>Removes the specified <see cref="T:System.Web.SiteMapNode" /> object from the node collection that is maintained by the site map provider.</summary>
		/// <param name="node">The <see cref="T:System.Web.SiteMapNode" /> to remove from the node collection maintained by the provider.</param>
		/// <exception cref="T:System.NotImplementedException">In all cases.</exception>
		// Token: 0x06000F1D RID: 3869 RVA: 0x00003ABB File Offset: 0x00001CBB
		protected internal virtual void RemoveNode(SiteMapNode node)
		{
			throw new NotImplementedException();
		}

		/// <summary>Raises the <see cref="E:System.Web.SiteMapProvider.SiteMapResolve" /> event. </summary>
		/// <param name="context">The <see cref="T:System.Web.HttpContext" /> for which the site map currently exists. </param>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> provided by the event handler delegate that is registered to handle the event or, if more than one delegate is registered to handle the event, the return value of the last delegate in the delegate chain; otherwise, <see langword="null" />. </returns>
		// Token: 0x06000F1E RID: 3870 RVA: 0x0002AB18 File Offset: 0x00028D18
		protected SiteMapNode ResolveSiteMapNode(HttpContext context)
		{
			SiteMapResolveEventHandler siteMapResolve = this.SiteMapResolve;
			if (siteMapResolve == null)
			{
				return null;
			}
			if (!context.Items.Contains(this._resolutionTicket))
			{
				context.Items.Add(this._resolutionTicket, true);
				try
				{
					Delegate[] invocationList = siteMapResolve.GetInvocationList();
					int num = invocationList.Length;
					for (int i = 0; i < num; i++)
					{
						SiteMapNode siteMapNode = ((SiteMapResolveEventHandler)invocationList[i])(this, new SiteMapResolveEventArgs(context, this));
						if (siteMapNode != null)
						{
							return siteMapNode;
						}
					}
				}
				finally
				{
					context.Items.Remove(this._resolutionTicket);
				}
			}
			return null;
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x0002ABBC File Offset: 0x00028DBC
		internal SiteMapNode ReturnNodeIfAccessible(SiteMapNode node)
		{
			if (node != null && node.IsAccessibleToUser(HttpContext.Current))
			{
				return node;
			}
			return null;
		}

		// Token: 0x040005BC RID: 1468
		private bool _securityTrimmingEnabled;

		// Token: 0x040005BD RID: 1469
		private bool _enableLocalization;

		// Token: 0x040005BE RID: 1470
		private string _resourceKey;

		// Token: 0x040005BF RID: 1471
		internal const string _securityTrimmingEnabledAttrName = "securityTrimmingEnabled";

		// Token: 0x040005C0 RID: 1472
		private const string _allRoles = "*";

		// Token: 0x040005C1 RID: 1473
		private SiteMapProvider _rootProvider;

		// Token: 0x040005C2 RID: 1474
		private SiteMapProvider _parentProvider;

		// Token: 0x040005C3 RID: 1475
		private object _resolutionTicket = new object();

		// Token: 0x040005C4 RID: 1476
		internal readonly object _lock = new object();
	}
}
