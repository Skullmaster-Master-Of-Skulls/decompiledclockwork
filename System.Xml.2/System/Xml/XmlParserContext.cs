using System;
using System.Text;

namespace System.Xml
{
	/// <summary>Provides all the context information required by the <see cref="T:System.Xml.XmlReader" /> to parse an XML fragment.</summary>
	// Token: 0x020000D1 RID: 209
	[__DynamicallyInvokable]
	public class XmlParserContext
	{
		/// <summary>Initializes a new instance of the <see langword="XmlParserContext" /> class with the specified <see cref="T:System.Xml.XmlNameTable" />, <see cref="T:System.Xml.XmlNamespaceManager" />, <see langword="xml:lang" />, and <see langword="xml:space" /> values.</summary>
		/// <param name="nt">The <see cref="T:System.Xml.XmlNameTable" /> to use to atomize strings. If this is <see langword="null" />, the name table used to construct the <paramref name="nsMgr" /> is used instead. For more information about atomized strings, see <see cref="T:System.Xml.XmlNameTable" />. </param>
		/// <param name="nsMgr">The <see cref="T:System.Xml.XmlNamespaceManager" /> to use for looking up namespace information, or <see langword="null" />. </param>
		/// <param name="xmlLang">The <see langword="xml:lang" /> scope. </param>
		/// <param name="xmlSpace">An <see cref="T:System.Xml.XmlSpace" /> value indicating the <see langword="xml:space" /> scope. </param>
		/// <exception cref="T:System.Xml.XmlException">
		///         <paramref name="nt" /> is not the same <see langword="XmlNameTable" /> used to construct <paramref name="nsMgr" />. </exception>
		// Token: 0x060008F8 RID: 2296 RVA: 0x000201B0 File Offset: 0x0001E3B0
		[__DynamicallyInvokable]
		public XmlParserContext(XmlNameTable nt, XmlNamespaceManager nsMgr, string xmlLang, XmlSpace xmlSpace)
			: this(nt, nsMgr, null, null, null, null, string.Empty, xmlLang, xmlSpace)
		{
		}

		/// <summary>Initializes a new instance of the <see langword="XmlParserContext" /> class with the specified <see cref="T:System.Xml.XmlNameTable" />, <see cref="T:System.Xml.XmlNamespaceManager" />, <see langword="xml:lang" />, <see langword="xml:space" />, and encoding.</summary>
		/// <param name="nt">The <see cref="T:System.Xml.XmlNameTable" /> to use to atomize strings. If this is <see langword="null" />, the name table used to construct the <paramref name="nsMgr" /> is used instead. For more information on atomized strings, see <see cref="T:System.Xml.XmlNameTable" />. </param>
		/// <param name="nsMgr">The <see cref="T:System.Xml.XmlNamespaceManager" /> to use for looking up namespace information, or <see langword="null" />. </param>
		/// <param name="xmlLang">The <see langword="xml:lang" /> scope. </param>
		/// <param name="xmlSpace">An <see cref="T:System.Xml.XmlSpace" /> value indicating the <see langword="xml:space" /> scope. </param>
		/// <param name="enc">An <see cref="T:System.Text.Encoding" /> object indicating the encoding setting. </param>
		/// <exception cref="T:System.Xml.XmlException">
		///         <paramref name="nt" /> is not the same <see langword="XmlNameTable" /> used to construct <paramref name="nsMgr" />. </exception>
		// Token: 0x060008F9 RID: 2297 RVA: 0x000201D4 File Offset: 0x0001E3D4
		[__DynamicallyInvokable]
		public XmlParserContext(XmlNameTable nt, XmlNamespaceManager nsMgr, string xmlLang, XmlSpace xmlSpace, Encoding enc)
			: this(nt, nsMgr, null, null, null, null, string.Empty, xmlLang, xmlSpace, enc)
		{
		}

