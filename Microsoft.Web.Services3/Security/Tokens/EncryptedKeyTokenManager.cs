using System;
using System.Configuration;
using System.Security.Cryptography.Xml;
using System.Xml;
using Microsoft.Web.Services3.Configuration;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x0200022A RID: 554
	public class EncryptedKeyTokenManager : KeyIdentifierCachedSecurityTokenManager
	{
		// Token: 0x06001016 RID: 4118 RVA: 0x00046A28 File Offset: 0x00045A28
		public EncryptedKeyTokenManager()
		{
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x00046A3C File Offset: 0x00045A3C
		public EncryptedKeyTokenManager(XmlNodeList configData)
			: base(configData)
		{
			if (configData != null)
			{
				foreach (object obj in configData)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = xmlNode as XmlElement;
						string localName;
						if ((localName = xmlElement.LocalName) != null && localName == "keyAlgorithm")
						{
							string attribute = xmlElement.GetAttribute("name");
							if (attribute == null || attribute.Length == 0)
							{
								throw new ConfigurationErrorsException(SR.GetString("WSE022", new object[] { xmlElement.LocalName, "name" }), xmlElement);
							}
							this._defaultKeyAlgorithm = attribute;
						}
					}
				}
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06001018 RID: 4120 RVA: 0x00046B20 File Offset: 0x00045B20
		// (set) Token: 0x06001019 RID: 4121 RVA: 0x00046B28 File Offset: 0x00045B28
		public override string DefaultKeyAlgorithm
		{
			get
			{
				return this._defaultKeyAlgorithm;
			}
			set
			{
				if (value == null || value.Length == 0)
				{
					throw new ArgumentNullException("DefaultKeyAlgorithm");
				}
				if (!WebServicesConfiguration.SecurityConfiguration.Cryptography.KeyAlgorithms.Contains(value))
				{
					throw new ArgumentNullException("The specified KeyAlgorithm name is not recognized");
				}
				this._defaultKeyAlgorithm = value;
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x0600101A RID: 4122 RVA: 0x00046B74 File Offset: 0x00045B74
		public override string TokenType
		{
			get
			{
				return "http://docs.oasis-open.org/wss/oasis-wss-soap-message-security-1.1#EncryptedKey";
			}
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x00046B7B File Offset: 0x00045B7B
		public override SecurityToken LoadTokenFromKeyInfo(KeyInfo keyInfo)
		{
			return base.LoadTokenFromKeyInfo(keyInfo) as EncryptedKeyToken;
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x00046B8C File Offset: 0x00045B8C
		public override SecurityToken LoadTokenFromXml(XmlElement element)
		{
			EncryptedKeyToken encryptedKeyToken = new EncryptedKeyToken(element);
			EncryptedKeyToken encryptedKeyToken2 = this.TokenCache[encryptedKeyToken.KeyIdentifier.Identifier] as EncryptedKeyToken;
			if (encryptedKeyToken2 != null)
			{
				return encryptedKeyToken2;
			}
			return encryptedKeyToken;
		}

		// Token: 0x04000961 RID: 2401
		private string _defaultKeyAlgorithm = "AES256";
	}
}
