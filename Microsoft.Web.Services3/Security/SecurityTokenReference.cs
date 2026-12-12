using System;
using System.Security.Cryptography.Xml;
using System.Xml;
using Microsoft.Web.Services3.Security.Tokens;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x020001A1 RID: 417
	public class SecurityTokenReference : KeyInfoClause, IXmlElement
	{
		// Token: 0x06000D2A RID: 3370 RVA: 0x0003B7D4 File Offset: 0x0003A7D4
		public static implicit operator SecurityTokenReference(KeyInfo obj)
		{
			return Utility.GetSecurityTokenReference(obj);
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x0003B7DC File Offset: 0x0003A7DC
		public static implicit operator KeyInfo(SecurityTokenReference str)
		{
			return Utility.GetKeyInfo(str);
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x0003B7E4 File Offset: 0x0003A7E4
		public SecurityTokenReference()
		{
			this._options = SecurityTokenReference.SerializationOptions.Unknown;
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x0003B7FE File Offset: 0x0003A7FE
		public SecurityTokenReference(SecurityToken token)
			: this(token, SecurityTokenReference.SerializationOptions.Reference)
		{
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x0003B808 File Offset: 0x0003A808
		public SecurityTokenReference(SecurityToken token, SecurityTokenReference.SerializationOptions options)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			this._options = options;
			this._token = token;
			if (this._options == SecurityTokenReference.SerializationOptions.Embedded)
			{
				this._embedded = new Embedded(this._token);
			}
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x0003B85C File Offset: 0x0003A85C
		public SecurityTokenReference(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000D30 RID: 3376 RVA: 0x0003B876 File Offset: 0x0003A876
		// (set) Token: 0x06000D31 RID: 3377 RVA: 0x0003B889 File Offset: 0x0003A889
		public string AbsoluteReference
		{
			get
			{
				if (this._options == SecurityTokenReference.SerializationOptions.AbsoluteReference)
				{
					return this._reference;
				}
				return null;
			}
			set
			{
				this._reference = value;
				this._options = SecurityTokenReference.SerializationOptions.AbsoluteReference;
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000D32 RID: 3378 RVA: 0x0003B899 File Offset: 0x0003A899
		public AttributeList AnyAttributes
		{
			get
			{
				if (this._anyAttributes == null)
				{
					this._anyAttributes = new AttributeList();
				}
				return this._anyAttributes;
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000D33 RID: 3379 RVA: 0x0003B8B4 File Offset: 0x0003A8B4
		public ElementList AnyElements
		{
			get
			{
				if (this._anyElements == null)
				{
					this._anyElements = new ElementList();
				}
				return this._anyElements;
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000D34 RID: 3380 RVA: 0x0003B8CF File Offset: 0x0003A8CF
		// (set) Token: 0x06000D35 RID: 3381 RVA: 0x0003B8D7 File Offset: 0x0003A8D7
		public Embedded Embedded
		{
			get
			{
				return this._embedded;
			}
			set
			{
				if (this._embedded != null)
				{
					throw new InvalidOperationException(SR.GetString("WSE2297"));
				}
				this._options = SecurityTokenReference.SerializationOptions.Embedded;
				this._embedded = value;
			}
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x0003B8FF File Offset: 0x0003A8FF
		public override int GetHashCode()
		{
			return (int)this._options;
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x0003B908 File Offset: 0x0003A908
		public override bool Equals(object obj)
		{
			if (obj == null || obj.GetType() != base.GetType())
			{
				return false;
			}
			SecurityTokenReference securityTokenReference = obj as SecurityTokenReference;
			if (securityTokenReference._options != this._options)
			{
				return false;
			}
			switch (this._options)
			{
			case SecurityTokenReference.SerializationOptions.AbsoluteReference:
			case SecurityTokenReference.SerializationOptions.Reference:
				if (securityTokenReference.Reference != this.Reference)
				{
					return false;
				}
				break;
			case SecurityTokenReference.SerializationOptions.Embedded:
				if (this._embedded != null && !this._embedded.Equals(securityTokenReference._embedded))
				{
					return false;
				}
				if (this._embedded == null && securityTokenReference._embedded != null)
				{
					return false;
				}
				break;
			case SecurityTokenReference.SerializationOptions.KeyIdentifier:
				if (this.KeyIdentifier != null && !this.KeyIdentifier.Equals(securityTokenReference.KeyIdentifier))
				{
					return false;
				}
				if (this.KeyIdentifier == null && securityTokenReference.KeyIdentifier != null)
				{
					return false;
				}
				break;
			}
			return securityTokenReference.AnyElements.Equals(this.AnyElements);
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x0003B9E9 File Offset: 0x0003A9E9
		public override XmlElement GetXml()
		{
			return this.GetXml(new XmlDocument());
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x0003B9F8 File Offset: 0x0003A9F8
		public virtual XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsse", "SecurityTokenReference", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
			this.GetXmlAttributes(xmlElement);
			this.GetInnerXml(xmlElement);
			return xmlElement;
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x0003BA38 File Offset: 0x0003AA38
		protected void GetXmlAttributes(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (this._id != null)
			{
				XmlAttribute xmlAttribute = element.OwnerDocument.CreateAttribute("wsu", "Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
				xmlAttribute.Value = this._id;
				element.Attributes.Append(xmlAttribute);
			}
			if (this._anyAttributes != null)
			{
				for (int i = 0; i < this._anyAttributes.Count; i++)
				{
					element.Attributes.Append(element.OwnerDocument.ImportNode(this._anyAttributes[i], true) as XmlAttribute);
				}
			}
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x0003BAD8 File Offset: 0x0003AAD8
		protected virtual void GetInnerXml(XmlElement parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			switch (this._options)
			{
			case SecurityTokenReference.SerializationOptions.AbsoluteReference:
			case SecurityTokenReference.SerializationOptions.Reference:
			{
				XmlElement xmlElement = parent.OwnerDocument.CreateElement("wsse", "Reference", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
				if (this._token != null && (this._token.TokenType == "urn:oasis:names:tc:SAML:1.0:assertion#Assertion" || this._token.TokenType == "urn:mpeg:mpeg21:2003:01-REL-R-NS#license"))
				{
					this._options = SecurityTokenReference.SerializationOptions.AbsoluteReference;
				}
				if (this.Reference != null && this.Reference.Length > 0)
				{
					if (this._options == SecurityTokenReference.SerializationOptions.AbsoluteReference)
					{
						xmlElement.SetAttribute("URI", this.Reference);
					}
					else
					{
						xmlElement.SetAttribute("URI", "#" + this.Reference);
					}
				}
				if (this.ValueType != null)
				{
					xmlElement.SetAttribute("ValueType", this.ValueType.ToString());
				}
				parent.AppendChild(xmlElement);
				break;
			}
			case SecurityTokenReference.SerializationOptions.Embedded:
				if (this._embedded != null)
				{
					parent.AppendChild(this._embedded.GetXml(parent.OwnerDocument));
				}
				break;
			case SecurityTokenReference.SerializationOptions.KeyIdentifier:
			{
				KeyIdentifier keyIdentifier = ((this._token != null) ? this._token.KeyIdentifier : this._identifier);
				if (keyIdentifier != null)
				{
					parent.AppendChild(keyIdentifier.GetXml(parent.OwnerDocument));
				}
				break;
			}
			}
			if (this._anyElements != null)
			{
				for (int i = 0; i < this._anyElements.Count; i++)
				{
					parent.AppendChild(parent.OwnerDocument.ImportNode(this._anyElements[i], true));
				}
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000D3C RID: 3388 RVA: 0x0003BC84 File Offset: 0x0003AC84
		// (set) Token: 0x06000D3D RID: 3389 RVA: 0x0003BCCF File Offset: 0x0003ACCF
		public string Id
		{
			get
			{
				if (this._id == null || this._id.Length == 0)
				{
					this._id = "STR-" + Guid.NewGuid().ToString();
				}
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x0003BCD8 File Offset: 0x0003ACD8
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "SecurityTokenReference" || element.NamespaceURI != "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "SecurityTokenReference", element.LocalName, element.NamespaceURI }));
			}
			this.LoadXmlAttributes(element);
			this.LoadInnerXml(element);
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x0003BD58 File Offset: 0x0003AD58
		protected void LoadXmlAttributes(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			this._anyAttributes = null;
			for (int i = 0; i < element.Attributes.Count; i++)
			{
				XmlAttribute xmlAttribute = element.Attributes[i];
				if (xmlAttribute.LocalName == "Id" && xmlAttribute.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd")
				{
					this._id = xmlAttribute.Value;
				}
				else
				{
					this.AnyAttributes.Add(xmlAttribute);
				}
			}
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x0003BDDC File Offset: 0x0003ADDC
		protected virtual void LoadInnerXml(XmlElement parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			this._anyElements = null;
			this._embedded = null;
			this._id = null;
			this._identifier = null;
			this._options = SecurityTokenReference.SerializationOptions.Unknown;
			this._reference = string.Empty;
			this._token = null;
			this._valueType = null;
			try
			{
				for (int i = 0; i < parent.ChildNodes.Count; i++)
				{
					XmlElement xmlElement = parent.ChildNodes[i] as XmlElement;
					if (xmlElement != null)
					{
						if (xmlElement.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd")
						{
							string localName;
							if ((localName = xmlElement.LocalName) != null)
							{
								if (!(localName == "Reference"))
								{
									if (localName == "KeyIdentifier")
									{
										this._identifier = new KeyIdentifier(xmlElement);
										this._options = SecurityTokenReference.SerializationOptions.KeyIdentifier;
										goto IL_0188;
									}
									if (localName == "Embedded")
									{
										this._embedded = new Embedded(xmlElement);
										if (this._embedded.Token != null)
										{
											this._token = this._embedded.Token;
										}
										this._options = SecurityTokenReference.SerializationOptions.Embedded;
										goto IL_0188;
									}
								}
								else
								{
									this._reference = xmlElement.GetAttribute("URI");
									if (this._reference.StartsWith("#", StringComparison.Ordinal))
									{
										this._options = SecurityTokenReference.SerializationOptions.Reference;
										this._reference = this._reference.Substring(1);
									}
									else
									{
										this._options = SecurityTokenReference.SerializationOptions.AbsoluteReference;
									}
									string attribute = xmlElement.GetAttribute("ValueType");
									if (attribute != null && attribute.Length != 0)
									{
										this._valueType = attribute;
										goto IL_0188;
									}
									goto IL_0188;
								}
							}
							this.AnyElements.Add(xmlElement);
						}
						else
						{
							this.AnyElements.Add(xmlElement);
						}
					}
					IL_0188:;
				}
			}
			catch (Exception ex)
			{
				throw new SecurityFormatException(SR.GetString("WSE552"), ex);
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x0003BFB8 File Offset: 0x0003AFB8
		// (set) Token: 0x06000D42 RID: 3394 RVA: 0x0003BFD4 File Offset: 0x0003AFD4
		public KeyIdentifier KeyIdentifier
		{
			get
			{
				if (this._token != null)
				{
					return this._token.KeyIdentifier;
				}
				return this._identifier;
			}
			set
			{
				if (this._token != null)
				{
					throw new InvalidOperationException(SR.GetString("WSE2298"));
				}
				this._identifier = value;
				this._options = SecurityTokenReference.SerializationOptions.KeyIdentifier;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000D43 RID: 3395 RVA: 0x0003BFFC File Offset: 0x0003AFFC
		// (set) Token: 0x06000D44 RID: 3396 RVA: 0x0003C030 File Offset: 0x0003B030
		public string Reference
		{
			get
			{
				if (this._reference != null && this._reference.Length > 0)
				{
					return this._reference;
				}
				if (this._token != null)
				{
					return this._token.Id;
				}
				return null;
			}
			set
			{
				if (this._token != null)
				{
					throw new InvalidOperationException(SR.GetString("WSE2299"));
				}
				this._reference = value;
				this._options = SecurityTokenReference.SerializationOptions.Reference;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000D45 RID: 3397 RVA: 0x0003C058 File Offset: 0x0003B058
		// (set) Token: 0x06000D46 RID: 3398 RVA: 0x0003C06B File Offset: 0x0003B06B
		public string RelativeReference
		{
			get
			{
				if (this._options == SecurityTokenReference.SerializationOptions.Reference)
				{
					return this.Reference;
				}
				return null;
			}
			set
			{
				if (this._token != null)
				{
					throw new InvalidOperationException(SR.GetString("WSE2300"));
				}
				this._reference = value;
				this._options = SecurityTokenReference.SerializationOptions.Reference;
			}
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x0003C093 File Offset: 0x0003B093
		public SecurityToken Resolve()
		{
			return this.Resolve(null);
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x0003C09C File Offset: 0x0003B09C
		public SecurityToken Resolve(SoapContext context)
		{
			KeyInfo keyInfo = new KeyInfo();
			keyInfo.AddClause(this);
			if (context != null)
			{
				this._token = SecurityTokenManager.GetTokenFromKeyInfo(keyInfo, context);
			}
			else
			{
				this._token = SecurityTokenManager.GetTokenFromKeyInfo(keyInfo);
			}
			if (this._token != null && this._valueType != null && this._valueType.Length > 0 && this._token.TokenType != this._valueType)
			{
				throw new InvalidOperationException(SR.GetString("WSE503"));
			}
			return this._token;
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000D49 RID: 3401 RVA: 0x0003C120 File Offset: 0x0003B120
		public SecurityToken Token
		{
			get
			{
				return this._token;
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x0003C128 File Offset: 0x0003B128
		// (set) Token: 0x06000D4B RID: 3403 RVA: 0x0003C144 File Offset: 0x0003B144
		public string ValueType
		{
			get
			{
				if (this._token != null)
				{
					return this._token.TokenType;
				}
				return this._valueType;
			}
			set
			{
				if (this._token != null)
				{
					throw new InvalidOperationException(SR.GetString("WSE2301"));
				}
				this._valueType = value;
			}
		}

		// Token: 0x040007EA RID: 2026
		private AttributeList _anyAttributes;

		// Token: 0x040007EB RID: 2027
		private ElementList _anyElements;

		// Token: 0x040007EC RID: 2028
		private SecurityTokenReference.SerializationOptions _options;

		// Token: 0x040007ED RID: 2029
		private string _id;

		// Token: 0x040007EE RID: 2030
		private Embedded _embedded;

		// Token: 0x040007EF RID: 2031
		private KeyIdentifier _identifier;

		// Token: 0x040007F0 RID: 2032
		private string _reference = string.Empty;

		// Token: 0x040007F1 RID: 2033
		private string _valueType;

		// Token: 0x040007F2 RID: 2034
		private SecurityToken _token;

		// Token: 0x020001A2 RID: 418
		public enum SerializationOptions
		{
			// Token: 0x040007F4 RID: 2036
			Unknown,
			// Token: 0x040007F5 RID: 2037
			AbsoluteReference,
			// Token: 0x040007F6 RID: 2038
			Embedded,
			// Token: 0x040007F7 RID: 2039
			KeyIdentifier,
			// Token: 0x040007F8 RID: 2040
			Reference,
			// Token: 0x040007F9 RID: 2041
			RelativeReference = 4
		}
	}
}
