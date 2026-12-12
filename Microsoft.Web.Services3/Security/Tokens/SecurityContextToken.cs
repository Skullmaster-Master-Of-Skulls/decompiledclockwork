using System;
using System.Security.Cryptography.Xml;
using System.Xml;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Security.Cryptography;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000236 RID: 566
	public class SecurityContextToken : IssuedToken
	{
		// Token: 0x060010B8 RID: 4280 RVA: 0x00048981 File Offset: 0x00047981
		public SecurityContextToken()
			: this(null, null)
		{
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x0004898B File Offset: 0x0004798B
		public SecurityContextToken(string identifier)
			: this(null, identifier)
		{
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x00048995 File Offset: 0x00047995
		public SecurityContextToken(SecurityToken baseToken)
			: this(baseToken, null)
		{
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x000489A0 File Offset: 0x000479A0
		public SecurityContextToken(SecurityToken baseToken, string identifier)
		{
			this._anyAttribute = new AttributeList();
			this._anyElement = new ElementList();
			base..ctor("http://schemas.xmlsoap.org/ws/2005/02/sc/sct");
			if (baseToken != null)
			{
				base.BaseToken = baseToken;
			}
			if (identifier == null)
			{
				this._identifier = new Identifier();
			}
			else
			{
				this._identifier = new Identifier(identifier);
			}
			base.LifeTime = new LifeTime((long)WebServicesConfiguration.TokenIssuerConfiguration.TtlInSeconds);
			SymmetricKeyAlgorithm symmetricKeyAlgorithm = SecurityTokenManager.CreateTokenKeyAlgorithm("http://schemas.xmlsoap.org/ws/2005/02/sc/sct", typeof(SymmetricKeyAlgorithm)) as SymmetricKeyAlgorithm;
			symmetricKeyAlgorithm.GenerateKey();
			base.InitializeKey(symmetricKeyAlgorithm);
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x00048A34 File Offset: 0x00047A34
		public SecurityContextToken(byte[] keyBytes)
		{
			this._anyAttribute = new AttributeList();
			this._anyElement = new ElementList();
			base..ctor("http://schemas.xmlsoap.org/ws/2005/02/sc/sct");
			if (keyBytes == null || keyBytes.Length == 0)
			{
				throw new ArgumentNullException("keyBytes");
			}
			this._identifier = new Identifier();
			base.LifeTime = new LifeTime((long)WebServicesConfiguration.TokenIssuerConfiguration.TtlInSeconds);
			SymmetricKeyAlgorithm symmetricKeyAlgorithm = SecurityTokenManager.CreateTokenKeyAlgorithm("http://schemas.xmlsoap.org/ws/2005/02/sc/sct", typeof(SymmetricKeyAlgorithm)) as SymmetricKeyAlgorithm;
			symmetricKeyAlgorithm.KeyBytes = keyBytes;
			base.InitializeKey(symmetricKeyAlgorithm);
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x00048ABE File Offset: 0x00047ABE
		public SecurityContextToken(XmlElement element)
		{
			this._anyAttribute = new AttributeList();
			this._anyElement = new ElementList();
			base..ctor(element, "http://schemas.xmlsoap.org/ws/2005/02/sc/sct");
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x060010BE RID: 4286 RVA: 0x00048AE4 File Offset: 0x00047AE4
		// (set) Token: 0x060010BF RID: 4287 RVA: 0x00048B34 File Offset: 0x00047B34
		public override KeyInfo UnattachedReference
		{
			get
			{
				if (this._keyInfo == null || this._keyInfo.Count == 0)
				{
					KeyInfo keyInfo = new KeyInfo();
					keyInfo.AddClause(new SecurityTokenReference(this, SecurityTokenReference.SerializationOptions.AbsoluteReference)
					{
						AbsoluteReference = this.Identifier
					});
					this._keyInfo = keyInfo;
				}
				return this._keyInfo;
			}
			set
			{
				this._keyInfo = value;
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x060010C0 RID: 4288 RVA: 0x00048B3D File Offset: 0x00047B3D
		public AttributeList AnyAttributes
		{
			get
			{
				return this._anyAttribute;
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x00048B45 File Offset: 0x00047B45
		public ElementList AnyElements
		{
			get
			{
				return this._anyElement;
			}
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x00048B50 File Offset: 0x00047B50
		internal void CheckValid()
		{
			if (this._identifier == null)
			{
				throw new SecurityFormatException(SR.GetString("WSE025", new object[] { "SecurityContextToken", "Identifier" }));
			}
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x00048B90 File Offset: 0x00047B90
		public SecurityContextToken CreateBareToken()
		{
			return new SecurityContextToken
			{
				Id = this.Id,
				_identifier = this._identifier
			};
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x00048BBC File Offset: 0x00047BBC
		public override bool Equals(SecurityToken token)
		{
			if (token == null || token.GetType() != base.GetType())
			{
				return false;
			}
			SecurityContextToken securityContextToken = (SecurityContextToken)token;
			return this.Identifier == securityContextToken.Identifier;
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x00048BF4 File Offset: 0x00047BF4
		public override int GetHashCode()
		{
			return this.Identifier.GetHashCode();
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x00048C04 File Offset: 0x00047C04
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wssc", "SecurityContextToken", "http://schemas.xmlsoap.org/ws/2005/02/sc");
			foreach (object obj in this.AnyAttributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				xmlElement.Attributes.Append((XmlAttribute)document.ImportNode(xmlAttribute, true));
			}
			if (this.Id != null && this.Id.Length != 0)
			{
				XmlAttribute xmlAttribute2 = document.CreateAttribute("wsu", "Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
				xmlAttribute2.InnerText = this.Id;
				xmlElement.Attributes.Append(xmlAttribute2);
			}
			if (this._identifier != null)
			{
				xmlElement.AppendChild(this._identifier.GetXml(document));
			}
			if (this._cookie != null)
			{
				xmlElement.AppendChild(document.ImportNode(this._cookie, true));
			}
			else if (!this._loaded && WebServicesConfiguration.TokenIssuerConfiguration.EnableStatefulSCT)
			{
				XmlElement xmlElement2 = document.CreateElement("p", "Cookie", "http://schemas.microsoft.com/wse/2005/03/StatefulSCT");
				ISecurityTokenManager securityTokenManagerByTokenType = SecurityTokenManager.GetSecurityTokenManagerByTokenType(this.TokenType);
				if (securityTokenManagerByTokenType is SecurityContextTokenManager)
				{
					SecurityContextTokenManager securityContextTokenManager = securityTokenManagerByTokenType as SecurityContextTokenManager;
					XmlElement xmlElement3 = securityContextTokenManager.EncryptTokenInfo(this, document);
					if (xmlElement3 == null)
					{
						throw new InvalidOperationException("WSE599");
					}
					xmlElement2.AppendChild(xmlElement3);
				}
				this._cookie = xmlElement2;
				xmlElement.AppendChild(this._cookie);
			}
			foreach (object obj2 in this.AnyElements)
			{
				XmlElement xmlElement4 = (XmlElement)obj2;
				xmlElement.AppendChild(document.ImportNode(xmlElement4, true));
			}
			return xmlElement;
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x060010C7 RID: 4295 RVA: 0x00048DF4 File Offset: 0x00047DF4
		public string Identifier
		{
			get
			{
				return this._identifier.Value;
			}
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x00048E04 File Offset: 0x00047E04
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "SecurityContextToken" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2005/02/sc")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "SecurityContextToken", element.LocalName, element.NamespaceURI }));
			}
			this._identifier = null;
			this._cookie = null;
			this._serviceToken = null;
			base.InitializeKey(null);
			this._loaded = true;
			foreach (object obj in element.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				if (xmlAttribute.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd")
				{
					string localName;
					if ((localName = xmlAttribute.LocalName) != null && localName == "Id")
					{
						this.Id = xmlAttribute.InnerText;
					}
					else
					{
						this.AnyAttributes.Add(xmlAttribute);
					}
				}
				else
				{
					this.AnyAttributes.Add(xmlAttribute);
				}
			}
			if (element.HasChildNodes)
			{
				foreach (object obj2 in element.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj2;
					XmlElement xmlElement = xmlNode as XmlElement;
					if (xmlElement != null)
					{
						if (xmlElement.NamespaceURI == "http://schemas.xmlsoap.org/ws/2005/02/sc")
						{
							string localName2;
							if ((localName2 = xmlElement.LocalName) != null && localName2 == "Identifier")
							{
								if (this._identifier != null)
								{
									throw new SecurityFormatException(SR.GetString("WSE001", new object[] { "SecurityContextToken", "Identifier" }));
								}
								this._identifier = new Identifier(xmlElement);
							}
							else
							{
								this.AnyElements.Add(xmlElement);
							}
						}
						else if (xmlElement.NamespaceURI == "http://schemas.microsoft.com/wse/2005/03/StatefulSCT")
						{
							string localName3;
							if ((localName3 = xmlElement.LocalName) != null && localName3 == "Cookie")
							{
								if (this._cookie != null)
								{
									throw new SecurityFormatException(SR.GetString("WSE001", new object[] { "SecurityContextToken", "EncryptedKey" }));
								}
								this._cookie = new XmlDocument().ImportNode(xmlElement, true) as XmlElement;
							}
							else
							{
								this.AnyElements.Add(xmlElement);
							}
						}
						else
						{
							this.AnyElements.Add(xmlElement);
						}
					}
				}
			}
			this.CheckValid();
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x000490D4 File Offset: 0x000480D4
		protected override void RecoverKey()
		{
			if (this._cookie != null)
			{
				if (this._cookie.ChildNodes.Count != 1)
				{
					throw new SecurityFault("An invalid security token was provided", SecurityFault.InvalidSecurityTokenCode);
				}
				ISecurityTokenManager securityTokenManagerByTokenType = SecurityTokenManager.GetSecurityTokenManagerByTokenType(this.TokenType);
				if (securityTokenManagerByTokenType is SecurityContextTokenManager)
				{
					SecurityContextTokenManager securityContextTokenManager = securityTokenManagerByTokenType as SecurityContextTokenManager;
					securityContextTokenManager.DecryptTokenInfo(this, this._cookie.FirstChild as XmlElement);
				}
				SecurityTokenManager.Cache(this);
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x060010CA RID: 4298 RVA: 0x00049144 File Offset: 0x00048144
		// (set) Token: 0x060010CB RID: 4299 RVA: 0x0004914C File Offset: 0x0004814C
		public SecurityToken ServiceToken
		{
			get
			{
				return this._serviceToken;
			}
			set
			{
				if (value != null && !value.SupportsDataEncryption)
				{
					throw new ArgumentException(SR.GetString("WSE2415"), "ServiceToken");
				}
				if (this._serviceToken != null)
				{
					throw new InvalidOperationException(SR.GetString("WSE2416"));
				}
				if (this._cookie != null)
				{
					throw new InvalidOperationException("The token already contains some encrypted key infomation");
				}
				this._serviceToken = value;
			}
		}

		// Token: 0x0400098A RID: 2442
		private Identifier _identifier;

		// Token: 0x0400098B RID: 2443
		private AttributeList _anyAttribute;

		// Token: 0x0400098C RID: 2444
		private ElementList _anyElement;

		// Token: 0x0400098D RID: 2445
		private KeyInfo _keyInfo;

		// Token: 0x0400098E RID: 2446
		private SecurityToken _serviceToken;

		// Token: 0x0400098F RID: 2447
		private XmlElement _cookie;

		// Token: 0x04000990 RID: 2448
		private bool _loaded;
	}
}
