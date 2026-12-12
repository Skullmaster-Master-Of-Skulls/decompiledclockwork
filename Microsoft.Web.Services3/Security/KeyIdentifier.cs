using System;
using System.Xml;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200017A RID: 378
	public class KeyIdentifier : OpenAttributeElement
	{
		// Token: 0x06000BDA RID: 3034 RVA: 0x00033D3F File Offset: 0x00032D3F
		public KeyIdentifier(string identifier)
			: this(identifier, null)
		{
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x00033D49 File Offset: 0x00032D49
		public KeyIdentifier(string identifier, string valueType)
			: this(identifier, valueType, "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary")
		{
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x00033D58 File Offset: 0x00032D58
		public KeyIdentifier(string identifier, string valueType, string encodingType)
		{
			if (identifier == null || identifier.Length == 0)
			{
				throw new ArgumentNullException("identifier");
			}
			this._identifier = identifier;
			this._valueType = valueType;
			this._encodingType = encodingType;
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x00033D8B File Offset: 0x00032D8B
		public KeyIdentifier(byte[] identifier)
			: this(identifier, null)
		{
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x00033D95 File Offset: 0x00032D95
		public KeyIdentifier(byte[] identifier, string valueType)
		{
			if (identifier == null || identifier.Length == 0)
			{
				throw new ArgumentNullException("identifier");
			}
			this._identifier = Convert.ToBase64String(identifier);
			this._valueType = valueType;
			this._encodingType = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary";
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x00033DCE File Offset: 0x00032DCE
		public KeyIdentifier(XmlElement element)
			: base(element)
		{
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x00033DD7 File Offset: 0x00032DD7
		private void CheckValid()
		{
			if (this._identifier == null || this._identifier.Length == 0)
			{
				throw new SecurityFormatException(SR.GetString("WSE577"));
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x00033DFE File Offset: 0x00032DFE
		public string EncodingType
		{
			get
			{
				return this._encodingType;
			}
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x00033E08 File Offset: 0x00032E08
		public override bool Equals(object obj)
		{
			if (obj == null || obj.GetType() != base.GetType())
			{
				return false;
			}
			KeyIdentifier keyIdentifier = obj as KeyIdentifier;
			return !(keyIdentifier.Identifier != this.Identifier) && !(keyIdentifier.ValueType != this.ValueType);
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x00033E5A File Offset: 0x00032E5A
		public override int GetHashCode()
		{
			return this.Identifier.GetHashCode();
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x00033E68 File Offset: 0x00032E68
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsse", "KeyIdentifier", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
			if (this._id != null && this._id.Length > 0)
			{
				XmlAttribute xmlAttribute = document.CreateAttribute("wsu", "Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
				xmlAttribute.InnerText = this._id;
				xmlElement.Attributes.Append(xmlAttribute);
			}
			if (this._valueType != null && this._valueType.Length > 0)
			{
				xmlElement.SetAttribute("ValueType", this._valueType);
			}
			if (this._encodingType != null && this._encodingType.Length > 0)
			{
				xmlElement.SetAttribute("EncodingType", this._encodingType);
			}
			this.GetXmlAttributes(document, xmlElement);
			xmlElement.InnerText = this._identifier;
			return xmlElement;
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000BE5 RID: 3045 RVA: 0x00033F41 File Offset: 0x00032F41
		// (set) Token: 0x06000BE6 RID: 3046 RVA: 0x00033F49 File Offset: 0x00032F49
		public string Id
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

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000BE7 RID: 3047 RVA: 0x00033F52 File Offset: 0x00032F52
		public string Identifier
		{
			get
			{
				return this._identifier;
			}
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x00033F5C File Offset: 0x00032F5C
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "KeyIdentifier" || element.NamespaceURI != "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "KeyIdentifier", element.LocalName, element.NamespaceURI }));
			}
			this._valueType = null;
			this._encodingType = null;
			this._id = null;
			this._identifier = null;
			foreach (object obj in element.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				if (xmlAttribute.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd" && xmlAttribute.LocalName == "Id")
				{
					this._id = xmlAttribute.InnerText;
				}
				else if (xmlAttribute.NamespaceURI.Length == 0 && xmlAttribute.LocalName == "EncodingType")
				{
					this._encodingType = xmlAttribute.InnerText;
				}
				else if (xmlAttribute.NamespaceURI.Length == 0 && xmlAttribute.LocalName == "ValueType")
				{
					this._valueType = xmlAttribute.InnerText;
				}
				else
				{
					base.AnyAttributes.Add(xmlAttribute);
				}
			}
			this._identifier = Utility.GetNodeText(element, true);
			this.CheckValid();
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000BE9 RID: 3049 RVA: 0x000340E0 File Offset: 0x000330E0
		public byte[] Value
		{
			get
			{
				if (this._encodingType != null && this._encodingType != "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary")
				{
					throw new InvalidOperationException(SR.GetString("WSE587"));
				}
				return Convert.FromBase64String(this._identifier);
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000BEA RID: 3050 RVA: 0x00034117 File Offset: 0x00033117
		internal string TokenType
		{
			get
			{
				if (this._tokenType == null && this._valueType != null)
				{
					this._tokenType = WebServicesConfiguration.SecurityConfiguration.GetTokenTypeFromKeyIdentifierValueType(this._valueType);
				}
				return this._tokenType;
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x00034145 File Offset: 0x00033145
		public string ValueType
		{
			get
			{
				return this._valueType;
			}
		}

		// Token: 0x0400074C RID: 1868
		private string _identifier;

		// Token: 0x0400074D RID: 1869
		private string _valueType;

		// Token: 0x0400074E RID: 1870
		private string _encodingType;

		// Token: 0x0400074F RID: 1871
		private string _id;

		// Token: 0x04000750 RID: 1872
		private string _tokenType;

		// Token: 0x0200017B RID: 379
		public class ValueTypes
		{
			// Token: 0x04000751 RID: 1873
			public const string DerivedKeyToken = "http://schemas.xmlsoap.org/ws/2005/02/sc/dk";

			// Token: 0x04000752 RID: 1874
			public const string Kerberosv5APREQSHA1 = "http://docs.oasis-open.org/wss/oasis-wss-kerberos-token-profile-1.1#Kerberosv5APREQSHA1";

			// Token: 0x04000753 RID: 1875
			public const string SecurityContextToken = "http://schemas.xmlsoap.org/ws/2005/02/sc/sct";

			// Token: 0x04000754 RID: 1876
			public const string EncryptedKeyToken = "http://docs.oasis-open.org/wss/oasis-wss-soap-message-security-1.1#EncryptedKeySHA1";

			// Token: 0x04000755 RID: 1877
			public const string UsernameToken = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#UsernameToken";

			// Token: 0x04000756 RID: 1878
			public const string X509SubjectKeyIdentifier = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509SubjectKeyIdentifier";

			// Token: 0x04000757 RID: 1879
			public const string ThumbprintSHA1 = "http://docs.oasis-open.org/wss/oasis-wss-soap-message-security-1.1#ThumbprintSHA1";

			// Token: 0x04000758 RID: 1880
			public const string X509ThumbprintSHA1 = "http://docs.oasis-open.org/wss/2004/xx/oasis-2004xx-wss-x509-token-profile-1.1#X509ThumbprintSHA1";
		}
	}
}
