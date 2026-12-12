using System;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000E0 RID: 224
	internal class XmlDocumentWrapper : XmlNodeWrapper, IXmlDocument, IXmlNode
	{
		// Token: 0x06000C39 RID: 3129 RVA: 0x00031926 File Offset: 0x0002FB26
		public XmlDocumentWrapper(XmlDocument document)
			: base(document)
		{
			this._document = document;
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x00031936 File Offset: 0x0002FB36
		public IXmlNode CreateComment(string data)
		{
			return new XmlNodeWrapper(this._document.CreateComment(data));
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x00031949 File Offset: 0x0002FB49
		public IXmlNode CreateTextNode(string text)
		{
			return new XmlNodeWrapper(this._document.CreateTextNode(text));
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x0003195C File Offset: 0x0002FB5C
		public IXmlNode CreateCDataSection(string data)
		{
			return new XmlNodeWrapper(this._document.CreateCDataSection(data));
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x0003196F File Offset: 0x0002FB6F
		public IXmlNode CreateWhitespace(string text)
		{
			return new XmlNodeWrapper(this._document.CreateWhitespace(text));
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x00031982 File Offset: 0x0002FB82
		public IXmlNode CreateSignificantWhitespace(string text)
		{
			return new XmlNodeWrapper(this._document.CreateSignificantWhitespace(text));
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x00031995 File Offset: 0x0002FB95
		public IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone)
		{
			return new XmlDeclarationWrapper(this._document.CreateXmlDeclaration(version, encoding, standalone));
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x000319AA File Offset: 0x0002FBAA
		public IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset)
		{
			return new XmlDocumentTypeWrapper(this._document.CreateDocumentType(name, publicId, systemId, null));
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x000319C0 File Offset: 0x0002FBC0
		public IXmlNode CreateProcessingInstruction(string target, string data)
		{
			return new XmlNodeWrapper(this._document.CreateProcessingInstruction(target, data));
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x000319D4 File Offset: 0x0002FBD4
		public IXmlElement CreateElement(string elementName)
		{
			return new XmlElementWrapper(this._document.CreateElement(elementName));
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x000319E7 File Offset: 0x0002FBE7
		public IXmlElement CreateElement(string qualifiedName, string namespaceUri)
		{
			return new XmlElementWrapper(this._document.CreateElement(qualifiedName, namespaceUri));
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x000319FB File Offset: 0x0002FBFB
		public IXmlNode CreateAttribute(string name, string value)
		{
			return new XmlNodeWrapper(this._document.CreateAttribute(name))
			{
				Value = value
			};
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x00031A15 File Offset: 0x0002FC15
		public IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value)
		{
			return new XmlNodeWrapper(this._document.CreateAttribute(qualifiedName, namespaceUri))
			{
				Value = value
			};
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000C46 RID: 3142 RVA: 0x00031A30 File Offset: 0x0002FC30
		public IXmlElement DocumentElement
		{
			get
			{
				if (this._document.DocumentElement == null)
				{
					return null;
				}
				return new XmlElementWrapper(this._document.DocumentElement);
			}
		}

		// Token: 0x040003CA RID: 970
		private readonly XmlDocument _document;
	}
}
