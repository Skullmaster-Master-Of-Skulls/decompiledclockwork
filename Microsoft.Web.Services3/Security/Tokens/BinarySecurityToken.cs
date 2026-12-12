using System;
using System.Xml;
using Microsoft.Web.Services3.Mime;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000220 RID: 544
	public abstract class BinarySecurityToken : SecurityToken
	{
		// Token: 0x06000F99 RID: 3993 RVA: 0x00044310 File Offset: 0x00043310
		protected BinarySecurityToken(string valueType)
			: this(valueType, valueType)
		{
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x0004431A File Offset: 0x0004331A
		protected BinarySecurityToken(string valueType, string tokenType)
		{
			this._encodingType = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary";
			base..ctor(tokenType);
			if (valueType == null)
			{
				throw new ArgumentNullException("valueType");
			}
			this._valueType = valueType;
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x00044343 File Offset: 0x00043343
		protected BinarySecurityToken(XmlElement element, string valueType)
			: this(element, valueType, valueType)
		{
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x0004434E File Offset: 0x0004334E
		protected BinarySecurityToken(XmlElement element, string valueType, string tokenType)
		{
			this._encodingType = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary";
			base..ctor(element, tokenType);
			if (valueType == null)
			{
				throw new ArgumentNullException("valueType");
			}
			this._valueType = valueType;
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000F9D RID: 3997 RVA: 0x00044378 File Offset: 0x00043378
		// (set) Token: 0x06000F9E RID: 3998 RVA: 0x00044380 File Offset: 0x00043380
		public virtual string ValueType
		{
			get
			{
				return this._valueType;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("ValueType");
				}
				this._valueType = value;
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x00044397 File Offset: 0x00043397
		// (set) Token: 0x06000FA0 RID: 4000 RVA: 0x000443A0 File Offset: 0x000433A0
		public string EncodingType
		{
			get
			{
				return this._encodingType;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("EncodingType");
				}
				if (value != "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary")
				{
					throw new SecurityFormatException(SR.GetString("WSE533", new object[] { value.ToString() }));
				}
				this._encodingType = value;
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000FA1 RID: 4001 RVA: 0x000443F0 File Offset: 0x000433F0
		// (set) Token: 0x06000FA2 RID: 4002 RVA: 0x000443F8 File Offset: 0x000433F8
		public virtual byte[] RawData
		{
			get
			{
				return this._rawData;
			}
			set
			{
				this._rawData = value;
			}
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x00044404 File Offset: 0x00043404
		public XmlElement GetSTRTransformXml(XmlDocument document, string STRPrefix, string STRNamespace)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement(STRPrefix, "BinarySecurityToken", STRNamespace);
			if (this.ValueType != null)
			{
				xmlElement.SetAttribute("ValueType", this.ValueType);
			}
			byte[] rawData = this.RawData;
			if (rawData != null)
			{
				xmlElement.InnerText = Convert.ToBase64String(rawData);
			}
			return xmlElement;
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x0004445D File Offset: 0x0004345D
		public override XmlElement GetXml(XmlDocument document)
		{
			return this.GetXml(document, this.ValueType);
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x0004446C File Offset: 0x0004346C
		protected XmlElement GetXml(XmlDocument document, string valueType)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsse", "BinarySecurityToken", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
			if (valueType != null)
			{
				xmlElement.SetAttribute("ValueType", valueType.ToString());
			}
			if (this.EncodingType != null)
			{
				if (this.EncodingType != "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary")
				{
					throw new SecurityFormatException(SR.GetString("WSE533", new object[] { this.EncodingType }));
				}
				xmlElement.SetAttribute("EncodingType", this.EncodingType);
			}
			if (this.Id != null && this.Id.Length != 0)
			{
				xmlElement.SetAttribute("xmlns:wsu", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
				xmlElement.SetAttribute("Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd", this.Id);
			}
			byte[] rawData = this.RawData;
			if (rawData != null)
			{
				XopDocument xopDocument = document as XopDocument;
				if (xopDocument != null)
				{
					XopContentsNode xopContentsNode = xopDocument.CreateBinaryNode(rawData);
					xmlElement.AppendChild(xopContentsNode);
				}
				else
				{
					xmlElement.InnerText = Convert.ToBase64String(rawData);
				}
			}
			return xmlElement;
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x00044570 File Offset: 0x00043570
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "BinarySecurityToken" || element.NamespaceURI != "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "BinarySecurityToken", element.LocalName, element.NamespaceURI }));
			}
			foreach (object obj in element.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				if (xmlAttribute.NamespaceURI.Length == 0 || xmlAttribute.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd")
				{
					string localName;
					if ((localName = xmlAttribute.LocalName) != null)
					{
						if (!(localName == "ValueType"))
						{
							if (localName == "EncodingType")
							{
								this.EncodingType = xmlAttribute.InnerText;
							}
						}
						else
						{
							this.ValueType = xmlAttribute.InnerText;
						}
					}
				}
				else if (xmlAttribute.LocalName == "Id" && xmlAttribute.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd")
				{
					this.Id = xmlAttribute.InnerText;
				}
			}
			string nodeText = Utility.GetNodeText(element, true);
			if (nodeText != null && nodeText.Length != 0)
			{
				this.RawData = Convert.FromBase64String(nodeText);
			}
		}

		// Token: 0x0400093F RID: 2367
		private string _encodingType;

		// Token: 0x04000940 RID: 2368
		private string _valueType;

		// Token: 0x04000941 RID: 2369
		private byte[] _rawData;
	}
}
