using System;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Security.Principal;
using System.Xml;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Security.Cryptography;
using Microsoft.Web.Services3.Security.Tokens;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000171 RID: 369
	public class EncryptedKey : IXmlElement
	{
		// Token: 0x06000B78 RID: 2936 RVA: 0x00031DF4 File Offset: 0x00030DF4
		public EncryptedKey(SecurityToken token, byte[] keyData)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			if (!token.IsCurrent)
			{
				throw new ArgumentException(SR.GetString("WSE511", new object[] { token.Id }));
			}
			if (keyData == null)
			{
				throw new ArgumentNullException("keyData");
			}
			this._token = token;
			if (this.EncryptionKey == null)
			{
				throw new ArgumentNullException("token");
			}
			this._keyBytes = keyData;
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x00031E78 File Offset: 0x00030E78
		public EncryptedKey(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000B7A RID: 2938 RVA: 0x00031E92 File Offset: 0x00030E92
		// (set) Token: 0x06000B7B RID: 2939 RVA: 0x00031E9A File Offset: 0x00030E9A
		public string CarriedKeyName
		{
			get
			{
				return this._carriedKeyName;
			}
			set
			{
				this._carriedKeyName = value;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000B7C RID: 2940 RVA: 0x00031EA3 File Offset: 0x00030EA3
		// (set) Token: 0x06000B7D RID: 2941 RVA: 0x00031EAB File Offset: 0x00030EAB
		public Security Container
		{
			get
			{
				return this._container;
			}
			set
			{
				this._container = value;
			}
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x00031EB4 File Offset: 0x00030EB4
		public void Decrypt()
		{
			if (this._keyBytes == null)
			{
				try
				{
					this._keyBytes = this.DecryptionKey.KeyExchangeFormatter.DecryptKey(this._keyCipher);
				}
				catch (CryptographicException ex)
				{
					X509SecurityToken x509SecurityToken = this._token as X509SecurityToken;
					if (x509SecurityToken != null)
					{
						throw new CryptographicException(SR.GetString("WSE600", new object[]
						{
							WindowsIdentity.GetCurrent().Name,
							x509SecurityToken.Certificate.Subject,
							x509SecurityToken.Certificate.Thumbprint
						}), ex);
					}
					throw;
				}
				if (this._keyBytes == null || this._keyBytes.Length == 0)
				{
					throw new SecurityFault("An error was discovered processing the <Security> header", SecurityFault.InvalidSecurityCode);
				}
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000B7F RID: 2943 RVA: 0x00031F70 File Offset: 0x00030F70
		private KeyAlgorithm DecryptionKey
		{
			get
			{
				return this._token.Key;
			}
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x00031F80 File Offset: 0x00030F80
		public void Encrypt()
		{
			if (this._keyCipher == null)
			{
				if (this._keyBytes == null)
				{
					throw new InvalidOperationException("No Key Material specified");
				}
				if (!this._token.IsCurrent)
				{
					throw new InvalidOperationException(SR.GetString("WSE511", new object[] { this._token.Id }));
				}
				this._keyCipher = this.EncryptionKey.KeyExchangeFormatter.EncryptKey(this._keyBytes);
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x00031FF8 File Offset: 0x00030FF8
		public EncryptionMethod EncryptionMethod
		{
			get
			{
				if (this._encryptionMethod == null)
				{
					KeyExchangeFormatter keyExchangeFormatter = this.EncryptionKey.KeyExchangeFormatter;
					this._encryptionMethod = new EncryptionMethod(keyExchangeFormatter.AlgorithmURI);
					this._encryptionMethod.Parameters = keyExchangeFormatter.Parameters;
				}
				return this._encryptionMethod;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000B82 RID: 2946 RVA: 0x00032041 File Offset: 0x00031041
		private KeyAlgorithm EncryptionKey
		{
			get
			{
				if (this._token is X509SecurityToken)
				{
					return ((X509SecurityToken)this._token).PublicKey;
				}
				return this._token.Key;
			}
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x0003206C File Offset: 0x0003106C
		public XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("xenc", "EncryptedKey", "http://www.w3.org/2001/04/xmlenc#");
			if (this.Id != null && this.Id.Length != 0)
			{
				XmlAttribute xmlAttribute = document.CreateAttribute("Id");
				xmlAttribute.InnerText = this.Id;
				xmlElement.Attributes.Append(xmlAttribute);
			}
			xmlElement.AppendChild(this.EncryptionMethod.GetXml(document));
			if (this._keyInfo == null)
			{
				SecurityTokenCollection securityTokenCollection = null;
				if (this._container != null)
				{
					securityTokenCollection = this._container.Tokens;
				}
				else if (SoapContext.Current != null)
				{
					securityTokenCollection = SoapContext.Current.Security.Tokens;
				}
				if (securityTokenCollection != null && securityTokenCollection.Contains(this._token))
				{
					this._keyInfo = this._token.AttachedReference;
				}
				else
				{
					if (this._token != null)
					{
						if (this._token is IMutableSecurityToken)
						{
							throw new InvalidOperationException("Mutable Security Token has to be added into the tokens collection");
						}
						this._keyInfo = this._token.UnattachedReference;
					}
					if (this._keyInfo == null || this._keyInfo.Count == 0)
					{
						throw new InvalidOperationException("Key info is required to reference a token which is not in the message");
					}
				}
			}
			xmlElement.AppendChild(KeyInfoHelper.GetXmlKeyInfo(document, this.KeyInfo));
			xmlElement.AppendChild(new CipherData
			{
				CipherValue = this.KeyCipher
			}.GetXml(document));
			if (this._referenceList.Count > 0)
			{
				xmlElement.AppendChild(this._referenceList.GetXml(document));
			}
			if (this._carriedKeyName != null && this._carriedKeyName.Length > 0)
			{
				XmlElement xmlElement2 = document.CreateElement("xenc", "CarriedKeyName", "http://www.w3.org/2001/04/xmlenc#");
				xmlElement2.InnerText = this._carriedKeyName;
				xmlElement.AppendChild(xmlElement2);
			}
			return xmlElement;
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000B84 RID: 2948 RVA: 0x00032231 File Offset: 0x00031231
		// (set) Token: 0x06000B85 RID: 2949 RVA: 0x00032239 File Offset: 0x00031239
		internal string Id
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000B86 RID: 2950 RVA: 0x00032242 File Offset: 0x00031242
		// (set) Token: 0x06000B87 RID: 2951 RVA: 0x0003224A File Offset: 0x0003124A
		public KeyInfo KeyInfo
		{
			get
			{
				return this._keyInfo;
			}
			set
			{
				this._keyInfo = value;
			}
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x00032254 File Offset: 0x00031254
		public void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "EncryptedKey" || element.NamespaceURI != "http://www.w3.org/2001/04/xmlenc#")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "EncryptedKey", element.LocalName, element.NamespaceURI }));
			}
			this._token = null;
			this._encryptionMethod = null;
			this._keyCipher = null;
			this._keyBytes = null;
			this._keyInfo = null;
			this._id = null;
			if (element.HasAttribute("Id"))
			{
				this.Id = element.GetAttribute("Id");
			}
			CipherData cipherData = null;
			foreach (object obj in element.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode is XmlElement)
				{
					XmlElement xmlElement = xmlNode as XmlElement;
					string namespaceURI;
					if ((namespaceURI = xmlElement.NamespaceURI) != null)
					{
						string localName2;
						if (!(namespaceURI == "http://www.w3.org/2001/04/xmlenc#"))
						{
							if (namespaceURI == "http://www.w3.org/2000/09/xmldsig#")
							{
								string localName;
								if ((localName = xmlElement.LocalName) != null && localName == "KeyInfo")
								{
									this._keyInfo = KeyInfoHelper.LoadXmlKeyInfo(xmlElement);
								}
							}
						}
						else if ((localName2 = xmlElement.LocalName) != null)
						{
							if (!(localName2 == "CipherData"))
							{
								if (!(localName2 == "EncryptionMethod"))
								{
									if (!(localName2 == "ReferenceList"))
									{
										if (localName2 == "CarriedKeyName")
										{
											this._carriedKeyName = Utility.GetNodeText(xmlElement, true);
										}
									}
									else
									{
										this._referenceList = new ReferenceList(xmlElement);
									}
								}
								else
								{
									this._encryptionMethod = new EncryptionMethod(xmlElement);
								}
							}
							else
							{
								cipherData = new CipherData(xmlElement);
							}
						}
					}
				}
			}
			if (this._keyInfo == null || this._keyInfo.Count == 0)
			{
				throw new SecurityFault("An error was discovered processing the <Security> header", SecurityFault.InvalidSecurityCode);
			}
			this._token = SecurityTokenManager.GetTokenFromKeyInfo(this._keyInfo);
			if (this._token == null)
			{
				throw new SecurityFault("Referenced security token could not be retrieved", SecurityFault.SecurityTokenUnavailableCode, new Exception(SR.GetString("WSE590", new object[] { KeyInfoHelper.GetXmlKeyInfo(element.OwnerDocument, this._keyInfo).OuterXml })));
			}
			if (this.DecryptionKey == null)
			{
				throw new SecurityFault("An error was discovered processing the <Security> header", SecurityFault.InvalidSecurityCode);
			}
			KeyExchangeFormatter keyExchangeFormatter = this.DecryptionKey.KeyExchangeFormatter;
			if (this._encryptionMethod == null || this._encryptionMethod.Algorithm == null || this._encryptionMethod.Algorithm.Length == 0 || !WebServicesConfiguration.SecurityConfiguration.Cryptography.KeyExchangeFormatters.Contains(this._encryptionMethod.Algorithm))
			{
				throw new SecurityFault("An unsupported signature or encryption algorithm was used", SecurityFault.UnsupportedAlgorithmCode);
			}
			if (this._encryptionMethod.Algorithm != keyExchangeFormatter.AlgorithmURI)
			{
				throw new SecurityFault("An unsupported signature or encryption algorithm was used", SecurityFault.UnsupportedAlgorithmCode, new Exception(SR.GetString("WSE3002", new object[]
				{
					keyExchangeFormatter.AlgorithmURI,
					this._encryptionMethod.Algorithm
				})));
			}
			if (this._encryptionMethod.Parameters != null && this._encryptionMethod.Parameters.Length != 0)
			{
				keyExchangeFormatter.Parameters = this._encryptionMethod.Parameters;
			}
			if (cipherData == null || cipherData.CipherValue == null || cipherData.CipherValue == null)
			{
				throw new SecurityFault("An error was discovered processing the <Security> header", SecurityFault.InvalidSecurityCode);
			}
			this._keyCipher = cipherData.CipherValue;
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000B89 RID: 2953 RVA: 0x00032610 File Offset: 0x00031610
		public ReferenceList ReferenceList
		{
			get
			{
				return this._referenceList;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000B8A RID: 2954 RVA: 0x00032618 File Offset: 0x00031618
		public SecurityToken SecurityToken
		{
			get
			{
				return this._token;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000B8B RID: 2955 RVA: 0x00032620 File Offset: 0x00031620
		public byte[] KeyBytes
		{
			get
			{
				if (this._keyBytes == null)
				{
					this.Decrypt();
				}
				return this._keyBytes;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000B8C RID: 2956 RVA: 0x00032636 File Offset: 0x00031636
		public byte[] KeyCipher
		{
			get
			{
				if (this._keyCipher == null)
				{
					this.Encrypt();
				}
				return this._keyCipher;
			}
		}

		// Token: 0x04000733 RID: 1843
		private SecurityToken _token;

		// Token: 0x04000734 RID: 1844
		private EncryptionMethod _encryptionMethod;

		// Token: 0x04000735 RID: 1845
		private KeyInfo _keyInfo;

		// Token: 0x04000736 RID: 1846
		private ReferenceList _referenceList = new ReferenceList();

		// Token: 0x04000737 RID: 1847
		private byte[] _keyCipher;

		// Token: 0x04000738 RID: 1848
		private byte[] _keyBytes;

		// Token: 0x04000739 RID: 1849
		private Security _container;

		// Token: 0x0400073A RID: 1850
		private string _carriedKeyName;

		// Token: 0x0400073B RID: 1851
		private string _id;
	}
}