		/// <summary>Initializes a new instance of the <see langword="XmlParserContext" /> class with the specified <see cref="T:System.Xml.XmlNameTable" />, <see cref="T:System.Xml.XmlNamespaceManager" />, base URI, <see langword="xml:lang" />, <see langword="xml:space" />, and document type values.</summary>
		/// <param name="nt">The <see cref="T:System.Xml.XmlNameTable" /> to use to atomize strings. If this is <see langword="null" />, the name table used to construct the <paramref name="nsMgr" /> is used instead. For more information about atomized strings, see <see cref="T:System.Xml.XmlNameTable" />. </param>
		/// <param name="nsMgr">The <see cref="T:System.Xml.XmlNamespaceManager" /> to use for looking up namespace information, or <see langword="null" />. </param>
		/// <param name="docTypeName">The name of the document type declaration. </param>
		/// <param name="pubId">The public identifier. </param>
		/// <param name="sysId">The system identifier. </param>
		/// <param name="internalSubset">The internal DTD subset. The DTD subset is used for entity resolution, not for document validation.</param>
		/// <param name="baseURI">The base URI for the XML fragment (the location from which the fragment was loaded). </param>
		/// <param name="xmlLang">The <see langword="xml:lang" /> scope. </param>
		/// <param name="xmlSpace">An <see cref="T:System.Xml.XmlSpace" /> value indicating the <see langword="xml:space" /> scope. </param>
		/// <exception cref="T:System.Xml.XmlException">
		///         <paramref name="nt" /> is not the same <see langword="XmlNameTable" /> used to construct <paramref name="nsMgr" />. </exception>
		// Token: 0x060008FA RID: 2298 RVA: 0x000201F8 File Offset: 0x0001E3F8
		[__DynamicallyInvokable]
		public XmlParserContext(XmlNameTable nt, XmlNamespaceManager nsMgr, string docTypeName, string pubId, string sysId, string internalSubset, string baseURI, string xmlLang, XmlSpace xmlSpace)
			: this(nt, nsMgr, docTypeName, pubId, sysId, internalSubset, baseURI, xmlLang, xmlSpace, null)
		{
		}

		/// <summary>Initializes a new instance of the <see langword="XmlParserContext" /> class with the specified <see cref="T:System.Xml.XmlNameTable" />, <see cref="T:System.Xml.XmlNamespaceManager" />, base URI, <see langword="xml:lang" />, <see langword="xml:space" />, encoding, and document type values.</summary>
		/// <param name="nt">The <see cref="T:System.Xml.XmlNameTable" /> to use to atomize strings. If this is <see langword="null" />, the name table used to construct the <paramref name="nsMgr" /> is used instead. For more information about atomized strings, see <see cref="T:System.Xml.XmlNameTable" />. </param>
		/// <param name="nsMgr">The <see cref="T:System.Xml.XmlNamespaceManager" /> to use for looking up namespace information, or <see langword="null" />. </param>
		/// <param name="docTypeName">The name of the document type declaration. </param>
		/// <param name="pubId">The public identifier. </param>
		/// <param name="sysId">The system identifier. </param>
		/// <param name="internalSubset">The internal DTD subset. The DTD is used for entity resolution, not for document validation.</param>
		/// <param name="baseURI">The base URI for the XML fragment (the location from which the fragment was loaded). </param>
		/// <param name="xmlLang">The <see langword="xml:lang" /> scope. </param>
		/// <param name="xmlSpace">An <see cref="T:System.Xml.XmlSpace" /> value indicating the <see langword="xml:space" /> scope. </param>
		/// <param name="enc">An <see cref="T:System.Text.Encoding" /> object indicating the encoding setting. </param>
		/// <exception cref="T:System.Xml.XmlException">
		///         <paramref name="nt" /> is not the same <see langword="XmlNameTable" /> used to construct <paramref name="nsMgr" />. </exception>
		// Token: 0x060008FB RID: 2299 RVA: 0x0002021C File Offset: 0x0001E41C
		[__DynamicallyInvokable]
		public XmlParserContext(XmlNameTable nt, XmlNamespaceManager nsMgr, string docTypeName, string pubId, string sysId, string internalSubset, string baseURI, string xmlLang, XmlSpace xmlSpace, Encoding enc)
		{
			if (nsMgr != null)
			{
				if (nt == null)
				{
					this._nt = nsMgr.NameTable;
				}
				else
				{
					if (nt != nsMgr.NameTable)
					{
						throw new XmlException("Xml_NotSameNametable", string.Empty);
					}
					this._nt = nt;
				}
			}
			else
			{
				this._nt = nt;
			}
			this._nsMgr = nsMgr;
			this._docTypeName = ((docTypeName == null) ? string.Empty : docTypeName);
			this._pubId = ((pubId == null) ? string.Empty : pubId);
			this._sysId = ((sysId == null) ? string.Empty : sysId);
			this._internalSubset = ((internalSubset == null) ? string.Empty : internalSubset);
			this._baseURI = ((baseURI == null) ? string.Empty : baseURI);
			this._xmlLang = ((xmlLang == null) ? string.Empty : xmlLang);
			this._xmlSpace = xmlSpace;
			this._encoding = enc;
		}

