using System;
using System.Xml;
using Microsoft.Web.Services3.Security.Tokens;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200016E RID: 366
	public class Embedded : OpenElement
	{
		// Token: 0x06000B42 RID: 2882 RVA: 0x00030808 File Offset: 0x0002F808
		public Embedded()
		{
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x00030840 File Offset: 0x0002F840
		public Embedded(SecurityToken token)
		{
			this._token = token;
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x00030880 File Offset: 0x0002F880
		public Embedded(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x000308C0 File Offset: 0x0002F8C0
		public override bool Equals(object obj)
		{
			if (obj == null || obj.GetType() != base.GetType())
			{
				return false;
			}
			Embedded embedded = obj as Embedded;
			return embedded.Token.Equals(this.Token) && embedded.AnyAttributes.Equals(base.AnyAttributes) && embedded.AnyElements.Equals(base.AnyElements);
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x00030927 File Offset: 0x0002F927
		public override int GetHashCode()
		{
			return this.Token.GetHashCode();
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x00030934 File Offset: 0x0002F934
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsse", "Embedded", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
			if (this._id != null && this._id.Length > 0)
			{
				xmlElement.SetAttribute("Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd", this._id);
			}
			if (this._token != null)
			{
				xmlElement.AppendChild(this._token.GetXml(document));
			}
			this.GetXmlAttributes(document, xmlElement);
			this.GetXmlElements(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x000309BE File Offset: 0x0002F9BE
		// (set) Token: 0x06000B49 RID: 2889 RVA: 0x000309C6 File Offset: 0x0002F9C6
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

		// Token: 0x06000B4A RID: 2890 RVA: 0x000309D0 File Offset: 0x0002F9D0
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "Embedded" || element.NamespaceURI != "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "Embedded", element.LocalName, element.NamespaceURI }));
			}
			for (int i = 0; i < element.Attributes.Count; i++)
			{
				XmlAttribute xmlAttribute = element.Attributes[i];
				if (xmlAttribute.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd")
				{
					string localName;
					if ((localName = xmlAttribute.LocalName) != null && localName == "Id")
					{
						this._id = xmlAttribute.InnerText;
					}
					else
					{
						base.AnyAttributes.Add(xmlAttribute);
					}
				}
				else
				{
					base.AnyAttributes.Add(xmlAttribute);
				}
			}
			XmlElement xmlElement = null;
			for (int j = 0; j < element.ChildNodes.Count; j++)
			{
				if (element.ChildNodes[j] is XmlElement)
				{
					if (xmlElement != null)
					{
						throw new SecurityFormatException(SR.GetString("WSE557"));
					}
					xmlElement = element.ChildNodes[j] as XmlElement;
					base.AnyElements.Add(xmlElement);
				}
			}
			this._loaded = true;
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000B4B RID: 2891 RVA: 0x00030B24 File Offset: 0x0002FB24
		// (set) Token: 0x06000B4C RID: 2892 RVA: 0x00030B9C File Offset: 0x0002FB9C
		public SecurityToken Token
		{
			get
			{
				if (this._token == null && this._loaded)
				{
					for (int i = 0; i < base.AnyElements.Count; i++)
					{
						this._token = SecurityTokenManager.GetTokenFromXml(base.AnyElements[i]);
						if (this._token != null)
						{
							base.AnyElements.Remove(base.AnyElements[i]);
							break;
						}
					}
					this._loaded = false;
				}
				return this._token;
			}
			set
			{
				this._token = value;
			}
		}

		// Token: 0x0400071F RID: 1823
		private string _id = "EmbeddedToken-" + Guid.NewGuid().ToString();

		// Token: 0x04000720 RID: 1824
		private SecurityToken _token;

		// Token: 0x04000721 RID: 1825
		private bool _loaded;
	}
}
