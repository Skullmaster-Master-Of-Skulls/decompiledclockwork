using System;
using System.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000188 RID: 392
	public class Properties : IXmlElement
	{
		// Token: 0x06000C5C RID: 3164 RVA: 0x00036A38 File Offset: 0x00035A38
		public Properties()
		{
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x00036A56 File Offset: 0x00035A56
		public Properties(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x00036A7C File Offset: 0x00035A7C
		public XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wssc", "Properties", "http://schemas.xmlsoap.org/ws/2005/02/sc");
			if (this._name.Length != 0)
			{
				XmlElement xmlElement2 = document.CreateElement("wssc", "Name", "http://schemas.xmlsoap.org/ws/2005/02/sc");
				xmlElement2.InnerText = this._name;
				xmlElement.AppendChild(xmlElement2);
			}
			if (this._label.Length != 0)
			{
				XmlElement xmlElement2 = document.CreateElement("wssc", "Label", "http://schemas.xmlsoap.org/ws/2005/02/sc");
				xmlElement2.InnerText = this._label;
				xmlElement.AppendChild(xmlElement2);
			}
			if (this._nonce != null)
			{
				xmlElement.AppendChild(this._nonce.GetXml(document));
			}
			return xmlElement;
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x00036B39 File Offset: 0x00035B39
		// (set) Token: 0x06000C60 RID: 3168 RVA: 0x00036B41 File Offset: 0x00035B41
		public string Label
		{
			get
			{
				return this._label;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Label");
				}
				this._label = value;
			}
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x00036B58 File Offset: 0x00035B58
		public void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "Properties" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2005/02/sc")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "Properties", element.LocalName, element.NamespaceURI }));
			}
			this._name = string.Empty;
			this._label = string.Empty;
			this._nonce = null;
			if (element.HasChildNodes)
			{
				foreach (object obj in element.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = xmlNode as XmlElement;
					if (xmlElement != null)
					{
						string localName;
						if (xmlElement.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd" && (localName = xmlElement.LocalName) != null && localName == "Nonce")
						{
							this._nonce = new Nonce(xmlElement);
						}
						string localName2;
						if (xmlElement.NamespaceURI == "http://schemas.xmlsoap.org/ws/2005/02/sc" && (localName2 = xmlElement.LocalName) != null)
						{
							if (!(localName2 == "Name"))
							{
								if (localName2 == "Label")
								{
									this._label = Utility.GetNodeText(xmlElement, true);
								}
							}
							else
							{
								this._name = Utility.GetNodeText(xmlElement, true);
							}
						}
					}
				}
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x00036CDC File Offset: 0x00035CDC
		// (set) Token: 0x06000C63 RID: 3171 RVA: 0x00036CE4 File Offset: 0x00035CE4
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Name");
				}
				this._name = value;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000C64 RID: 3172 RVA: 0x00036CFB File Offset: 0x00035CFB
		// (set) Token: 0x06000C65 RID: 3173 RVA: 0x00036D03 File Offset: 0x00035D03
		public Nonce Nonce
		{
			get
			{
				return this._nonce;
			}
			set
			{
				this._nonce = value;
			}
		}

		// Token: 0x04000790 RID: 1936
		private string _name = string.Empty;

		// Token: 0x04000791 RID: 1937
		private string _label = string.Empty;

		// Token: 0x04000792 RID: 1938
		private Nonce _nonce;
	}
}