		/// <summary>Gets the <see cref="T:System.Xml.XmlNameTable" /> used to atomize strings. For more information on atomized strings, see <see cref="T:System.Xml.XmlNameTable" />.</summary>
		/// <returns>The <see langword="XmlNameTable" />.</returns>
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x00020335 File Offset: 0x0001E535
		// (set) Token: 0x060008FD RID: 2301 RVA: 0x0002033D File Offset: 0x0001E53D
		[__DynamicallyInvokable]
		public XmlNameTable NameTable
		{
			[__DynamicallyInvokable]
			get
			{
				return this._nt;
			}
			[__DynamicallyInvokable]
			set
			{
				this._nt = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.XmlNamespaceManager" />.</summary>
		/// <returns>The <see langword="XmlNamespaceManager" />.</returns>
		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x00020346 File Offset: 0x0001E546
		// (set) Token: 0x060008FF RID: 2303 RVA: 0x0002034E File Offset: 0x0001E54E
		[__DynamicallyInvokable]
		public XmlNamespaceManager NamespaceManager
		{
			[__DynamicallyInvokable]
			get
			{
				return this._nsMgr;
			}
			[__DynamicallyInvokable]
			set
			{
				this._nsMgr = value;
			}
		}

		/// <summary>Gets or sets the name of the document type declaration.</summary>
		/// <returns>The name of the document type declaration.</returns>
		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x00020357 File Offset: 0x0001E557
		// (set) Token: 0x06000901 RID: 2305 RVA: 0x0002035F File Offset: 0x0001E55F
		[__DynamicallyInvokable]
		public string DocTypeName
		{
			[__DynamicallyInvokable]
			get
			{
				return this._docTypeName;
			}
			[__DynamicallyInvokable]
			set
			{
				this._docTypeName = ((value == null) ? string.Empty : value);
			}
		}

		/// <summary>Gets or sets the public identifier.</summary>
		/// <returns>The public identifier.</returns>
		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x00020372 File Offset: 0x0001E572
		// (set) Token: 0x06000903 RID: 2307 RVA: 0x0002037A File Offset: 0x0001E57A
		[__DynamicallyInvokable]
		public string PublicId
		{
			[__DynamicallyInvokable]
			get
			{
				return this._pubId;
			}
			[__DynamicallyInvokable]
			set
			{
				this._pubId = ((value == null) ? string.Empty : value);
			}
		}

		/// <summary>Gets or sets the system identifier.</summary>
		/// <returns>The system identifier.</returns>
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x0002038D File Offset: 0x0001E58D
		// (set) Token: 0x06000905 RID: 2309 RVA: 0x00020395 File Offset: 0x0001E595
		[__DynamicallyInvokable]
		public string SystemId
		{
			[__DynamicallyInvokable]
			get
			{
				return this._sysId;
			}
			[__DynamicallyInvokable]
			set
			{
				this._sysId = ((value == null) ? string.Empty : value);
			}
		}

		/// <summary>Gets or sets the base URI.</summary>
		/// <returns>The base URI to use to resolve the DTD file.</returns>
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x000203A8 File Offset: 0x0001E5A8
		// (set) Token: 0x06000907 RID: 2311 RVA: 0x000203B0 File Offset: 0x0001E5B0
		[__DynamicallyInvokable]
		public string BaseURI
		{
			[__DynamicallyInvokable]
			get
			{
				return this._baseURI;
			}
			[__DynamicallyInvokable]
			set
			{
				this._baseURI = ((value == null) ? string.Empty : value);
			}
		}

		/// <summary>Gets or sets the internal DTD subset.</summary>
		/// <returns>The internal DTD subset. For example, this property returns everything between the square brackets &lt;!DOCTYPE doc [...]&gt;.</returns>
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x000203C3 File Offset: 0x0001E5C3
		// (set) Token: 0x06000909 RID: 2313 RVA: 0x000203CB File Offset: 0x0001E5CB
		[__DynamicallyInvokable]
		public string InternalSubset
		{
			[__DynamicallyInvokable]
			get
			{
				return this._internalSubset;
			}
			[__DynamicallyInvokable]
			set
			{
				this._internalSubset = ((value == null) ? string.Empty : value);
			}
		}

		/// <summary>Gets or sets the current <see langword="xml:lang" /> scope.</summary>
		/// <returns>The current <see langword="xml:lang" /> scope. If there is no <see langword="xml:lang" /> in scope, <see langword="String.Empty" /> is returned.</returns>
		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600090A RID: 2314 RVA: 0x000203DE File Offset: 0x0001E5DE
		// (set) Token: 0x0600090B RID: 2315 RVA: 0x000203E6 File Offset: 0x0001E5E6
		[__DynamicallyInvokable]
		public string XmlLang
		{
			[__DynamicallyInvokable]
			get
			{
				return this._xmlLang;
			}
			[__DynamicallyInvokable]
			set
			{
				this._xmlLang = ((value == null) ? string.Empty : value);
			}
		}

		/// <summary>Gets or sets the current <see langword="xml:space" /> scope.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlSpace" /> value indicating the <see langword="xml:space" /> scope.</returns>
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600090C RID: 2316 RVA: 0x000203F9 File Offset: 0x0001E5F9
		// (set) Token: 0x0600090D RID: 2317 RVA: 0x00020401 File Offset: 0x0001E601
		[__DynamicallyInvokable]
		public XmlSpace XmlSpace
		{
			[__DynamicallyInvokable]
			get
			{
				return this._xmlSpace;
			}
			[__DynamicallyInvokable]
			set
			{
				this._xmlSpace = value;
			}
		}

		/// <summary>Gets or sets the encoding type.</summary>
		/// <returns>An <see cref="T:System.Text.Encoding" /> object indicating the encoding type.</returns>
		// Token: 0x1700019B RID: 411
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x0002040A File Offset: 0x0001E60A
		// (set) Token: 0x0600090F RID: 2319 RVA: 0x00020412 File Offset: 0x0001E612
		[__DynamicallyInvokable]
		public Encoding Encoding
		{
			[__DynamicallyInvokable]
			get
			{
				return this._encoding;
			}
			[__DynamicallyInvokable]
			set
			{
				this._encoding = value;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x0002041B File Offset: 0x0001E61B
		internal bool HasDtdInfo
		{
			get
			{
				return this._internalSubset != string.Empty || this._pubId != string.Empty || this._sysId != string.Empty;
			}
		}

		// Token: 0x04000328 RID: 808
		private XmlNameTable _nt;

		// Token: 0x04000329 RID: 809
		private XmlNamespaceManager _nsMgr;

		// Token: 0x0400032A RID: 810
		private string _docTypeName = string.Empty;

		// Token: 0x0400032B RID: 811
		private string _pubId = string.Empty;

		// Token: 0x0400032C RID: 812
		private string _sysId = string.Empty;

		// Token: 0x0400032D RID: 813
		private string _internalSubset = string.Empty;

		// Token: 0x0400032E RID: 814
		private string _xmlLang = string.Empty;

		// Token: 0x0400032F RID: 815
		private XmlSpace _xmlSpace;

		// Token: 0x04000330 RID: 816
		private string _baseURI = string.Empty;

		// Token: 0x04000331 RID: 817
		private Encoding _encoding;
	}
}
