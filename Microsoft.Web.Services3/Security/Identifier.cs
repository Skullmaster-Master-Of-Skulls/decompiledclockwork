using System;
using System.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000179 RID: 377
	public class Identifier : IXmlElement
	{
		// Token: 0x06000BD4 RID: 3028 RVA: 0x00033B74 File Offset: 0x00032B74
		public Identifier()
			: this("urn:uuid:" + Guid.NewGuid().ToString())
		{
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x00033BA4 File Offset: 0x00032BA4
		public Identifier(string identifier)
		{
			if (identifier == null)
			{
				throw new ArgumentNullException("identifier");
			}
			if (identifier.Length == 0)
			{
				throw new ArgumentException(SR.GetString("WSE543"), "identifier");
			}
			this._attributes = new XmlAttribute[0];
			this._identifier = identifier;
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x00033BF5 File Offset: 0x00032BF5
		public Identifier(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x00033C04 File Offset: 0x00032C04
		public XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wssc", "Identifier", "http://schemas.xmlsoap.org/ws/2005/02/sc");
			foreach (XmlAttribute xmlAttribute in this._attributes)
			{
				xmlElement.Attributes.Append(document.ImportNode(xmlAttribute, true) as XmlAttribute);
			}
			xmlElement.InnerText = this._identifier;
			return xmlElement;
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x00033C74 File Offset: 0x00032C74
		public void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "Identifier" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2005/02/sc")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "Identifier", element.LocalName, element.NamespaceURI }));
			}
			this._attributes = new XmlAttribute[element.Attributes.Count];
			int num = 0;
			for (int i = 0; i < element.Attributes.Count; i++)
			{
				this._attributes[num++] = element.Attributes[i];
			}
			this._identifier = element.InnerXml;
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x00033D37 File Offset: 0x00032D37
		public string Value
		{
			get
			{
				return this._identifier;
			}
		}

		// Token: 0x0400074A RID: 1866
		private string _identifier;

		// Token: 0x0400074B RID: 1867
		private XmlAttribute[] _attributes;
	}
}
