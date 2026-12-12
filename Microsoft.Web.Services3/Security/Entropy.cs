using System;
using System.Xml;
using Microsoft.Web.Services3.Security.Cryptography;
using Microsoft.Web.Services3.Security.Tokens;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000175 RID: 373
	public class Entropy : OpenElement
	{
		// Token: 0x06000BA0 RID: 2976 RVA: 0x00032A0E File Offset: 0x00031A0E
		public Entropy()
		{
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x00032A18 File Offset: 0x00031A18
		public Entropy(int sizeInBytes)
		{
			if (sizeInBytes <= 0)
			{
				throw new ArgumentOutOfRangeException("sizeInBytes");
			}
			if (sizeInBytes > 1024)
			{
				throw new ArgumentOutOfRangeException("sizeInBytes", SR.GetString("WSE514", new object[] { sizeInBytes, 1024 }));
			}
			this._secret = new BinarySecret(RandomKeyGenerator.GetBytes(sizeInBytes));
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x00032A88 File Offset: 0x00031A88
		public Entropy(int sizeInBytes, SecurityToken encryptingToken)
		{
			if (sizeInBytes <= 0)
			{
				throw new ArgumentOutOfRangeException("sizeInBytes");
			}
			if (sizeInBytes > 1024)
			{
				throw new ArgumentOutOfRangeException("sizeInBytes", SR.GetString("WSE514", new object[] { sizeInBytes, 1024 }));
			}
			if (encryptingToken == null)
			{
				throw new ArgumentNullException("encryptingToken");
			}
			this._encryptedKey = new EncryptedKey(encryptingToken, RandomKeyGenerator.GetBytes(sizeInBytes));
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x00032B08 File Offset: 0x00031B08
		public Entropy(byte[] secret)
		{
			if (secret == null || secret.Length == 0)
			{
				throw new ArgumentNullException("secret");
			}
			if (secret.Length > 1024)
			{
				throw new ArgumentOutOfRangeException("secret", SR.GetString("WSE514", new object[] { secret.Length, 1024 }));
			}
			this._secret = new BinarySecret(secret);
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x00032B7C File Offset: 0x00031B7C
		public Entropy(byte[] key, SecurityToken encryptingToken)
		{
			if (key == null || key.Length == 0)
			{
				throw new ArgumentNullException("key");
			}
			if (key.Length > 1024)
			{
				throw new ArgumentOutOfRangeException("key", SR.GetString("WSE514", new object[] { key.Length, 1024 }));
			}
			if (encryptingToken == null)
			{
				throw new ArgumentNullException("encryptingToken");
			}
			this._encryptedKey = new EncryptedKey(encryptingToken, key);
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x00032BFC File Offset: 0x00031BFC
		public Entropy(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x00032C0B File Offset: 0x00031C0B
		public BinarySecret BinarySecret
		{
			get
			{
				return this._secret;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x00032C13 File Offset: 0x00031C13
		public EncryptedKey EncryptedKey
		{
			get
			{
				return this._encryptedKey;
			}
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x00032C1C File Offset: 0x00031C1C
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wst", "Entropy", "http://schemas.xmlsoap.org/ws/2005/02/trust");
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
			this.GetXmlAttributes(document, xmlElement);
			this.GetXmlElements(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x00032CCA File Offset: 0x00031CCA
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

		// Token: 0x06000BAA RID: 2986 RVA: 0x00032CF8 File Offset: 0x00031CF8
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "Entropy" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2005/02/trust")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "Entropy", element.LocalName, element.NamespaceURI }));
			}
			this._encryptedKey = null;
			this._secret = null;
			base.AnyAttributes.Clear();
			base.AnyElements.Clear();
			this.LoadXmlAttributes(element);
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
								if (this._encryptedKey.KeyBytes.Length > 1024)
								{
									throw new TrustFormatException(SR.GetString("WSE514", new object[]
									{
										this._encryptedKey.KeyBytes.Length,
										1024
									}));
								}
							}
							else
							{
								base.AnyElements.Add(xmlElement);
							}
						}
						else if (xmlElement.NamespaceURI == "http://schemas.xmlsoap.org/ws/2005/02/trust")
						{
							string localName2;
							if ((localName2 = xmlElement.LocalName) != null && localName2 == "BinarySecret")
							{
								this._secret = new BinarySecret(xmlElement);
								if (this._secret.Value.Length > 1024)
								{
									throw new TrustFormatException(SR.GetString("WSE514", new object[]
									{
										this._secret.Value.Length,
										1024
									}));
								}
							}
							else
							{
								base.AnyElements.Add(xmlElement);
							}
						}
						else
						{
							base.AnyElements.Add(xmlElement);
						}
					}
				}
			}
		}

		// Token: 0x04000742 RID: 1858
		private const int _entropySizeLimit = 1024;

		// Token: 0x04000743 RID: 1859
		private EncryptedKey _encryptedKey;

		// Token: 0x04000744 RID: 1860
		private BinarySecret _secret;
	}
}
