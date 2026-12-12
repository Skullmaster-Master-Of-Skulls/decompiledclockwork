using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Resources;
using System.Web.Compilation;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Util;

namespace System.Web
{
	/// <summary>Represents a node in the hierarchical site map structure such as that described by the <see cref="T:System.Web.SiteMap" /> class and classes that implement the abstract <see cref="T:System.Web.SiteMapProvider" /> class.</summary>
	// Token: 0x020000F6 RID: 246
	public class SiteMapNode : ICloneable, IHierarchyData, INavigateUIData
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.SiteMapNode" /> class, using the specified <paramref name="key" /> to identify the page that the node represents and the site map provider that manages the node.</summary>
		/// <param name="provider">The <see cref="T:System.Web.SiteMapProvider" /> with which the node is associated. </param>
		/// <param name="key">A provider-specific lookup key.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <see cref="T:System.Web.SiteMapProvider" /> is <see langword="null" />. - or -
		///         <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06000E93 RID: 3731 RVA: 0x00029950 File Offset: 0x00027B50
		public SiteMapNode(SiteMapProvider provider, string key)
			: this(provider, key, null, null, null, null, null, null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.SiteMapNode" /> class using the specified URL, a <paramref name="key" /> to identify the page that the node represents, and the site map provider that manages the node.</summary>
		/// <param name="provider">The <see cref="T:System.Web.SiteMapProvider" /> with which the node is associated. </param>
		/// <param name="key">A provider-specific lookup key.</param>
		/// <param name="url">The URL of the page that the node represents within the site. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <see cref="T:System.Web.SiteMapProvider" /> is <see langword="null" />. - or -
		///         <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06000E94 RID: 3732 RVA: 0x0002996C File Offset: 0x00027B6C
		public SiteMapNode(SiteMapProvider provider, string key, string url)
			: this(provider, key, url, null, null, null, null, null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.SiteMapNode" /> class using the specified URL, a <paramref name="key" /> to identify the page that the node represents, a title, and the site map provider that manages the node.</summary>
		/// <param name="provider">The <see cref="T:System.Web.SiteMapProvider" /> with which the node is associated. </param>
		/// <param name="key">A provider-specific lookup key.</param>
		/// <param name="url">The URL of the page that the node represents within the site. </param>
		/// <param name="title">A label for the node, often displayed by navigation controls. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <see cref="T:System.Web.SiteMapProvider" /> is <see langword="null" />. - or -
		///         <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06000E95 RID: 3733 RVA: 0x00029988 File Offset: 0x00027B88
		public SiteMapNode(SiteMapProvider provider, string key, string url, string title)
			: this(provider, key, url, title, null, null, null, null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.SiteMapNode" /> class using the specified URL, a <paramref name="key" /> to identify the page that the node represents, a title and description, and the site map provider that manages the node.</summary>
		/// <param name="provider">The <see cref="T:System.Web.SiteMapProvider" /> with which the node is associated. </param>
		/// <param name="key">A provider-specific lookup key.</param>
		/// <param name="url">The URL of the page that the node represents within the site. </param>
		/// <param name="title">A label for the node, often displayed by navigation controls. </param>
		/// <param name="description">A description of the page that the node represents. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <see cref="T:System.Web.SiteMapProvider" /> is <see langword="null" />. - or -
		///         <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06000E96 RID: 3734 RVA: 0x000299A8 File Offset: 0x00027BA8
		public SiteMapNode(SiteMapProvider provider, string key, string url, string title, string description)
			: this(provider, key, url, title, description, null, null, null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.SiteMapNode" /> class using the specified site map provider that manages the node, URL, title, description, roles, additional attributes, and explicit and implicit resource keys for localization.</summary>
		/// <param name="provider">The <see cref="T:System.Web.SiteMapProvider" /> with which the node is associated. </param>
		/// <param name="key">A provider-specific lookup key. </param>
		/// <param name="url">The URL of the page that the node represents within the site. </param>
		/// <param name="title">A label for the node, often displayed by navigation controls. </param>
		/// <param name="description">A description of the page that the node represents. </param>
		/// <param name="roles">An <see cref="T:System.Collections.IList" /> of roles that are allowed to view the page represented by the <see cref="T:System.Web.SiteMapNode" />. </param>
		/// <param name="attributes">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> of additional attributes used to initialize the <see cref="T:System.Web.SiteMapNode" />. </param>
		/// <param name="explicitResourceKeys">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> of explicit resource keys used for localization. </param>
		/// <param name="implicitResourceKey">An implicit resource key used for localization.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <see cref="T:System.Web.SiteMapProvider" /> is <see langword="null" />. - or -
		///         <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06000E97 RID: 3735 RVA: 0x000299C8 File Offset: 0x00027BC8
		public SiteMapNode(SiteMapProvider provider, string key, string url, string title, string description, IList roles, NameValueCollection attributes, NameValueCollection explicitResourceKeys, string implicitResourceKey)
		{
			this._provider = provider;
			this._title = title;
			this._description = description;
			this._roles = roles;
			this._attributes = attributes;
			this._key = key;
			this._resourceKeys = explicitResourceKeys;
			this._resourceKey = implicitResourceKey;
			if (url != null)
			{
				this._url = url.Trim();
			}
			this._virtualPath = this.CreateVirtualPathFromUrl(this._url);
			if (this._key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (this._provider == null)
			{
				throw new ArgumentNullException("provider");
			}
		}

		/// <summary>Gets or sets a collection of additional attributes beyond the strongly typed properties that are defined for the <see cref="T:System.Web.SiteMapNode" /> class.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.NameValueCollection" /> of additional attributes for the <see cref="T:System.Web.SiteMapNode" /> beyond <see cref="P:System.Web.SiteMapNode.Title" />, <see cref="P:System.Web.SiteMapNode.Description" />, <see cref="P:System.Web.SiteMapNode.Url" />, and <see cref="P:System.Web.SiteMapNode.Roles" />; otherwise, <see langword="null" />, if no attributes exist.</returns>
		/// <exception cref="T:System.InvalidOperationException">The node is read-only.</exception>
		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000E98 RID: 3736 RVA: 0x00029A60 File Offset: 0x00027C60
		// (set) Token: 0x06000E99 RID: 3737 RVA: 0x00029A68 File Offset: 0x00027C68
		protected NameValueCollection Attributes
		{
			get
			{
				return this._attributes;
			}
			set
			{
				if (this._readonly)
				{
					throw new InvalidOperationException(SR.GetString("SiteMapNode_readonly", new object[] { "Attributes" }));
				}
				this._attributes = value;
			}
		}

		/// <summary>Gets or sets a custom attribute from the <see cref="P:System.Web.SiteMapNode.Attributes" /> collection or a resource string based on the specified key.</summary>
		/// <param name="key">A string that identifies the attribute or resource string to retrieve.</param>
		/// <returns>A custom attribute or resource string identified by <paramref name="key" />; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The node is read-only.</exception>
		// Token: 0x1700050A RID: 1290
		public virtual string this[string key]
		{
			get
			{
				string text = null;
				if (this._attributes != null)
				{
					text = this._attributes[key];
				}
				if (this._provider.EnableLocalization)
				{
					string text2 = this.GetImplicitResourceString(key);
					if (text2 != null)
					{
						return text2;
					}
					text2 = this.GetExplicitResourceString(key, text, true);
					if (text2 != null)
					{
						return text2;
					}
				}
				return text;
			}
			set
			{
				if (this._readonly)
				{
					throw new InvalidOperationException(SR.GetString("SiteMapNode_readonly", new object[] { "Item" }));
				}
				if (this._attributes == null)
				{
					this._attributes = new NameValueCollection();
				}
				this._attributes[key] = value;
			}
		}

		/// <summary>Gets or sets all the child nodes of the current <see cref="T:System.Web.SiteMapNode" /> object from the associated <see cref="T:System.Web.SiteMapProvider" /> provider.</summary>
		/// <returns>A read-only <see cref="T:System.Web.SiteMapNodeCollection" /> of child nodes, if any exist for the current node; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The node is read-only.</exception>
		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06000E9C RID: 3740 RVA: 0x00029B3B File Offset: 0x00027D3B
		// (set) Token: 0x06000E9D RID: 3741 RVA: 0x00029B58 File Offset: 0x00027D58
		public virtual SiteMapNodeCollection ChildNodes
		{
			get
			{
				if (this._childNodesSet)
				{
					return this._childNodes;
				}
				return this._provider.GetChildNodes(this);
			}
			set
			{
				if (this._readonly)
				{
					throw new InvalidOperationException(SR.GetString("SiteMapNode_readonly", new object[] { "ChildNodes" }));
				}
				this._childNodes = value;
				this._childNodesSet = true;
			}
		}

		/// <summary>Gets or sets a description for the <see cref="T:System.Web.SiteMapNode" />. </summary>
		/// <returns>A string that represents a description of the node; otherwise, <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The node is read-only.</exception>
		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06000E9E RID: 3742 RVA: 0x00029B90 File Offset: 0x00027D90
		// (set) Token: 0x06000E9F RID: 3743 RVA: 0x00029BE7 File Offset: 0x00027DE7
		[Localizable(true)]
		public virtual string Description
		{
			get
			{
				if (this._provider.EnableLocalization)
				{
					string text = this.GetImplicitResourceString("description");
					if (text != null)
					{
						return text;
					}
					text = this.GetExplicitResourceString("description", this._description, true);
					if (text != null)
					{
						return text;
					}
				}
				if (this._description != null)
				{
					return this._description;
				}
				return string.Empty;
			}
			set
			{
				if (this._readonly)
				{
					throw new InvalidOperationException(SR.GetString("SiteMapNode_readonly", new object[] { "Description" }));
				}
				this._description = value;
			}
		}

		/// <summary>Gets a string representing a lookup key for a site map node.</summary>
		/// <returns>A string representing a lookup key.</returns>
		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06000EA0 RID: 3744 RVA: 0x00029C16 File Offset: 0x00027E16
		public string Key
		{
			get
			{
				return this._key;
			}
		}

		/// <summary>Gets a value indicating whether the current <see cref="T:System.Web.SiteMapNode" /> has any child nodes.</summary>
		/// <returns>
		///     <see langword="true" /> if the node has children; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x00029C20 File Offset: 0x00027E20
		public virtual bool HasChildNodes
		{
			get
			{
				IList childNodes = this.ChildNodes;
				return childNodes != null && childNodes.Count > 0;
			}
		}

		/// <summary>Gets the next <see cref="T:System.Web.SiteMapNode" /> node on the same hierarchical level as the current one, relative to the <see cref="P:System.Web.SiteMapNode.ParentNode" /> property (if one exists).</summary>
		/// <returns>The next <see cref="T:System.Web.SiteMapNode" />, serially, after the current one, under the parent node; otherwise, <see langword="null" />, if no parent exists, there is no node that follows this one, or security trimming is enabled and the user cannot view the parent or next sibling nodes.</returns>
		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06000EA2 RID: 3746 RVA: 0x00029C44 File Offset: 0x00027E44
		public virtual SiteMapNode NextSibling
		{
			get
			{
				IList siblingNodes = this.SiblingNodes;
				if (siblingNodes == null)
				{
					return null;
				}
				int num = siblingNodes.IndexOf(this);
				if (num >= 0 && num < siblingNodes.Count - 1)
				{
					return (SiteMapNode)siblingNodes[num + 1];
				}
				return null;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.SiteMapNode" /> object that is the parent of the current node.</summary>
		/// <returns>The parent <see cref="T:System.Web.SiteMapNode" />; otherwise, <see langword="null" />, if security trimming is enabled and the user cannot view the parent node.</returns>
		/// <exception cref="T:System.InvalidOperationException">The node is read-only.</exception>
		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x00029C84 File Offset: 0x00027E84
		// (set) Token: 0x06000EA4 RID: 3748 RVA: 0x00029CA1 File Offset: 0x00027EA1
		public virtual SiteMapNode ParentNode
		{
			get
			{
				if (this._parentNodeSet)
				{
					return this._parentNode;
				}
				return this._provider.GetParentNode(this);
			}
			set
			{
				if (this._readonly)
				{
					throw new InvalidOperationException(SR.GetString("SiteMapNode_readonly", new object[] { "ParentNode" }));
				}
				this._parentNode = value;
				this._parentNodeSet = true;
			}
		}

		/// <summary>Gets the previous <see cref="T:System.Web.SiteMapNode" /> object on the same level as the current one, relative to the <see cref="P:System.Web.SiteMapNode.ParentNode" /> object (if one exists).</summary>
		/// <returns>The previous <see cref="T:System.Web.SiteMapNode" />, serially, before the current one, under the parent node; otherwise, <see langword="null" />, if no parent exists, there is no node before this one, or security trimming is enabled and the user cannot view the parent or previous sibling nodes.</returns>
		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06000EA5 RID: 3749 RVA: 0x00029CD8 File Offset: 0x00027ED8
		public virtual SiteMapNode PreviousSibling
		{
			get
			{
				IList siblingNodes = this.SiblingNodes;
				if (siblingNodes == null)
				{
					return null;
				}
				int num = siblingNodes.IndexOf(this);
				if (num > 0 && num <= siblingNodes.Count - 1)
				{
					return (SiteMapNode)siblingNodes[num - 1];
				}
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.SiteMapProvider" /> provider that the <see cref="T:System.Web.SiteMapNode" /> object is tracked by.</summary>
		/// <returns>The <see cref="T:System.Web.SiteMapProvider" /> that the <see cref="T:System.Web.SiteMapNode" /> is tracked by. </returns>
		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06000EA6 RID: 3750 RVA: 0x00029D18 File Offset: 0x00027F18
		public SiteMapProvider Provider
		{
			get
			{
				return this._provider;
			}
		}

		/// <summary>Gets or sets a value indicating whether the site map node can be modified.</summary>
		/// <returns>
		///     <see langword="true" /> if the site map node can be modified; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06000EA7 RID: 3751 RVA: 0x00029D20 File Offset: 0x00027F20
		// (set) Token: 0x06000EA8 RID: 3752 RVA: 0x00029D28 File Offset: 0x00027F28
		public bool ReadOnly
		{
			get
			{
				return this._readonly;
			}
			set
			{
				this._readonly = value;
			}
		}

		/// <summary>Gets or sets the resource key that is used to localize the <see cref="T:System.Web.SiteMapNode" />.</summary>
		/// <returns>A string containing the resource key name.</returns>
		/// <exception cref="T:System.InvalidOperationException">The node is read-only.</exception>
		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06000EA9 RID: 3753 RVA: 0x00029D31 File Offset: 0x00027F31
		// (set) Token: 0x06000EAA RID: 3754 RVA: 0x00029D39 File Offset: 0x00027F39
		public string ResourceKey
		{
			get
			{
				return this._resourceKey;
			}
			set
			{
				if (this._readonly)
				{
					throw new InvalidOperationException(SR.GetString("SiteMapNode_readonly", new object[] { "ResourceKey" }));
				}
				this._resourceKey = value;
			}
		}

		/// <summary>Gets or sets a collection of roles that are associated with the <see cref="T:System.Web.SiteMapNode" /> object, used during security trimming. </summary>
		/// <returns>An <see cref="T:System.Collections.IList" /> of roles.</returns>
		/// <exception cref="T:System.InvalidOperationException">The node is read-only.</exception>
		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x00029D68 File Offset: 0x00027F68
		// (set) Token: 0x06000EAC RID: 3756 RVA: 0x00029D70 File Offset: 0x00027F70
		public IList Roles
		{
			get
			{
				return this._roles;
			}
			set
			{
				if (this._readonly)
				{
					throw new InvalidOperationException(SR.GetString("SiteMapNode_readonly", new object[] { "Roles" }));
				}
				this._roles = value;
			}
		}

		/// <summary>Gets the root node of the root provider in a site map provider hierarchy. If no provider hierarchy exists, the <see cref="P:System.Web.SiteMapNode.RootNode" /> property gets the root node of the current provider. </summary>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents the root node of the site navigation structure.</returns>
		/// <exception cref="T:System.InvalidOperationException">The root node cannot be retrieved from the root provider.</exception>
		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06000EAD RID: 3757 RVA: 0x00029DA0 File Offset: 0x00027FA0
		public virtual SiteMapNode RootNode
		{
			get
			{
				SiteMapNode rootNode = this._provider.RootProvider.RootNode;
				if (rootNode == null)
				{
					string name = this._provider.RootProvider.Name;
					throw new InvalidOperationException(SR.GetString("SiteMapProvider_Invalid_RootNode", new object[] { name }));
				}
				return rootNode;
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06000EAE RID: 3758 RVA: 0x00029DF0 File Offset: 0x00027FF0
		private SiteMapNodeCollection SiblingNodes
		{
			get
			{
				SiteMapNode parentNode = this.ParentNode;
				if (parentNode != null)
				{
					return parentNode.ChildNodes;
				}
				return null;
			}
		}

		/// <summary>Gets or sets the title of the <see cref="T:System.Web.SiteMapNode" /> object. </summary>
		/// <returns>A string that represents the title of the node. The default is <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The node is read-only.</exception>
		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06000EAF RID: 3759 RVA: 0x00029E10 File Offset: 0x00028010
		// (set) Token: 0x06000EB0 RID: 3760 RVA: 0x00029E67 File Offset: 0x00028067
		[Localizable(true)]
		public virtual string Title
		{
			get
			{
				if (this._provider.EnableLocalization)
				{
					string text = this.GetImplicitResourceString("title");
					if (text != null)
					{
						return text;
					}
					text = this.GetExplicitResourceString("title", this._title, true);
					if (text != null)
					{
						return text;
					}
				}
				if (this._title != null)
				{
					return this._title;
				}
				return string.Empty;
			}
			set
			{
				if (this._readonly)
				{
					throw new InvalidOperationException(SR.GetString("SiteMapNode_readonly", new object[] { "Title" }));
				}
				this._title = value;
			}
		}

		/// <summary>Gets or sets the URL of the page that the <see cref="T:System.Web.SiteMapNode" /> object represents.</summary>
		/// <returns>The URL of the page that the node represents. The default is <see cref="F:System.String.Empty" />. </returns>
		/// <exception cref="T:System.InvalidOperationException">The node is read-only.</exception>
		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06000EB1 RID: 3761 RVA: 0x00029E96 File Offset: 0x00028096
		// (set) Token: 0x06000EB2 RID: 3762 RVA: 0x00029EAC File Offset: 0x000280AC
		public virtual string Url
		{
			get
			{
				if (this._url != null)
				{
					return this._url;
				}
				return string.Empty;
			}
			set
			{
				if (this._readonly)
				{
					throw new InvalidOperationException(SR.GetString("SiteMapNode_readonly", new object[] { "Url" }));
				}
				if (value != null)
				{
					this._url = value.Trim();
				}
				this._virtualPath = this.CreateVirtualPathFromUrl(this._url);
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06000EB3 RID: 3763 RVA: 0x00029F00 File Offset: 0x00028100
		internal VirtualPath VirtualPath
		{
			get
			{
				return this._virtualPath;
			}
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x00029F08 File Offset: 0x00028108
		private VirtualPath CreateVirtualPathFromUrl(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				return null;
			}
			if (!UrlPath.IsValidVirtualPathWithoutProtocol(url))
			{
				return null;
			}
			if (UrlPath.IsAbsolutePhysicalPath(url))
			{
				return null;
			}
			if (HttpRuntime.AppDomainAppVirtualPath == null)
			{
				return null;
			}
			if (UrlPath.IsRelativeUrl(url) && !UrlPath.IsAppRelativePath(url))
			{
				url = UrlPath.Combine(HttpRuntime.AppDomainAppVirtualPathString, url);
			}
			int num = url.IndexOf('?');
			if (num != -1)
			{
				url = url.Substring(0, num);
			}
			return VirtualPath.Create(url, VirtualPathOptions.AllowAbsolutePath | VirtualPathOptions.AllowAppRelativePath);
		}

		/// <summary>Creates a new node that is a copy of the current node.</summary>
		/// <returns>A new node that is a copy of the current node.</returns>
		// Token: 0x06000EB5 RID: 3765 RVA: 0x00029F78 File Offset: 0x00028178
		public virtual SiteMapNode Clone()
		{
			ArrayList arrayList = null;
			NameValueCollection nameValueCollection = null;
			NameValueCollection nameValueCollection2 = null;
			if (this._roles != null)
			{
				arrayList = new ArrayList(this._roles);
			}
			if (this._attributes != null)
			{
				nameValueCollection = new NameValueCollection(this._attributes);
			}
			if (this._resourceKeys != null)
			{
				nameValueCollection2 = new NameValueCollection(this._resourceKeys);
			}
			return new SiteMapNode(this._provider, this.Key, this.Url, this.Title, this.Description, arrayList, nameValueCollection, nameValueCollection2, this._resourceKey);
		}

		/// <summary>Creates a new copy that is a copy of the current node, optionally cloning all parent and ancestor nodes of the current node.</summary>
		/// <param name="cloneParentNodes">
		///       <see langword="true" /> to clone all parent and ancestor nodes of the current node; otherwise, <see langword="false" />.</param>
		/// <returns>A new node that is a copy of the current node.</returns>
		// Token: 0x06000EB6 RID: 3766 RVA: 0x00029FF8 File Offset: 0x000281F8
		public virtual SiteMapNode Clone(bool cloneParentNodes)
		{
			SiteMapNode siteMapNode = this.Clone();
			if (cloneParentNodes)
			{
				SiteMapNode siteMapNode2 = siteMapNode;
				SiteMapNode siteMapNode3 = this.ParentNode;
				while (siteMapNode3 != null)
				{
					SiteMapNode siteMapNode4 = siteMapNode3.Clone();
					siteMapNode2.ParentNode = siteMapNode4;
					siteMapNode4.ChildNodes = new SiteMapNodeCollection(siteMapNode2);
					siteMapNode3 = siteMapNode3.ParentNode;
					siteMapNode2 = siteMapNode4;
				}
			}
			return siteMapNode;
		}

		/// <summary>Gets a value indicating whether the current <see cref="T:System.Web.SiteMapNode" /> is identical to the specified object. </summary>
		/// <param name="obj">An object to compare to the current <see cref="T:System.Web.SiteMapNode" />. </param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="obj" /> is both a <see cref="T:System.Web.SiteMapNode" /> and identical to the current <see cref="T:System.Web.SiteMapNode" />; otherwise, <see langword="false" />. </returns>
		// Token: 0x06000EB7 RID: 3767 RVA: 0x0002A044 File Offset: 0x00028244
		public override bool Equals(object obj)
		{
			SiteMapNode siteMapNode = obj as SiteMapNode;
			return siteMapNode != null && this._key == siteMapNode.Key && string.Equals(this._url, siteMapNode._url, StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>Retrieves a read-only collection of all <see cref="T:System.Web.SiteMapNode" /> objects that are descendants of the calling node, regardless of the degree of separation.</summary>
		/// <returns>A read-only <see cref="T:System.Web.SiteMapNodeCollection" /> that represents all the descendants of a <see cref="T:System.Web.SiteMapNode" /> within the scope of the current provider.</returns>
		// Token: 0x06000EB8 RID: 3768 RVA: 0x0002A084 File Offset: 0x00028284
		public SiteMapNodeCollection GetAllNodes()
		{
			SiteMapNodeCollection siteMapNodeCollection = new SiteMapNodeCollection();
			this.GetAllNodesRecursive(siteMapNodeCollection);
			return SiteMapNodeCollection.ReadOnly(siteMapNodeCollection);
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x0002A0A4 File Offset: 0x000282A4
		private void GetAllNodesRecursive(SiteMapNodeCollection collection)
		{
			SiteMapNodeCollection childNodes = this.ChildNodes;
			if (childNodes != null && childNodes.Count > 0)
			{
				collection.AddRange(childNodes);
				foreach (object obj in childNodes)
				{
					SiteMapNode siteMapNode = (SiteMapNode)obj;
					siteMapNode.GetAllNodesRecursive(collection);
				}
			}
		}

		/// <summary>Retrieves the <see cref="T:System.Web.UI.WebControls.SiteMapDataSourceView" /> object that is associated with the current node.</summary>
		/// <param name="owner">A <see cref="T:System.Web.UI.WebControls.SiteMapDataSource" /> control that the view is associated with.</param>
		/// <param name="viewName">The name of the view.</param>
		/// <returns>A named <see cref="T:System.Web.UI.WebControls.SiteMapDataSourceView" /> for the current node.</returns>
		// Token: 0x06000EBA RID: 3770 RVA: 0x0002A114 File Offset: 0x00028314
		public SiteMapDataSourceView GetDataSourceView(SiteMapDataSource owner, string viewName)
		{
			return new SiteMapDataSourceView(owner, viewName, this);
		}

		/// <summary>Retrieves the <see cref="T:System.Web.UI.WebControls.SiteMapHierarchicalDataSourceView" /> object that is associated with the current node.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.SiteMapHierarchicalDataSourceView" /> for the current node.</returns>
		// Token: 0x06000EBB RID: 3771 RVA: 0x0002A11E File Offset: 0x0002831E
		public SiteMapHierarchicalDataSourceView GetHierarchicalDataSourceView()
		{
			return new SiteMapHierarchicalDataSourceView(this);
		}

		/// <summary>Retrieves a localized string based on a <see cref="T:System.Web.SiteMapNode" /> attribute to localize, a default string to return if no resource is found, and a Boolean value indicating whether to throw an exception if no resource is found. </summary>
		/// <param name="attributeName">The <see cref="T:System.Web.SiteMapNode" /> attribute to localize. </param>
		/// <param name="defaultValue">The default value to return if a matching resource is not found.</param>
		/// <param name="throwIfNotFound">
		///       <see langword="true" /> to throw an <see cref="T:System.InvalidOperationException" />, if an explicit resource is defined for <paramref name="attributeName" />, <paramref name="defaultValue" /> is <see langword="null" />, and a localized value is not found; otherwise, <see langword="false" />. </param>
		/// <returns>A string representing the localized attribute.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="attributeName" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.InvalidOperationException">A matching resource object was not found and <paramref name="throwIfNotFound" /> is <see langword="true" />. </exception>
		// Token: 0x06000EBC RID: 3772 RVA: 0x0002A128 File Offset: 0x00028328
		protected string GetExplicitResourceString(string attributeName, string defaultValue, bool throwIfNotFound)
		{
			if (attributeName == null)
			{
				throw new ArgumentNullException("attributeName");
			}
			string text = null;
			if (this._resourceKeys != null)
			{
				string[] values = this._resourceKeys.GetValues(attributeName);
				if (values != null && values.Length > 1)
				{
					try
					{
						text = ResourceExpressionBuilder.GetGlobalResourceObject(values[0], values[1]) as string;
					}
					catch (MissingManifestResourceException)
					{
						if (defaultValue != null)
						{
							return defaultValue;
						}
					}
					if (text == null && throwIfNotFound)
					{
						throw new InvalidOperationException(SR.GetString("Res_not_found_with_class_and_key", new object[]
						{
							values[0],
							values[1]
						}));
					}
					return text;
				}
			}
			return text;
		}

		/// <summary>Returns the hash code of the <see cref="T:System.Web.SiteMapNode" /> object. </summary>
		/// <returns>A 32-bit signed integer representing the hash code.</returns>
		// Token: 0x06000EBD RID: 3773 RVA: 0x0002A1C0 File Offset: 0x000283C0
		public override int GetHashCode()
		{
			return this._key.GetHashCode();
		}

		/// <summary>Gets a localized string based on the attribute name and <see cref="P:System.Web.SiteMapProvider.ResourceKey" /> property that is specified by the <see cref="T:System.Web.SiteMapProvider" /> by which the <see cref="T:System.Web.SiteMapNode" /> is tracked.</summary>
		/// <param name="attributeName">The <see cref="T:System.Web.SiteMapNode" /> attribute to localize.</param>
		/// <returns>A string representing the localized attribute. The default is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="attributeName" /> is <see langword="null" />. </exception>
		// Token: 0x06000EBE RID: 3774 RVA: 0x0002A1D0 File Offset: 0x000283D0
		protected string GetImplicitResourceString(string attributeName)
		{
			if (attributeName == null)
			{
				throw new ArgumentNullException("attributeName");
			}
			string text = null;
			if (!string.IsNullOrEmpty(this._resourceKey))
			{
				try
				{
					text = ResourceExpressionBuilder.GetGlobalResourceObject(this.Provider.ResourceKey, this.ResourceKey + "." + attributeName) as string;
				}
				catch
				{
				}
			}
			return text;
		}

		/// <summary>Gets a value indicating whether the specified site map node can be viewed by the user in the specified context.</summary>
		/// <param name="context">The <see cref="T:System.Web.HttpContext" /> that contains user information.</param>
		/// <returns>
		///     <see langword="true" /> if any one of the following conditions is met: the security trimming is enabled and the current user is a member of at least one of the roles allowing access to view the site map node; the current user is authorized specifically for the requested node's URL in the authorization element for the current application and the URL is located within the directory structure for the application; the current thread has an associated <see cref="T:System.Security.Principal.WindowsIdentity" /> that has file access to the requested node's URL and the URL is located within the directory structure for the application; or security trimming is not enabled and therefore any user is allowed to view the site map node; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The specified context is <see langword="null" />.</exception>
		// Token: 0x06000EBF RID: 3775 RVA: 0x0002A238 File Offset: 0x00028438
		public virtual bool IsAccessibleToUser(HttpContext context)
		{
			return this._provider.IsAccessibleToUser(context, this);
		}

		/// <summary>Gets a value indicating whether the current site map node is a child or a direct descendant of the specified node.</summary>
		/// <param name="node">The <see cref="T:System.Web.SiteMapNode" /> to check if the current node is a child or descendant of.</param>
		/// <returns>
		///     <see langword="true" /> if the current node is a child or descendant of the specified node; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000EC0 RID: 3776 RVA: 0x0002A248 File Offset: 0x00028448
		public virtual bool IsDescendantOf(SiteMapNode node)
		{
			for (SiteMapNode siteMapNode = this.ParentNode; siteMapNode != null; siteMapNode = siteMapNode.ParentNode)
			{
				if (siteMapNode.Equals(node))
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>Converts the value of this instance of the <see cref="T:System.Web.SiteMapNode" /> class to its equivalent string representation.</summary>
		/// <returns>The string representation of the value of this <see cref="T:System.Web.SiteMapNode" />.</returns>
		// Token: 0x06000EC1 RID: 3777 RVA: 0x0002A274 File Offset: 0x00028474
		public override string ToString()
		{
			return this.Title;
		}

		/// <summary>Creates a new node that is a copy of the current node. For a description of this member, see <see cref="M:System.ICloneable.Clone" />.</summary>
		/// <returns>A new node that is a copy of the current node.</returns>
		// Token: 0x06000EC2 RID: 3778 RVA: 0x0002A27C File Offset: 0x0002847C
		object ICloneable.Clone()
		{
			return this.Clone();
		}

		/// <summary>Gets a value that indicates whether the current <see cref="T:System.Web.SiteMapNode" /> object has any child nodes. For a description of this member, see <see cref="P:System.Web.UI.IHierarchyData.HasChildren" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the node has child nodes; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06000EC3 RID: 3779 RVA: 0x0002A284 File Offset: 0x00028484
		bool IHierarchyData.HasChildren
		{
			get
			{
				return this.HasChildNodes;
			}
		}

		/// <summary>Gets the hierarchical data item. For a description of this member, see <see cref="P:System.Web.UI.IHierarchyData.Item" />.</summary>
		/// <returns>An hierarchical data node object.</returns>
		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x00004335 File Offset: 0x00002535
		object IHierarchyData.Item
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets the path of the hierarchical data item. For a description of this member, see <see cref="P:System.Web.UI.IHierarchyData.Path" />.</summary>
		/// <returns>The path of the data item.</returns>
		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x0002A28C File Offset: 0x0002848C
		string IHierarchyData.Path
		{
			get
			{
				return this.Key;
			}
		}

		/// <summary>Gets a string that represents the type name of the hierarchical data item. For a description of this member, see <see cref="P:System.Web.UI.IHierarchyData.Type" />.</summary>
		/// <returns>The string named "SiteMapNode".</returns>
		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06000EC6 RID: 3782 RVA: 0x0002A294 File Offset: 0x00028494
		string IHierarchyData.Type
		{
			get
			{
				return SiteMapNode._siteMapNodeType;
			}
		}

		/// <summary>Retrieves the hierarchical children data items of the current item. For a description of this member, see <see cref="M:System.Web.UI.IHierarchyData.GetChildren" />.</summary>
		/// <returns>An <see cref="T:System.Web.UI.IHierarchicalEnumerable" /> that represents the immediate children of the current item in the hierarchy.</returns>
		// Token: 0x06000EC7 RID: 3783 RVA: 0x0002A29B File Offset: 0x0002849B
		IHierarchicalEnumerable IHierarchyData.GetChildren()
		{
			return this.ChildNodes;
		}

		/// <summary>Retrieves the hierarchical parent of the current item. For a description of this member, see <see cref="M:System.Web.UI.IHierarchyData.GetParent" />.</summary>
		/// <returns>An <see cref="T:System.Web.UI.IHierarchicalEnumerable" /> that represents the parent of the current item in the hierarchy.</returns>
		// Token: 0x06000EC8 RID: 3784 RVA: 0x0002A2A4 File Offset: 0x000284A4
		IHierarchyData IHierarchyData.GetParent()
		{
			SiteMapNode parentNode = this.ParentNode;
			if (parentNode == null)
			{
				return null;
			}
			return parentNode;
		}

		/// <summary>Gets the <see cref="P:System.Web.SiteMapNode.Description" /> property of the site map node. For a description of this member, see <see cref="P:System.Web.UI.INavigateUIData.Description" />. </summary>
		/// <returns>Text displayed in a ToolTip for a node of a navigation control; otherwise, <see cref="F:System.String.Empty" />, if no <see cref="P:System.Web.SiteMapNode.Description" /> is set.</returns>
		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06000EC9 RID: 3785 RVA: 0x0002A2BE File Offset: 0x000284BE
		string INavigateUIData.Description
		{
			get
			{
				return this.Description;
			}
		}

		/// <summary>Gets the <see cref="P:System.Web.SiteMapNode.Title" /> property of the site map node. For a description of this member, see <see cref="P:System.Web.UI.INavigateUIData.Name" />.</summary>
		/// <returns>Text that is displayed for a node of a navigation control; otherwise, <see cref="F:System.String.Empty" /> if no <see cref="P:System.Web.SiteMapNode.Title" /> is set for the node.</returns>
		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06000ECA RID: 3786 RVA: 0x0002A274 File Offset: 0x00028474
		string INavigateUIData.Name
		{
			get
			{
				return this.Title;
			}
		}

		/// <summary>Gets the <see cref="P:System.Web.SiteMapNode.Url" /> property of the site map node. For a description of this member, see <see cref="P:System.Web.UI.INavigateUIData.NavigateUrl" />.</summary>
		/// <returns>The URL to navigate to when the node is clicked; otherwise, <see cref="F:System.String.Empty" /> if no <see cref="P:System.Web.SiteMapNode.Url" /> is set for the node.</returns>
		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06000ECB RID: 3787 RVA: 0x0002A2C6 File Offset: 0x000284C6
		string INavigateUIData.NavigateUrl
		{
			get
			{
				return this.Url;
			}
		}

		/// <summary>Gets the <see cref="P:System.Web.SiteMapNode.Title" /> property of the site map node. For a description of this member, see <see cref="P:System.Web.UI.INavigateUIData.Value" />.</summary>
		/// <returns>A value that is not displayed; otherwise, <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06000ECC RID: 3788 RVA: 0x0002A274 File Offset: 0x00028474
		string INavigateUIData.Value
		{
			get
			{
				return this.Title;
			}
		}

		// Token: 0x040005A9 RID: 1449
		private static readonly string _siteMapNodeType = typeof(SiteMapNode).Name;

		// Token: 0x040005AA RID: 1450
		private SiteMapProvider _provider;

		// Token: 0x040005AB RID: 1451
		private bool _readonly;

		// Token: 0x040005AC RID: 1452
		private bool _parentNodeSet;

		// Token: 0x040005AD RID: 1453
		private bool _childNodesSet;

		// Token: 0x040005AE RID: 1454
		private VirtualPath _virtualPath;

		// Token: 0x040005AF RID: 1455
		private string _title;

		// Token: 0x040005B0 RID: 1456
		private string _description;

		// Token: 0x040005B1 RID: 1457
		private string _url;

		// Token: 0x040005B2 RID: 1458
		private string _key;

		// Token: 0x040005B3 RID: 1459
		private string _resourceKey;

		// Token: 0x040005B4 RID: 1460
		private IList _roles;

		// Token: 0x040005B5 RID: 1461
		private NameValueCollection _attributes;

		// Token: 0x040005B6 RID: 1462
		private NameValueCollection _resourceKeys;

		// Token: 0x040005B7 RID: 1463
		private SiteMapNode _parentNode;

		// Token: 0x040005B8 RID: 1464
		private SiteMapNodeCollection _childNodes;
	}
}
