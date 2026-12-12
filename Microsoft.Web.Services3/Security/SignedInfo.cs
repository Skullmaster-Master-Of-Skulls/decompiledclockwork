using System;
using System.Collections;
using System.Security.Cryptography;
using System.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x020001A7 RID: 423
	public class SignedInfo : ICollection, IEnumerable
	{
		// Token: 0x06000D7D RID: 3453 RVA: 0x0003D141 File Offset: 0x0003C141
		public SignedInfo()
			: this(null)
		{
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x0003D14A File Offset: 0x0003C14A
		public SignedInfo(string prefixList)
		{
			this._canonicalizationMethod = new CanonicalizationMethod("http://www.w3.org/2001/10/xml-exc-c14n#", prefixList);
			this._references = new ArrayList();
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x0003D16E File Offset: 0x0003C16E
		public IEnumerator GetEnumerator()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x0003D175 File Offset: 0x0003C175
		public void CopyTo(Array array, int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000D81 RID: 3457 RVA: 0x0003D17C File Offset: 0x0003C17C
		public int Count
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000D82 RID: 3458 RVA: 0x0003D183 File Offset: 0x0003C183
		public bool IsReadOnly
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000D83 RID: 3459 RVA: 0x0003D18A File Offset: 0x0003C18A
		public bool IsSynchronized
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000D84 RID: 3460 RVA: 0x0003D191 File Offset: 0x0003C191
		public object SyncRoot
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000D85 RID: 3461 RVA: 0x0003D198 File Offset: 0x0003C198
		// (set) Token: 0x06000D86 RID: 3462 RVA: 0x0003D1A0 File Offset: 0x0003C1A0
		public string Id
		{
			get
			{
				return this.m_strId;
			}
			set
			{
				this.m_strId = value;
				this._cachedXml = null;
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000D87 RID: 3463 RVA: 0x0003D1B0 File Offset: 0x0003C1B0
		// (set) Token: 0x06000D88 RID: 3464 RVA: 0x0003D1CB File Offset: 0x0003C1CB
		public string CanonicalizationMethod
		{
			get
			{
				if (this._canonicalizationMethod == null)
				{
					return "http://www.w3.org/2001/10/xml-exc-c14n#";
				}
				return this._canonicalizationMethod.Algorithm;
			}
			set
			{
				this._canonicalizationMethod = new CanonicalizationMethod(value);
				this._cachedXml = null;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000D89 RID: 3465 RVA: 0x0003D1E0 File Offset: 0x0003C1E0
		internal string InclusiveNamespacesPrefixList
		{
			get
			{
				if (this._canonicalizationMethod == null)
				{
					return null;
				}
				return this._canonicalizationMethod.PrefixList;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x0003D1F7 File Offset: 0x0003C1F7
		// (set) Token: 0x06000D8B RID: 3467 RVA: 0x0003D1FF File Offset: 0x0003C1FF
		public string SignatureMethod
		{
			get
			{
				return this._signatureMethod;
			}
			set
			{
				this._signatureMethod = value;
				this._cachedXml = null;
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000D8C RID: 3468 RVA: 0x0003D20F File Offset: 0x0003C20F
		// (set) Token: 0x06000D8D RID: 3469 RVA: 0x0003D217 File Offset: 0x0003C217
		public string SignatureLength
		{
			get
			{
				return this._signatureLength;
			}
			set
			{
				this._signatureLength = value;
				this._cachedXml = null;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000D8E RID: 3470 RVA: 0x0003D227 File Offset: 0x0003C227
		public ArrayList References
		{
			get
			{
				return this._references;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000D8F RID: 3471 RVA: 0x0003D230 File Offset: 0x0003C230
		internal bool CacheValid
		{
			get
			{
				if (this._cachedXml == null)
				{
					return false;
				}
				foreach (object obj in this.References)
				{
					SignatureReference signatureReference = (SignatureReference)obj;
					if (!signatureReference.CacheValid)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x0003D29C File Offset: 0x0003C29C
		public XmlElement GetXml()
		{
			if (this.CacheValid)
			{
				return this._cachedXml;
			}
			XmlDocument xmlDocument = new XmlDocument();
			XmlElement xmlElement = xmlDocument.CreateElement("SignedInfo", "http://www.w3.org/2000/09/xmldsig#");
			xmlElement.AppendChild(this._canonicalizationMethod.GetXml(xmlDocument));
			if (this._signatureMethod == null)
			{
				throw new CryptographicException(SR.GetString("Cryptography_Xml_SignatureMethodRequired"));
			}
			XmlElement xmlElement2 = xmlDocument.CreateElement("SignatureMethod", "http://www.w3.org/2000/09/xmldsig#");
			xmlElement2.SetAttribute("Algorithm", this._signatureMethod);
			if (this._signatureLength != null && this._signatureMethod == "http://www.w3.org/2000/09/xmldsig#hmac-sha1")
			{
				XmlElement xmlElement3 = xmlDocument.CreateElement(null, "HMACOutputLength", "http://www.w3.org/2000/09/xmldsig#");
				XmlText xmlText = xmlDocument.CreateTextNode(this._signatureLength);
				xmlElement3.AppendChild(xmlText);
				xmlElement2.AppendChild(xmlElement3);
			}
			xmlElement.AppendChild(xmlElement2);
			if (this._references.Count == 0)
			{
				throw new CryptographicException(SR.GetString("Cryptography_Xml_ReferenceElementRequired"));
			}
			for (int i = 0; i < this._references.Count; i++)
			{
				SignatureReference signatureReference = (SignatureReference)this._references[i];
				xmlElement.AppendChild(xmlDocument.ImportNode(signatureReference.GetXml(), true));
			}
			return xmlElement;
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x0003D3D0 File Offset: 0x0003C3D0
		public void LoadXml(XmlElement value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.LocalName != "SignedInfo" || value.NamespaceURI != "http://www.w3.org/2000/09/xmldsig#")
			{
				throw new ArgumentException(SR.GetString("Cryptography_Xml_InvalidElement", new object[] { "SignedInfo" }));
			}
			this._canonicalizationMethod = null;
			this._signatureMethod = null;
			this._signatureLength = null;
			this._references.Clear();
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(value.OwnerDocument.NameTable);
			xmlNamespaceManager.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
			for (int i = 0; i < value.ChildNodes.Count; i++)
			{
				XmlElement xmlElement = value.ChildNodes[i] as XmlElement;
				string namespaceURI;
				string localName;
				if (xmlElement != null && (namespaceURI = xmlElement.NamespaceURI) != null && namespaceURI == "http://www.w3.org/2000/09/xmldsig#" && (localName = xmlElement.LocalName) != null)
				{
					if (!(localName == "CanonicalizationMethod"))
					{
						if (!(localName == "Reference"))
						{
							if (localName == "SignatureMethod")
							{
								this._signatureMethod = xmlElement.GetAttribute("Algorithm");
								foreach (object obj in xmlElement.ChildNodes)
								{
									XmlNode xmlNode = (XmlNode)obj;
									if (xmlNode is XmlElement && xmlNode.LocalName == "HMACOutputLength" && xmlNode.NamespaceURI == "http://www.w3.org/2000/09/xmldsig#")
									{
										this._signatureLength = Utility.GetNodeText((XmlElement)xmlNode, true);
										break;
									}
								}
							}
						}
						else
						{
							SignatureReference signatureReference = new SignatureReference();
							signatureReference.LoadXml(xmlElement);
							this._references.Add(signatureReference);
						}
					}
					else
					{
						this._canonicalizationMethod = new CanonicalizationMethod(xmlElement);
					}
				}
			}
			if (this._canonicalizationMethod == null)
			{
				throw new CryptographicException(SR.GetString("Cryptography_Xml_InvalidElement"), "SignedInfo/CanonicalizationMethod");
			}
			if (this._signatureMethod == null)
			{
				throw new CryptographicException(SR.GetString("Cryptography_Xml_InvalidElement"), "SignedInfo/SignatureMethod");
			}
			this._cachedXml = value;
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x0003D61C File Offset: 0x0003C61C
		public void AddReference(SignatureReference reference)
		{
			this._references.Add(reference);
		}

		// Token: 0x0400080E RID: 2062
		private string m_strId;

		// Token: 0x0400080F RID: 2063
		private CanonicalizationMethod _canonicalizationMethod;

		// Token: 0x04000810 RID: 2064
		private string _signatureMethod;

		// Token: 0x04000811 RID: 2065
		private string _signatureLength;

		// Token: 0x04000812 RID: 2066
		private ArrayList _references;

		// Token: 0x04000813 RID: 2067
		private XmlElement _cachedXml;
	}
}
