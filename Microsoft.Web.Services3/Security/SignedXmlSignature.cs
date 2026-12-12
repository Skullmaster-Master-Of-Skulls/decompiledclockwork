using System;
using System.Collections;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Xml;
using Microsoft.Web.Services3.Security.Tokens;
using Microsoft.Web.Services3.Security.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x020001A8 RID: 424
	public class SignedXmlSignature : IXmlElement
	{
		// Token: 0x06000D93 RID: 3475 RVA: 0x0003D62B File Offset: 0x0003C62B
		public SignedXmlSignature()
		{
			this.m_embeddedObjects = new ArrayList();
			this.m_referencedItems = new CanonicalXmlNodeList();
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x0003D649 File Offset: 0x0003C649
		// (set) Token: 0x06000D95 RID: 3477 RVA: 0x0003D651 File Offset: 0x0003C651
		public Security Container
		{
			get
			{
				return this.m_container;
			}
			set
			{
				this.m_container = value;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x0003D65A File Offset: 0x0003C65A
		// (set) Token: 0x06000D97 RID: 3479 RVA: 0x0003D662 File Offset: 0x0003C662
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

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x0003D66B File Offset: 0x0003C66B
		// (set) Token: 0x06000D99 RID: 3481 RVA: 0x0003D673 File Offset: 0x0003C673
		public SignedInfo SignedInfo
		{
			get
			{
				return this.m_signedInfo;
			}
			set
			{
				this.m_signedInfo = value;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x0003D67C File Offset: 0x0003C67C
		// (set) Token: 0x06000D9B RID: 3483 RVA: 0x0003D684 File Offset: 0x0003C684
		public byte[] SignatureValue
		{
			get
			{
				return this.m_rgbSignatureValue;
			}
			set
			{
				this.m_rgbSignatureValue = value;
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000D9C RID: 3484 RVA: 0x0003D68D File Offset: 0x0003C68D
		// (set) Token: 0x06000D9D RID: 3485 RVA: 0x0003D695 File Offset: 0x0003C695
		public SecurityToken SigningToken
		{
			get
			{
				return this.m_signingToken;
			}
			set
			{
				this.m_signingToken = value;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x0003D69E File Offset: 0x0003C69E
		// (set) Token: 0x06000D9F RID: 3487 RVA: 0x0003D6A6 File Offset: 0x0003C6A6
		public KeyInfo KeyInfo
		{
			get
			{
				return this.m_keyInfo;
			}
			set
			{
				this.m_keyInfo = value;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x0003D6AF File Offset: 0x0003C6AF
		public IList ObjectList
		{
			get
			{
				return this.m_embeddedObjects;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000DA1 RID: 3489 RVA: 0x0003D6B7 File Offset: 0x0003C6B7
		internal CanonicalXmlNodeList ReferencedItems
		{
			get
			{
				return this.m_referencedItems;
			}
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x0003D6BF File Offset: 0x0003C6BF
		private void CheckValid()
		{
			if (this.m_signedInfo == null)
			{
				throw new CryptographicException(SR.GetString("Cryptography_Xml_InvalidElement"), "SignedInfo");
			}
			if (this.m_rgbSignatureValue == null)
			{
				throw new CryptographicException(SR.GetString("Cryptography_Xml_InvalidElement"), "SignedInfo/SignatureValue");
			}
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x0003D6FC File Offset: 0x0003C6FC
		public XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("Signature", "http://www.w3.org/2000/09/xmldsig#");
			if (this.m_strId != null)
			{
				xmlElement.SetAttribute("Id", this.m_strId);
			}
			if (this.m_signedInfo == null)
			{
				throw new CryptographicException(SR.GetString("Cryptography_Xml_SignedInfoRequired"));
			}
			xmlElement.AppendChild(document.ImportNode(this.m_signedInfo.GetXml(), true));
			if (this.m_rgbSignatureValue == null)
			{
				throw new CryptographicException(SR.GetString("Cryptography_Xml_SignatureValueRequired"));
			}
			XmlElement xmlElement2 = document.CreateElement("SignatureValue", "http://www.w3.org/2000/09/xmldsig#");
			xmlElement2.AppendChild(document.CreateTextNode(Convert.ToBase64String(this.m_rgbSignatureValue)));
			xmlElement.AppendChild(xmlElement2);
			if (this.m_keyInfo == null)
			{
				SecurityTokenCollection securityTokenCollection = null;
				if (this.m_container != null)
				{
					securityTokenCollection = this.m_container.Tokens;
				}
				else if (SoapContext.Current != null)
				{
					securityTokenCollection = SoapContext.Current.Security.Tokens;
				}
				if (securityTokenCollection != null && securityTokenCollection.Contains(this.m_signingToken))
				{
					this.m_keyInfo = this.m_signingToken.AttachedReference;
				}
				else
				{
					if (this.m_signingToken != null)
					{
						if (this.m_signingToken is IMutableSecurityToken)
						{
							throw new InvalidOperationException("Mutable Security Token has to be added into the tokens collection");
						}
						this.m_keyInfo = this.m_signingToken.UnattachedReference;
					}
					if (this.m_keyInfo == null || this.m_keyInfo.Count == 0)
					{
						throw new InvalidOperationException("Key info is required to reference a token which is not in the message");
					}
				}
			}
			xmlElement.AppendChild(KeyInfoHelper.GetXmlKeyInfo(document, this.KeyInfo));
			foreach (object obj in this.m_embeddedObjects)
			{
				DataObject dataObject = obj as DataObject;
				if (dataObject != null)
				{
					xmlElement.AppendChild(document.ImportNode(dataObject.GetXml(), true));
				}
			}
			return xmlElement;
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x0003D8E8 File Offset: 0x0003C8E8
		public void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "Signature")
			{
				throw new CryptographicException(SR.GetString("Cryptography_Xml_InvalidElement"), "Signature");
			}
			this.m_strId = null;
			this.m_embeddedObjects.Clear();
			this.m_keyInfo = null;
			this.m_referencedItems.Clear();
			this.m_rgbSignatureValue = null;
			this.m_signedInfo = null;
			this.m_signingToken = null;
			string attribute = element.GetAttribute("Id");
			if (attribute != null && attribute.Length > 0)
			{
				this.m_strId = attribute;
			}
			foreach (object obj in element.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode is XmlElement)
				{
					XmlElement xmlElement = xmlNode as XmlElement;
					string namespaceURI;
					string localName;
					if ((namespaceURI = xmlElement.NamespaceURI) != null && namespaceURI == "http://www.w3.org/2000/09/xmldsig#" && (localName = xmlElement.LocalName) != null)
					{
						if (!(localName == "SignedInfo"))
						{
							if (!(localName == "SignatureValue"))
							{
								if (!(localName == "KeyInfo"))
								{
									if (localName == "Object")
									{
										if (this.m_embeddedObjects == null)
										{
											this.m_embeddedObjects = new ArrayList();
										}
										DataObject dataObject = new DataObject();
										dataObject.LoadXml(xmlElement);
										this.m_embeddedObjects.Add(dataObject);
									}
								}
								else
								{
									if (this.m_keyInfo != null)
									{
										throw new CryptographicException(SR.GetString("WSE513", new object[] { "KeyInfo" }));
									}
									this.m_keyInfo = KeyInfoHelper.LoadXmlKeyInfo(xmlElement);
								}
							}
							else
							{
								if (this.m_rgbSignatureValue != null)
								{
									throw new CryptographicException(SR.GetString("WSE513", new object[] { "SignatureValue" }));
								}
								string nodeText = Utility.GetNodeText(xmlElement, true);
								this.m_rgbSignatureValue = Convert.FromBase64String(MessageSignature.DiscardWhiteSpaces(nodeText));
							}
						}
						else
						{
							if (this.m_signedInfo != null)
							{
								throw new CryptographicException(SR.GetString("WSE513", new object[] { "SignedInfo" }));
							}
							this.m_signedInfo = new SignedInfo();
							this.m_signedInfo.LoadXml(xmlElement);
						}
					}
				}
			}
			this.CheckValid();
			Hashtable hashtable = new Hashtable();
			Utility.FindIdElements(element, hashtable);
			foreach (object obj2 in hashtable.Values)
			{
				XmlNode xmlNode2 = (XmlNode)obj2;
				this.m_referencedItems.Add(xmlNode2);
			}
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x0003DBD8 File Offset: 0x0003CBD8
		public void AddObject(DataObject dataObject)
		{
			this.m_embeddedObjects.Add(dataObject);
		}

		// Token: 0x04000814 RID: 2068
		private string m_strId;

		// Token: 0x04000815 RID: 2069
		private SignedInfo m_signedInfo;

		// Token: 0x04000816 RID: 2070
		private byte[] m_rgbSignatureValue;

		// Token: 0x04000817 RID: 2071
		private KeyInfo m_keyInfo;

		// Token: 0x04000818 RID: 2072
		private IList m_embeddedObjects;

		// Token: 0x04000819 RID: 2073
		private CanonicalXmlNodeList m_referencedItems;

		// Token: 0x0400081A RID: 2074
		private Security m_container;

		// Token: 0x0400081B RID: 2075
		private SecurityToken m_signingToken;
	}
}
