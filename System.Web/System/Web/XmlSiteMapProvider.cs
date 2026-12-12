using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration;
using System.Configuration.Provider;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.UI;
using System.Web.Util;
using System.Xml;

namespace System.Web
{
	/// <summary>
	///     The <see cref="T:System.Web.XmlSiteMapProvider" /> class is derived from the <see cref="T:System.Web.SiteMapProvider" /> class and is the default site map provider for ASP.NET. The <see cref="T:System.Web.XmlSiteMapProvider" /> class generates site map trees from XML files with the file name extension .sitemap.</summary>
	// Token: 0x02000111 RID: 273
	public class XmlSiteMapProvider : StaticSiteMapProvider, IDisposable
	{
		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x0600111B RID: 4379 RVA: 0x0002EEB8 File Offset: 0x0002D0B8
		private ArrayList ChildProviderList
		{
			get
			{
				ArrayList arrayList = this._childProviderList;
				if (arrayList == null)
				{
					object @lock = this._lock;
					lock (@lock)
					{
						if (this._childProviderList == null)
						{
							arrayList = ArrayList.ReadOnly(new ArrayList(this.ChildProviderTable.Keys));
							this._childProviderList = arrayList;
						}
						else
						{
							arrayList = this._childProviderList;
						}
					}
				}
				return arrayList;
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x0600111C RID: 4380 RVA: 0x0002EF2C File Offset: 0x0002D12C
		private Hashtable ChildProviderTable
		{
			get
			{
				if (this._childProviderTable == null)
				{
					object @lock = this._lock;
					lock (@lock)
					{
						if (this._childProviderTable == null)
						{
							this._childProviderTable = new Hashtable();
						}
					}
				}
				return this._childProviderTable;
			}
		}

		/// <summary>Gets the root node of the site map.</summary>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents the root node of the site map; otherwise, <see langword="null" />, if security trimming is enabled and the root node is not accessible to the current user.</returns>
		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x0600111D RID: 4381 RVA: 0x0002EF88 File Offset: 0x0002D188
		public override SiteMapNode RootNode
		{
			get
			{
				this.BuildSiteMap();
				SiteMapNode siteMapNode = base.ReturnNodeIfAccessible(this._siteMapNode);
				return XmlSiteMapProvider.ApplyModifierIfExists(siteMapNode);
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.SiteMapNode" /> object that represents the currently requested page.</summary>
		/// <returns>The site map object that represents the currently requested page.</returns>
		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x0600111E RID: 4382 RVA: 0x0002EFAF File Offset: 0x0002D1AF
		public override SiteMapNode CurrentNode
		{
			get
			{
				return XmlSiteMapProvider.ApplyModifierIfExists(base.CurrentNode);
			}
		}

		/// <summary>Returns the parent node of the site map.</summary>
		/// <param name="node">The <see cref="T:System.Web.SiteMapNode" /> object to get the parent node from.</param>
		/// <returns>The parent node of the site map.</returns>
		// Token: 0x0600111F RID: 4383 RVA: 0x0002EFBC File Offset: 0x0002D1BC
		public override SiteMapNode GetParentNode(SiteMapNode node)
		{
			SiteMapNode parentNode = base.GetParentNode(node);
			return XmlSiteMapProvider.ApplyModifierIfExists(parentNode);
		}

		/// <summary>Returns the child nodes of the site map.</summary>
		/// <param name="node">The <see cref="T:System.Web.SiteMapNode" /> object to get child nodes from.</param>
		/// <returns>A collection of site map nodes.</returns>
		// Token: 0x06001120 RID: 4384 RVA: 0x0002EFD8 File Offset: 0x0002D1D8
		public override SiteMapNodeCollection GetChildNodes(SiteMapNode node)
		{
			SiteMapNodeCollection childNodes = base.GetChildNodes(node);
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null || !httpContext.Response.UsePathModifier || childNodes.Count == 0)
			{
				return childNodes;
			}
			SiteMapNodeCollection siteMapNodeCollection = new SiteMapNodeCollection(childNodes.Count);
			foreach (object obj in childNodes)
			{
				SiteMapNode siteMapNode = (SiteMapNode)obj;
				siteMapNodeCollection.Add(XmlSiteMapProvider.ApplyModifierIfExists(siteMapNode));
			}
			return siteMapNodeCollection;
		}

		/// <summary>Adds a <see cref="T:System.Web.SiteMapNode" /> object to the collections that are maintained by the current provider.</summary>
		/// <param name="node">The <see cref="T:System.Web.SiteMapNode" /> to add to the provider.</param>
		/// <param name="parentNode">The <see cref="T:System.Web.SiteMapNode" /> under which to add <paramref name="node" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="node" /> or <paramref name="parentNode" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The current <see cref="T:System.Web.XmlSiteMapProvider" /> is not the provider associated with <paramref name="node" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">A node with the same URL or key is already registered with the <see cref="T:System.Web.XmlSiteMapProvider" />. - or -A duplicate site map node has been encountered programmatically, such as when linking two site map providers.- or -
		///         <paramref name="node" /> is the root node of the <see cref="T:System.Web.XmlSiteMapProvider" />.</exception>
		// Token: 0x06001121 RID: 4385 RVA: 0x0002F06C File Offset: 0x0002D26C
		protected internal override void AddNode(SiteMapNode node, SiteMapNode parentNode)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (parentNode == null)
			{
				throw new ArgumentNullException("parentNode");
			}
			SiteMapProvider provider = node.Provider;
			SiteMapProvider provider2 = parentNode.Provider;
			if (provider != this)
			{
				throw new ArgumentException(SR.GetString("XmlSiteMapProvider_cannot_add_node", new object[] { node.ToString() }), "node");
			}
			if (provider2 != this)
			{
				throw new ArgumentException(SR.GetString("XmlSiteMapProvider_cannot_add_node", new object[] { parentNode.ToString() }), "parentNode");
			}
			object @lock = this._lock;
			lock (@lock)
			{
				this.RemoveNode(node);
				this.AddNodeInternal(node, parentNode, null);
			}
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x0002F130 File Offset: 0x0002D330
		private void AddNodeInternal(SiteMapNode node, SiteMapNode parentNode, XmlNode xmlNode)
		{
			object @lock = this._lock;
			lock (@lock)
			{
				string url = node.Url;
				string key = node.Key;
				bool flag2 = false;
				if (!string.IsNullOrEmpty(url))
				{
					if (base.UrlTable[url] != null)
					{
						if (xmlNode != null)
						{
							throw new ConfigurationErrorsException(SR.GetString("XmlSiteMapProvider_Multiple_Nodes_With_Identical_Url", new object[] { url }), xmlNode);
						}
						throw new InvalidOperationException(SR.GetString("XmlSiteMapProvider_Multiple_Nodes_With_Identical_Url", new object[] { url }));
					}
					else
					{
						flag2 = true;
					}
				}
				if (base.KeyTable.Contains(key))
				{
					if (xmlNode != null)
					{
						throw new ConfigurationErrorsException(SR.GetString("XmlSiteMapProvider_Multiple_Nodes_With_Identical_Key", new object[] { key }), xmlNode);
					}
					throw new InvalidOperationException(SR.GetString("XmlSiteMapProvider_Multiple_Nodes_With_Identical_Key", new object[] { key }));
				}
				else
				{
					if (flag2)
					{
						base.UrlTable[url] = node;
					}
					base.KeyTable[key] = node;
					if (parentNode != null)
					{
						base.ParentNodeTable[node] = parentNode;
						if (base.ChildNodeCollectionTable[parentNode] == null)
						{
							base.ChildNodeCollectionTable[parentNode] = new SiteMapNodeCollection();
						}
						((SiteMapNodeCollection)base.ChildNodeCollectionTable[parentNode]).Add(node);
					}
				}
			}
		}

		/// <summary>Links a child site map provider to the current provider. </summary>
		/// <param name="providerName">The name of one of the <see cref="T:System.Web.SiteMapProvider" /> objects currently registered in the <see cref="P:System.Web.SiteMap.Providers" />.</param>
		/// <param name="parentNode">A site map node of the current site map provider under which the root node and all nodes of the child provider is added.</param>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Web.SiteMapNode.Provider" /> property of the <paramref name="parentNode" /> does not reference the current provider. </exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="parentNode" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">
		///         <paramref name="providerName" /> cannot be resolved.</exception>
		/// <exception cref="T:System.InvalidOperationException">The site map file used by <paramref name="providerName" /> is already in use within the provider hierarchy. -or-The root node returned by <paramref name="providerName" /> is <see langword="null" />.-or-The root node returned by <paramref name="providerName" /> has a URL or key that is already registered with the parent <see cref="T:System.Web.XmlSiteMapProvider" />.   </exception>
		// Token: 0x06001123 RID: 4387 RVA: 0x0002F284 File Offset: 0x0002D484
		protected virtual void AddProvider(string providerName, SiteMapNode parentNode)
		{
			if (parentNode == null)
			{
				throw new ArgumentNullException("parentNode");
			}
			if (parentNode.Provider != this)
			{
				throw new ArgumentException(SR.GetString("XmlSiteMapProvider_cannot_add_node", new object[] { parentNode.ToString() }), "parentNode");
			}
			SiteMapNode nodeFromProvider = this.GetNodeFromProvider(providerName);
			this.AddNodeInternal(nodeFromProvider, parentNode, null);
		}

		/// <summary>Loads the site map information from an XML file and builds it in memory.</summary>
		/// <returns>Returns the root <see cref="T:System.Web.SiteMapNode" /> of the site map navigation structure.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.XmlSiteMapProvider" /> was not initialized properly.- or -A <see langword="siteMapFile" /> is parsed for a <see langword="&lt;siteMapNode&gt;" /> that is not unique.- or -The file specified by the <see langword="siteMapFile" /> does not have the file name extension .sitemap.- or -The file specified by the <see langword="siteMapFile" /> does not exist.- or -A provider configured in the <see langword="provider" /> of a <see langword="&lt;siteMapNode&gt;" /> returns a null root node. </exception>
		/// <exception cref="T:System.ArgumentException">The <see langword="siteMapFile" /> is specified but the path lies outside the current directory structure for the application.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">There is an error loading the configuration file.- or -The top element of the configuration file is not <see langword="named &lt;siteMap&gt;" />.- or - More than one top node exists in the configuration file.- or -A child of the <see langword="&lt;siteMap&gt;" /> has a name other than <see langword="&lt;siteMapNode&gt;" />. - or -An unexpected attribute is parsed for the <see langword="&lt;siteMapNode&gt;" />.- or -Sub-elements are nested beneath a <see langword="&lt;siteMapNode&gt;" /> where the <see langword="provider" /> is set.- or -The <see langword="roles" /> of the <see langword="&lt;siteMapNode&gt;" /> contain characters that are not valid.- or - A <see langword="url" /> is parsed for a <see langword="&lt;siteMapNode&gt;" /> that is not unique.- or - A <see cref="T:System.Web.SiteMapNode" /> was encountered with a duplicate value for <see cref="P:System.Web.SiteMapNode.Key" />. - or -The <see cref="P:System.Web.SiteMapNode.ResourceKey" /> or <see cref="P:System.Web.SiteMapNode.Title" /> was specified on a <see cref="T:System.Web.SiteMapNode" /> or a <see langword="custom" /> attribute defined for the node contained an explicit resource expression.- or -An explicit resource expression was applied either to the <see cref="P:System.Web.SiteMapNode.Title" /> or <see cref="P:System.Web.SiteMapNode.Description" /> or to a <see langword="custom" /> attribute of a <see cref="T:System.Web.SiteMapNode" /> but the explicit information was not valid.- or -An error occurred while parsing the <see cref="P:System.Web.SiteMapNode.Url" /> of a <see cref="T:System.Web.SiteMapNode" />.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">A named provider cannot be found in the current site map providers collection. </exception>
		/// <exception cref="T:System.ArgumentNullException">A <see langword="&lt;siteMapNode&gt;" /> referencing a site map file contains an empty string for the <see langword="siteMapFile" />.</exception>
		/// <exception cref="T:System.Web.HttpException">A <see langword="siteMapFile" /> of a <see langword="&lt;siteMapNode&gt;" /> uses a physical path.- or -An error occurred while attempting to parse the virtual path to the file specified in the <see langword="siteMapFile" />.</exception>
		// Token: 0x06001124 RID: 4388 RVA: 0x0002F2E0 File Offset: 0x0002D4E0
		public override SiteMapNode BuildSiteMap()
		{
			SiteMapNode siteMapNode = this._siteMapNode;
			if (siteMapNode != null)
			{
				return siteMapNode;
			}
			XmlDocument configDocument = this.GetConfigDocument();
			object @lock = this._lock;
			SiteMapNode siteMapNode2;
			lock (@lock)
			{
				if (this._siteMapNode != null)
				{
					siteMapNode2 = this._siteMapNode;
				}
				else
				{
					this.Clear();
					this.CheckSiteMapFileExists();
					try
					{
						using (Stream stream = this._normalizedVirtualPath.OpenFile())
						{
							XmlReader xmlReader = new XmlTextReader(stream);
							configDocument.Load(xmlReader);
						}
					}
					catch (XmlException ex)
					{
						string text = this._virtualPath.VirtualPathString;
						string text2 = this._normalizedVirtualPath.MapPathInternal();
						if (text2 != null && HttpRuntime.HasPathDiscoveryPermission(text2))
						{
							text = text2;
						}
						throw new ConfigurationErrorsException(SR.GetString("XmlSiteMapProvider_Error_loading_Config_file", new object[] { this._virtualPath, ex.Message }), ex, text, ex.LineNumber);
					}
					catch (Exception ex2)
					{
						throw new ConfigurationErrorsException(SR.GetString("XmlSiteMapProvider_Error_loading_Config_file", new object[] { this._virtualPath, ex2.Message }), ex2);
					}
					XmlNode xmlNode = null;
					foreach (object obj in configDocument.ChildNodes)
					{
						XmlNode xmlNode2 = (XmlNode)obj;
						if (string.Equals(xmlNode2.Name, "siteMap", StringComparison.Ordinal))
						{
							xmlNode = xmlNode2;
							break;
						}
					}
					if (xmlNode == null)
					{
						throw new ConfigurationErrorsException(SR.GetString("XmlSiteMapProvider_Top_Element_Must_Be_SiteMap"), configDocument);
					}
					bool flag2 = false;
					HandlerBase.GetAndRemoveBooleanAttribute(xmlNode, "enableLocalization", ref flag2);
					base.EnableLocalization = flag2;
					XmlNode xmlNode3 = null;
					foreach (object obj2 in xmlNode.ChildNodes)
					{
						XmlNode xmlNode4 = (XmlNode)obj2;
						if (xmlNode4.NodeType == XmlNodeType.Element)
						{
							if (!"siteMapNode".Equals(xmlNode4.Name))
							{
								throw new ConfigurationErrorsException(SR.GetString("XmlSiteMapProvider_Only_SiteMapNode_Allowed"), xmlNode4);
							}
							if (xmlNode3 != null)
							{
								throw new ConfigurationErrorsException(SR.GetString("XmlSiteMapProvider_Only_One_SiteMapNode_Required_At_Top"), xmlNode4);
							}
							xmlNode3 = xmlNode4;
						}
					}
					if (xmlNode3 == null)
					{
						throw new ConfigurationErrorsException(SR.GetString("XmlSiteMapProvider_Only_One_SiteMapNode_Required_At_Top"), xmlNode);
					}
					Queue queue = new Queue(50);
					queue.Enqueue(null);
					queue.Enqueue(xmlNode3);
					this._siteMapNode = this.ConvertFromXmlNode(queue);
					siteMapNode2 = this._siteMapNode;
				}
			}
			return siteMapNode2;
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x0002F5EC File Offset: 0x0002D7EC
		private void CheckSiteMapFileExists()
		{
			if (!Util.VirtualFileExistsWithAssert(this._normalizedVirtualPath))
			{
				throw new InvalidOperationException(SR.GetString("XmlSiteMapProvider_FileName_does_not_exist", new object[] { this._virtualPath }));
			}
		}

		/// <summary>Removes all elements in the collections of child and parent site map nodes and site map providers that the <see cref="T:System.Web.XmlSiteMapProvider" /> object internally tracks as part of its state.</summary>
		// Token: 0x06001126 RID: 4390 RVA: 0x0002F61C File Offset: 0x0002D81C
		protected override void Clear()
		{
			object @lock = this._lock;
			lock (@lock)
			{
				this.ChildProviderTable.Clear();
				this._siteMapNode = null;
				this._childProviderList = null;
				base.Clear();
			}
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x0002F678 File Offset: 0x0002D878
		private SiteMapNode ConvertFromXmlNode(Queue queue)
		{
			SiteMapNode siteMapNode = null;
			while (queue.Count != 0)
			{
				SiteMapNode siteMapNode2 = (SiteMapNode)queue.Dequeue();
				XmlNode xmlNode = (XmlNode)queue.Dequeue();
				if (!"siteMapNode".Equals(xmlNode.Name))
				{
					throw new ConfigurationErrorsException(SR.GetString("XmlSiteMapProvider_Only_SiteMapNode_Allowed"), xmlNode);
				}
				string text = null;
				HandlerBase.GetAndRemoveNonEmptyStringAttribute(xmlNode, "provider", ref text);
				SiteMapNode siteMapNode3;
				if (text != null)
				{
					siteMapNode3 = this.GetNodeFromProvider(text);
					HandlerBase.CheckForUnrecognizedAttributes(xmlNode);
					HandlerBase.CheckForNonCommentChildNodes(xmlNode);
				}
				else
				{
					string text2 = null;
					HandlerBase.GetAndRemoveNonEmptyStringAttribute(xmlNode, "siteMapFile", ref text2);
					if (text2 != null)
					{
						siteMapNode3 = this.GetNodeFromSiteMapFile(xmlNode, VirtualPath.Create(text2));
					}
					else
					{
						siteMapNode3 = this.GetNodeFromXmlNode(xmlNode, queue);
					}
				}
				this.AddNodeInternal(siteMapNode3, siteMapNode2, xmlNode);
				if (siteMapNode == null)
				{
					siteMapNode = siteMapNode3;
				}
			}
			return siteMapNode;
		}

		/// <summary>Notifies the file monitor of the Web.sitemap file that the <see cref="T:System.Web.XmlSiteMapProvider" /> object no longer requires the file to be monitored. The <see cref="M:System.Web.XmlSiteMapProvider.Dispose(System.Boolean)" /> method takes a Boolean parameter indicating whether the method is called by user code.</summary>
		/// <param name="disposing">
		///       <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06001128 RID: 4392 RVA: 0x0002F73E File Offset: 0x0002D93E
		protected virtual void Dispose(bool disposing)
		{
			if (this._handler != null)
			{
				HttpRuntime.FileChangesMonitor.StopMonitoringFile(this._filename, this._handler);
			}
		}

		/// <summary>Notifies the file monitor of the Web.sitemap file that the <see cref="T:System.Web.XmlSiteMapProvider" /> object no longer requires the file to be monitored.</summary>
		// Token: 0x06001129 RID: 4393 RVA: 0x0002F75E File Offset: 0x0002D95E
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x0002F770 File Offset: 0x0002D970
		private void EnsureChildSiteMapProviderUpToDate(SiteMapProvider childProvider)
		{
			SiteMapNode siteMapNode = (SiteMapNode)this.ChildProviderTable[childProvider];
			SiteMapNode siteMapNode2 = childProvider.GetRootNodeCore();
			if (siteMapNode2 == null)
			{
				throw new ProviderException(SR.GetString("XmlSiteMapProvider_invalid_sitemapnode_returned", new object[] { childProvider.Name }));
			}
			if (!siteMapNode.Equals(siteMapNode2))
			{
				if (siteMapNode == null)
				{
					return;
				}
				object @lock = this._lock;
				lock (@lock)
				{
					siteMapNode = (SiteMapNode)this.ChildProviderTable[childProvider];
					if (siteMapNode != null)
					{
						siteMapNode2 = childProvider.GetRootNodeCore();
						if (siteMapNode2 == null)
						{
							throw new ProviderException(SR.GetString("XmlSiteMapProvider_invalid_sitemapnode_returned", new object[] { childProvider.Name }));
						}
						if (!siteMapNode.Equals(siteMapNode2))
						{
							if (this._siteMapNode.Equals(siteMapNode))
							{
								base.UrlTable.Remove(siteMapNode.Url);
								base.KeyTable.Remove(siteMapNode.Key);
								base.UrlTable.Add(siteMapNode2.Url, siteMapNode2);
								base.KeyTable.Add(siteMapNode2.Key, siteMapNode2);
								this._siteMapNode = siteMapNode2;
							}
							SiteMapNode siteMapNode3 = (SiteMapNode)base.ParentNodeTable[siteMapNode];
							if (siteMapNode3 != null)
							{
								SiteMapNodeCollection siteMapNodeCollection = (SiteMapNodeCollection)base.ChildNodeCollectionTable[siteMapNode3];
								int num = siteMapNodeCollection.IndexOf(siteMapNode);
								if (num != -1)
								{
									siteMapNodeCollection.Remove(siteMapNode);
									siteMapNodeCollection.Insert(num, siteMapNode2);
								}
								else
								{
									siteMapNodeCollection.Add(siteMapNode2);
								}
								base.ParentNodeTable[siteMapNode2] = siteMapNode3;
								base.ParentNodeTable.Remove(siteMapNode);
								base.UrlTable.Remove(siteMapNode.Url);
								base.KeyTable.Remove(siteMapNode.Key);
								base.UrlTable.Add(siteMapNode2.Url, siteMapNode2);
								base.KeyTable.Add(siteMapNode2.Key, siteMapNode2);
							}
							else
							{
								XmlSiteMapProvider xmlSiteMapProvider = this.ParentProvider as XmlSiteMapProvider;
								if (xmlSiteMapProvider != null)
								{
									xmlSiteMapProvider.EnsureChildSiteMapProviderUpToDate(this);
								}
							}
							this.ChildProviderTable[childProvider] = siteMapNode2;
							this._childProviderList = null;
						}
					}
				}
			}
		}

		/// <summary>Retrieves a <see cref="T:System.Web.SiteMapNode" /> object that represents the page at the specified URL.</summary>
		/// <param name="rawUrl">A URL that identifies the page for which to retrieve a <see cref="T:System.Web.SiteMapNode" />. </param>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents the page identified by <paramref name="rawURL" />.</returns>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">A child provider linked to the current site map provider returned a node that is not valid.</exception>
		// Token: 0x0600112B RID: 4395 RVA: 0x0002F994 File Offset: 0x0002DB94
		public override SiteMapNode FindSiteMapNode(string rawUrl)
		{
			SiteMapNode siteMapNode = base.FindSiteMapNode(rawUrl);
			if (siteMapNode == null)
			{
				foreach (object obj in this.ChildProviderList)
				{
					SiteMapProvider siteMapProvider = (SiteMapProvider)obj;
					this.EnsureChildSiteMapProviderUpToDate(siteMapProvider);
					siteMapNode = siteMapProvider.FindSiteMapNode(rawUrl);
					if (siteMapNode != null)
					{
						return siteMapNode;
					}
				}
				return siteMapNode;
			}
			return siteMapNode;
		}

		/// <summary>Retrieves a <see cref="T:System.Web.SiteMapNode" /> object based on a specified key.</summary>
		/// <param name="key">A lookup key with which to search for a <see cref="T:System.Web.SiteMapNode" />.</param>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents the page identified by <paramref name="key" />; otherwise, <see langword="null" />, if security trimming is enabled and the node cannot be shown to the current user or the node is not found by <paramref name="key" /> in the node collection.</returns>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">A child provider linked to the current site map provider returned a node that is not valid.</exception>
		// Token: 0x0600112C RID: 4396 RVA: 0x0002FA10 File Offset: 0x0002DC10
		public override SiteMapNode FindSiteMapNodeFromKey(string key)
		{
			SiteMapNode siteMapNode = base.FindSiteMapNodeFromKey(key);
			if (siteMapNode == null)
			{
				foreach (object obj in this.ChildProviderList)
				{
					SiteMapProvider siteMapProvider = (SiteMapProvider)obj;
					this.EnsureChildSiteMapProviderUpToDate(siteMapProvider);
					siteMapNode = siteMapProvider.FindSiteMapNodeFromKey(key);
					if (siteMapNode != null)
					{
						return siteMapNode;
					}
				}
				return siteMapNode;
			}
			return siteMapNode;
		}

		// Token: 0x0600112D RID: 4397 RVA: 0x0002FA8C File Offset: 0x0002DC8C
		private XmlDocument GetConfigDocument()
		{
			if (this._document != null)
			{
				return this._document;
			}
			if (!this._initialized)
			{
				throw new InvalidOperationException(SR.GetString("XmlSiteMapProvider_Not_Initialized"));
			}
			if (this._virtualPath == null)
			{
				throw new ArgumentException(SR.GetString("XmlSiteMapProvider_missing_siteMapFile", new object[] { "siteMapFile" }));
			}
			if (!this._virtualPath.Extension.Equals(".sitemap", StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidOperationException(SR.GetString("XmlSiteMapProvider_Invalid_Extension", new object[] { this._virtualPath }));
			}
			this._normalizedVirtualPath = this._virtualPath.CombineWithAppRoot();
			this._normalizedVirtualPath.FailIfNotWithinAppRoot();
			this.CheckSiteMapFileExists();
			this._parentSiteMapFileCollection = new StringCollection();
			XmlSiteMapProvider xmlSiteMapProvider = this.ParentProvider as XmlSiteMapProvider;
			if (xmlSiteMapProvider != null && xmlSiteMapProvider._parentSiteMapFileCollection != null)
			{
				if (xmlSiteMapProvider._parentSiteMapFileCollection.Contains(this._normalizedVirtualPath.VirtualPathString))
				{
					throw new InvalidOperationException(SR.GetString("XmlSiteMapProvider_FileName_already_in_use", new object[] { this._virtualPath }));
				}
				foreach (string text in xmlSiteMapProvider._parentSiteMapFileCollection)
				{
					this._parentSiteMapFileCollection.Add(text);
				}
			}
			this._parentSiteMapFileCollection.Add(this._normalizedVirtualPath.VirtualPathString);
			this._filename = HostingEnvironment.MapPathInternal(this._normalizedVirtualPath);
			if (!string.IsNullOrEmpty(this._filename))
			{
				this._handler = new FileChangeEventHandler(this.OnConfigFileChange);
				HttpRuntime.FileChangesMonitor.StartMonitoringFile(this._filename, this._handler);
				base.ResourceKey = new FileInfo(this._filename).Name;
			}
			this._document = new ConfigXmlDocument();
			return this._document;
		}

		// Token: 0x0600112E RID: 4398 RVA: 0x0002FC70 File Offset: 0x0002DE70
		private SiteMapNode GetNodeFromProvider(string providerName)
		{
			SiteMapProvider providerFromName = this.GetProviderFromName(providerName);
			if (providerFromName is XmlSiteMapProvider)
			{
				XmlSiteMapProvider xmlSiteMapProvider = (XmlSiteMapProvider)providerFromName;
				StringCollection stringCollection = new StringCollection();
				if (this._parentSiteMapFileCollection != null)
				{
					foreach (string text in this._parentSiteMapFileCollection)
					{
						stringCollection.Add(text);
					}
				}
				xmlSiteMapProvider.BuildSiteMap();
				stringCollection.Add(this._normalizedVirtualPath.VirtualPathString);
				if (stringCollection.Contains(VirtualPath.GetVirtualPathString(xmlSiteMapProvider._normalizedVirtualPath)))
				{
					throw new InvalidOperationException(SR.GetString("XmlSiteMapProvider_FileName_already_in_use", new object[] { xmlSiteMapProvider._virtualPath }));
				}
				xmlSiteMapProvider._parentSiteMapFileCollection = stringCollection;
			}
			SiteMapNode rootNodeCore = providerFromName.GetRootNodeCore();
			if (rootNodeCore == null)
			{
				throw new InvalidOperationException(SR.GetString("XmlSiteMapProvider_invalid_GetRootNodeCore", new object[] { providerFromName.Name }));
			}
			this.ChildProviderTable.Add(providerFromName, rootNodeCore);
			this._childProviderList = null;
			providerFromName.ParentProvider = this;
			return rootNodeCore;
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x0002FD90 File Offset: 0x0002DF90
		private SiteMapNode GetNodeFromSiteMapFile(XmlNode xmlNode, VirtualPath siteMapFile)
		{
			bool securityTrimmingEnabled = base.SecurityTrimmingEnabled;
			HandlerBase.GetAndRemoveBooleanAttribute(xmlNode, "securityTrimmingEnabled", ref securityTrimmingEnabled);
			HandlerBase.CheckForUnrecognizedAttributes(xmlNode);
			HandlerBase.CheckForNonCommentChildNodes(xmlNode);
			XmlSiteMapProvider xmlSiteMapProvider = new XmlSiteMapProvider();
			siteMapFile = this._normalizedVirtualPath.Parent.Combine(siteMapFile);
			xmlSiteMapProvider.ParentProvider = this;
			xmlSiteMapProvider.Initialize(siteMapFile, securityTrimmingEnabled);
			xmlSiteMapProvider.BuildSiteMap();
			SiteMapNode siteMapNode = xmlSiteMapProvider._siteMapNode;
			this.ChildProviderTable.Add(xmlSiteMapProvider, siteMapNode);
			this._childProviderList = null;
			return siteMapNode;
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x0002FE0C File Offset: 0x0002E00C
		private void HandleResourceAttribute(XmlNode xmlNode, ref NameValueCollection collection, string attrName, ref string text, bool allowImplicitResource)
		{
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			string text2 = text.TrimStart(new char[] { ' ' });
			if (text2 != null && text2.Length > 10 && text2.ToLower(CultureInfo.InvariantCulture).StartsWith("$resources:", StringComparison.Ordinal))
			{
				if (!allowImplicitResource)
				{
					throw new ConfigurationErrorsException(SR.GetString("XmlSiteMapProvider_multiple_resource_definition", new object[] { attrName }), xmlNode);
				}
				string text3 = text2.Substring(11);
				if (text3.Length == 0)
				{
					throw new ConfigurationErrorsException(SR.GetString("XmlSiteMapProvider_resourceKey_cannot_be_empty"), xmlNode);
				}
				int num = text3.IndexOf(',');
				if (num == -1)
				{
					throw new ConfigurationErrorsException(SR.GetString("XmlSiteMapProvider_invalid_resource_key", new object[] { text3 }), xmlNode);
				}
				string text4 = text3.Substring(0, num);
				string text5 = text3.Substring(num + 1);
				int num2 = text5.IndexOf(',');
				if (num2 != -1)
				{
					text = text5.Substring(num2 + 1);
					text5 = text5.Substring(0, num2);
				}
				else
				{
					text = null;
				}
				if (collection == null)
				{
					collection = new NameValueCollection();
				}
				collection.Add(attrName, text4.Trim());
				collection.Add(attrName, text5.Trim());
			}
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x0002FF40 File Offset: 0x0002E140
		private SiteMapNode GetNodeFromXmlNode(XmlNode xmlNode, Queue queue)
		{
			SiteMapNode siteMapNode = null;
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			string text5 = null;
			HandlerBase.GetAndRemoveStringAttribute(xmlNode, "url", ref text2);
			HandlerBase.GetAndRemoveStringAttribute(xmlNode, "title", ref text);
			HandlerBase.GetAndRemoveStringAttribute(xmlNode, "description", ref text3);
			HandlerBase.GetAndRemoveStringAttribute(xmlNode, "roles", ref text4);
			HandlerBase.GetAndRemoveStringAttribute(xmlNode, "resourceKey", ref text5);
			if (!string.IsNullOrEmpty(text5) && !this.ValidateResource(base.ResourceKey, text5 + ".title"))
			{
				text5 = null;
			}
			HandlerBase.CheckForbiddenAttribute(xmlNode, "securityTrimmingEnabled");
			NameValueCollection nameValueCollection = null;
			bool flag = string.IsNullOrEmpty(text5);
			this.HandleResourceAttribute(xmlNode, ref nameValueCollection, "title", ref text, flag);
			this.HandleResourceAttribute(xmlNode, ref nameValueCollection, "description", ref text3, flag);
			ArrayList arrayList = new ArrayList();
			if (text4 != null)
			{
				int num = text4.IndexOf('?');
				if (num != -1)
				{
					throw new ConfigurationErrorsException(SR.GetString("Auth_rule_names_cant_contain_char", new object[] { text4[num].ToString(CultureInfo.InvariantCulture) }), xmlNode);
				}
				foreach (string text6 in text4.Split(XmlSiteMapProvider._seperators))
				{
					string text7 = text6.Trim();
					if (text7.Length > 0)
					{
						arrayList.Add(text7);
					}
				}
			}
			arrayList = ArrayList.ReadOnly(arrayList);
			string text8 = null;
			if (!string.IsNullOrEmpty(text2))
			{
				text2 = text2.Trim();
				if (!UrlPath.IsAbsolutePhysicalPath(text2) && UrlPath.IsRelativeUrl(text2))
				{
					text2 = UrlPath.Combine(HttpRuntime.AppDomainAppVirtualPathString, text2);
				}
				string text9 = HttpUtility.UrlDecode(text2);
				if (!string.Equals(text2, text9, StringComparison.Ordinal))
				{
					throw new ConfigurationErrorsException(SR.GetString("Property_Had_Malformed_Url", new object[] { "url", text2 }), xmlNode);
				}
				text8 = text2.ToLowerInvariant();
			}
			else
			{
				text8 = Guid.NewGuid().ToString();
			}
			XmlSiteMapProvider.ReadOnlyNameValueCollection readOnlyNameValueCollection = new XmlSiteMapProvider.ReadOnlyNameValueCollection();
			readOnlyNameValueCollection.SetReadOnly(false);
			foreach (object obj in xmlNode.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				string value = xmlAttribute.Value;
				this.HandleResourceAttribute(xmlNode, ref nameValueCollection, xmlAttribute.Name, ref value, flag);
				readOnlyNameValueCollection[xmlAttribute.Name] = value;
			}
			readOnlyNameValueCollection.SetReadOnly(true);
			siteMapNode = new SiteMapNode(this, text8, text2, text, text3, arrayList, readOnlyNameValueCollection, nameValueCollection, text5);
			siteMapNode.ReadOnly = true;
			foreach (object obj2 in xmlNode.ChildNodes)
			{
				XmlNode xmlNode2 = (XmlNode)obj2;
				if (xmlNode2.NodeType == XmlNodeType.Element)
				{
					queue.Enqueue(siteMapNode);
					queue.Enqueue(xmlNode2);
				}
			}
			return siteMapNode;
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x00030234 File Offset: 0x0002E434
		private SiteMapProvider GetProviderFromName(string providerName)
		{
			SiteMapProvider siteMapProvider = SiteMap.Providers[providerName];
			if (siteMapProvider == null)
			{
				throw new ProviderException(SR.GetString("Provider_Not_Found", new object[] { providerName }));
			}
			return siteMapProvider;
		}

		/// <summary>Retrieves the top-level node of the current site map data structure.</summary>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents the top-level node in the current site map data structure.</returns>
		// Token: 0x06001133 RID: 4403 RVA: 0x0003026B File Offset: 0x0002E46B
		protected internal override SiteMapNode GetRootNodeCore()
		{
			this.BuildSiteMap();
			return this._siteMapNode;
		}

		/// <summary>Initializes the <see cref="T:System.Web.XmlSiteMapProvider" /> object. The <see cref="M:System.Web.XmlSiteMapProvider.Initialize(System.String,System.Collections.Specialized.NameValueCollection)" /> method does not actually build a site map, it only prepares the state of the <see cref="T:System.Web.XmlSiteMapProvider" /> to do so.</summary>
		/// <param name="name">The <see cref="T:System.Web.XmlSiteMapProvider" /> to initialize. </param>
		/// <param name="attributes">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> that can contain additional attributes to help initialize <paramref name="name" />. These attributes are read from the <see cref="T:System.Web.XmlSiteMapProvider" /> configuration in the Web.config file. </param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.XmlSiteMapProvider" /> is initialized more than once.</exception>
		/// <exception cref="T:System.Web.HttpException">A <see cref="T:System.Web.SiteMapNode" /> used a physical path to reference a site map file.- or -An error occurred while attempting to parse the virtual path supplied for the <see langword="siteMapFile" /> attribute.</exception>
		// Token: 0x06001134 RID: 4404 RVA: 0x0003027C File Offset: 0x0002E47C
		public override void Initialize(string name, NameValueCollection attributes)
		{
			if (this._initialized)
			{
				throw new InvalidOperationException(SR.GetString("XmlSiteMapProvider_Cannot_Be_Inited_Twice"));
			}
			if (attributes != null)
			{
				if (string.IsNullOrEmpty(attributes["description"]))
				{
					attributes.Remove("description");
					attributes.Add("description", SR.GetString("XmlSiteMapProvider_Description"));
				}
				string text = null;
				ProviderUtil.GetAndRemoveStringAttribute(attributes, "siteMapFile", name, ref text);
				this._virtualPath = VirtualPath.CreateAllowNull(text);
			}
			base.Initialize(name, attributes);
			if (attributes != null)
			{
				ProviderUtil.CheckUnrecognizedAttributes(attributes, name);
			}
			this._initialized = true;
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x0003030C File Offset: 0x0002E50C
		private void Initialize(VirtualPath virtualPath, bool secuityTrimmingEnabled)
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection.Add("siteMapFile", virtualPath.VirtualPathString);
			nameValueCollection.Add("securityTrimmingEnabled", Util.GetStringFromBool(secuityTrimmingEnabled));
			this.Initialize(virtualPath.VirtualPathString, nameValueCollection);
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x00030350 File Offset: 0x0002E550
		private void OnConfigFileChange(object sender, FileChangeEvent e)
		{
			XmlSiteMapProvider xmlSiteMapProvider = this.ParentProvider as XmlSiteMapProvider;
			if (xmlSiteMapProvider != null)
			{
				xmlSiteMapProvider.OnConfigFileChange(sender, e);
			}
			this.Clear();
		}

		/// <summary>Removes the specified <see cref="T:System.Web.SiteMapNode" /> object from all node collections that are tracked by the provider.</summary>
		/// <param name="node">The node to remove from the node collections.</param>
		/// <exception cref="T:System.InvalidOperationException">
		///         <paramref name="node" /> is the root node of the site map provider that owns it.- or -
		///         <paramref name="node" /> is not managed by the provider or by a provider in the chain of parent providers for this provider.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="node" /> is <see langword="null" />. </exception>
		// Token: 0x06001137 RID: 4407 RVA: 0x0003037C File Offset: 0x0002E57C
		protected internal override void RemoveNode(SiteMapNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			SiteMapProvider provider = node.Provider;
			if (provider != this)
			{
				for (SiteMapProvider siteMapProvider = provider.ParentProvider; siteMapProvider != this; siteMapProvider = siteMapProvider.ParentProvider)
				{
					if (siteMapProvider == null)
					{
						throw new InvalidOperationException(SR.GetString("XmlSiteMapProvider_cannot_remove_node", new object[]
						{
							node.ToString(),
							this.Name,
							provider.Name
						}));
					}
				}
			}
			if (node.Equals(provider.GetRootNodeCore()))
			{
				throw new InvalidOperationException(SR.GetString("SiteMapProvider_cannot_remove_root_node"));
			}
			if (provider != this)
			{
				provider.RemoveNode(node);
			}
			base.RemoveNode(node);
		}

		/// <summary>Removes a linked child site map provider from the hierarchy for the current provider.</summary>
		/// <param name="providerName">The name of one of the <see cref="T:System.Web.SiteMapProvider" /> objects currently registered in the <see cref="P:System.Web.SiteMap.Providers" />.</param>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">
		///         <paramref name="providerName" /> cannot be resolved.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///         <paramref name="providerName" /> is not a registered child provider of the current site map provider.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="providerName" /> is <see langword="null" />.</exception>
		// Token: 0x06001138 RID: 4408 RVA: 0x0003041C File Offset: 0x0002E61C
		protected virtual void RemoveProvider(string providerName)
		{
			if (providerName == null)
			{
				throw new ArgumentNullException("providerName");
			}
			object @lock = this._lock;
			lock (@lock)
			{
				SiteMapProvider providerFromName = this.GetProviderFromName(providerName);
				SiteMapNode siteMapNode = (SiteMapNode)this.ChildProviderTable[providerFromName];
				if (siteMapNode == null)
				{
					throw new InvalidOperationException(SR.GetString("XmlSiteMapProvider_cannot_find_provider", new object[] { providerFromName.Name, this.Name }));
				}
				providerFromName.ParentProvider = null;
				this.ChildProviderTable.Remove(providerFromName);
				this._childProviderList = null;
				base.RemoveNode(siteMapNode);
			}
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x000304CC File Offset: 0x0002E6CC
		private bool ValidateResource(string classKey, string resourceKey)
		{
			try
			{
				HttpContext.GetGlobalResourceObject(classKey, resourceKey);
			}
			catch (MissingManifestResourceException)
			{
				return false;
			}
			return true;
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x000304FC File Offset: 0x0002E6FC
		private static SiteMapNode ApplyModifierIfExists(SiteMapNode node)
		{
			HttpContext httpContext = HttpContext.Current;
			if (node == null || httpContext == null || !httpContext.Response.UsePathModifier)
			{
				return node;
			}
			SiteMapNode siteMapNode = node.Clone();
			siteMapNode.Url = httpContext.Response.ApplyAppPathModifier(node.Url);
			return siteMapNode;
		}

		// Token: 0x0400068F RID: 1679
		private string _filename;

		// Token: 0x04000690 RID: 1680
		private VirtualPath _virtualPath;

		// Token: 0x04000691 RID: 1681
		private VirtualPath _normalizedVirtualPath;

		// Token: 0x04000692 RID: 1682
		private SiteMapNode _siteMapNode;

		// Token: 0x04000693 RID: 1683
		private XmlDocument _document;

		// Token: 0x04000694 RID: 1684
		private bool _initialized;

		// Token: 0x04000695 RID: 1685
		private FileChangeEventHandler _handler;

		// Token: 0x04000696 RID: 1686
		private StringCollection _parentSiteMapFileCollection;

		// Token: 0x04000697 RID: 1687
		private const string _providerAttribute = "provider";

		// Token: 0x04000698 RID: 1688
		private const string _siteMapFileAttribute = "siteMapFile";

		// Token: 0x04000699 RID: 1689
		private const string _siteMapNodeName = "siteMapNode";

		// Token: 0x0400069A RID: 1690
		private const string _xmlSiteMapFileExtension = ".sitemap";

		// Token: 0x0400069B RID: 1691
		private const string _resourcePrefix = "$resources:";

		// Token: 0x0400069C RID: 1692
		private const int _resourcePrefixLength = 10;

		// Token: 0x0400069D RID: 1693
		private const char _resourceKeySeparator = ',';

		// Token: 0x0400069E RID: 1694
		private static readonly char[] _seperators = new char[] { ';', ',' };

		// Token: 0x0400069F RID: 1695
		private ArrayList _childProviderList;

		// Token: 0x040006A0 RID: 1696
		private Hashtable _childProviderTable;

		// Token: 0x020008F7 RID: 2295
		private class ReadOnlyNameValueCollection : NameValueCollection
		{
			// Token: 0x06006874 RID: 26740 RVA: 0x00173B3D File Offset: 0x00171D3D
			public ReadOnlyNameValueCollection()
			{
				base.IsReadOnly = true;
			}

			// Token: 0x06006875 RID: 26741 RVA: 0x00173B4C File Offset: 0x00171D4C
			internal void SetReadOnly(bool isReadonly)
			{
				base.IsReadOnly = isReadonly;
			}
		}
	}
}
