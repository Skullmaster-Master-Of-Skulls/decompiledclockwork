using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.Caching;
using System.Web.Util;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace System.Web.UI.WebControls
{
	/// <summary>Displays an XML document without formatting or using Extensible Stylesheet Language Transformations (XSLT).</summary>
	// Token: 0x02000520 RID: 1312
	[DefaultProperty("DocumentSource")]
	[PersistChildren(false, true)]
	[ControlBuilder(typeof(XmlBuilder))]
	[Designer("System.Web.UI.Design.WebControls.XmlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class Xml : Control
	{
		// Token: 0x06004255 RID: 16981 RVA: 0x000D875C File Offset: 0x000D695C
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		static Xml()
		{
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<xsl:stylesheet version='1.0' xmlns:xsl='http://www.w3.org/1999/XSL/Transform'><xsl:template match=\"/\"> <xsl:copy-of select=\".\"/> </xsl:template> </xsl:stylesheet>"));
			Xml._identityTransform = new XslTransform();
			Xml._identityTransform.Load(xmlTextReader, null, null);
		}

		/// <summary>Overrides the <see cref="P:System.Web.UI.Control.ClientID" /> property and returns the base server control identifier.</summary>
		/// <returns>The base server control identifier.</returns>
		// Token: 0x1700137B RID: 4987
		// (get) Token: 0x06004256 RID: 16982 RVA: 0x00060DAF File Offset: 0x0005EFAF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ClientID
		{
			get
			{
				return base.ClientID;
			}
		}

		/// <summary>Overrides the <see cref="P:System.Web.UI.Control.Controls" /> property and returns the base <see cref="T:System.Web.UI.ControlCollection" /> collection.</summary>
		/// <returns>The base <see cref="T:System.Web.UI.ControlCollection" /> collection.</returns>
		// Token: 0x1700137C RID: 4988
		// (get) Token: 0x06004257 RID: 16983 RVA: 0x00060DBF File Offset: 0x0005EFBF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override ControlCollection Controls
		{
			get
			{
				return base.Controls;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.XmlDocument" /> to display in the <see cref="T:System.Web.UI.WebControls.Xml" /> control.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlDocument" /> to display in the <see cref="T:System.Web.UI.WebControls.Xml" /> control.</returns>
		// Token: 0x1700137D RID: 4989
		// (get) Token: 0x06004258 RID: 16984 RVA: 0x000D8790 File Offset: 0x000D6990
		// (set) Token: 0x06004259 RID: 16985 RVA: 0x000D87A6 File Offset: 0x000D69A6
		[Browsable(false)]
		[WebSysDescription("Xml_Document")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Obsolete("The recommended alternative is the XPathNavigator property. Create a System.Xml.XPath.XPathDocument and call CreateNavigator() to create an XPathNavigator. http://go.microsoft.com/fwlink/?linkid=14202")]
		public XmlDocument Document
		{
			get
			{
				if (this._document == null)
				{
					this.LoadXmlDocument();
				}
				return this._document;
			}
			set
			{
				this.DocumentSource = null;
				this._xpathDocument = null;
				this._documentContent = null;
				this._document = value;
			}
		}

		/// <summary>Sets a string that contains the XML document to display in the <see cref="T:System.Web.UI.WebControls.Xml" /> control.</summary>
		/// <returns>A string that contains the XML document to display in the <see cref="T:System.Web.UI.WebControls.Xml" /> control.</returns>
		// Token: 0x1700137E RID: 4990
		// (get) Token: 0x0600425A RID: 16986 RVA: 0x000D87C4 File Offset: 0x000D69C4
		// (set) Token: 0x0600425B RID: 16987 RVA: 0x000D87DA File Offset: 0x000D69DA
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("Xml_DocumentContent")]
		public string DocumentContent
		{
			get
			{
				if (this._documentContent == null)
				{
					return string.Empty;
				}
				return this._documentContent;
			}
			set
			{
				this._document = null;
				this._xpathDocument = null;
				this._xpathNavigator = null;
				this._documentContent = value;
				if (base.DesignMode)
				{
					this.ViewState["OriginalContent"] = null;
				}
			}
		}

		/// <summary>Gets or sets the path to an XML document to display in the <see cref="T:System.Web.UI.WebControls.Xml" /> control.</summary>
		/// <returns>The path to an XML document to display in the <see cref="T:System.Web.UI.WebControls.Xml" /> control.</returns>
		// Token: 0x1700137F RID: 4991
		// (get) Token: 0x0600425C RID: 16988 RVA: 0x000D8811 File Offset: 0x000D6A11
		// (set) Token: 0x0600425D RID: 16989 RVA: 0x000D8827 File Offset: 0x000D6A27
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.XmlUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("Xml_DocumentSource")]
		public string DocumentSource
		{
			get
			{
				if (this._documentSource != null)
				{
					return this._documentSource;
				}
				return string.Empty;
			}
			set
			{
				this._document = null;
				this._xpathDocument = null;
				this._documentContent = null;
				this._xpathNavigator = null;
				this._documentSource = value;
			}
		}

		/// <summary>Overrides the <see cref="P:System.Web.UI.Control.EnableTheming" /> property. This property is not supported by the <see cref="T:System.Web.UI.WebControls.Xml" /> class.</summary>
		/// <returns>Always returns <see langword="false" />. This property is not supported.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt is made to set the value of this property.</exception>
		// Token: 0x17001380 RID: 4992
		// (get) Token: 0x0600425E RID: 16990 RVA: 0x00007722 File Offset: 0x00005922
		// (set) Token: 0x0600425F RID: 16991 RVA: 0x00060DC7 File Offset: 0x0005EFC7
		[Browsable(false)]
		[DefaultValue(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool EnableTheming
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("NoThemingSupport", new object[] { base.GetType().Name }));
			}
		}

		/// <summary>Overrides the <see cref="P:System.Web.UI.Control.SkinID" /> property. This property is not supported by the <see cref="T:System.Web.UI.WebControls.Xml" /> class.</summary>
		/// <returns>Always returns an empty string (""). This property is not supported.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt is made to set the value of this property.</exception>
		// Token: 0x17001381 RID: 4993
		// (get) Token: 0x06004260 RID: 16992 RVA: 0x0002871A File Offset: 0x0002691A
		// (set) Token: 0x06004261 RID: 16993 RVA: 0x00060DC7 File Offset: 0x0005EFC7
		[Browsable(false)]
		[DefaultValue("")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string SkinID
		{
			get
			{
				return string.Empty;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("NoThemingSupport", new object[] { base.GetType().Name }));
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Xsl.XslTransform" /> object that formats the XML document before it is written to the output stream.</summary>
		/// <returns>The <see cref="T:System.Xml.Xsl.XslTransform" /> that formats the XML document before it is written to the output stream.</returns>
		// Token: 0x17001382 RID: 4994
		// (get) Token: 0x06004262 RID: 16994 RVA: 0x000D884C File Offset: 0x000D6A4C
		// (set) Token: 0x06004263 RID: 16995 RVA: 0x000D8859 File Offset: 0x000D6A59
		[Browsable(false)]
		[WebSysDescription("Xml_Transform")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public XslTransform Transform
		{
			get
			{
				return XmlUtils.GetXslTransform(this._transform);
			}
			set
			{
				if (XmlUtils.GetXslTransform(value) != null)
				{
					this.TransformSource = null;
					this._transform = value;
				}
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Xml.Xsl.XsltArgumentList" /> that contains a list of optional arguments passed to the style sheet and used during the Extensible Stylesheet Language Transformation (XSLT).</summary>
		/// <returns>A <see cref="T:System.Xml.Xsl.XsltArgumentList" /> that contains a list of optional arguments passed to the style sheet and used during the XSL Transformation.</returns>
		// Token: 0x17001383 RID: 4995
		// (get) Token: 0x06004264 RID: 16996 RVA: 0x000D8871 File Offset: 0x000D6A71
		// (set) Token: 0x06004265 RID: 16997 RVA: 0x000D8879 File Offset: 0x000D6A79
		[Browsable(false)]
		[WebSysDescription("Xml_TransformArgumentList")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public XsltArgumentList TransformArgumentList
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

		/// <summary>Gets or sets the path to an Extensible Stylesheet Language Transformation (XSLT) style sheet that formats the XML document before it is written to the output stream.</summary>
		/// <returns>The path to an XSL Transformation style sheet that formats the XML document before it is written to the output stream.</returns>
		// Token: 0x17001384 RID: 4996
		// (get) Token: 0x06004266 RID: 16998 RVA: 0x000D8882 File Offset: 0x000D6A82
		// (set) Token: 0x06004267 RID: 16999 RVA: 0x000D8898 File Offset: 0x000D6A98
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.XslUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebSysDescription("Xml_TransformSource")]
		public string TransformSource
		{
			get
			{
				if (this._transformSource != null)
				{
					return this._transformSource;
				}
				return string.Empty;
			}
			set
			{
				this._transform = null;
				this._transformSource = value;
			}
		}

		/// <summary>Gets or sets a cursor model for navigating and editing the XML data associated with the <see cref="T:System.Web.UI.WebControls.Xml" /> control.</summary>
		/// <returns>An <see cref="T:System.Xml.XPath.XPathNavigator" /> object.</returns>
		// Token: 0x17001385 RID: 4997
		// (get) Token: 0x06004268 RID: 17000 RVA: 0x000D88A8 File Offset: 0x000D6AA8
		// (set) Token: 0x06004269 RID: 17001 RVA: 0x000D88B0 File Offset: 0x000D6AB0
		[Browsable(false)]
		[WebSysDescription("Xml_XPathNavigator")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public XPathNavigator XPathNavigator
		{
			get
			{
				return this._xpathNavigator;
			}
			set
			{
				this.DocumentSource = null;
				this._xpathDocument = null;
				this._documentContent = null;
				this._document = null;
				this._xpathNavigator = value;
			}
		}

		/// <summary>Notifies the server control that an element, either XML or HTML, was parsed, and adds the element to the server control's <see cref="T:System.Web.UI.ControlCollection" /> object.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> that represents the parsed element. </param>
		/// <exception cref="T:System.Web.HttpException">
		///         <paramref name="obj" /> is not of type <see cref="T:System.Web.UI.LiteralControl" />.</exception>
		// Token: 0x0600426A RID: 17002 RVA: 0x000D88D8 File Offset: 0x000D6AD8
		protected override void AddParsedSubObject(object obj)
		{
			if (!(obj is LiteralControl))
			{
				throw new HttpException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
				{
					"Xml",
					obj.GetType().Name.ToString(CultureInfo.InvariantCulture)
				}));
			}
			string text = ((LiteralControl)obj).Text;
			int num = Util.FirstNonWhiteSpaceIndex(text);
			this.DocumentContent = text.Substring(num);
			if (base.DesignMode)
			{
				this.ViewState["OriginalContent"] = text;
				return;
			}
		}

		/// <summary>Creates a new <see cref="T:System.Web.UI.EmptyControlCollection" /> object.</summary>
		/// <returns>Always returns an <see cref="T:System.Web.UI.EmptyControlCollection" />.</returns>
		// Token: 0x0600426B RID: 17003 RVA: 0x0006080F File Offset: 0x0005EA0F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		/// <summary>Searches the page naming container for the specified server control.</summary>
		/// <param name="id">The identifier for the control to be found.</param>
		/// <returns>The specified control; otherwise, <see langword="null" /> if the specified control does not exist.</returns>
		// Token: 0x0600426C RID: 17004 RVA: 0x00060E40 File Offset: 0x0005F040
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Control FindControl(string id)
		{
			return base.FindControl(id);
		}

		/// <summary>Overrides the <see cref="M:System.Web.UI.Control.Focus" /> method. This method is not supported by the <see cref="T:System.Web.UI.WebControls.Xml" /> class.</summary>
		/// <exception cref="T:System.NotSupportedException">An attempt is made to invoke this method.</exception>
		// Token: 0x0600426D RID: 17005 RVA: 0x00060E49 File Offset: 0x0005F049
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void Focus()
		{
			throw new NotSupportedException(SR.GetString("NoFocusSupport", new object[] { base.GetType().Name }));
		}

		/// <summary>Gets design-time data for a control.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> containing the design-time data for the <see cref="T:System.Web.UI.WebControls.Xml" /> control.</returns>
		// Token: 0x0600426E RID: 17006 RVA: 0x000D8960 File Offset: 0x000D6B60
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		protected override IDictionary GetDesignModeState()
		{
			IDictionary dictionary = new HybridDictionary();
			dictionary["OriginalContent"] = this.ViewState["OriginalContent"];
			return dictionary;
		}

		/// <summary>Determines whether the server control contains any child controls.</summary>
		/// <returns>
		///     <see langword="true" /> if the control contains other controls; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600426F RID: 17007 RVA: 0x00060E6E File Offset: 0x0005F06E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool HasControls()
		{
			return base.HasControls();
		}

		// Token: 0x06004270 RID: 17008 RVA: 0x000D8990 File Offset: 0x000D6B90
		private void LoadTransformFromSource()
		{
			if (this._transform != null)
			{
				return;
			}
			if (string.IsNullOrEmpty(this._transformSource) || this._transformSource.Trim().Length == 0)
			{
				return;
			}
			VirtualPath virtualPath;
			string text;
			base.ResolvePhysicalOrVirtualPath(this._transformSource, out virtualPath, out text);
			CacheStoreProvider internalCache = HttpRuntime.Cache.InternalCache;
			string text2 = "p" + ((text != null) ? text : virtualPath.VirtualPathString);
			object obj = internalCache.Get(text2);
			if (obj == null)
			{
				CacheDependency cacheDependency;
				using (Stream stream = base.OpenFileAndGetDependency(virtualPath, text, out cacheDependency))
				{
					if (text == null)
					{
						text = virtualPath.MapPath();
					}
					XmlReader xmlReader = XmlUtils.CreateXmlReader(stream, text);
					this._transform = XmlUtils.CreateXslTransform(xmlReader);
					if (this._transform == null)
					{
						this._compiledTransform = XmlUtils.CreateXslCompiledTransform(xmlReader);
					}
				}
				if (cacheDependency == null)
				{
					return;
				}
				using (cacheDependency)
				{
					internalCache.Insert(text2, (this._compiledTransform == null) ? this._transform : this._compiledTransform, new CacheInsertOptions
					{
						Dependencies = cacheDependency
					});
					return;
				}
			}
			this._compiledTransform = obj as XslCompiledTransform;
			if (this._compiledTransform == null)
			{
				this._transform = (XslTransform)obj;
			}
		}

		// Token: 0x06004271 RID: 17009 RVA: 0x000D8AD8 File Offset: 0x000D6CD8
		private void LoadXmlDocument()
		{
			if (!string.IsNullOrEmpty(this._documentContent))
			{
				this._document = XmlUtils.CreateXmlDocumentFromContent(this._documentContent);
				return;
			}
			if (string.IsNullOrEmpty(this._documentSource))
			{
				return;
			}
			string text = base.MapPathSecure(this._documentSource);
			CacheStoreProvider internalCache = HttpRuntime.Cache.InternalCache;
			string text2 = "q" + text;
			this._document = (XmlDocument)internalCache.Get(text2);
			if (this._document == null)
			{
				CacheDependency cacheDependency;
				using (Stream stream = base.OpenFileAndGetDependency(null, text, out cacheDependency))
				{
					this._document = new XmlDocument();
					this._document.Load(XmlUtils.CreateXmlReader(stream, text));
					internalCache.Insert(text2, this._document, new CacheInsertOptions
					{
						Dependencies = cacheDependency
					});
				}
			}
			XmlDocument document = this._document;
			lock (document)
			{
				this._document = (XmlDocument)this._document.CloneNode(true);
			}
		}

		// Token: 0x06004272 RID: 17010 RVA: 0x000D8BF8 File Offset: 0x000D6DF8
		private void LoadXPathDocument()
		{
			if (!string.IsNullOrEmpty(this._documentContent))
			{
				this._xpathDocument = XmlUtils.CreateXPathDocumentFromContent(this._documentContent);
				return;
			}
			if (string.IsNullOrEmpty(this._documentSource))
			{
				return;
			}
			VirtualPath virtualPath;
			string text;
			base.ResolvePhysicalOrVirtualPath(this._documentSource, out virtualPath, out text);
			CacheStoreProvider internalCache = HttpRuntime.Cache.InternalCache;
			string text2 = "p" + ((text != null) ? text : virtualPath.VirtualPathString);
			this._xpathDocument = (XPathDocument)internalCache.Get(text2);
			if (this._xpathDocument == null)
			{
				CacheDependency cacheDependency;
				using (Stream stream = base.OpenFileAndGetDependency(virtualPath, text, out cacheDependency))
				{
					if (text == null)
					{
						text = virtualPath.MapPath();
					}
					this._xpathDocument = new XPathDocument(XmlUtils.CreateXmlReader(stream, text));
				}
				if (cacheDependency != null)
				{
					using (cacheDependency)
					{
						internalCache.Insert(text2, this._xpathDocument, new CacheInsertOptions
						{
							Dependencies = cacheDependency
						});
					}
				}
			}
		}

		/// <summary>Renders the results to the output stream.</summary>
		/// <param name="output">The result of the output stream.</param>
		// Token: 0x06004273 RID: 17011 RVA: 0x000D8D04 File Offset: 0x000D6F04
		protected internal override void Render(HtmlTextWriter output)
		{
			if (this._document == null && this._xpathNavigator == null)
			{
				this.LoadXPathDocument();
			}
			this.LoadTransformFromSource();
			if (this._document == null && this._xpathDocument == null && this._xpathNavigator == null)
			{
				return;
			}
			if (this._transform == null)
			{
				this._transform = Xml._identityTransform;
			}
			XmlUrlResolver xmlUrlResolver = null;
			if (HttpRuntime.HasUnmanagedPermission())
			{
				xmlUrlResolver = new XmlUrlResolver();
			}
			IXPathNavigable ixpathNavigable;
			if (this._document != null)
			{
				ixpathNavigable = this._document;
			}
			else if (this._xpathNavigator != null)
			{
				ixpathNavigable = this._xpathNavigator;
			}
			else
			{
				ixpathNavigable = this._xpathDocument;
			}
			if (this._compiledTransform != null)
			{
				XmlWriter xmlWriter = XmlWriter.Create(output);
				this._compiledTransform.Transform(ixpathNavigable, this._transformArgumentList, xmlWriter, null);
				return;
			}
			this._transform.Transform(ixpathNavigable, this._transformArgumentList, output, xmlUrlResolver);
		}

		// Token: 0x04002562 RID: 9570
		private XPathNavigator _xpathNavigator;

		// Token: 0x04002563 RID: 9571
		private XmlDocument _document;

		// Token: 0x04002564 RID: 9572
		private XPathDocument _xpathDocument;

		// Token: 0x04002565 RID: 9573
		private XslTransform _transform;

		// Token: 0x04002566 RID: 9574
		private XslCompiledTransform _compiledTransform;

		// Token: 0x04002567 RID: 9575
		private XsltArgumentList _transformArgumentList;

		// Token: 0x04002568 RID: 9576
		private string _documentContent;

		// Token: 0x04002569 RID: 9577
		private string _documentSource;

		// Token: 0x0400256A RID: 9578
		private string _transformSource;

		// Token: 0x0400256B RID: 9579
		private const string identityXslStr = "<xsl:stylesheet version='1.0' xmlns:xsl='http://www.w3.org/1999/XSL/Transform'><xsl:template match=\"/\"> <xsl:copy-of select=\".\"/> </xsl:template> </xsl:stylesheet>";

		// Token: 0x0400256C RID: 9580
		private static XslTransform _identityTransform;
	}
}
