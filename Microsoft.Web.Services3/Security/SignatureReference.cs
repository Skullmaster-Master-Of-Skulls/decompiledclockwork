using System;
using System.Collections;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Xml;
using Microsoft.Web.Services3.Security.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x020001A5 RID: 421
	public class SignatureReference
	{
		// Token: 0x06000D66 RID: 3430 RVA: 0x0003C6D0 File Offset: 0x0003B6D0
		public SignatureReference()
		{
			this.m_transformChain = new TransformChain();
			this.m_refTarget = null;
			this.m_refTargetType = SignatureReference.TargetType.UriReference;
			this.m_cachedXml = null;
			this.m_strDigestMethod = "http://www.w3.org/2000/09/xmldsig#sha1";
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x0003C703 File Offset: 0x0003B703
		public SignatureReference(Stream stream)
			: this()
		{
			this.m_refTarget = stream;
			this.m_refTargetType = SignatureReference.TargetType.Stream;
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x0003C719 File Offset: 0x0003B719
		public SignatureReference(string uri)
			: this()
		{
			if (uri != null && uri.Length > 0 && !uri.StartsWith("#", StringComparison.Ordinal))
			{
				throw new ArgumentException(SR.GetString("WSE2340"), "uri");
			}
			this.m_strUri = uri;
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x0003C758 File Offset: 0x0003B758
		internal SignatureReference(XmlElement element)
			: this()
		{
			string text = string.Empty;
			string namespaceURI;
			if ((namespaceURI = element.NamespaceURI) != null)
			{
				if (namespaceURI == "http://www.w3.org/2000/09/xmldsig#" || namespaceURI == "http://www.w3.org/2001/04/xmlenc#")
				{
					text = element.GetAttribute("Id");
					goto IL_0087;
				}
				if (namespaceURI == "urn:oasis:names:tc:SAML:1.0:assertion")
				{
					text = element.GetAttribute("AssertionID");
					goto IL_0087;
				}
				if (namespaceURI == "urn:mpeg:mpeg21:2003:01-REL-R-NS")
				{
					text = element.GetAttribute("licenseId");
					goto IL_0087;
				}
			}
			text = element.GetAttribute("Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
			IL_0087:
			if (text.Length == 0)
			{
				string text2 = element.GetPrefixOfNamespace("http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
				if (text2.Length == 0)
				{
					text2 = "wsu";
				}
				text = "Id-" + Guid.NewGuid().ToString();
				XmlAttribute xmlAttribute = element.OwnerDocument.CreateAttribute(text2, "Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
				xmlAttribute.Value = text;
				element.Attributes.Append(xmlAttribute);
			}
			this.m_refTarget = element;
			this.m_refTargetType = SignatureReference.TargetType.XmlElement;
			this.m_strUri = "#" + text;
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x0003C879 File Offset: 0x0003B879
		public void AddTransform(Transform transform)
		{
			this.m_transformChain.Add(transform);
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000D6B RID: 3435 RVA: 0x0003C887 File Offset: 0x0003B887
		internal bool CacheValid
		{
			get
			{
				return this.m_cachedXml != null;
			}
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x0003C898 File Offset: 0x0003B898
		internal byte[] CalculateHashValue(XmlDocument document, CanonicalXmlNodeList refList)
		{
			this.m_hashAlgorithm = (HashAlgorithm)CryptoConfig.CreateFromName(this.DigestMethod);
			if (this.m_hashAlgorithm == null)
			{
				throw new CryptographicException(SR.GetString("Cryptography_Xml_CreateHashAlgorithmFailed"));
			}
			object obj;
			switch (this.m_refTargetType)
			{
			case SignatureReference.TargetType.Stream:
			case SignatureReference.TargetType.XmlElement:
				obj = this.m_refTarget;
				this._targetElement = this.m_refTarget as XmlElement;
				break;
			case SignatureReference.TargetType.UriReference:
				if (this.m_strUri == null || this.m_strUri.Length == 0)
				{
					if (document == null)
					{
						throw new CryptographicException(SR.GetString("Cryptography_Xml_SelfReferenceRequiresContext", new object[] { this.m_strUri }));
					}
					obj = document;
				}
				else
				{
					if (this.m_strUri[0] != '#')
					{
						throw new CryptographicException(SR.GetString("Cryptography_Xml_InvalidReference"));
					}
					string text = this.m_strUri.Substring(1);
					if (text == "xpointer(/)")
					{
						if (document == null)
						{
							throw new CryptographicException(SR.GetString("Cryptography_Xml_SelfReferenceRequiresContext", new object[] { this.m_strUri }));
						}
						obj = document;
					}
					else
					{
						if (text.StartsWith("xpointer(id(", StringComparison.Ordinal))
						{
							int num = text.IndexOf("id(", StringComparison.Ordinal);
							int num2 = text.IndexOf(")", StringComparison.Ordinal);
							if (num2 < 0 || num2 < num + 3)
							{
								throw new CryptographicException(SR.GetString("Cryptography_Xml_InvalidReference"));
							}
							text = text.Substring(num + 3, num2 - num - 3);
							text = text.Replace("'", "");
							text = text.Replace("\"", "");
						}
						XmlElement xmlElement = this.m_signedXml.GetIdElement(document, text);
						if (xmlElement == null && refList != null)
						{
							foreach (object obj2 in refList)
							{
								XmlNode xmlNode = (XmlNode)obj2;
								if (xmlNode is XmlElement)
								{
									XmlElement xmlElement2 = xmlNode as XmlElement;
									foreach (object obj3 in xmlElement2.Attributes)
									{
										XmlAttribute xmlAttribute = (XmlAttribute)obj3;
										if (xmlAttribute.LocalName == "Id" && xmlAttribute.InnerText == text)
										{
											xmlElement = xmlElement2;
											break;
										}
									}
								}
								if (xmlElement != null)
								{
									break;
								}
							}
						}
						if (xmlElement == null)
						{
							throw new CryptographicException(SR.GetString("WSE502", new object[] { text }));
						}
						this._targetElement = xmlElement;
						obj = xmlElement;
					}
				}
				break;
			default:
				throw new CryptographicException();
			}
			ArrayList arrayList = null;
			XmlElement xmlElement3 = null;
			byte[] array = null;
			try
			{
				if (obj is XmlElement)
				{
					xmlElement3 = obj as XmlElement;
					if (xmlElement3.ParentNode is XmlElement)
					{
						arrayList = MessageSignature.SetPropagatedAttributes(xmlElement3.ParentNode as XmlElement, xmlElement3);
					}
					else
					{
						arrayList = MessageSignature.SetPropagatedAttributes(document.DocumentElement, xmlElement3);
					}
				}
				if (this.m_transformChain.Count == 0)
				{
					this.m_transformChain.Add(new Microsoft.Web.Services3.Security.Xml.XmlDsigExcC14NTransform());
				}
				if (this.m_transformChain.CanTransformAndHash)
				{
					array = this.m_transformChain.TransformAndHash(obj, this.m_hashAlgorithm);
				}
				else
				{
					Stream stream = this.m_transformChain.TransformToOctetStream(obj);
					stream.Position = 0L;
					array = this.m_hashAlgorithm.ComputeHash(stream);
				}
			}
			finally
			{
				if (arrayList != null && arrayList.Count > 0)
				{
					MessageSignature.RemovePropagatedAttributes(arrayList, xmlElement3);
				}
			}
			return array;
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000D6D RID: 3437 RVA: 0x0003CC38 File Offset: 0x0003BC38
		// (set) Token: 0x06000D6E RID: 3438 RVA: 0x0003CC40 File Offset: 0x0003BC40
		public string DigestMethod
		{
			get
			{
				return this.m_strDigestMethod;
			}
			set
			{
				this.m_strDigestMethod = value;
				this.m_cachedXml = null;
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000D6F RID: 3439 RVA: 0x0003CC50 File Offset: 0x0003BC50
		// (set) Token: 0x06000D70 RID: 3440 RVA: 0x0003CC58 File Offset: 0x0003BC58
		public byte[] DigestValue
		{
			get
			{
				return this.m_rgbDigestValue;
			}
			set
			{
				this.m_rgbDigestValue = value;
				this.m_cachedXml = null;
			}
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x0003CC68 File Offset: 0x0003BC68
		public XmlElement GetXml()
		{
			if (this.CacheValid)
			{
				return this.m_cachedXml;
			}
			XmlDocument xmlDocument = new XmlDocument();
			XmlElement xmlElement = xmlDocument.CreateElement("Reference", "http://www.w3.org/2000/09/xmldsig#");
			if (this.m_strId != null && this.m_strId.Length != 0)
			{
				xmlElement.SetAttribute("Id", this.m_strId);
			}
			if (this.m_strUri != null && this.m_strUri.Length != 0)
			{
				xmlElement.SetAttribute("URI", this.m_strUri);
			}
			if (this.m_strType != null && this.m_strType.Length != 0)
			{
				xmlElement.SetAttribute("Type", this.m_strType);
			}
			if (this.m_transformChain.Count != 0)
			{
				XmlElement xmlElement2 = xmlDocument.CreateElement("Transforms", "http://www.w3.org/2000/09/xmldsig#");
				foreach (object obj in this.m_transformChain)
				{
					Transform transform = (Transform)obj;
					if (transform != null)
					{
						XmlElement xml = transform.GetXml();
						if (xml != null)
						{
							xmlElement2.AppendChild(xmlDocument.ImportNode(xml, true));
						}
					}
				}
				xmlElement.AppendChild(xmlElement2);
			}
			if (this.DigestMethod == null)
			{
				throw new CryptographicException(SR.GetString("Cryptography_Xml_DigestMethodRequired"));
			}
			XmlElement xmlElement3 = xmlDocument.CreateElement("DigestMethod", "http://www.w3.org/2000/09/xmldsig#");
			xmlElement3.SetAttribute("Algorithm", this.m_strDigestMethod);
			xmlElement.AppendChild(xmlElement3);
			if (this.DigestValue == null)
			{
				if (this.m_hashAlgorithm.Hash == null)
				{
					throw new CryptographicException(SR.GetString("Cryptography_Xml_DigestValueRequired"));
				}
				this.DigestValue = this.m_hashAlgorithm.Hash;
			}
			XmlElement xmlElement4 = xmlDocument.CreateElement("DigestValue", "http://www.w3.org/2000/09/xmldsig#");
			xmlElement4.AppendChild(xmlDocument.CreateTextNode(Convert.ToBase64String(this.m_rgbDigestValue)));
			xmlElement.AppendChild(xmlElement4);
			return xmlElement;
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000D72 RID: 3442 RVA: 0x0003CE50 File Offset: 0x0003BE50
		// (set) Token: 0x06000D73 RID: 3443 RVA: 0x0003CE58 File Offset: 0x0003BE58
		public string Id
		{
			get
			{
				return this.m_strId;
			}
			set
			{
				this.m_strId = value;
			}
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x0003CE64 File Offset: 0x0003BE64
		public void LoadXml(XmlElement value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(value.OwnerDocument.NameTable);
			xmlNamespaceManager.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
			this.m_cachedXml = value;
			this.m_strId = value.GetAttribute("Id");
			this.m_strUri = value.GetAttribute("URI");
			this.m_strType = value.GetAttribute("Type");
			this.m_transformChain = new TransformChain();
			XmlNodeList xmlNodeList = value.SelectNodes("ds:Transforms", xmlNamespaceManager);
			if (xmlNodeList.Count != 0)
			{
				XmlElement xmlElement = (XmlElement)xmlNodeList.Item(0);
				XmlNodeList xmlNodeList2 = xmlElement.SelectNodes("ds:Transform", xmlNamespaceManager);
				if (xmlNodeList2.Count == 0)
				{
					throw new CryptographicException(SR.GetString("Cryptography_Xml_InvalidElement"), "Transforms");
				}
				for (int i = 0; i < xmlNodeList2.Count; i++)
				{
					if (xmlNodeList2[i] is XmlElement)
					{
						XmlElement xmlElement2 = xmlNodeList2[i] as XmlElement;
						string attribute = xmlElement2.GetAttribute("Algorithm");
						Transform transform = MessageSignature.CreateTransform(attribute);
						if (transform == null)
						{
							throw new CryptographicException(SR.GetString("Cryptography_Xml_UnknownTransform"));
						}
						if (transform is Microsoft.Web.Services3.Security.Xml.XmlDsigEnvelopedSignatureTransform)
						{
							XmlNode xmlNode = xmlElement2.SelectSingleNode("ancestor::ds:Signature[1]", xmlNamespaceManager);
							XmlNodeList xmlNodeList3 = xmlElement2.SelectNodes("//ds:Signature", xmlNamespaceManager);
							if (xmlNodeList3 != null)
							{
								int num = 0;
								foreach (object obj in xmlNodeList3)
								{
									XmlNode xmlNode2 = (XmlNode)obj;
									num++;
									if (xmlNode2 == xmlNode)
									{
										((Microsoft.Web.Services3.Security.Xml.XmlDsigEnvelopedSignatureTransform)transform).SignaturePosition = num;
										break;
									}
								}
							}
						}
						transform.LoadInnerXml(xmlElement2.ChildNodes);
						this.AddTransform(transform);
					}
				}
			}
			XmlNodeList xmlNodeList4 = value.SelectNodes("ds:DigestMethod", xmlNamespaceManager);
			if (xmlNodeList4.Count == 0)
			{
				throw new CryptographicException(SR.GetString("Cryptography_Xml_InvalidElement"), "Reference/DigestMethod");
			}
			XmlElement xmlElement3 = (XmlElement)xmlNodeList4.Item(0);
			this.m_strDigestMethod = xmlElement3.GetAttribute("Algorithm");
			XmlNodeList xmlNodeList5 = value.SelectNodes("ds:DigestValue", xmlNamespaceManager);
			if (xmlNodeList5.Count == 0)
			{
				throw new CryptographicException(SR.GetString("Cryptography_Xml_InvalidElement"), "Reference/DigestValue");
			}
			XmlElement xmlElement4 = (XmlElement)xmlNodeList5.Item(0);
			string nodeText = Utility.GetNodeText(xmlElement4, true);
			this.m_rgbDigestValue = Convert.FromBase64String(MessageSignature.DiscardWhiteSpaces(nodeText));
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000D75 RID: 3445 RVA: 0x0003D0E8 File Offset: 0x0003C0E8
		public XmlElement TargetElement
		{
			get
			{
				return this._targetElement;
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000D76 RID: 3446 RVA: 0x0003D0F0 File Offset: 0x0003C0F0
		public TransformChain TransformChain
		{
			get
			{
				return this.m_transformChain;
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000D77 RID: 3447 RVA: 0x0003D0F8 File Offset: 0x0003C0F8
		// (set) Token: 0x06000D78 RID: 3448 RVA: 0x0003D100 File Offset: 0x0003C100
		public string Type
		{
			get
			{
				return this.m_strType;
			}
			set
			{
				this.m_strType = value;
				this.m_cachedXml = null;
			}
		}

		// Token: 0x170002FA RID: 762
		// (set) Token: 0x06000D79 RID: 3449 RVA: 0x0003D110 File Offset: 0x0003C110
		internal MessageSignature Signature
		{
			set
			{
				this.m_signedXml = value;
			}
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x0003D119 File Offset: 0x0003C119
		internal void UpdateHashValue(XmlDocument document, CanonicalXmlNodeList refList)
		{
			this.DigestValue = this.CalculateHashValue(document, refList);
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000D7B RID: 3451 RVA: 0x0003D129 File Offset: 0x0003C129
		// (set) Token: 0x06000D7C RID: 3452 RVA: 0x0003D131 File Offset: 0x0003C131
		public string Uri
		{
			get
			{
				return this.m_strUri;
			}
			set
			{
				this.m_strUri = value;
				this.m_cachedXml = null;
			}
		}

		// Token: 0x040007FE RID: 2046
		private string m_strId;

		// Token: 0x040007FF RID: 2047
		private string m_strUri;

		// Token: 0x04000800 RID: 2048
		private string m_strType;

		// Token: 0x04000801 RID: 2049
		private TransformChain m_transformChain;

		// Token: 0x04000802 RID: 2050
		private string m_strDigestMethod;

		// Token: 0x04000803 RID: 2051
		private byte[] m_rgbDigestValue;

		// Token: 0x04000804 RID: 2052
		private XmlElement _targetElement;

		// Token: 0x04000805 RID: 2053
		private HashAlgorithm m_hashAlgorithm;

		// Token: 0x04000806 RID: 2054
		private object m_refTarget;

		// Token: 0x04000807 RID: 2055
		private SignatureReference.TargetType m_refTargetType;

		// Token: 0x04000808 RID: 2056
		private XmlElement m_cachedXml;

		// Token: 0x04000809 RID: 2057
		private MessageSignature m_signedXml;

		// Token: 0x020001A6 RID: 422
		private enum TargetType
		{
			// Token: 0x0400080B RID: 2059
			Stream = 1,
			// Token: 0x0400080C RID: 2060
			XmlElement,
			// Token: 0x0400080D RID: 2061
			UriReference
		}
	}
}
