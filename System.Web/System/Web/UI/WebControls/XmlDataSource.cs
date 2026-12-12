using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Caching;
using System.Web.Hosting;
using System.Web.Util;
using System.Xml;
using System.Xml.Xsl;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents an XML data source to data-bound controls.</summary>
	// Token: 0x02000521 RID: 1313
	[DefaultEvent("Transforming")]
	[DefaultProperty("DataFile")]
	[Designer("System.Web.UI.Design.WebControls.XmlDataSourceDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	[ToolboxBitmap(typeof(XmlDataSource))]
	[WebSysDescription("XmlDataSource_Description")]
	[WebSysDisplayName("XmlDataSource_DisplayName")]
	public class XmlDataSource : HierarchicalDataSourceControl, IDataSource, IListSource
	{
		// Token: 0x17001386 RID: 4998
		// (get) Token: 0x06004275 RID: 17013 RVA: 0x000D8DCB File Offset: 0x000D6FCB
		private DataSourceCache Cache
		{
			get
			{
				if (this._cache == null)
				{
					this._cache = new DataSourceCache();
					this._cache.Enabled = true;
				}
				return this._cache;
			}
		}

		/// <summary>Gets or sets the length of time, in seconds, that the data source control caches data it has retrieved.</summary>
		/// <returns>The number of seconds that the <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control caches the results of a data retrieval operation. The default value is 0.</returns>
		// Token: 0x17001387 RID: 4999
		// (get) Token: 0x06004276 RID: 17014 RVA: 0x000D8DF2 File Offset: 0x000D6FF2
		// (set) Token: 0x06004277 RID: 17015 RVA: 0x000D8DFF File Offset: 0x000D6FFF
		[DefaultValue(0)]
		[TypeConverter(typeof(DataSourceCacheDurationConverter))]
		[WebCategory("Cache")]
		[WebSysDescription("DataSourceCache_Duration")]
		public virtual int CacheDuration
		{
			get
			{
				return this.Cache.Duration;
			}
			set
			{
				this.Cache.Duration = value;
			}
		}

		/// <summary>Gets or sets the cache expiration policy that is combined with the cache duration to describe the caching behavior of the cache that the data source control uses.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.DataSourceCacheExpiry" /> values. The default cache expiration policy setting is <see cref="F:System.Web.UI.DataSourceCacheExpiry.Absolute" />.</returns>
		// Token: 0x17001388 RID: 5000
		// (get) Token: 0x06004278 RID: 17016 RVA: 0x000D8E0D File Offset: 0x000D700D
		// (set) Token: 0x06004279 RID: 17017 RVA: 0x000D8E1A File Offset: 0x000D701A
		[DefaultValue(DataSourceCacheExpiry.Absolute)]
		[WebCategory("Cache")]
		[WebSysDescription("DataSourceCache_ExpirationPolicy")]
		public virtual DataSourceCacheExpiry CacheExpirationPolicy
		{
			get
			{
				return this.Cache.ExpirationPolicy;
			}
			set
			{
				this.Cache.ExpirationPolicy = value;
			}
		}

		/// <summary>Gets or sets a user-defined key dependency that is linked to all data cache objects created by the data source control. All cache objects explicitly expire when the key expires.</summary>
		/// <returns>A key that identifies all cache objects created by the <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control.</returns>
		// Token: 0x17001389 RID: 5001
		// (get) Token: 0x0600427A RID: 17018 RVA: 0x000D8E28 File Offset: 0x000D7028
		// (set) Token: 0x0600427B RID: 17019 RVA: 0x000D8E35 File Offset: 0x000D7035
		[DefaultValue("")]
		[WebCategory("Cache")]
		[WebSysDescription("DataSourceCache_KeyDependency")]
		public virtual string CacheKeyDependency
		{
			get
			{
				return this.Cache.KeyDependency;
			}
			set
			{
				this.Cache.KeyDependency = value;
			}
		}

		/// <summary>Gets or sets the value of the cache key for the data source control from view state, or adds the cache key to view state.</summary>
		/// <returns>The value of the cache key, or an empty string if the cache key is not in view state.</returns>
		// Token: 0x1700138A RID: 5002
		// (get) Token: 0x0600427C RID: 17020 RVA: 0x000D8E43 File Offset: 0x000D7043
		// (set) Token: 0x0600427D RID: 17021 RVA: 0x000D8E63 File Offset: 0x000D7063
		[DefaultValue("")]
		[WebCategory("Cache")]
		[WebSysDescription("XmlDataSource_CacheKeyContext")]
		public virtual string CacheKeyContext
		{
			get
			{
				return ((string)this.ViewState["CacheKeyContext "]) ?? string.Empty;
			}
			set
			{
				this.ViewState["CacheKeyContext "] = value;
			}
		}

		/// <summary>Gets or sets a block of XML data that the data source control binds to.</summary>
		/// <returns>A string of inline XML data that the <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control binds to. The default value is <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The document is loading.</exception>
		// Token: 0x1700138B RID: 5003
		// (get) Token: 0x0600427E RID: 17022 RVA: 0x000D8E76 File Offset: 0x000D7076
		// (set) Token: 0x0600427F RID: 17023 RVA: 0x000D8E8C File Offset: 0x000D708C
		[DefaultValue("")]
		[Editor("System.ComponentModel.Design.MultilineStringEditor,System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TypeConverter("System.ComponentModel.MultilineStringConverter,System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
		[WebCategory("Data")]
		[WebSysDescription("XmlDataSource_Data")]
		public virtual string Data
		{
			get
			{
				if (this._data == null)
				{
					return string.Empty;
				}
				return this._data;
			}
			set
			{
				if (value != null)
				{
					value = value.Trim();
				}
				if (this.Data != value)
				{
					if (this._disallowChanges)
					{
						throw new InvalidOperationException(SR.GetString("XmlDataSource_CannotChangeWhileLoading", new object[] { "Data", this.ID }));
					}
					this._data = value;
					this._xmlDocument = null;
					this.OnDataSourceChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Specifies the file name of an XML file that the data source binds to.</summary>
		/// <returns>The absolute physical path or relative path of the XML file that contains data that the <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control represents. The default value is <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The document is loading.</exception>
		// Token: 0x1700138C RID: 5004
		// (get) Token: 0x06004280 RID: 17024 RVA: 0x000D8EFA File Offset: 0x000D70FA
		// (set) Token: 0x06004281 RID: 17025 RVA: 0x000D8F10 File Offset: 0x000D7110
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.XmlDataFileEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebCategory("Data")]
		[WebSysDescription("XmlDataSource_DataFile")]
		public virtual string DataFile
		{
			get
			{
				if (this._dataFile == null)
				{
					return string.Empty;
				}
				return this._dataFile;
			}
			set
			{
				if (this.DataFile != value)
				{
					if (this._disallowChanges)
					{
						throw new InvalidOperationException(SR.GetString("XmlDataSource_CannotChangeWhileLoading", new object[] { "DataFile", this.ID }));
					}
					this._dataFile = value;
					this._xmlDocument = null;
					this._writeableDataFile = null;
					this.OnDataSourceChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control has data caching enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if data caching is enabled for the data source control; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x1700138D RID: 5005
		// (get) Token: 0x06004282 RID: 17026 RVA: 0x000D8F7A File Offset: 0x000D717A
		// (set) Token: 0x06004283 RID: 17027 RVA: 0x000D8F87 File Offset: 0x000D7187
		[DefaultValue(true)]
		[WebCategory("Cache")]
		[WebSysDescription("DataSourceCache_Enabled")]
		public virtual bool EnableCaching
		{
			get
			{
				return this.Cache.Enabled;
			}
			set
			{
				this.Cache.Enabled = value;
			}
		}

		// Token: 0x1700138E RID: 5006
		// (get) Token: 0x06004284 RID: 17028 RVA: 0x000D8F95 File Offset: 0x000D7195
		internal bool IsModifiable
		{
			get
			{
				return string.IsNullOrEmpty(this.TransformFile) && string.IsNullOrEmpty(this.Transform) && !string.IsNullOrEmpty(this.WriteableDataFile);
			}
		}

		/// <summary>Gets or sets a block of Extensible Stylesheet Language (XSL) data that defines an XSLT transformation to be performed on the XML data managed by the <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control.</summary>
		/// <returns>A string of inline XSL that defines an XML transformation to be performed on the data contained in the <see cref="P:System.Web.UI.WebControls.XmlDataSource.Data" /> or <see cref="P:System.Web.UI.WebControls.XmlDataSource.DataFile" /> properties. The default value is <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The document is loading.</exception>
		// Token: 0x1700138F RID: 5007
		// (get) Token: 0x06004285 RID: 17029 RVA: 0x000D8FC1 File Offset: 0x000D71C1
		// (set) Token: 0x06004286 RID: 17030 RVA: 0x000D8FD8 File Offset: 0x000D71D8
		[DefaultValue("")]
		[Editor("System.ComponentModel.Design.MultilineStringEditor,System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TypeConverter("System.ComponentModel.MultilineStringConverter,System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
		[WebCategory("Data")]
		[WebSysDescription("XmlDataSource_Transform")]
		public virtual string Transform
		{
			get
			{
				if (this._transform == null)
				{
					return string.Empty;
				}
				return this._transform;
			}
			set
			{
				if (value != null)
				{
					value = value.Trim();
				}
				if (this.Transform != value)
				{
					if (this._disallowChanges)
					{
						throw new InvalidOperationException(SR.GetString("XmlDataSource_CannotChangeWhileLoading", new object[] { "Transform", this.ID }));
					}
					this._transform = value;
					this._xmlDocument = null;
					this.OnDataSourceChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Provides a list of XSLT arguments that are used with the style sheet defined by the <see cref="P:System.Web.UI.WebControls.XmlDataSource.Transform" /> or <see cref="P:System.Web.UI.WebControls.XmlDataSource.TransformFile" /> properties to perform a transformation on the XML data.</summary>
		/// <returns>An <see cref="T:System.Xml.Xsl.XsltArgumentList" /> object that contains XSLT parameters and objects to be applied to XML data when it is loaded by the <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control. The default value is <see langword="null" />.</returns>
		// Token: 0x17001390 RID: 5008
		// (get) Token: 0x06004287 RID: 17031 RVA: 0x000D9046 File Offset: 0x000D7246
		// (set) Token: 0x06004288 RID: 17032 RVA: 0x000D904E File Offset: 0x000D724E
		[Browsable(false)]
		public virtual XsltArgumentList TransformArgumentList
		{
			get
			{
				return this._transformArgumentList;
			}
			set
			{
				this._transformArgumentList = value;
			}
		}

		/// <summary>Specifies the file name of an Extensible Stylesheet Language (XSL) file (.xsl) that defines an XSLT transformation to be performed on the XML data managed by the <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control.</summary>
		/// <returns>The absolute physical path or relative path of the XSL style sheet file that defines an XML transformation to be performed on the data contained in the <see cref="P:System.Web.UI.WebControls.XmlDataSource.Data" /> or <see cref="P:System.Web.UI.WebControls.XmlDataSource.DataFile" /> properties. The default value is <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The document is loading.</exception>
		// Token: 0x17001391 RID: 5009
		// (get) Token: 0x06004289 RID: 17033 RVA: 0x000D9057 File Offset: 0x000D7257
		// (set) Token: 0x0600428A RID: 17034 RVA: 0x000D9070 File Offset: 0x000D7270
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.XslTransformFileEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebCategory("Data")]
		[WebSysDescription("XmlDataSource_TransformFile")]
		public virtual string TransformFile
		{
			get
			{
				if (this._transformFile == null)
				{
					return string.Empty;
				}
				return this._transformFile;
			}
			set
			{
				if (this.TransformFile != value)
				{
					if (this._disallowChanges)
					{
						throw new InvalidOperationException(SR.GetString("XmlDataSource_CannotChangeWhileLoading", new object[] { "TransformFile", this.ID }));
					}
					this._transformFile = value;
					this._xmlDocument = null;
					this.OnDataSourceChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x17001392 RID: 5010
		// (get) Token: 0x0600428B RID: 17035 RVA: 0x000D90D3 File Offset: 0x000D72D3
		private string WriteableDataFile
		{
			get
			{
				if (this._writeableDataFile == null)
				{
					this._writeableDataFile = this.GetWriteableDataFile();
				}
				return this._writeableDataFile;
			}
		}

		/// <summary>Specifies an XPath expression to be applied to the XML data contained by the <see cref="P:System.Web.UI.WebControls.XmlDataSource.Data" /> property or by the XML file indicated by the <see cref="P:System.Web.UI.WebControls.XmlDataSource.DataFile" /> property.</summary>
		/// <returns>A string that represents an XPath expression that can be used to filter the data contained by the <see cref="P:System.Web.UI.WebControls.XmlDataSource.Data" /> property or by the XML file indicated by the <see cref="P:System.Web.UI.WebControls.XmlDataSource.DataFile" /> property. The default value is <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The document is loading.</exception>
		// Token: 0x17001393 RID: 5011
		// (get) Token: 0x0600428C RID: 17036 RVA: 0x000D90EF File Offset: 0x000D72EF
		// (set) Token: 0x0600428D RID: 17037 RVA: 0x000D9108 File Offset: 0x000D7308
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("XmlDataSource_XPath")]
		public virtual string XPath
		{
			get
			{
				if (this._xPath == null)
				{
					return string.Empty;
				}
				return this._xPath;
			}
			set
			{
				if (this.XPath != value)
				{
					if (this._disallowChanges)
					{
						throw new InvalidOperationException(SR.GetString("XmlDataSource_CannotChangeWhileLoading", new object[] { "XPath", this.ID }));
					}
					this._xPath = value;
					this.OnDataSourceChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Occurs before the style sheet that is defined by the <see cref="P:System.Web.UI.WebControls.XmlDataSource.Transform" /> property or identified by the <see cref="P:System.Web.UI.WebControls.XmlDataSource.TransformFile" /> property is applied to XML data.</summary>
		// Token: 0x1400010C RID: 268
		// (add) Token: 0x0600428E RID: 17038 RVA: 0x000D9164 File Offset: 0x000D7364
		// (remove) Token: 0x0600428F RID: 17039 RVA: 0x000D9177 File Offset: 0x000D7377
		[WebCategory("Data")]
		[WebSysDescription("XmlDataSource_Transforming")]
		public event EventHandler Transforming
		{
			add
			{
				base.Events.AddHandler(XmlDataSource.EventTransforming, value);
			}
			remove
			{
				base.Events.RemoveHandler(XmlDataSource.EventTransforming, value);
			}
		}

		// Token: 0x06004290 RID: 17040 RVA: 0x000D918C File Offset: 0x000D738C
		internal string CreateCacheKey()
		{
			StringBuilder stringBuilder = new StringBuilder("u", 1024);
			stringBuilder.Append(base.GetType().GetHashCode().ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(this.CacheDuration.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(':');
			stringBuilder.Append(((int)this.CacheExpirationPolicy).ToString(CultureInfo.InvariantCulture));
			bool flag = false;
			if (!string.IsNullOrEmpty(this.CacheKeyContext))
			{
				stringBuilder.Append(':');
				stringBuilder.Append(this.CacheKeyContext);
			}
			if (this.DataFile.Length > 0)
			{
				stringBuilder.Append(':');
				stringBuilder.Append(this.DataFile);
			}
			else if (this.Data.Length > 0)
			{
				flag = true;
			}
			if (this.TransformFile.Length > 0)
			{
				stringBuilder.Append(':');
				stringBuilder.Append(this.TransformFile);
			}
			else if (this.Transform.Length > 0)
			{
				flag = true;
			}
			if (flag)
			{
				if (this.Page != null)
				{
					stringBuilder.Append(':');
					stringBuilder.Append(this.Page.GetType().AssemblyQualifiedName);
				}
				stringBuilder.Append(':');
				string uniqueID = this.UniqueID;
				if (string.IsNullOrEmpty(uniqueID))
				{
					throw new InvalidOperationException(SR.GetString("XmlDataSource_NeedUniqueIDForCache"));
				}
				stringBuilder.Append(uniqueID);
			}
			return stringBuilder.ToString();
		}

		/// <summary>Gets the data source view object for the <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control. The <paramref name="viewPath" /> parameter can be an XPath expression.</summary>
		/// <param name="viewPath">An XPath expression that identifies a node from which the current hierarchical view is built. </param>
		/// <returns>Returns an <see cref="T:System.Web.UI.WebControls.XmlHierarchicalDataSourceView" /> object that represents a single view of the data starting with the data node identified by <paramref name="viewPath" />.</returns>
		// Token: 0x06004291 RID: 17041 RVA: 0x000D92F7 File Offset: 0x000D74F7
		protected override HierarchicalDataSourceView GetHierarchicalView(string viewPath)
		{
			return new XmlHierarchicalDataSourceView(this, viewPath);
		}

		// Token: 0x06004292 RID: 17042 RVA: 0x000D9300 File Offset: 0x000D7500
		private XmlReader GetReader(string path, string content, out CacheDependency cacheDependency)
		{
			if (path.Length != 0)
			{
				Uri uri;
				bool flag = Uri.TryCreate(path, UriKind.Absolute, out uri);
				if (flag && uri.Scheme == Uri.UriSchemeHttp)
				{
					if (!HttpRuntime.HasWebPermission(uri))
					{
						throw new InvalidOperationException(SR.GetString("XmlDataSource_NoWebPermission", new object[] { uri.PathAndQuery, this.ID }));
					}
					cacheDependency = null;
					return XmlUtils.CreateXmlReader(path);
				}
				else
				{
					VirtualPath virtualPath;
					string text;
					base.ResolvePhysicalOrVirtualPath(path, out virtualPath, out text);
					if (virtualPath != null && base.DesignMode)
					{
						throw new NotSupportedException(SR.GetString("XmlDataSource_DesignTimeRelativePathsNotSupported", new object[] { this.ID }));
					}
					Stream stream = base.OpenFileAndGetDependency(virtualPath, text, out cacheDependency);
					return XmlUtils.CreateXmlReader(stream);
				}
			}
			else
			{
				cacheDependency = null;
				content = content.Trim();
				if (content.Length == 0)
				{
					return null;
				}
				return XmlUtils.CreateXmlReader(new StringReader(content));
			}
		}

		// Token: 0x06004293 RID: 17043 RVA: 0x000D93E0 File Offset: 0x000D75E0
		private string GetWriteableDataFile()
		{
			if (this.DataFile.Length == 0)
			{
				return null;
			}
			Uri uri;
			bool flag = Uri.TryCreate(this.DataFile, UriKind.Absolute, out uri);
			if (flag && uri.Scheme == Uri.UriSchemeHttp)
			{
				return null;
			}
			if (HostingEnvironment.UsingMapPathBasedVirtualPathProvider)
			{
				VirtualPath virtualPath;
				string text;
				base.ResolvePhysicalOrVirtualPath(this.DataFile, out virtualPath, out text);
				if (text == null)
				{
					text = virtualPath.MapPathInternal(base.TemplateControlVirtualDirectory, true);
				}
				return text;
			}
			return null;
		}

		/// <summary>Loads the XML data into memory, either directly from the underlying data storage or from the cache, and returns it in the form of an <see cref="T:System.Xml.XmlDataDocument" /> object.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlDataDocument" /> object that represents the XML specified in the <see cref="P:System.Web.UI.WebControls.XmlDataSource.Data" /> property or in the file identified by the <see cref="P:System.Web.UI.WebControls.XmlDataSource.DataFile" /> property, with any transformations and <see cref="P:System.Web.UI.WebControls.XmlDataSource.XPath" /> queries applied.</returns>
		/// <exception cref="T:System.InvalidOperationException">A URL is specified for the <see cref="P:System.Web.UI.WebControls.XmlDataSource.DataFile" /> property; however, the <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control does not have the correct permissions for the Web resource.</exception>
		/// <exception cref="T:System.NotSupportedException">A URL is specified for the <see cref="P:System.Web.UI.WebControls.XmlDataSource.DataFile" /> property; however, it is not an HTTP-based URL. - or -A design-time relative path was not mapped correctly by the designer before using the <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control.- or -Both caching and client impersonation are enabled. The <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control does not support caching when client impersonation is enabled.</exception>
		/// <exception cref="T:System.Web.HttpException">Access is denied to the path specified for the <see cref="P:System.Web.UI.WebControls.XmlDataSource.DataFile" /> property.</exception>
		// Token: 0x06004294 RID: 17044 RVA: 0x000D9450 File Offset: 0x000D7650
		public XmlDocument GetXmlDocument()
		{
			string text = null;
			if (!this._cacheLookupDone && this.Cache.Enabled)
			{
				text = this.CreateCacheKey();
				this._xmlDocument = this.Cache.LoadDataFromCache(text) as XmlDocument;
				this._cacheLookupDone = true;
			}
			if (this._xmlDocument == null)
			{
				this._xmlDocument = new XmlDocument();
				CacheDependency cacheDependency;
				CacheDependency cacheDependency2;
				this.PopulateXmlDocument(this._xmlDocument, out cacheDependency, out cacheDependency2);
				if (text != null)
				{
					CacheDependency cacheDependency3;
					if (cacheDependency != null)
					{
						if (cacheDependency2 != null)
						{
							AggregateCacheDependency aggregateCacheDependency = new AggregateCacheDependency();
							aggregateCacheDependency.Add(new CacheDependency[] { cacheDependency, cacheDependency2 });
							cacheDependency3 = aggregateCacheDependency;
						}
						else
						{
							cacheDependency3 = cacheDependency;
						}
					}
					else
					{
						cacheDependency3 = cacheDependency2;
					}
					this.Cache.SaveDataToCache(text, this._xmlDocument, cacheDependency3);
				}
			}
			return this._xmlDocument;
		}

		// Token: 0x06004295 RID: 17045 RVA: 0x000D9508 File Offset: 0x000D7708
		private void PopulateXmlDocument(XmlDocument document, out CacheDependency dataCacheDependency, out CacheDependency transformCacheDependency)
		{
			XmlReader xmlReader = null;
			XmlReader xmlReader2 = null;
			XmlReader xmlReader3 = null;
			try
			{
				this._disallowChanges = true;
				xmlReader = this.GetReader(this.TransformFile, this.Transform, out transformCacheDependency);
				if (xmlReader != null)
				{
					xmlReader3 = this.GetReader(this.DataFile, this.Data, out dataCacheDependency);
					XslTransform xslTransform = XmlUtils.CreateXslTransform(xmlReader, null);
					if (xslTransform != null)
					{
						this.OnTransforming(EventArgs.Empty);
						XmlDocument xmlDocument = new XmlDocument();
						xmlDocument.Load(xmlReader3);
						xmlReader2 = xslTransform.Transform(xmlDocument, this._transformArgumentList, null);
						document.Load(xmlReader2);
						return;
					}
					XslCompiledTransform xslCompiledTransform = XmlUtils.CreateXslCompiledTransform(xmlReader);
					this.OnTransforming(EventArgs.Empty);
					using (MemoryStream memoryStream = new MemoryStream())
					{
						XmlWriter xmlWriter = XmlWriter.Create(memoryStream);
						xslCompiledTransform.Transform(xmlReader3, this._transformArgumentList, xmlWriter, null);
						document.Load(XmlUtils.CreateXmlReader(memoryStream));
						return;
					}
				}
				xmlReader2 = this.GetReader(this.DataFile, this.Data, out dataCacheDependency);
				document.Load(xmlReader2);
			}
			finally
			{
				this._disallowChanges = false;
				if (xmlReader2 != null)
				{
					xmlReader2.Close();
				}
				if (xmlReader3 != null)
				{
					xmlReader3.Close();
				}
				if (xmlReader != null)
				{
					xmlReader.Close();
				}
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.XmlDataSource.Transforming" /> event before the <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control performs an XSLT transformation on its XML data.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06004296 RID: 17046 RVA: 0x000D963C File Offset: 0x000D783C
		protected virtual void OnTransforming(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[XmlDataSource.EventTransforming];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Saves the XML data currently held in memory by the <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control to disk if the <see cref="P:System.Web.UI.WebControls.XmlDataSource.DataFile" /> property is set.</summary>
		/// <exception cref="T:System.InvalidOperationException">XML data was loaded using the <see cref="P:System.Web.UI.WebControls.XmlDataSource.Data" /> property instead of the <see cref="P:System.Web.UI.WebControls.XmlDataSource.DataFile" /> property. - or -A URL is specified for the <see cref="P:System.Web.UI.WebControls.XmlDataSource.DataFile" /> property; however, the <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control does not have the correct permissions for the Web resource.</exception>
		/// <exception cref="T:System.NotSupportedException">A URL is specified for the <see cref="P:System.Web.UI.WebControls.XmlDataSource.DataFile" /> property; however, it is not an HTTP-based URL. - or -A design-time relative path was not mapped correctly by the designer before using the <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control.</exception>
		/// <exception cref="T:System.Web.HttpException">Access is denied to the path specified for the <see cref="P:System.Web.UI.WebControls.XmlDataSource.DataFile" /> property.</exception>
		// Token: 0x06004297 RID: 17047 RVA: 0x000D966C File Offset: 0x000D786C
		public void Save()
		{
			if (!this.IsModifiable)
			{
				throw new InvalidOperationException(SR.GetString("XmlDataSource_SaveNotAllowed", new object[] { this.ID }));
			}
			string writeableDataFile = this.WriteableDataFile;
			HttpRuntime.CheckFilePermission(writeableDataFile, true);
			this.GetXmlDocument().Save(writeableDataFile);
		}

		/// <summary>For a description of this member, see <see cref="E:System.Web.UI.IDataSource.DataSourceChanged" />.</summary>
		// Token: 0x1400010D RID: 269
		// (add) Token: 0x06004298 RID: 17048 RVA: 0x000C4B2B File Offset: 0x000C2D2B
		// (remove) Token: 0x06004299 RID: 17049 RVA: 0x000C4B34 File Offset: 0x000C2D34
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

		/// <summary>Gets the named data source view associated with the data source control.</summary>
		/// <param name="viewName">The name of the view to retrieve. If <see cref="F:System.String.Empty" /> is specified, the default view for the <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control is retrieved. </param>
		/// <returns>Returns the named <see cref="T:System.Web.UI.WebControls.XmlDataSourceView" /> object associated with the <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control.</returns>
		// Token: 0x0600429A RID: 17050 RVA: 0x000D96BA File Offset: 0x000D78BA
		DataSourceView IDataSource.GetView(string viewName)
		{
			if (viewName.Length == 0)
			{
				viewName = "DefaultView";
			}
			return new XmlDataSourceView(this, viewName);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IDataSource.GetViewNames" />.</summary>
		/// <returns>An object implementing <see cref="T:System.Collections.ICollection" /> containing names representing the list of view objects associated with the <see cref="T:System.Web.UI.IDataSource" /> object.</returns>
		// Token: 0x0600429B RID: 17051 RVA: 0x000D96D2 File Offset: 0x000D78D2
		ICollection IDataSource.GetViewNames()
		{
			if (this._viewNames == null)
			{
				this._viewNames = new string[] { "DefaultView" };
			}
			return this._viewNames;
		}

		/// <summary>For a description of this member, see <see cref="P:System.ComponentModel.IListSource.ContainsListCollection" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the collection is a collection of <see cref="T:System.Collections.IList" /> objects; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001394 RID: 5012
		// (get) Token: 0x0600429C RID: 17052 RVA: 0x00060F26 File Offset: 0x0005F126
		bool IListSource.ContainsListCollection
		{
			get
			{
				return !base.DesignMode && ListSourceHelper.ContainsListCollection(this);
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.ComponentModel.IListSource.GetList" />.</summary>
		/// <returns>An object implementing <see cref="T:System.Collections.IList" /> that can be bound to a data source.</returns>
		// Token: 0x0600429D RID: 17053 RVA: 0x00060F38 File Offset: 0x0005F138
		IList IListSource.GetList()
		{
			if (base.DesignMode)
			{
				return null;
			}
			return ListSourceHelper.GetList(this);
		}

		// Token: 0x0400256D RID: 9581
		private static readonly object EventTransforming = new object();

		// Token: 0x0400256E RID: 9582
		private const string DefaultViewName = "DefaultView";

		// Token: 0x0400256F RID: 9583
		private DataSourceCache _cache;

		// Token: 0x04002570 RID: 9584
		private bool _cacheLookupDone;

		// Token: 0x04002571 RID: 9585
		private bool _disallowChanges;

		// Token: 0x04002572 RID: 9586
		private XsltArgumentList _transformArgumentList;

		// Token: 0x04002573 RID: 9587
		private ICollection _viewNames;

		// Token: 0x04002574 RID: 9588
		private XmlDocument _xmlDocument;

		// Token: 0x04002575 RID: 9589
		private string _writeableDataFile;

		// Token: 0x04002576 RID: 9590
		private string _data;

		// Token: 0x04002577 RID: 9591
		private string _dataFile;

		// Token: 0x04002578 RID: 9592
		private string _transform;

		// Token: 0x04002579 RID: 9593
		private string _transformFile;

		// Token: 0x0400257A RID: 9594
		private string _xPath;
	}
}
