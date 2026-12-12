using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000EC RID: 236
	internal class XDocumentWrapper : XContainerWrapper, IXmlDocument, IXmlNode
	{
		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x00031EB4 File Offset: 0x000300B4
		private XDocument Document
		{
			get
			{
				return (XDocument)base.WrappedNode;
			}
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x00031EC1 File Offset: 0x000300C1
		public XDocumentWrapper(XDocument document)
			: base(document)
		{
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000C98 RID: 3224 RVA: 0x00031ECC File Offset: 0x000300CC
		public override List<IXmlNode> ChildNodes
		{
			get
			{
				List<IXmlNode> childNodes = base.ChildNodes;
				if (this.Document.Declaration != null && (childNodes.Count == 0 || childNodes[0].NodeType != XmlNodeType.XmlDeclaration))
				{
					childNodes.Insert(0, new XDeclarationWrapper(this.Document.Declaration));
				}
				return childNodes;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000C99 RID: 3225 RVA: 0x00031F1D File Offset: 0x0003011D
		protected override bool HasChildNodes
		{
			get
			{
				return base.HasChildNodes || this.Document.Declaration != null;
			}
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x00031F37 File Offset: 0x00030137
		public IXmlNode CreateComment(string text)
		{
			return new XObjectWrapper(new XComment(text));
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x00031F44 File Offset: 0x00030144
		public IXmlNode CreateTextNode(string text)
		{
			return new XObjectWrapper(new XText(text));
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x00031F51 File Offset: 0x00030151
		public IXmlNode CreateCDataSection(string data)
		{
			return new XObjectWrapper(new XCData(data));
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x00031F5E File Offset: 0x0003015E
		public IXmlNode CreateWhitespace(string text)
		{
			return new XObjectWrapper(new XText(text));
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x00031F6B File Offset: 0x0003016B
		public IXmlNode CreateSignificantWhitespace(string text)
		{
			return new XObjectWrapper(new XText(text));
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x00031F78 File Offset: 0x00030178
		public IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone)
		{
			return new XDeclarationWrapper(new XDeclaration(version, encoding, standalone));
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x00031F87 File Offset: 0x00030187
		public IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset)
		{
			return new XDocumentTypeWrapper(new XDocumentType(name, publicId, systemId, internalSubset));
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x00031F98 File Offset: 0x00030198
		public IXmlNode CreateProcessingInstruction(string target, string data)
		{
			return new XProcessingInstructionWrapper(new XProcessingInstruction(target, data));
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x00031FA6 File Offset: 0x000301A6
		public IXmlElement CreateElement(string elementName)
		{
			return new XElementWrapper(new XElement(elementName));
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00031FB8 File Offset: 0x000301B8
		public IXmlElement CreateElement(string qualifiedName, string namespaceUri)
		{
			return new XElementWrapper(new XElement(XName.Get(MiscellaneousUtils.GetLocalName(qualifiedName), namespaceUri)));
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00031FD0 File Offset: 0x000301D0
		public IXmlNode CreateAttribute(string name, string value)
		{
			return new XAttributeWrapper(new XAttribute(name, value));
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x00031FE3 File Offset: 0x000301E3
		public IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value)
		{
			return new XAttributeWrapper(new XAttribute(XName.Get(MiscellaneousUtils.GetLocalName(qualifiedName), namespaceUri), value));
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000CA6 RID: 3238 RVA: 0x00031FFC File Offset: 0x000301FC
		public IXmlElement DocumentElement
		{
			get
			{
				if (this.Document.Root == null)
				{
					return null;
				}
				return new XElementWrapper(this.Document.Root);
			}
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00032020 File Offset: 0x00030220
		public override IXmlNode AppendChild(IXmlNode newChild)
		{
			XDeclarationWrapper xdeclarationWrapper = newChild as XDeclarationWrapper;
			if (xdeclarationWrapper != null)
			{
				this.Document.Declaration = xdeclarationWrapper.Declaration;
				return xdeclarationWrapper;
			}
			return base.AppendChild(newChild);
		}
	}
}
