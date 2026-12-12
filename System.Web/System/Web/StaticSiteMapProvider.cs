using System;
using System.Collections;
using System.Web.Util;

namespace System.Web
{
	/// <summary>Serves as a partial implementation of the abstract <see cref="T:System.Web.SiteMapProvider" /> class and serves as a base class for the <see cref="T:System.Web.XmlSiteMapProvider" /> class, which is the default site map provider in ASP.NET. </summary>
	// Token: 0x020000FC RID: 252
	public abstract class StaticSiteMapProvider : SiteMapProvider
	{
		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06000F34 RID: 3892 RVA: 0x0002B614 File Offset: 0x00029814
		internal IDictionary ChildNodeCollectionTable
		{
			get
			{
				if (this._childNodeCollectionTable == null)
				{
					object @lock = this._lock;
					lock (@lock)
					{
						if (this._childNodeCollectionTable == null)
						{
							this._childNodeCollectionTable = new Hashtable();
						}
					}
				}
				return this._childNodeCollectionTable;
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06000F35 RID: 3893 RVA: 0x0002B670 File Offset: 0x00029870
		internal IDictionary KeyTable
		{
			get
			{
				if (this._keyTable == null)
				{
					object @lock = this._lock;
					lock (@lock)
					{
						if (this._keyTable == null)
						{
							this._keyTable = new Hashtable();
						}
					}
				}
				return this._keyTable;
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06000F36 RID: 3894 RVA: 0x0002B6CC File Offset: 0x000298CC
		internal IDictionary ParentNodeTable
		{
			get
			{
				if (this._parentNodeTable == null)
				{
					object @lock = this._lock;
					lock (@lock)
					{
						if (this._parentNodeTable == null)
						{
							this._parentNodeTable = new Hashtable();
						}
					}
				}
				return this._parentNodeTable;
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06000F37 RID: 3895 RVA: 0x0002B728 File Offset: 0x00029928
		internal IDictionary UrlTable
		{
			get
			{
				if (this._urlTable == null)
				{
					object @lock = this._lock;
					lock (@lock)
					{
						if (this._urlTable == null)
						{
							this._urlTable = new Hashtable(StringComparer.OrdinalIgnoreCase);
						}
					}
				}
				return this._urlTable;
			}
		}

		/// <summary>Adds a <see cref="T:System.Web.SiteMapNode" /> to the collections that are maintained by the site map provider and establishes a parent/child relationship between the <see cref="T:System.Web.SiteMapNode" /> objects.</summary>
		/// <param name="node">The <see cref="T:System.Web.SiteMapNode" /> to add to the site map provider. </param>
		/// <param name="parentNode">The <see cref="T:System.Web.SiteMapNode" /> under which to add <paramref name="node" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="node" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.SiteMapNode.Url" /> or <see cref="P:System.Web.SiteMapNode.Key" /> is already registered with the <see cref="T:System.Web.StaticSiteMapProvider" />. A site map node must be made up of pages with unique URLs or keys. </exception>
		// Token: 0x06000F38 RID: 3896 RVA: 0x0002B788 File Offset: 0x00029988
		protected internal override void AddNode(SiteMapNode node, SiteMapNode parentNode)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			object @lock = this._lock;
			lock (@lock)
			{
				bool flag2 = false;
				string text = node.Url;
				if (!string.IsNullOrEmpty(text))
				{
					if (HttpRuntime.AppDomainAppVirtualPath != null)
					{
						if (!UrlPath.IsAbsolutePhysicalPath(text))
						{
							text = UrlPath.Combine(HttpRuntime.AppDomainAppVirtualPathString, text);
							text = UrlPath.MakeVirtualPathAppAbsolute(text);
						}
						if (this.UrlTable[text] != null)
						{
							throw new InvalidOperationException(SR.GetString("XmlSiteMapProvider_Multiple_Nodes_With_Identical_Url", new object[] { text }));
						}
					}
					flag2 = true;
				}
				string key = node.Key;
				if (this.KeyTable.Contains(key))
				{
					throw new InvalidOperationException(SR.GetString("XmlSiteMapProvider_Multiple_Nodes_With_Identical_Key", new object[] { key }));
				}
				this.KeyTable[key] = node;
				if (flag2)
				{
					this.UrlTable[text] = node;
				}
				if (parentNode != null)
				{
					this.ParentNodeTable[node] = parentNode;
					if (this.ChildNodeCollectionTable[parentNode] == null)
					{
						this.ChildNodeCollectionTable[parentNode] = new SiteMapNodeCollection();
					}
					((SiteMapNodeCollection)this.ChildNodeCollectionTable[parentNode]).Add(node);
				}
			}
		}

		/// <summary>When overridden in a derived class, loads the site map information from persistent storage and builds it in memory.</summary>
		/// <returns>The root <see cref="T:System.Web.SiteMapNode" /> of the site map navigation structure.</returns>
		// Token: 0x06000F39 RID: 3897
		public abstract SiteMapNode BuildSiteMap();

		/// <summary>Removes all elements in the collections of child and parent site map nodes that the <see cref="T:System.Web.StaticSiteMapProvider" /> tracks as part of its state.</summary>
		// Token: 0x06000F3A RID: 3898 RVA: 0x0002B8C4 File Offset: 0x00029AC4
		protected virtual void Clear()
		{
			object @lock = this._lock;
			lock (@lock)
			{
				if (this._childNodeCollectionTable != null)
				{
					this._childNodeCollectionTable.Clear();
				}
				if (this._urlTable != null)
				{
					this._urlTable.Clear();
				}
				if (this._parentNodeTable != null)
				{
					this._parentNodeTable.Clear();
				}
				if (this._keyTable != null)
				{
					this._keyTable.Clear();
				}
			}
		}

		/// <summary>Retrieves a <see cref="T:System.Web.SiteMapNode" /> object based on a specified key.</summary>
		/// <param name="key">A lookup key with which a <see cref="T:System.Web.SiteMapNode" /> is created.</param>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents the page identified by <paramref name="key" />; otherwise, <see langword="null" />, if security trimming is enabled and the site map node cannot be shown to the current user or the site map node is not found in the site map node collection by <paramref name="key" />. </returns>
		// Token: 0x06000F3B RID: 3899 RVA: 0x0002B94C File Offset: 0x00029B4C
		public override SiteMapNode FindSiteMapNodeFromKey(string key)
		{
			SiteMapNode siteMapNode = base.FindSiteMapNodeFromKey(key);
			if (siteMapNode == null)
			{
				siteMapNode = (SiteMapNode)this.KeyTable[key];
			}
			return base.ReturnNodeIfAccessible(siteMapNode);
		}

		/// <summary>Retrieves a <see cref="T:System.Web.SiteMapNode" /> object that represents the page at the specified URL.</summary>
		/// <param name="rawUrl">A URL that identifies the page for which to retrieve a <see cref="T:System.Web.SiteMapNode" />. </param>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents the page identified by <paramref name="rawURL" />; otherwise, <see langword="null" />, if no corresponding site map node is found.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="rawURL" /> is <see langword="null" />. </exception>
		// Token: 0x06000F3C RID: 3900 RVA: 0x0002B980 File Offset: 0x00029B80
		public override SiteMapNode FindSiteMapNode(string rawUrl)
		{
			if (rawUrl == null)
			{
				throw new ArgumentNullException("rawUrl");
			}
			rawUrl = rawUrl.Trim();
			if (rawUrl.Length == 0)
			{
				return null;
			}
			if (UrlPath.IsAppRelativePath(rawUrl))
			{
				rawUrl = UrlPath.MakeVirtualPathAppAbsolute(rawUrl);
			}
			this.BuildSiteMap();
			return base.ReturnNodeIfAccessible((SiteMapNode)this.UrlTable[rawUrl]);
		}

		/// <summary>Retrieves the child site map nodes of a specific <see cref="T:System.Web.SiteMapNode" /> object.</summary>
		/// <param name="node">The <see cref="T:System.Web.SiteMapNode" /> for which to retrieve all child site map nodes. </param>
		/// <returns>A read-only <see cref="T:System.Web.SiteMapNodeCollection" /> that contains the child site map nodes of <paramref name="node" />. If security trimming is enabled, the collection contains only site map nodes that the user is permitted to see.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="node" /> is <see langword="null" />. </exception>
		// Token: 0x06000F3D RID: 3901 RVA: 0x0002B9DC File Offset: 0x00029BDC
		public override SiteMapNodeCollection GetChildNodes(SiteMapNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			this.BuildSiteMap();
			SiteMapNodeCollection siteMapNodeCollection = (SiteMapNodeCollection)this.ChildNodeCollectionTable[node];
			if (siteMapNodeCollection == null)
			{
				SiteMapNode siteMapNode = (SiteMapNode)this.KeyTable[node.Key];
				if (siteMapNode != null)
				{
					siteMapNodeCollection = (SiteMapNodeCollection)this.ChildNodeCollectionTable[siteMapNode];
				}
			}
			if (siteMapNodeCollection == null)
			{
				return SiteMapNodeCollection.Empty;
			}
			if (!base.SecurityTrimmingEnabled)
			{
				return SiteMapNodeCollection.ReadOnly(siteMapNodeCollection);
			}
			HttpContext httpContext = HttpContext.Current;
			SiteMapNodeCollection siteMapNodeCollection2 = new SiteMapNodeCollection(siteMapNodeCollection.Count);
			foreach (object obj in siteMapNodeCollection)
			{
				SiteMapNode siteMapNode2 = (SiteMapNode)obj;
				if (siteMapNode2.IsAccessibleToUser(httpContext))
				{
					siteMapNodeCollection2.Add(siteMapNode2);
				}
			}
			return SiteMapNodeCollection.ReadOnly(siteMapNodeCollection2);
		}

		/// <summary>Retrieves the parent site map node of a specific <see cref="T:System.Web.SiteMapNode" /> object.</summary>
		/// <param name="node">The <see cref="T:System.Web.SiteMapNode" /> for which to retrieve the parent site map node. </param>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents the parent of the specified <see cref="T:System.Web.SiteMapNode" />; otherwise, <see langword="null" />, if no parent site map node exists or the user is not permitted to see the parent site map node.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="node" /> is <see langword="null" />. </exception>
		// Token: 0x06000F3E RID: 3902 RVA: 0x0002BACC File Offset: 0x00029CCC
		public override SiteMapNode GetParentNode(SiteMapNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			this.BuildSiteMap();
			SiteMapNode siteMapNode = (SiteMapNode)this.ParentNodeTable[node];
			if (siteMapNode == null)
			{
				SiteMapNode siteMapNode2 = (SiteMapNode)this.KeyTable[node.Key];
				if (siteMapNode2 != null)
				{
					siteMapNode = (SiteMapNode)this.ParentNodeTable[siteMapNode2];
				}
			}
			if (siteMapNode == null && this.ParentProvider != null)
			{
				siteMapNode = this.ParentProvider.GetParentNode(node);
			}
			return base.ReturnNodeIfAccessible(siteMapNode);
		}

		/// <summary>Removes the specified <see cref="T:System.Web.SiteMapNode" /> object from all site map node collections that are tracked by the site map provider.</summary>
		/// <param name="node">The site map node to remove from the site map node collections. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="node" /> is <see langword="null" />. </exception>
		// Token: 0x06000F3F RID: 3903 RVA: 0x0002BB50 File Offset: 0x00029D50
		protected internal override void RemoveNode(SiteMapNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			object @lock = this._lock;
			lock (@lock)
			{
				SiteMapNode siteMapNode = (SiteMapNode)this.ParentNodeTable[node];
				if (this.ParentNodeTable.Contains(node))
				{
					this.ParentNodeTable.Remove(node);
				}
				if (siteMapNode != null)
				{
					SiteMapNodeCollection siteMapNodeCollection = (SiteMapNodeCollection)this.ChildNodeCollectionTable[siteMapNode];
					if (siteMapNodeCollection != null && siteMapNodeCollection.Contains(node))
					{
						siteMapNodeCollection.Remove(node);
					}
				}
				string url = node.Url;
				if (url != null && url.Length > 0 && this.UrlTable.Contains(url))
				{
					this.UrlTable.Remove(url);
				}
				string key = node.Key;
				if (this.KeyTable.Contains(key))
				{
					this.KeyTable.Remove(key);
				}
			}
		}

		// Token: 0x040005D2 RID: 1490
		private Hashtable _childNodeCollectionTable;

		// Token: 0x040005D3 RID: 1491
		private Hashtable _keyTable;

		// Token: 0x040005D4 RID: 1492
		private Hashtable _parentNodeTable;

		// Token: 0x040005D5 RID: 1493
		private Hashtable _urlTable;
	}
}
