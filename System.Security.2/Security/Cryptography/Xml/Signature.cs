using System;
using System.Collections;
using System.Security.Permissions;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	/// <summary>Represents the <see langword="&lt;Signature&gt;" /> element of an XML signature.</summary>
	// Token: 0x02000050 RID: 80
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class Signature
	{
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0000BAC4 File Offset: 0x00009CC4
		// (set) Token: 0x06000291 RID: 657 RVA: 0x0000BACC File Offset: 0x00009CCC
		internal SignedXml SignedXml
		{
			get
			{
				return this.m_signedXml;
			}
			set
			{
				this.m_signedXml = value;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.Xml.Signature" /> class.</summary>
		// Token: 0x06000292 RID: 658 RVA: 0x0000BAD5 File Offset: 0x00009CD5
		public Signature()
		{
			this.m_embeddedObjects = new ArrayList();
			this.m_referencedItems = new CanonicalXmlNodeList();
		}

		/// <summary>Gets or sets the ID of the current <see cref="T:System.Security.Cryptography.Xml.Signature" />.</summary>
		/// <returns>The ID of the current <see cref="T:System.Security.Cryptography.Xml.Signature" />. The default is <see langword="null" />.</returns>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000BAF3 File Offset: 0x00009CF3
		// (set) Token: 0x06000294 RID: 660 RVA: 0x0000BAFB File Offset: 0x00009CFB
		public string Id
		{
			get
			{
				return this.m_id;
			}
			set
			{
				this.m_id = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Security.Cryptography.Xml.SignedInfo" /> of the current <see cref="T:System.Security.Cryptography.Xml.Signature" />.</summary>
		/// <returns>The <see cref="T:System.Security.Cryptography.Xml.SignedInfo" /> of the current <see cref="T:System.Security.Cryptography.Xml.Signature" />.</returns>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000295 RID: 661 RVA: 0x0000BB04 File Offset: 0x00009D04
		// (set) Token: 0x06000296 RID: 662 RVA: 0x0000BB0C File Offset: 0x00009D0C
		public SignedInfo SignedInfo
		{
			get
			{
				return this.m_signedInfo;
			}
			set
			{
				this.m_signedInfo = value;
				if (this.SignedXml != null && this.m_signedInfo != null)
				{
					this.m_signedInfo.SignedXml = this.SignedXml;
				}
			}
		}

		/// <summary>Gets or sets the value of the digital signature.</summary>
		/// <returns>A byte array that contains the value of the digital signature.</returns>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000297 RID: 663 RVA: 0x0000BB36 File Offset: 0x00009D36
		// (set) Token: 0x06000298 RID: 664 RVA: 0x0000BB3E File Offset: 0x00009D3E
		public byte[] SignatureValue
		{
			get
			{
				return this.m_signatureValue;
			}
			set
			{
				this.m_signatureValue = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Security.Cryptography.Xml.KeyInfo" /> of the current <see cref="T:System.Security.Cryptography.Xml.Signature" />.</summary>
		/// <returns>The <see cref="T:System.Security.Cryptography.Xml.KeyInfo" /> of the current <see cref="T:System.Security.Cryptography.Xml.Signature" />.</returns>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000299 RID: 665 RVA: 0x0000BB47 File Offset: 0x00009D47
		// (set) Token: 0x0600029A RID: 666 RVA: 0x0000BB62 File Offset: 0x00009D62
		public KeyInfo KeyInfo
		{
			get
			{
				if (this.m_keyInfo == null)
				{
					this.m_keyInfo = new KeyInfo();
				}
				return this.m_keyInfo;
			}
			set
			{
				this.m_keyInfo = value;
			}
		}

		/// <summary>Gets or sets a list of objects to be signed.</summary>
		/// <returns>A list of objects to be signed.</returns>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600029B RID: 667 RVA: 0x0000BB6B File Offset: 0x00009D6B
		// (set) Token: 0x0600029C RID: 668 RVA: 0x0000BB73 File Offset: 0x00009D73
		public IList ObjectList
		{
			get
			{
				return this.m_embeddedObjects;
			}
			set
			{
				this.m_embeddedObjects = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600029D RID: 669 RVA: 0x0000BB7C File Offset: 0x00009D7C
		internal CanonicalXmlNodeList ReferencedItems
		{
			get
			{
				return this.m_referencedItems;
			}
		}

		/// <summary>Returns the XML representation of the <see cref="T:System.Security.Cryptography.Xml.Signature" />.</summary>
		/// <returns>The XML representation of the <see cref="T:System.Security.Cryptography.Xml.Signature" />.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The <see cref="P:System.Security.Cryptography.Xml.Signature.SignedInfo" /> property is <see langword="null" />.  
		///  -or-  
		///  The <see cref="P:System.Security.Cryptography.Xml.Signature.SignatureValue" /> property is <see langword="null" />.</exception>
		// Token: 0x0600029E RID: 670 RVA: 0x0000BB84 File Offset: 0x00009D84
		public XmlElement GetXml()
		{
			return this.GetXml(new XmlDocument
			{
				PreserveWhitespace = true
			});
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000BBA8 File Offset: 0x00009DA8
		internal XmlElement GetXml(XmlDocument document)
		{
			XmlElement xmlElement = document.CreateElement("Signature", "http://www.w3.org/2000/09/xmldsig#");
			if (!string.IsNullOrEmpty(this.m_id))
			{
				xmlElement.SetAttribute("Id", this.m_id);
			}
			if (this.m_signedInfo == null)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_SignedInfoRequired"));
			}
			xmlElement.AppendChild(this.m_signedInfo.GetXml(document));
			if (this.m_signatureValue == null)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_SignatureValueRequired"));
			}
			XmlElement xmlElement2 = document.CreateElement("SignatureValue", "http://www.w3.org/2000/09/xmldsig#");
			xmlElement2.AppendChild(document.CreateTextNode(Convert.ToBase64String(this.m_signatureValue)));
			if (!string.IsNullOrEmpty(this.m_signatureValueId))
			{
				xmlElement2.SetAttribute("Id", this.m_signatureValueId);
			}
			xmlElement.AppendChild(xmlElement2);
			if (this.KeyInfo.Count > 0)
			{
				xmlElement.AppendChild(this.KeyInfo.GetXml(document));
			}
			foreach (object obj in this.m_embeddedObjects)
			{
				DataObject dataObject = obj as DataObject;
				if (dataObject != null)
				{
					xmlElement.AppendChild(dataObject.GetXml(document));
				}
			}
			return xmlElement;
		}

		/// <summary>Loads a <see cref="T:System.Security.Cryptography.Xml.Signature" /> state from an XML element.</summary>
		/// <param name="value">The XML element from which to load the <see cref="T:System.Security.Cryptography.Xml.Signature" /> state.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="value" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The <paramref name="value" /> parameter does not contain a valid <see cref="P:System.Security.Cryptography.Xml.Signature.SignatureValue" />.  
		///  -or-  
		///  The <paramref name="value" /> parameter does not contain a valid <see cref="P:System.Security.Cryptography.Xml.Signature.SignedInfo" />.</exception>
		// Token: 0x060002A0 RID: 672 RVA: 0x0000BCF8 File Offset: 0x00009EF8
		public void LoadXml(XmlElement value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!value.LocalName.Equals("Signature"))
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "Signature");
			}
			this.m_id = Utils.GetAttribute(value, "Id", "http://www.w3.org/2000/09/xmldsig#");
			if (!Utils.VerifyAttributes(value, "Id"))
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "Signature");
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(value.OwnerDocument.NameTable);
			xmlNamespaceManager.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
			int num = 0;
			XmlNodeList xmlNodeList = value.SelectNodes("ds:SignedInfo", xmlNamespaceManager);
			if (xmlNodeList == null || xmlNodeList.Count == 0 || (!Utils.GetAllowAdditionalSignatureNodes() && xmlNodeList.Count > 1))
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "SignedInfo");
			}
			XmlElement xmlElement = xmlNodeList[0] as XmlElement;
			num += xmlNodeList.Count;
			this.SignedInfo = new SignedInfo();
			this.SignedInfo.LoadXml(xmlElement);
			XmlNodeList xmlNodeList2 = value.SelectNodes("ds:SignatureValue", xmlNamespaceManager);
			if (xmlNodeList2 == null || xmlNodeList2.Count == 0 || (!Utils.GetAllowAdditionalSignatureNodes() && xmlNodeList2.Count > 1))
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "SignatureValue");
			}
			XmlElement xmlElement2 = xmlNodeList2[0] as XmlElement;
			num += xmlNodeList2.Count;
			this.m_signatureValue = Convert.FromBase64String(Utils.DiscardWhiteSpaces(xmlElement2.InnerText));
			this.m_signatureValueId = Utils.GetAttribute(xmlElement2, "Id", "http://www.w3.org/2000/09/xmldsig#");
			if (!Utils.VerifyAttributes(xmlElement2, "Id"))
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "SignatureValue");
			}
			XmlNodeList xmlNodeList3 = value.SelectNodes("ds:KeyInfo", xmlNamespaceManager);
			this.m_keyInfo = new KeyInfo();
			if (xmlNodeList3 != null)
			{
				if (!Utils.GetAllowAdditionalSignatureNodes() && xmlNodeList3.Count > 1)
				{
					throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "KeyInfo");
				}
				foreach (object obj in xmlNodeList3)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement3 = xmlNode as XmlElement;
					if (xmlElement3 != null)
					{
						this.m_keyInfo.LoadXml(xmlElement3);
					}
				}
				num += xmlNodeList3.Count;
			}
			XmlNodeList xmlNodeList4 = value.SelectNodes("ds:Object", xmlNamespaceManager);
			this.m_embeddedObjects.Clear();
			if (xmlNodeList4 != null)
			{
				foreach (object obj2 in xmlNodeList4)
				{
					XmlNode xmlNode2 = (XmlNode)obj2;
					XmlElement xmlElement4 = xmlNode2 as XmlElement;
					if (xmlElement4 != null)
					{
						DataObject dataObject = new DataObject();
						dataObject.LoadXml(xmlElement4);
						this.m_embeddedObjects.Add(dataObject);
					}
				}
				num += xmlNodeList4.Count;
			}
			XmlNodeList xmlNodeList5 = value.SelectNodes("//*[@Id]", xmlNamespaceManager);
			if (xmlNodeList5 != null)
			{
				foreach (object obj3 in xmlNodeList5)
				{
					XmlNode xmlNode3 = (XmlNode)obj3;
					this.m_referencedItems.Add(xmlNode3);
				}
			}
			if (!Utils.GetAllowAdditionalSignatureNodes() && value.SelectNodes("*").Count != num)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "Signature");
			}
		}

		/// <summary>Adds a <see cref="T:System.Security.Cryptography.Xml.DataObject" /> to the list of objects to be signed.</summary>
		/// <param name="dataObject">The <see cref="T:System.Security.Cryptography.Xml.DataObject" /> to be added to the list of objects to be signed.</param>
		// Token: 0x060002A1 RID: 673 RVA: 0x0000C08C File Offset: 0x0000A28C
		public void AddObject(DataObject dataObject)
		{
			this.m_embeddedObjects.Add(dataObject);
		}

		// Token: 0x04000406 RID: 1030
		private string m_id;

		// Token: 0x04000407 RID: 1031
		private SignedInfo m_signedInfo;

		// Token: 0x04000408 RID: 1032
		private byte[] m_signatureValue;

		// Token: 0x04000409 RID: 1033
		private string m_signatureValueId;

		// Token: 0x0400040A RID: 1034
		private KeyInfo m_keyInfo;

		// Token: 0x0400040B RID: 1035
		private IList m_embeddedObjects;

		// Token: 0x0400040C RID: 1036
		private CanonicalXmlNodeList m_referencedItems;

		// Token: 0x0400040D RID: 1037
		private SignedXml m_signedXml;
	}
}
