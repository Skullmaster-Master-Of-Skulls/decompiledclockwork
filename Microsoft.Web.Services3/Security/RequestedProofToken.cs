using System;
using System.Xml;
using Microsoft.Web.Services3.Security.Tokens;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200018A RID: 394
	public class RequestedProofToken : OpenElementElement, IXmlElement
	{
		// Token: 0x06000C70 RID: 3184 RVA: 0x00037014 File Offset: 0x00036014
		public RequestedProofToken()
		{
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x0003701C File Offset: 0x0003601C
		public RequestedProofToken(byte[] secret)
		{
			if (secret == null || secret.Length == 0)
			{
				throw new ArgumentNullException("secret");
			}
			this._secret = new BinarySecret(secret);
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x00037043 File Offset: 0x00036043
		public RequestedProofToken(byte[] key, SecurityToken encryptingToken)
		{
			if (key == null || key.Length == 0)
			{
				throw new ArgumentNullException("key");
			}
			if (encryptingToken == null)
			{
				throw new ArgumentNullException("encryptingToken");
			}
			this._encryptedKey = new EncryptedKey(encryptingToken, key);
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x00037079 File Offset: 0x00036079
		public RequestedProofToken(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000C74 RID: 3188 RVA: 0x00037088 File Offset: 0x00036088
		public BinarySecret BinarySecret
		{
			get
			{
				return this._secret;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x00037090 File Offset: 0x00036090
		public EncryptedKey EncryptedKey
		{
			get
			{
				return this._encryptedKey;
			}
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x00037098 File Offset: 0x00036098
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wst", "RequestedProofToken", "http://schemas.xmlsoap.org/ws/2005/02/trust");
			if (this._encryptedKey != null)
			{
				if (this._encryptedKey.SecurityToken is IMutableSecurityToken && this._encryptedKey.KeyInfo == null)
				{
					((IMutableSecurityToken)this._encryptedKey.SecurityToken).Mutate();
				}
				xmlElement.AppendChild(this._encryptedKey.GetXml(document));
			}
			else if (this._secret != null)
			{
				xmlElement.AppendChild(this._secret.GetXml(document));
			}
			if (this._computedKeyAlgorithm != null && this._computedKeyAlgorithm.Length > 0)
			{
				XmlElement xmlElement2 = document.CreateElement("wst", "ComputedKey", "http://schemas.xmlsoap.org/ws/2005/02/trust");
				xmlElement2.InnerText = this._computedKeyAlgorithm;
				xmlElement.AppendChild(xmlElement2);
			}
			this.GetXmlElements(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x0003717E File Offset: 0x0003617E
		public byte[] KeyBytes
		{
			get
			{
				if (this._encryptedKey != null)
				{
					return this._encryptedKey.KeyBytes;
				}
				if (this._secret != null)
				{
					return this._secret.Value;
				}
				return null;
			}
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x000371AC File Offset: 0x000361AC
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "RequestedProofToken" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2005/02/trust")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "RequestedProofToken", element.LocalName, element.NamespaceURI }));
			}
			this._encryptedKey = null;
			this._secret = null;
			base.AnyElements.Clear();
			if (element.HasChildNodes)
			{
				foreach (object obj in element.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = xmlNode as XmlElement;
					if (xmlElement != null)
					{
						if (xmlElement.NamespaceURI == "http://www.w3.org/2001/04/xmlenc#")
						{
							string localName;
							if ((localName = xmlElement.LocalName) != null && localName == "EncryptedKey")
							{
								this._encryptedKey = new EncryptedKey(xmlElement);
								this._encryptedKey.Decrypt();
							}
							else
							{
								base.AnyElements.Add(xmlElement);
							}
						}
						else if (xmlElement.NamespaceURI == "http://schemas.xmlsoap.org/ws/2005/02/trust")
						{
							string localName2;
							if ((localName2 = xmlElement.LocalName) != null)
							{
								if (localName2 == "BinarySecret")
								{
									this._secret = new BinarySecret(xmlElement);
									continue;
								}
								if (localName2 == "ComputedKey")
								{
									this._computedKeyAlgorithm = xmlElement.InnerText;
									continue;
								}
							}
							base.AnyElements.Add(xmlElement);
						}
						else
						{
							base.AnyElements.Add(xmlElement);
						}
					}
				}
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000C79 RID: 3193 RVA: 0x00037368 File Offset: 0x00036368
		// (set) Token: 0x06000C7A RID: 3194 RVA: 0x00037370 File Offset: 0x00036370
		public string ComputedKeyAlgorithm
		{
			get
			{
				return this._computedKeyAlgorithm;
			}
			set
			{
				this._computedKeyAlgorithm = value;
			}
		}

		// Token: 0x04000794 RID: 1940
		private EncryptedKey _encryptedKey;

		// Token: 0x04000795 RID: 1941
		private BinarySecret _secret;

		// Token: 0x04000796 RID: 1942
		private string _computedKeyAlgorithm;
	}
}
